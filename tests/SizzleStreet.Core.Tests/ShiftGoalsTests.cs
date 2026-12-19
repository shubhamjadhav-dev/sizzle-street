using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-13: Reach shift goals.
    public class ShiftGoalsTests
    {
        private static readonly Recipe Fries = new Recipe("fries", "Fries", new[] { "fries" }, 10);

        private static Kitchen NewKitchen() => new Kitchen(new[] { Fries }, UpgradeShop.CreateDefault());

        private static void ServeOne(Shift shift)
        {
            shift.AddCustomer(new Customer("c", new[] { Fries }, 20));
            var tray = new ServingTray(Fries);
            tray.Add("fries");
            Assert.That(shift.Serve(tray).Success, Is.True);
        }

        private static void Burn(Kitchen kitchen)
        {
            kitchen.Take("fries");
            kitchen.Tick(60);
        }

        [Test]
        public void Constructor_TargetNotPositive_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ShiftGoal(GoalKind.EarnCoins, 0));
        }

        [TestCase(GoalKind.EarnCoins, 15)] // price 10 and a tip of 5
        [TestCase(GoalKind.ServeDishes, 1)]
        [TestCase(GoalKind.ReachCombo, 1)]
        public void StateIn_AmountReached_IsReachedAtOnce(GoalKind kind, int target)
        {
            var goal = new ShiftGoal(kind, target);
            var shift = new Shift();
            Assert.That(goal.StateIn(shift, NewKitchen()), Is.EqualTo(GoalState.Open));
            ServeOne(shift);
            Assert.That(goal.AmountIn(shift), Is.EqualTo(target));
            Assert.That(goal.StateIn(shift, NewKitchen()), Is.EqualTo(GoalState.Reached));
        }

        [TestCase(GoalKind.EarnCoins)]
        [TestCase(GoalKind.ServeDishes)]
        [TestCase(GoalKind.ReachCombo)]
        public void StateIn_TimeIsUpBeforeTheAmount_IsMissed(GoalKind kind) // E1
        {
            var shift = new Shift(30);
            ServeOne(shift);
            shift.Tick(30);
            Assert.That(new ShiftGoal(kind, 1000).StateIn(shift, NewKitchen()), Is.EqualTo(GoalState.Missed));
        }

        [Test]
        public void StateIn_ComboLostAfterReachingIt_StaysReached()
        {
            var shift = new Shift();
            ServeOne(shift);
            shift.AddCustomer(new Customer("impatient", new[] { Fries }, 1));
            shift.Tick(1);
            Assert.That(shift.Combo, Is.EqualTo(0));
            Assert.That(new ShiftGoal(GoalKind.ReachCombo, 1).StateIn(shift, NewKitchen()), Is.EqualTo(GoalState.Reached));
        }

        [TestCase(GoalKind.BurnNothing)]
        [TestCase(GoalKind.LoseNobody)]
        public void StateIn_CarefulShift_IsReachedOnlyAtTheEnd(GoalKind kind)
        {
            var goal = new ShiftGoal(kind);
            var shift = new Shift(30);
            ServeOne(shift);
            Assert.That(goal.StateIn(shift, NewKitchen()), Is.EqualTo(GoalState.Open));
            shift.Tick(30);
            Assert.That(goal.StateIn(shift, NewKitchen()), Is.EqualTo(GoalState.Reached));
        }

        [TestCase(GoalKind.BurnNothing)]
        [TestCase(GoalKind.LoseNobody)]
        public void StateIn_NothingServed_IsMissed(GoalKind kind) // E2
        {
            var shift = new Shift(30);
            shift.Tick(30);
            Assert.That(new ShiftGoal(kind).StateIn(shift, NewKitchen()), Is.EqualTo(GoalState.Missed));
        }

        [Test]
        public void StateIn_FoodBurnt_IsMissedAtOnceAndForGood()
        {
            var goal = new ShiftGoal(GoalKind.BurnNothing);
            var kitchen = NewKitchen();
            var shift = new Shift();
            ServeOne(shift);
            Burn(kitchen);
            Assert.That(goal.StateIn(shift, kitchen), Is.EqualTo(GoalState.Missed));
            kitchen.Collect(0); // throwing it away does not undo it
            Assert.That(goal.StateIn(shift, kitchen), Is.EqualTo(GoalState.Missed));
        }

        [Test]
        public void BurntFood_LeftOnTheStove_CountsOnce()
        {
            var kitchen = NewKitchen();
            Burn(kitchen);
            kitchen.Tick(10);
            Assert.That(kitchen.BurntFood, Is.EqualTo(1));
        }

        [Test]
        public void StateIn_CustomerLost_IsMissedAtOnce()
        {
            var shift = new Shift();
            ServeOne(shift);
            shift.AddCustomer(new Customer("impatient", new[] { Fries }, 1));
            shift.Tick(1);
            Assert.That(new ShiftGoal(GoalKind.LoseNobody).StateIn(shift, NewKitchen()), Is.EqualTo(GoalState.Missed));
        }

        [Test]
        public void Choose_AnyShift_GivesOneEarningOneServingAndOneCarefulGoal()
        {
            var seen = new HashSet<GoalKind>();
            for (var seed = 0; seed < 100; seed++)
            {
                var goals = ShiftGoals.Choose(3, seed);
                Assert.That(goals.Count, Is.EqualTo(3));
                Assert.That(goals[0].Kind, Is.EqualTo(GoalKind.EarnCoins));
                Assert.That(goals[1].Kind, Is.AnyOf(GoalKind.ServeDishes, GoalKind.ReachCombo));
                Assert.That(goals[2].Kind, Is.AnyOf(GoalKind.BurnNothing, GoalKind.LoseNobody));
                foreach (var goal in goals) seen.Add(goal.Kind);
            }
            Assert.That(seen.Count, Is.EqualTo(5), "every kind of goal comes up");
        }

        [Test]
        public void Choose_SameSeed_GivesTheSameGoals()
        {
            string Text(IEnumerable<ShiftGoal> goals) => string.Join(",", goals.Select(g => g.Kind + " " + g.Target));
            Assert.That(Text(ShiftGoals.Choose(4, 123)), Is.EqualTo(Text(ShiftGoals.Choose(4, 123))));
        }

        [Test]
        public void Choose_LevelBelowOne_Throws() => Assert.Throws<ArgumentOutOfRangeException>(() => ShiftGoals.Choose(0, 1));

        [Test]
        public void CountStars_CountsReachedGoalsOnly()
        {
            var shift = new Shift(30);
            ServeOne(shift);
            shift.Tick(30);
            var goals = new[] { new ShiftGoal(GoalKind.EarnCoins, 15), new ShiftGoal(GoalKind.ServeDishes, 2), new ShiftGoal(GoalKind.LoseNobody) };
            Assert.That(ShiftGoals.CountStars(goals, shift, NewKitchen()), Is.EqualTo(2));
        }

        [TestCase(0, 15)] // E1: what the shift earned is kept
        [TestCase(3, 60)]
        public void FinishShift_Stars_PayCoinsButNoExperience(int stars, int coins)
        {
            var shift = new Shift(30);
            ServeOne(shift);
            shift.Tick(30);
            var progress = new PlayerProgress();
            progress.FinishShift(shift, stars);
            Assert.That(progress.Wallet.Coins, Is.EqualTo(coins));
            Assert.That(progress.Xp, Is.EqualTo(10));
            Assert.That(progress.BonusReward, Is.EqualTo(10), "the bonus ad depends on cooking only");
        }

        [TestCase(-1)]
        [TestCase(4)]
        public void FinishShift_ImpossibleStars_Throws(int stars)
        {
            var shift = new Shift(30);
            shift.Tick(30);
            Assert.Throws<ArgumentOutOfRangeException>(() => new PlayerProgress().FinishShift(shift, stars));
        }

        [Test]
        public void NextGoals_AfterAShift_AreForTheNewChefLevel()
        {
            Assert.That(new PlayerProgress(ChefLevel.XpFor(5), 0, new Dictionary<string, int>()).NextGoals[0].Target,
                Is.GreaterThan(new PlayerProgress().NextGoals[0].Target));
        }
    }
}
