using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // Constitution Article 1: all food and every coin upgrade can be reached without spending money or watching ads.
    public class FairPlayTests
    {
        /// <summary>Plays a shift like an unhurried person: one tap every 1.2 seconds.</summary>
        internal static Shift Play(PlayerProgress progress, int seed, double secondsPerTap = 1.2, params Booster[] boosters) => Play(progress, seed, out _, secondsPerTap, boosters);

        private static Shift Play(PlayerProgress progress, int seed, out Kitchen kitchen, double secondsPerTap = 1.2, params Booster[] boosters)
        {
            var shift = new Shift(Boosters.SecondsWith(boosters), extraPerDish: progress.Shop.ExtraPerDish, extraPercent: progress.Shop.ExtraPercent, tipMultiplier: progress.Shop.TipMultiplier);
            kitchen = new Kitchen(progress.Menu, progress.Shop);
            var arrivals = new CustomerArrivals(progress.Menu, seed, progress.Shop.PatienceMultiplier, KitchenRules.MaxDishes(progress.ChefLevel));
            while (!shift.IsOver)
            {
                shift.Tick(secondsPerTap);
                kitchen.Tick(secondsPerTap);
                var guest = arrivals.Tick(secondsPerTap, shift.Customers.Count(c => c.IsWaiting) < 3);
                if (guest != null) shift.AddCustomer(guest);
                Tap(shift, kitchen);
            }
            return shift;
        }

        private static void Tap(Shift shift, Kitchen kitchen)
        {
            if (kitchen.Counter.Trays.Any(t => t.IsFinished && shift.Serve(t).Success)) return;
            for (var i = 0; i < kitchen.Stations.Count; i++)
            {
                if (kitchen.Stations[i].State != StationState.Burnt && kitchen.Stations[i].State != StationState.Ready) continue;
                var result = kitchen.Collect(i);
                if (result.Success || result.Error == StationError.Burnt) return;
            }
            foreach (var dish in shift.Customers.Where(c => c.IsWaiting).SelectMany(c => c.Order.Where(c.Wants)))
                foreach (var item in dish.Ingredients)
                    if (kitchen.Counter.HasRoomFor(item) && kitchen.Stations.All(s => s.Item != item) && kitchen.Take(item).Success) return;
        }

        /// <summary>Always buys the cheapest coin upgrade they can afford.</summary>
        private static void BuyUpgrades(PlayerProgress progress)
        {
            while (true)
            {
                var next = progress.Shop.IdsFor(Currency.Coins).Where(id => progress.Shop.GetNextCost(id) != null).OrderBy(id => progress.Shop.GetNextCost(id)).FirstOrDefault();
                if (next is null || !progress.Shop.Purchase(next, progress.Wallet).Success) return;
            }
        }

        private static PlayerProgress AfterShifts(int count, int seed)
        {
            var progress = new PlayerProgress();
            for (var i = 0; i < count; i++)
            {
                progress.FinishShift(Play(progress, seed * 1000 + i));
                BuyUpgrades(progress);
            }
            return progress;
        }

        [Test]
        public void FirstShift_CalmBeginner_CanBuyAnUpgradeAndUnlocksFoodSoon()
        {
            for (var seed = 1; seed <= 20; seed++)
            {
                var progress = AfterShifts(1, seed);
                Assert.That(progress.Shop.Ids.Any(id => progress.Shop.GetLevel(id) > 0), Is.True, "seed " + seed);
                Assert.That(AfterShifts(3, seed).ChefLevel, Is.GreaterThanOrEqualTo(2), "seed " + seed);
            }
        }

        [Test]
        public void AllFood_IsUnlockedByPlayingTwentyShifts()
        {
            for (var seed = 1; seed <= 10; seed++)
                Assert.That(AfterShifts(20, seed).NextUnlock, Is.Null, "seed " + seed);
        }

        [Test]
        public void AllCoinUpgrades_CanBeEarnedByPlayingSixtyShifts()
        {
            for (var seed = 1; seed <= 5; seed++)
            {
                var shop = AfterShifts(60, seed).Shop;
                Assert.That(shop.IdsFor(Currency.Coins).All(id => shop.GetNextCost(id) is null), Is.True, "seed " + seed);
            }
        }

        [TestCase(1, 0)]
        [TestCase(3, 1)]
        [TestCase(5, 2)]
        [TestCase(8, 4)]
        [TestCase(30, 5)]
        public void ShiftGoals_CalmPlayerWithoutEliteUpgrades_GetsAllStarsInMostShifts(int chefLevel, int upgradeLevel)
        {
            var all = Enumerable.Range(1, 200).Count(seed =>
            {
                var progress = new PlayerProgress(ChefLevel.XpFor(chefLevel), 0, new Dictionary<string, int>
                {
                    [UpgradeIds.FasterStove] = upgradeLevel, [UpgradeIds.ComfyChairs] = upgradeLevel,
                    [UpgradeIds.SturdyPans] = upgradeLevel, [UpgradeIds.FreshIngredients] = upgradeLevel,
                });
                var shift = Play(progress, seed, out var kitchen);
                return ShiftGoals.CountStars(ShiftGoals.Choose(chefLevel, seed), shift, kitchen) == ShiftGoals.PerShift;
            });
            Assert.That(all, Is.GreaterThan(120), "of 200 shifts");
        }

        [TestCase(UpgradeIds.FasterStove)]
        [TestCase(UpgradeIds.ComfyChairs)]
        [TestCase(UpgradeIds.FreshIngredients)]
        public void Upgrade_Maxed_EarnsMoreThanWithout(string upgrade) // nobody pays for something that does nothing
        {
            var plain = Average(new Dictionary<string, int>());
            Assert.That(Average(new Dictionary<string, int> { [upgrade] = 5 }), Is.GreaterThan(plain * 1.05));
        }

        private static double Average(IReadOnlyDictionary<string, int> upgrades) =>
            Enumerable.Range(1, 100).Average(seed => Play(new PlayerProgress(ChefLevel.XpFor(5), 0, upgrades), seed).EarnedCoins);
    }
}
