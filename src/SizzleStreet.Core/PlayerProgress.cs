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
        /// <summary>Coins for the "Free coins" ad, once per shift.</summary>
        public const int FreeCoins = 25;

        /// <summary>The bonus ad adds one part in four of what the shift earned: helpful, but never more important than cooking.</summary>
        private const int BonusShare = 4, SmallestBonus = 10;

        /// <summary>The store reports a purchase again only while it is unconfirmed, so remembering the latest ones is enough.</summary>
        private const int RememberedPurchases = 100;

        private readonly List<string> _deliveredPurchases;
        private readonly HashSet<string> _dishesOff;
        private Shift? _lastFinished;

        public PlayerProgress() : this(0, 0, new Dictionary<string, int>()) { }

        public PlayerProgress(int xp, int coins, IReadOnlyDictionary<string, int> upgradeLevels, bool tutorialSeen = false,
            IEnumerable<string>? deliveredPurchases = null, bool freeCoinsAvailable = true, IEnumerable<string>? dishesOff = null)
        {
            if (xp < 0) throw new ArgumentOutOfRangeException(nameof(xp));
            if (upgradeLevels is null) throw new ArgumentNullException(nameof(upgradeLevels));
            Xp = xp;
            Wallet = new Wallet(coins);
            Shop = UpgradeShop.CreateDefault(upgradeLevels);
            TutorialSeen = tutorialSeen;
            FreeCoinsAvailable = freeCoinsAvailable;
            _deliveredPurchases = deliveredPurchases?.ToList() ?? new List<string>();
            _dishesOff = new HashSet<string>(dishesOff ?? Enumerable.Empty<string>(), StringComparer.Ordinal);
            if (Menu.Count == 0) _dishesOff.Clear();
        }

        /// <summary>Experience from cooking. It never goes down.</summary>
        public int Xp { get; private set; }
        public int ChefLevel => Core.ChefLevel.FromXp(Xp);
        public Wallet Wallet { get; }
        public UpgradeShop Shop { get; }

        /// <summary>True once the player finished or skipped the tutorial.</summary>
        public bool TutorialSeen { get; private set; }

        /// <summary>What the restaurant sells now: unlocked and not switched off by the player. Never empty.</summary>
        public IReadOnlyList<Recipe> Menu => KitchenRules.Dishes.Where(d => IsUnlocked(d) && !_dishesOff.Contains(d.Id)).ToList();

        /// <summary>The next dish the player will unlock, or null when they have everything.</summary>
        public Recipe? NextUnlock => KitchenRules.Dishes.FirstOrDefault(d => !IsUnlocked(d));

        /// <summary>Dishes the player took off the menu.</summary>
        public IEnumerable<string> DishesOff => _dishesOff.OrderBy(id => id, StringComparer.Ordinal);

        /// <summary>Coins the bonus ad adds for the shift that just ended; 0 if there is nothing to claim.</summary>
        public int BonusReward { get; private set; }

        /// <summary>False after the "Free coins" ad, until the next shift is finished.</summary>
        public bool FreeCoinsAvailable { get; private set; }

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
            if (_dishesOff.Remove(dish.Id)) return MenuOutcome.Changed;
            if (Menu.Count == 1) return MenuOutcome.LastDish;
            _dishesOff.Add(dish.Id);
            return MenuOutcome.Changed;
        }

        /// <summary>Adds the coins and experience of a finished shift. Returns the dishes it unlocked.</summary>
        public IReadOnlyList<Recipe> FinishShift(Shift shift)
        {
            if (shift is null) throw new ArgumentNullException(nameof(shift));
            if (!shift.IsOver) throw new InvalidOperationException("The shift is not finished yet.");
            if (ReferenceEquals(shift, _lastFinished)) throw new InvalidOperationException("This shift was already paid out.");
            _lastFinished = shift;
            var locked = KitchenRules.Dishes.Where(d => !IsUnlocked(d)).ToList();
            Wallet.Add(shift.EarnedCoins);
            Xp = (int)Math.Min(int.MaxValue, (long)Xp + shift.EarnedXp);
            BonusReward = shift.EarnedCoins == 0 ? 0 : Math.Max(SmallestBonus, (shift.EarnedCoins + BonusShare - 1) / BonusShare);
            FreeCoinsAvailable = true;
            return locked.Where(IsUnlocked).ToList();
        }

        /// <summary>Pays out the bonus ad, once per shift. Returns the coins added.</summary>
        public int ClaimBonus()
        {
            var coins = BonusReward;
            BonusReward = 0;
            Wallet.Add(coins);
            return coins;
        }

        /// <summary>Pays out the "Free coins" ad, once per shift. Returns the coins added.</summary>
        public int ClaimFreeCoins()
        {
            if (!FreeCoinsAvailable) return 0;
            FreeCoinsAvailable = false;
            Wallet.Add(FreeCoins);
            return FreeCoins;
        }

        /// <summary>
        /// Pays out a coin pack that the store says was paid for. The same purchase can be reported more than once
        /// (after a crash, for example) and is paid out only the first time. Save before confirming it to the store.
        /// </summary>
        public DeliveryOutcome Deliver(string productId, string transactionId)
        {
            if (string.IsNullOrWhiteSpace(transactionId)) throw new ArgumentException("Transaction id is required.", nameof(transactionId));
            var pack = CoinPack.All.FirstOrDefault(p => p.Id == productId);
            if (pack is null) return DeliveryOutcome.UnknownProduct;
            var fingerprint = Fnv.Hash64(transactionId).ToString("x16", CultureInfo.InvariantCulture);
            if (_deliveredPurchases.Contains(fingerprint)) return DeliveryOutcome.AlreadyDelivered;
            Wallet.Add(pack.Coins);
            _deliveredPurchases.Add(fingerprint);
            if (_deliveredPurchases.Count > RememberedPurchases) _deliveredPurchases.RemoveAt(0);
            return DeliveryOutcome.Delivered;
        }
    }
}
