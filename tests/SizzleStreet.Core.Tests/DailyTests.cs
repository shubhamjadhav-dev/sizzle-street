using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-16: Collect the daily bonus, UC-17: Finish the daily tasks
    public class DailyTests
    {
        private const int Monday = 739000;

        private static PlayerProgress OnDay(int day, int chefLevel = 1)
        {
            var progress = new PlayerProgress(ChefLevel.XpFor(chefLevel), 0, new Dictionary<string, int>());
            progress.Daily.BeginDay(day, progress.ChefLevel);
            return progress;
        }

        private static Shift Serve(params string[] dishIds)
        {
            var shift = new Shift(30);
            foreach (var id in dishIds)
            {
                var dish = KitchenRules.Dishes.Single(d => d.Id == id);
                shift.AddCustomer(new Customer("c", new[] { dish }, 20));
                var tray = new ServingTray(dish);
                foreach (var item in dish.Ingredients) tray.Add(item);
                shift.Serve(tray);
            }
            shift.Tick(30);
            return shift;
        }

        private static Shift ServeMany(string dishId, int count) => Serve(Enumerable.Repeat(dishId, count).ToArray());

        /// <summary>A day with the wanted tasks, so that tests do not depend on which day has which.</summary>
        private static int DayWith(DailyTaskKind kind, int chefLevel = 1) =>
            Enumerable.Range(Monday, 100).First(day => DailyTasks.Choose(day, chefLevel).Any(t => t.Kind == kind));

        [Test]
        public void ClaimDailyBonus_NewDay_AddsTheFirstGift()
        {
            var progress = OnDay(Monday);
            var gift = progress.ClaimDailyBonus();
            Assert.That(gift, Is.Not.Null);
            Assert.That(gift!.Coins, Is.EqualTo(30));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(30));
        }

        [Test]
        public void ClaimDailyBonus_TwiceOnOneDay_AddsNothing() // UC-16 E1
        {
            var progress = OnDay(Monday);
            progress.ClaimDailyBonus();
            progress.Daily.BeginDay(Monday, 1);
            Assert.That(progress.Daily.BonusReady, Is.False);
            Assert.That(progress.ClaimDailyBonus(), Is.Null);
            Assert.That(progress.Wallet.Coins, Is.EqualTo(30));
        }

        [Test]
        public void ClaimDailyBonus_BeforeAnyDayBegan_AddsNothing()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.ClaimDailyBonus(), Is.Null);
            Assert.That(progress.Wallet.Coins, Is.EqualTo(0));
        }

        [Test]
        public void ClaimDailyBonus_SevenDays_GrowsAndEndsWithDiamondsThenStartsAgain()
        {
            var progress = new PlayerProgress();
            var gifts = new List<DailyReward>();
            for (var day = 0; day < 8; day++)
            {
                progress.Daily.BeginDay(Monday + day, 1);
                gifts.Add(progress.ClaimDailyBonus()!);
            }
            Assert.That(gifts.Take(7).Select(g => g.Coins), Is.Ordered.Ascending);
            Assert.That(gifts.Select(g => g.Diamonds), Is.EqualTo(new[] { 0, 0, 0, 0, 0, 0, 5, 0 }));
            Assert.That(gifts[7].Coins, Is.EqualTo(gifts[0].Coins));
            Assert.That(progress.Wallet.Diamonds, Is.EqualTo(5));
        }

        [Test]
        public void ClaimDailyBonus_AfterMissedDays_GoesOnWhereItWas()
        {
            var progress = OnDay(Monday);
            progress.ClaimDailyBonus();
            progress.Daily.BeginDay(Monday + 30, 1);
            Assert.That(progress.ClaimDailyBonus()!.Coins, Is.EqualTo(40));
        }

        [Test]
        public void ClaimDailyBonus_DateWentBack_IsANewDay() // UC-16 E2
        {
            var progress = OnDay(Monday + 400);
            progress.ClaimDailyBonus();
            progress.Daily.BeginDay(Monday, 1);
            Assert.That(progress.Daily.BonusReady, Is.True);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void BeginDay_InvalidDay_Throws(int day) =>
            Assert.That(() => new Daily().BeginDay(day, 1), Throws.InstanceOf<ArgumentOutOfRangeException>());

        [Test]
        public void Choose_SameDayAndLevel_GivesTheSameTasks() =>
            Assert.That(DailyTasks.Choose(Monday, 5).Select(t => (t.Kind, t.Target, t.Dish)), Is.EqualTo(DailyTasks.Choose(Monday, 5).Select(t => (t.Kind, t.Target, t.Dish))));

        [Test]
        public void Choose_ManyDays_GivesThreeDifferentTasksThatChange()
        {
            var days = Enumerable.Range(Monday, 60).Select(day => DailyTasks.Choose(day, 13)).ToList();
            Assert.That(days.All(tasks => tasks.Count == 3 && tasks.Select(t => t.Kind).Distinct().Count() == 3), Is.True);
            Assert.That(days.SelectMany(tasks => tasks).Select(t => t.Kind).Distinct().Count(), Is.EqualTo(Enum.GetValues(typeof(DailyTaskKind)).Length));
            Assert.That(days.SelectMany(tasks => tasks).Where(t => t.Dish != null).Select(t => t.Dish!.Id).Distinct().Count(), Is.EqualTo(KitchenRules.Dishes.Count));
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(7)]
        public void Choose_AskedDish_IsAlwaysUnlocked(int chefLevel)
        {
            foreach (var day in Enumerable.Range(Monday, 100))
                Assert.That(DailyTasks.Choose(day, chefLevel).Single(t => t.Kind == DailyTaskKind.ServeDish).Dish!.UnlockLevel, Is.LessThanOrEqualTo(chefLevel));
        }

        [Test]
        public void FinishShift_CountsOnlyTheAskedDish()
        {
            var progress = OnDay(Monday);
            var index = progress.Daily.Tasks.ToList().FindIndex(t => t.Kind == DailyTaskKind.ServeDish);
            var asked = progress.Daily.Tasks[index].Dish!.Id;
            progress.FinishShift(Serve(asked, asked, asked == "burger" ? "fries" : "burger"));
            Assert.That(progress.Daily.DoneOf(index), Is.EqualTo(2));
        }

        [TestCase(DailyTaskKind.ServeDishes, 3)]
        [TestCase(DailyTaskKind.EarnStars, 2)]
        [TestCase(DailyTaskKind.FinishShifts, 1)]
        public void FinishShift_CountsTowardsTheTask(DailyTaskKind kind, int expected)
        {
            var progress = OnDay(DayWith(kind));
            progress.FinishShift(Serve("burger", "fries", "fries"), stars: 2);
            var index = progress.Daily.Tasks.ToList().FindIndex(t => t.Kind == kind);
            Assert.That(progress.Daily.DoneOf(index), Is.EqualTo(expected));
        }

        [Test]
        public void FinishShift_CountsEarnedCoins()
        {
            var progress = OnDay(DayWith(DailyTaskKind.EarnCoins));
            var shift = Serve("burger");
            progress.FinishShift(shift);
            Assert.That(progress.Daily.DoneOf(progress.Daily.Tasks.ToList().FindIndex(t => t.Kind == DailyTaskKind.EarnCoins)), Is.EqualTo(shift.EarnedCoins));
        }

        [Test]
        public void FinishShift_NothingServed_IsNoFinishedShift() // no reward for doing nothing
        {
            var progress = OnDay(DayWith(DailyTaskKind.FinishShifts));
            progress.FinishShift(Serve());
            Assert.That(Enumerable.Range(0, 3).Sum(progress.Daily.DoneOf), Is.EqualTo(0));
        }

        [Test]
        public void FinishShift_TaskFinished_PaysOnceAndStopsAtTheTarget()
        {
            var progress = OnDay(Monday);
            var index = progress.Daily.Tasks.ToList().FindIndex(t => t.Kind == DailyTaskKind.ServeDish);
            var dish = progress.Daily.Tasks[index].Dish!.Id;
            var target = progress.Daily.Tasks[index].Target;
            progress.FinishShift(ServeMany(dish, target - 1));
            Assert.That(progress.Daily.IsFinished(index), Is.False);
            var shift = ServeMany(dish, 2);
            var before = progress.Daily.FinishedCount;
            var coins = progress.Wallet.Coins;
            progress.FinishShift(shift);
            Assert.That(progress.Daily.DoneOf(index), Is.EqualTo(target));
            Assert.That(progress.TaskReward.Coins, Is.EqualTo((progress.Daily.FinishedCount - before) * 40).And.GreaterThan(0));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(coins + shift.EarnedCoins + progress.TaskReward.Coins));
        }

        [Test]
        public void FinishShift_AllTasksFinished_PaysDiamondsOnce()
        {
            var progress = OnDay(Monday);
            var dish = progress.Daily.Tasks.Single(t => t.Dish != null).Dish!.Id;
            var total = new DailyReward(0, 0);
            for (var i = 0; i < 12; i++)
            {
                progress.FinishShift(ServeMany(dish, 12), stars: 3);
                total = new DailyReward(total.Coins + progress.TaskReward.Coins, total.Diamonds + progress.TaskReward.Diamonds);
            }
            Assert.That(progress.Daily.FinishedCount, Is.EqualTo(3));
            Assert.That(total.Coins, Is.EqualTo(120));
            Assert.That(total.Diamonds, Is.EqualTo(2));
        }

        [Test]
        public void FinishShift_NoDayBegan_CountsNothing()
        {
            var progress = new PlayerProgress();
            progress.FinishShift(Serve("burger"), stars: 3);
            Assert.That(progress.Daily.Tasks, Is.Empty);
            Assert.That(progress.TaskReward.Coins, Is.EqualTo(0));
        }

        [Test]
        public void BeginDay_SameDayWithHigherLevel_KeepsTasksAndProgress()
        {
            var progress = OnDay(Monday);
            progress.FinishShift(Serve("burger", "fries"), stars: 1);
            var tasks = progress.Daily.Tasks;
            var done = Enumerable.Range(0, 3).Select(progress.Daily.DoneOf).ToList();
            Assert.That(progress.Daily.BeginDay(Monday, 9), Is.False);
            Assert.That(progress.Daily.Tasks, Is.SameAs(tasks));
            Assert.That(Enumerable.Range(0, 3).Select(progress.Daily.DoneOf), Is.EqualTo(done));
        }

        [Test]
        public void BeginDay_NextDay_StartsNewTasks() // UC-17 E1
        {
            var progress = OnDay(Monday);
            progress.FinishShift(Serve("burger", "fries"), stars: 1);
            Assert.That(progress.Daily.BeginDay(Monday + 1, 1), Is.True);
            Assert.That(Enumerable.Range(0, 3).Sum(progress.Daily.DoneOf), Is.EqualTo(0));
        }

        [Test]
        public void Load_SameDay_KeepsBonusAndTasks()
        {
            var progress = OnDay(Monday, chefLevel: 5);
            progress.ClaimDailyBonus();
            progress.FinishShift(Serve("burger", "fries"), stars: 1);
            var daily = SaveFile.Load(SaveFile.Write(progress), null).Progress.Daily;
            daily.BeginDay(Monday, 6);
            Assert.That(daily.BonusReady, Is.False);
            Assert.That(daily.BonusStep, Is.EqualTo(1));
            Assert.That(daily.Tasks.Select(t => (t.Kind, t.Target, t.Dish)), Is.EqualTo(progress.Daily.Tasks.Select(t => (t.Kind, t.Target, t.Dish))));
            Assert.That(Enumerable.Range(0, 3).Select(daily.DoneOf), Is.EqualTo(Enumerable.Range(0, 3).Select(progress.Daily.DoneOf)));
        }

        [Test]
        public void Load_SaveFromBeforeDailyRewards_StartsFresh()
        {
            var result = SaveFile.Load(SaveFile.Seal("version=2\nxp=700\ncoins=5\n"), null);
            Assert.That(result.Outcome, Is.EqualTo(LoadOutcome.Loaded));
            Assert.That(result.Progress.Daily.Tasks, Is.Empty);
            Assert.That(result.Progress.Daily.BeginDay(Monday, 1), Is.True);
            Assert.That(result.Progress.Daily.BonusReady, Is.True);
        }

        [TestCase("day=739000\ndaylevel=0\n")]
        [TestCase("day=739000\n")]
        [TestCase("day=739000\ndaylevel=2147483647\ndaytask.0=2147483647\ndaytask.9=4\nbonusstep=2147483647\n")]
        public void Load_StrangeDailyValues_AreMadeValid(string lines) // saves are untrusted input
        {
            var result = SaveFile.Load(SaveFile.Seal("version=2\nxp=700\ncoins=5\n" + lines), null);
            Assert.That(result.Outcome, Is.EqualTo(LoadOutcome.Loaded));
            var daily = result.Progress.Daily;
            Assert.That(daily.Tasks, Has.Count.EqualTo(3));
            Assert.That(daily.DoneOf(0), Is.InRange(0, daily.Tasks[0].Target));
            Assert.That(result.Progress.ClaimDailyBonus(), Is.Not.Null);
        }
    }
}
