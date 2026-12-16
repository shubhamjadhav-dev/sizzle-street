using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-2: Serve a customer, UC-4: Finish a level
    public class LevelTests
    {
        private static readonly Recipe Burger = new Recipe("burger", "Burger", new[] { "bun", "patty" }, price: 10);
        private static readonly Recipe Fries = new Recipe("fries", "Fries", new[] { "fries" }, price: 4);

        private static ServingTray Ready(Recipe dish)
        {
            var tray = new ServingTray(dish);
            foreach (var item in dish.Ingredients) tray.Add(item);
            return tray;
        }

        private static Customer Guest(Level level, double patience, params Recipe[] order) =>
            level.AddCustomer(new Customer("c" + level.Customers.Count, order, patience));

        private static Level NewLevel(int goal = 20, double time = 60) => new Level(new LevelConfig(time, goal));

        [Test]
        public void Serve_FinishedDishAtFullPatience_PaysPricePlusHalfTip()
        {
            var level = NewLevel();
            var customer = Guest(level, 20, Burger);
            var result = level.Serve(Ready(Burger));
            Assert.That(result.Success, Is.True);
            Assert.That(result.CoinsEarned, Is.EqualTo(10 + 5));
            Assert.That(result.Customer, Is.SameAs(customer));
            Assert.That(level.EarnedCoins, Is.EqualTo(15));
            Assert.That(customer.IsServed, Is.True);
        }

        [Test]
        public void Serve_FinishedDish_EmptiesTheTray()
        {
            var level = NewLevel();
            Guest(level, 20, Burger);
            var tray = Ready(Burger);
            level.Serve(tray);
            Assert.That(tray.Items, Is.Empty);
        }

        [Test]
        public void Serve_PartOfAnOrder_PaysForItAndKeepsTheRestOpen()
        {
            var level = NewLevel();
            var customer = Guest(level, 20, Burger, Fries);
            var result = level.Serve(Ready(Fries));
            Assert.That(result.CoinsEarned, Is.EqualTo(4 + 2));
            Assert.That(customer.IsServed, Is.False);
            Assert.That(customer.IsWaiting, Is.True);
            Assert.That(customer.IsDelivered(0), Is.False);
            Assert.That(customer.IsDelivered(1), Is.True);
            Assert.That(customer.Wants(Fries), Is.False);

            level.Serve(Ready(Burger));
            Assert.That(customer.IsServed, Is.True);
        }

        [Test]
        public void Serve_SameDishOrderedTwice_NeedsTwo()
        {
            var level = NewLevel();
            var customer = Guest(level, 20, Fries, Fries);
            level.Serve(Ready(Fries));
            Assert.That(customer.Wants(Fries), Is.True);
            level.Serve(Ready(Fries));
            Assert.That(customer.IsServed, Is.True);
        }

        [Test]
        public void Serve_TwoCustomersWantIt_GoesToTheOneWithLeastPatience()
        {
            var level = NewLevel();
            Guest(level, 20, Fries);
            var hurried = Guest(level, 12, Fries);
            level.Tick(5);
            Assert.That(level.Serve(Ready(Fries)).Customer, Is.SameAs(hurried));
        }

        [Test]
        public void Serve_NobodyOrderedIt_IsRejectedAndNothingIsLost() // UC-2 E1
        {
            var level = NewLevel();
            Guest(level, 20, Fries);
            var waiting = Guest(level, 20, Burger);
            level.Serve(Ready(Fries));
            var tray = Ready(Fries);

            var result = level.Serve(tray);

            Assert.That(result.Success, Is.False);
            Assert.That(result.Error, Is.EqualTo(ServeError.NobodyWants));
            Assert.That(result.CoinsEarned, Is.EqualTo(0));
            Assert.That(level.Combo, Is.EqualTo(1));
            Assert.That(tray.IsFinished, Is.True);
            Assert.That(waiting.IsWaiting, Is.True);
        }

        [Test]
        public void Serve_DishNotFinished_ReturnsNotFinished() // UC-2 E4
        {
            var level = NewLevel();
            Guest(level, 20, Burger);
            var tray = new ServingTray(Burger);
            tray.Add("bun");
            Assert.That(level.Serve(tray).Error, Is.EqualTo(ServeError.NotFinished));
            Assert.That(tray.Items, Has.Count.EqualTo(1));
        }

        [Test]
        public void ServeAll_HandsOverEverythingReadyThatTheyWant()
        {
            var level = NewLevel();
            var customer = Guest(level, 20, Burger, Fries, Fries);
            var trays = new[] { Ready(Fries), Ready(Fries), new ServingTray(Burger) };
            var result = level.ServeAll(customer, trays);
            Assert.That(result.CoinsEarned, Is.EqualTo((4 + 2) + (4 + 2 + 1)));
            Assert.That(customer.Wants(Fries), Is.False);
            Assert.That(customer.Wants(Burger), Is.True);
        }

        [Test]
        public void ServeAll_NothingReadyForThem_ReturnsNotFinishedAndKeepsTheCombo()
        {
            var level = NewLevel();
            var first = Guest(level, 20, Fries);
            level.ServeAll(first, new[] { Ready(Fries) });
            var other = Ready(Fries);
            Assert.That(level.ServeAll(Guest(level, 20, Burger), new[] { other }).Error, Is.EqualTo(ServeError.NotFinished));
            Assert.That(level.Combo, Is.EqualTo(1));
            Assert.That(other.IsFinished, Is.True);
        }

        [Test]
        public void ServeAll_CustomerWhosePatienceRanOut_ReturnsCustomerGone() // UC-2 E2
        {
            var level = NewLevel();
            var customer = Guest(level, 5, Burger);
            level.Tick(5);
            Assert.That(level.ServeAll(customer, new[] { Ready(Burger) }).Error, Is.EqualTo(ServeError.CustomerGone));
            Assert.That(level.Serve(Ready(Burger)).Error, Is.EqualTo(ServeError.NobodyWants));
            Assert.That(level.LostCustomers, Is.EqualTo(1));
        }

        [Test]
        public void CustomerLeavesAfterPartOfTheOrder_CoinsStayButComboResets() // UC-2 E2
        {
            var level = NewLevel();
            Guest(level, 5, Burger, Fries);
            level.Serve(Ready(Fries));
            level.Tick(5);
            Assert.That(level.EarnedCoins, Is.EqualTo(6));
            Assert.That(level.LostCustomers, Is.EqualTo(1));
            Assert.That(level.Combo, Is.EqualTo(0));
        }

        [Test]
        public void ServeAll_SameCustomerTwice_ReturnsAlreadyServed()
        {
            var level = NewLevel();
            var customer = Guest(level, 20, Fries);
            level.Serve(Ready(Fries));
            Assert.That(level.ServeAll(customer, new[] { Ready(Fries) }).Error, Is.EqualTo(ServeError.AlreadyServed));
        }

        [Test]
        public void ServeAll_CustomerOfAnotherLevel_ReturnsUnknownCustomer()
        {
            var stranger = new Customer("x", new[] { Fries }, 20);
            Assert.That(NewLevel().ServeAll(stranger, new[] { Ready(Fries) }).Error, Is.EqualTo(ServeError.UnknownCustomer));
        }

        [Test]
        public void Customer_WithEmptyOrder_Throws()
        {
            Assert.Throws<System.ArgumentException>(() => new Customer("c", new Recipe[0], 20));
        }

        [Test]
        public void Serve_ConsecutiveServes_AddComboBonus()
        {
            var level = NewLevel();
            Guest(level, 20, Fries);
            Guest(level, 20, Fries);
            level.Serve(Ready(Fries));
            // price 4 + tip floor(4 * 0.5 * 1.0) = 2 + combo bonus 1
            Assert.That(level.Serve(Ready(Fries)).CoinsEarned, Is.EqualTo(7));
        }

        [Test]
        public void Payout_TipShrinksWithPatience_AndComboBonusIsCapped()
        {
            Assert.That(Payout.Calculate(price: 10, patienceRatio: 0.5, streakBefore: 0), Is.EqualTo(10 + 2));
            Assert.That(Payout.Calculate(price: 10, patienceRatio: 0.0, streakBefore: 50), Is.EqualTo(10 + 0 + Payout.MaxComboBonus));
        }

        [Test]
        public void CustomerLeaving_ResetsCombo()
        {
            var level = NewLevel();
            Guest(level, 20, Fries);
            Guest(level, 2, Burger);
            level.Serve(Ready(Fries));
            level.Tick(2);
            Assert.That(level.Combo, Is.EqualTo(0));
        }

        [Test]
        public void TimeRunsOut_WithGoalReached_LevelWonWithOneStar() // UC-4 main
        {
            var level = NewLevel(goal: 6, time: 30);
            Guest(level, 20, Fries);
            level.Serve(Ready(Fries)); // 6 coins
            level.Tick(30);
            Assert.That(level.Status, Is.EqualTo(LevelStatus.Won));
            Assert.That(level.Stars, Is.EqualTo(1));
        }

        [Test]
        public void TimeRunsOut_AfterManySmallTicks_LevelEnds()
        {
            var level = NewLevel(goal: 10, time: 1);
            for (var i = 0; i < 10; i++) level.Tick(0.1);
            Assert.That(level.Status, Is.EqualTo(LevelStatus.Lost));
        }

        [TestCase(15, 2)]
        [TestCase(20, 3)]
        [TestCase(14, 1)]
        public void Stars_DependOnEarningsComparedToGoal(int earned, int expectedStars)
        {
            Assert.That(Level.CalculateStars(earned, goal: 10), Is.EqualTo(expectedStars));
        }

        [Test]
        public void TimeRunsOut_GoalMissed_LevelLostAndServesRejected() // UC-4 E1
        {
            var level = NewLevel(goal: 100, time: 10);
            var customer = Guest(level, 60, Fries);
            level.Tick(10);
            Assert.That(level.Status, Is.EqualTo(LevelStatus.Lost));
            Assert.That(level.Stars, Is.EqualTo(0));
            Assert.That(level.Serve(Ready(Fries)).Error, Is.EqualTo(ServeError.LevelOver));
            Assert.That(level.ServeAll(customer, new[] { Ready(Fries) }).Error, Is.EqualTo(ServeError.LevelOver));
        }
    }
}
