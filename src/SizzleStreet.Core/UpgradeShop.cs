#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    public sealed class UpgradeShop
    {
        private const int ElitePrice = 80;
        private const double SpeedPerMachineLevel = 0.1;

        // Recipe prices are for every coin the dish costs, so that an expensive dish is also expensive to improve.
        private static readonly int[] RecipeCostPerCoin = { 8, 25, 60, 120, 200 };
        private static readonly int[] MachineCost = { 150, 500, 1200, 2400, 4000 };

        private readonly Dictionary<string, UpgradeDefinition> _definitions = new Dictionary<string, UpgradeDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> _levels = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly List<UpgradeDefinition> _order = new List<UpgradeDefinition>();

        public UpgradeShop(IEnumerable<UpgradeDefinition> definitions)
        {
            if (definitions is null) throw new ArgumentNullException(nameof(definitions));
            foreach (var d in definitions)
            {
                if (d is null) throw new ArgumentException("Definitions must not contain null.", nameof(definitions));
                if (_definitions.ContainsKey(d.Id)) throw new ArgumentException($"Duplicate upgrade id '{d.Id}'.", nameof(definitions));
                _definitions.Add(d.Id, d);
                _levels.Add(d.Id, 0);
                _order.Add(d);
            }
        }

        public static UpgradeShop CreateDefault() => CreateDefault(new Dictionary<string, int>());

        /// <summary>The shop as a returning player left it. Upgrades that no longer exist are ignored; levels above the maximum are limited to it.</summary>
        public static UpgradeShop CreateDefault(IReadOnlyDictionary<string, int> levels)
        {
            if (levels is null) throw new ArgumentNullException(nameof(levels));
            var shop = new UpgradeShop(new[]
            {
                new UpgradeDefinition(UpgradeIds.FasterStove, new[] { 50, 120, 250, 500, 900 }),
                new UpgradeDefinition(UpgradeIds.ComfyChairs, new[] { 40, 100, 200, 400, 750 }),
                new UpgradeDefinition(UpgradeIds.SturdyPans, new[] { 60, 140, 280, 500, 850 }),
                new UpgradeDefinition(UpgradeIds.FreshIngredients, new[] { 80, 200, 400, 700, 1200 }),
            }
            .Concat(KitchenRules.Dishes.Select(dish => new UpgradeDefinition(UpgradeIds.Recipe(dish.Id), RecipeCostPerCoin.Select(cost => cost * dish.Price))))
            .Concat(KitchenRules.Machines.Select(machine => new UpgradeDefinition(UpgradeIds.Machine(machine), MachineCost)))
            .Concat(new[]
            {
                Elite(UpgradeIds.SmartStove),
                Elite(UpgradeIds.DoubleStove),
                Elite(UpgradeIds.VipLounge),
                Elite(UpgradeIds.GoldenPlates),
            }));
            foreach (var pair in levels)
            {
                if (pair.Value < 0) throw new ArgumentOutOfRangeException(nameof(levels), pair.Value, "Upgrade levels cannot be negative.");
                if (shop._definitions.TryGetValue(pair.Key, out var definition)) shop._levels[pair.Key] = Math.Min(pair.Value, definition.MaxLevel);
            }
            return shop;
        }

        private static UpgradeDefinition Elite(string id) => new UpgradeDefinition(id, new[] { ElitePrice }, Currency.Diamonds);

        /// <summary>The upgrades sold for one currency, in shop order.</summary>
        public IEnumerable<string> IdsFor(Currency currency) { foreach (var d in _order) if (d.Currency == currency) yield return d.Id; }

        /// <summary>Every upgrade on sale, in shop order.</summary>
        public IEnumerable<string> Ids { get { foreach (var d in _order) yield return d.Id; } }

        /// <summary>+25% cook speed per Faster Stove level.</summary>
        public double CookSpeedMultiplier => 1.0 + 0.25 * GetLevel(UpgradeIds.FasterStove);

        /// <summary>How fast one kind of station cooks: the Faster Stove, and 10% more per level of the machine itself.</summary>
        public double CookSpeedOf(string machine) => CookSpeedMultiplier + SpeedPerMachineLevel * GetLevel(UpgradeIds.Machine(machine));

        /// <summary>Coins added to this dish: a fifth of its price per recipe level, and 1 per level of each machine it is made on.</summary>
        public int ExtraFor(Recipe dish)
        {
            if (dish is null) throw new ArgumentNullException(nameof(dish));
            return GetLevel(UpgradeIds.Recipe(dish.Id)) * RecipeStep(dish)
                + KitchenRules.Machines.Where(machine => KitchenRules.IsMadeOn(dish, machine)).Sum(machine => GetLevel(UpgradeIds.Machine(machine)));
        }

        /// <summary>Coins one recipe level adds.</summary>
        public static int RecipeStep(Recipe dish) => (dish.Price + 4) / 5;

        /// <summary>+20% customer patience per Comfy Chairs level; the VIP Lounge doubles it.</summary>
        public double PatienceMultiplier => (1.0 + 0.2 * GetLevel(UpgradeIds.ComfyChairs)) * (1 + GetLevel(UpgradeIds.VipLounge));

        /// <summary>+25% time before food burns per Sturdy Pans level.</summary>
        public double BurnTimeMultiplier => 1.0 + 0.25 * GetLevel(UpgradeIds.SturdyPans);

        /// <summary>+1 coin for every dish per Fresh Ingredients level.</summary>
        public int ExtraPerDish => GetLevel(UpgradeIds.FreshIngredients);

        /// <summary>The Golden Plates raise everything a dish pays by this many percent.</summary>
        public int ExtraPercent => 50 * GetLevel(UpgradeIds.GoldenPlates);

        /// <summary>The VIP Lounge doubles the tips.</summary>
        public int TipMultiplier => 1 + GetLevel(UpgradeIds.VipLounge);

        /// <summary>With the Double Stove, everything that is cooked or blended makes two.</summary>
        public int PortionsPerCook => 1 + GetLevel(UpgradeIds.DoubleStove);

        /// <summary>With the Smart Stove, finished food goes to its place by itself and never burns.</summary>
        public bool MovesFoodByItself => GetLevel(UpgradeIds.SmartStove) > 0;

        public int GetLevel(string upgradeId) => upgradeId != null && _levels.TryGetValue(upgradeId, out var level) ? level : 0;

        /// <summary>Cost of the next level, or null if the upgrade is unknown or already at max level.</summary>
        public int? GetNextCost(string upgradeId)
        {
            if (upgradeId is null || !_definitions.TryGetValue(upgradeId, out var definition)) return null;
            var current = _levels[upgradeId];
            return current < definition.MaxLevel ? definition.CostPerLevel[current] : (int?)null;
        }

        public PurchaseResult Purchase(string upgradeId, Wallet wallet)
        {
            if (wallet is null) throw new ArgumentNullException(nameof(wallet));
            if (upgradeId is null || !_definitions.TryGetValue(upgradeId, out var definition))
                return PurchaseResult.Fail(PurchaseError.UnknownUpgrade);

            var current = _levels[upgradeId];
            if (current >= definition.MaxLevel) return PurchaseResult.Fail(PurchaseError.MaxLevelReached);
            var cost = definition.CostPerLevel[current];
            if (definition.Currency == Currency.Diamonds)
            {
                if (!wallet.TrySpendDiamonds(cost)) return PurchaseResult.Fail(PurchaseError.InsufficientDiamonds);
            }
            else if (!wallet.TrySpend(cost)) return PurchaseResult.Fail(PurchaseError.InsufficientCoins);

            _levels[upgradeId] = current + 1;
            return PurchaseResult.Ok(current + 1);
        }
    }
}
