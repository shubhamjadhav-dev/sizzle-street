#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>Everything a player keeps between shifts and between sessions.</summary>
    public sealed class PlayerProgress
    {
        /// <summary>Diamonds for the "Free diamonds" ad, once per shift: few, but enough for an elite upgrade in the end.</summary>
        public const int FreeDiamonds = 2;

        /// <summary>Diamonds for every new chef level, so that playing alone also leads to elite upgrades.</summary>
        public const int DiamondsPerChefLevel = 5;

        /// <summary>The bonus ad adds one part in four of what the shift earned: helpful, but never more important than cooking.</summary>
        private const int BonusShare = 4, SmallestBonus = 10;

        /// <summary>The store reports a purchase again only while it is unconfirmed, so remembering the latest ones is enough.</summary>
        private const int RememberedPurchases = 100;

        private readonly List<string> _deliveredPurchases;
        private readonly HashSet<string> _dishesOff;
        private Shift? _lastFinished;

        public PlayerProgress() : this(0, 0, new Dictionary<string, int>()) { }

        public PlayerProgress(int xp, int coins, IReadOnlyDictionary<string, int> upgradeLevels, bool tutorialSeen = false,
            IEnumerable<string>? deliveredPurchases = null, bool freeDiamondsAvailable = true, IEnumerable<string>? dishesOff = null, int diamonds = 0, Daily? daily = null)
        {
            if (xp < 0) throw new ArgumentOutOfRangeException(nameof(xp));
            if (upgradeLevels is null) throw new ArgumentNullException(nameof(upgradeLevels));
            Xp = xp;
            Wallet = new Wallet(coins, diamonds);
            Shop = UpgradeShop.CreateDefault(upgradeLevels);
            TutorialSeen = tutorialSeen;
            Daily = daily ?? new Daily();
            FreeDiamondsAvailable = freeDiamondsAvailable;
            _deliveredPurchases = deliveredPurchases?.ToList() ?? new List<string>();
            _dishesOff = new HashSet<string>(dishesOff ?? Enumerable.Empty<string>(), StringComparer.Ordinal);
            if (Menu.Count == 0) _dishesOff.Clear();
            KeepMenuSmall();
        }

        /// <summary>Experience from cooking. It never goes down.</summary>
        public int Xp { get; private set; }
        public int ChefLevel => Core.ChefLevel.FromXp(Xp);
        public Wallet Wallet { get; }
        public UpgradeShop Shop { get; }

        /// <summary>The daily bonus and the daily tasks.</summary>
        public Daily Daily { get; }

        /// <summary>What the last finished shift paid for daily tasks.</summary>
        public DailyReward TaskReward { get; private set; } = new DailyReward(0, 0);

        /// <summary>True once the player finished or skipped the tutorial.</summary>
        public bool TutorialSeen { get; private set; }

        /// <summary>What the restaurant sells now: unlocked and not switched off. Never empty, never more than the counter holds.</summary>
        public IReadOnlyList<Recipe> Menu => KitchenRules.Dishes.Where(d => IsUnlocked(d) && !_dishesOff.Contains(d.Id)).ToList();

        /// <summary>The next dish the player will unlock, or null when they have everything.</summary>
        public Recipe? NextUnlock => KitchenRules.Dishes.FirstOrDefault(d => !IsUnlocked(d));

        /// <summary>The goals of the next shift. They stay the same until a shift gives experience, so reopening the game does not change them.</summary>
        public IReadOnlyList<ShiftGoal> NextGoals => ShiftGoals.Choose(ChefLevel, Xp);

        /// <summary>Dishes the player took off the menu.</summary>
        public IEnumerable<string> DishesOff => _dishesOff.OrderBy(id => id, StringComparer.Ordinal);

        /// <summary>Diamonds the last finished shift gave for new chef levels.</summary>
        public int LevelDiamonds { get; private set; }

        /// <summary>Coins the bonus ad adds for the shift that just ended; 0 if there is nothing to claim.</summary>
        public int BonusReward { get; private set; }

        /// <summary>False after the "Free diamonds" ad, until the next shift is finished.</summary>
        public bool FreeDiamondsAvailable { get; private set; }

        /// <summary>Diamonds still missing to own every elite upgrade. At 0 there is nothing to buy more of them for.</summary>
        public int DiamondsNeeded => Math.Max(0, Shop.IdsFor(Currency.Diamonds).Sum(id => Shop.GetNextCost(id) ?? 0) - Wallet.Diamonds);

        /// <summary>Fingerprints of the purchases already paid out, oldest first.</summary>
        public IReadOnlyList<string> DeliveredPurchases => _deliveredPurchases;

        public void MarkTutorialSeen() => TutorialSeen = true;

        public bool IsUnlocked(Recipe dish)
        {
            if (dish is null) throw new ArgumentNullException(nameof(dish));
            return dish.UnlockLevel <= ChefLevel;
        }

        /// <summary>Takes a dish off the menu, or puts it back.</summary>
        public MenuOutcome ToggleDish(string dishId)
        {
            var dish = KitchenRules.Dishes.FirstOrDefault(d => d.Id == dishId);
            if (dish is null || !IsUnlocked(dish)) return MenuOutcome.Locked;
            if (_dishesOff.Contains(dish.Id))
            {
                if (Menu.Count >= KitchenRules.MenuSize) return MenuOutcome.MenuFull;
                _dishesOff.Remove(dish.Id);
                return MenuOutcome.Changed;
            }
            if (Menu.Count == 1) return MenuOutcome.LastDish;
            _dishesOff.Add(dish.Id);
            return MenuOutcome.Changed;
        }

        /// <summary>The chef level an upgrade needs: that of the first dish it is for. 1 for all others.</summary>
        public int UnlockLevelOf(string upgradeId)
        {
            var dishes = KitchenRules.Dishes.Where(d => UpgradeIds.Recipe(d.Id) == upgradeId
                || KitchenRules.Machines.Any(machine => UpgradeIds.Machine(machine) == upgradeId && KitchenRules.IsMadeOn(d, machine)));
            return dishes.Select(d => d.UnlockLevel).DefaultIfEmpty(1).Min();
        }

        /// <summary>Buys the next level of an upgrade, unless its food is still locked.</summary>
        public PurchaseResult BuyUpgrade(string upgradeId) =>
            UnlockLevelOf(upgradeId) > ChefLevel ? PurchaseResult.Fail(PurchaseError.Locked) : Shop.Purchase(upgradeId, Wallet);

        /// <summary>The next shift, with everything the player owns.</summary>
        public Shift NewShift(ICollection<Booster> boosters) => new Shift(Boosters.SecondsWith(boosters), Shop.ExtraPerDish, Shop.ExtraPercent, Shop.TipMultiplier,
            cookiePlates: boosters.Contains(Booster.Cookies) ? 1 : 0, extraFor: Shop.ExtraFor);

        /// <summary>The kitchen of the next shift.</summary>
        public Kitchen NewKitchen(ICollection<Booster> boosters) => new Kitchen(Menu, Shop, neverBurns: boosters.Contains(Booster.CoolStove));

        /// <summary>The customers of the next shift.</summary>
        public CustomerArrivals NewArrivals(int seed) => new CustomerArrivals(Menu, seed, Shop.PatienceMultiplier, KitchenRules.MaxDishes(ChefLevel));

        /// <summary>False if an upgrade the player owns already does what the booster does.</summary>
        public bool Needs(Booster booster) => booster != Booster.CoolStove || !Shop.MovesFoodByItself;

        /// <summary>
        /// Pays for the boosters of one shift: all of them or none. Do not save until the shift is finished; then closing the game
        /// during the shift loses neither the shift nor the coins.
        /// </summary>
        public BoosterOutcome BuyBoosters(IEnumerable<Booster> boosters)
        {
            if (boosters is null) throw new ArgumentNullException(nameof(boosters));
            var chosen = boosters.Distinct().ToList();
            if (!chosen.All(Needs)) return BoosterOutcome.NotNeeded;
            return Wallet.TrySpend(chosen.Sum(Boosters.PriceOf)) ? BoosterOutcome.Bought : BoosterOutcome.NotEnoughCoins;
        }

        /// <summary>When more dishes are unlocked than the counter holds, the newest ones wait until the player makes room.</summary>
        private void KeepMenuSmall()
        {
            foreach (var dish in Menu.Skip(KitchenRules.MenuSize)) _dishesOff.Add(dish.Id);
        }

        /// <summary>Adds the coins, experience and new-level diamonds of a finished shift. Returns the dishes it unlocked.</summary>
        /// <param name="stars">Goals reached, from ShiftGoals.CountStars. Each pays a few coins.</param>
        public IReadOnlyList<Recipe> FinishShift(Shift shift, int stars = 0)
        {
            if (shift is null) throw new ArgumentNullException(nameof(shift));
            if (stars < 0 || stars > ShiftGoals.PerShift) throw new ArgumentOutOfRangeException(nameof(stars));
            if (!shift.IsOver) throw new InvalidOperationException("The shift is not finished yet.");
            if (ReferenceEquals(shift, _lastFinished)) throw new InvalidOperationException("This shift was already paid out.");
            _lastFinished = shift;
            var locked = KitchenRules.Dishes.Where(d => !IsUnlocked(d)).ToList();
            var levelBefore = ChefLevel;
            Wallet.Add(shift.EarnedCoins);
            Wallet.Add(stars * ShiftGoals.StarCoins);
            TaskReward = Daily.Count(shift, stars);
            Pay(TaskReward);
            Xp = (int)Math.Min(int.MaxValue, (long)Xp + shift.EarnedXp);
            LevelDiamonds = (ChefLevel - levelBefore) * DiamondsPerChefLevel;
            Wallet.AddDiamonds(LevelDiamonds);
            BonusReward = shift.EarnedCoins == 0 ? 0 : Math.Max(SmallestBonus, (shift.EarnedCoins + BonusShare - 1) / BonusShare);
            FreeDiamondsAvailable = true;
            KeepMenuSmall();
            return locked.Where(IsUnlocked).ToList();
        }

        /// <summary>Pays out the gift of today. Returns it, or null if it was already taken.</summary>
        public DailyReward? ClaimDailyBonus()
        {
            var gift = Daily.TakeBonus();
            if (gift != null) Pay(gift);
            return gift;
        }

        private void Pay(DailyReward reward)
        {
            Wallet.Add(reward.Coins);
            Wallet.AddDiamonds(reward.Diamonds);
        }

        /// <summary>Pays out the bonus ad, once per shift. Returns the coins added.</summary>
        public int ClaimBonus()
        {
            var coins = BonusReward;
            BonusReward = 0;
            Wallet.Add(coins);
            return coins;
        }

        /// <summary>Pays out the "Free diamonds" ad, once per shift. Returns the diamonds added.</summary>
        public int ClaimFreeDiamonds()
        {
            if (!FreeDiamondsAvailable) return 0;
            FreeDiamondsAvailable = false;
            Wallet.AddDiamonds(FreeDiamonds);
            return FreeDiamonds;
        }

        /// <summary>
        /// Pays out a diamond pack that the store says was paid for. The same purchase can be reported more than once
        /// (after a crash, for example) and is paid out only the first time. Save before confirming it to the store.
        /// </summary>
        public DeliveryOutcome Deliver(string productId, string transactionId)
        {
            if (string.IsNullOrWhiteSpace(transactionId)) throw new ArgumentException("Transaction id is required.", nameof(transactionId));
            var pack = DiamondPack.All.FirstOrDefault(p => p.Id == productId);
            if (pack is null) return DeliveryOutcome.UnknownProduct;
            var fingerprint = Fnv.Hash64(transactionId).ToString("x16", CultureInfo.InvariantCulture);
            if (_deliveredPurchases.Contains(fingerprint)) return DeliveryOutcome.AlreadyDelivered;
            Wallet.AddDiamonds(pack.Diamonds);
            _deliveredPurchases.Add(fingerprint);
            if (_deliveredPurchases.Count > RememberedPurchases) _deliveredPurchases.RemoveAt(0);
            return DeliveryOutcome.Delivered;
        }
    }
}
