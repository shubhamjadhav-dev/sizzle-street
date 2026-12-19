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
            var shift = progress.NewShift(boosters);
            kitchen = progress.NewKitchen(boosters);
            var arrivals = progress.NewArrivals(seed);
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
                var next = progress.Shop.IdsFor(Currency.Coins).Where(id => progress.Shop.GetNextCost(id) != null && progress.UnlockLevelOf(id) <= progress.ChefLevel)
                    .OrderBy(id => progress.Shop.GetNextCost(id)).FirstOrDefault();
                if (next is null || !progress.BuyUpgrade(next).Success) return;
            }
        }

        private static bool HasAllCoinUpgrades(PlayerProgress progress) => progress.Shop.IdsFor(Currency.Coins).All(id => progress.Shop.GetNextCost(id) is null);

        private static PlayerProgress AfterShifts(int count, int seed, double secondsPerTap = 1.2)
        {
            var progress = new PlayerProgress();
            for (var i = 0; i < count; i++)
            {
                progress.FinishShift(Play(progress, seed * 1000 + i, secondsPerTap));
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
        public void AllFood_IsUnlockedByPlayingSeventyShifts()
        {
            for (var seed = 1; seed <= 10; seed++)
                Assert.That(AfterShifts(70, seed).NextUnlock, Is.Null, "seed " + seed);
        }

        [Test]
        public void AllCoinUpgrades_CanBeEarnedByPlayingOnly()
        {
            for (var seed = 1; seed <= 3; seed++) Assert.That(HasAllCoinUpgrades(AfterShifts(200, seed)), Is.True, "seed " + seed);
        }

        [Test]
        public void AllCoinUpgrades_FastPlayer_LastForAtLeastAHundredShifts() // two and a half hours of cooking; it used to be half an hour
        {
            for (var seed = 1; seed <= 3; seed++) Assert.That(HasAllCoinUpgrades(AfterShifts(100, seed, 0.6)), Is.False, "seed " + seed);
        }

        [Test]
        public void Upgrades_SomethingNewIsNeverFarAway() // Constitution Art. 1: progress without paying must not turn into waiting
        {
            var progress = new PlayerProgress();
            var without = 0;
            for (var i = 0; i < 100; i++)
            {
                var before = progress.Shop.Ids.Sum(progress.Shop.GetLevel);
                progress.FinishShift(Play(progress, 7000 + i));
                BuyUpgrades(progress);
                without = progress.Shop.Ids.Sum(progress.Shop.GetLevel) == before ? without + 1 : 0;
                Assert.That(without, Is.LessThan(6), "shift " + i);
            }
        }

        private static Dictionary<string, int> Owning(int upgradeLevel, int recipeLevel)
        {
            var upgrades = KitchenRules.Dishes.ToDictionary(d => UpgradeIds.Recipe(d.Id), _ => recipeLevel);
            foreach (var id in new[] { UpgradeIds.FasterStove, UpgradeIds.ComfyChairs, UpgradeIds.SturdyPans, UpgradeIds.FreshIngredients }) upgrades[id] = upgradeLevel;
            return upgrades;
        }

        [TestCase(1, 0, 0)]
        [TestCase(3, 1, 0)]
        [TestCase(5, 2, 0)]
        [TestCase(8, 4, 1)]
        [TestCase(12, 5, 2)] // what a player owns who keeps spending their coins
        [TestCase(30, 5, 3)]
        public void ShiftGoals_CalmPlayerWithoutEliteUpgrades_GetsAllStarsInMostShifts(int chefLevel, int upgradeLevel, int recipeLevel)
        {
            var all = Enumerable.Range(1, 200).Count(seed =>
            {
                var progress = new PlayerProgress(ChefLevel.XpFor(chefLevel), 0, Owning(upgradeLevel, recipeLevel));
                var shift = Play(progress, seed, out var kitchen);
                return ShiftGoals.CountStars(ShiftGoals.Choose(chefLevel, seed), shift, kitchen) == ShiftGoals.PerShift;
            });
            Assert.That(all, Is.GreaterThan(120), "of 200 shifts");
        }

        [TestCase(1, 0, 0)]
        [TestCase(5, 2, 0)]
        [TestCase(13, 5, 2)]
        [TestCase(30, 5, 3)]
        public void DailyTasks_CalmPlayer_FinishesAllWithinFourShiftsOnMostDays(int chefLevel, int upgradeLevel, int recipeLevel)
        {
            var days = Enumerable.Range(739000, 100).Count(day =>
            {
                var progress = new PlayerProgress(ChefLevel.XpFor(chefLevel), 0, Owning(upgradeLevel, recipeLevel));
                progress.Daily.BeginDay(day, chefLevel);
                var asked = progress.Daily.Tasks.Single(t => t.Dish != null).Dish!;
                if (!progress.Menu.Contains(asked)) // the menu is full: make room, as the game tells the player to do
                {
                    progress.ToggleDish(progress.Menu.Last().Id);
                    progress.ToggleDish(asked.Id);
                }
                for (var i = 0; i < 4; i++)
                {
                    var goals = progress.NextGoals;
                    var shift = Play(progress, day * 10 + i, out var kitchen);
                    progress.FinishShift(shift, ShiftGoals.CountStars(goals, shift, kitchen));
                }
                return progress.Daily.FinishedCount == progress.Daily.Tasks.Count;
            });
            Assert.That(days, Is.GreaterThan(85), "of 100 days");
        }

        [Test]
        public void DailyRewards_ThreeShiftsADay_StillLeaveSomethingToBuyAfterThreeWeeks()
        {
            var progress = new PlayerProgress();
            for (var day = 0; day < 21; day++)
            {
                progress.Daily.BeginDay(739000 + day, progress.ChefLevel);
                progress.ClaimDailyBonus();
                for (var i = 0; i < 3; i++)
                {
                    progress.FinishShift(Play(progress, day * 10 + i, 0.6), stars: 3);
                    BuyUpgrades(progress);
                }
            }
            Assert.That(HasAllCoinUpgrades(progress), Is.False);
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
