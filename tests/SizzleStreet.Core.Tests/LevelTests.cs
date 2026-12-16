using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-2: Serve a customer, UC-4: Finish a level
    public class LevelTests
    {
        private static readonly Recipe Burger = new Recipe("burger", "Burger", new[] { "bun", "patty" }, price: 10);
        private static readonly Recipe Fries = new Recipe("fries", "Fries", new[] { "fries" }, price: 4);

        private static Plate PlateOf(params string[] items)
        {
            var plate = new Plate();
            foreach (var item in items) plate.Add(item);
            return plate;
        }

        private static Level NewLevel(int goal = 20, double time = 60) => new Level(new LevelConfig(time, goal));

        [Test]
        public void Serve_CorrectDishAtFullPatience_PaysPricePlusHalfTip()
        {
            var level = NewLevel();
            var customer = level.AddCustomer(new Customer("c1", Burger, patienceSeconds: 20));
            var result = level.Serve(customer, PlateOf("patty", "bun"));
            Assert.That(result.Success, Is.True);
            Assert.That(result.CoinsEarned, Is.EqualTo(10 + 5));
            Assert.That(level.EarnedCoins, Is.EqualTo(15));
            Assert.That(customer.IsServed, Is.True);
        }

        [Test]
        public void Serve_CorrectDish_ClearsPlate()
        {
            var level = NewLevel();
            var customer = level.AddCustomer(new Customer("c1", Burger, 20));
            var plate = PlateOf("bun", "patty");
            level.Serve(customer, plate);
            Assert.That(plate.Items, Is.Empty);
        }

        [Test]
        public void Serve_WrongDish_IsRejectedAndResetsCombo() // UC-2 E1
        {
            var level = NewLevel();
            var first = level.AddCustomer(new Customer("c1", Fries, 20));
            var second = level.AddCustomer(new Customer("c2", Burger, 20));
            level.Serve(first, PlateOf("fries"));
            Assert.That(level.Combo, Is.EqualTo(1));

            var plate = PlateOf("fries");
            var result = level.Serve(second, plate);

            Assert.That(result.Success, Is.False);
            Assert.That(result.Error, Is.EqualTo(ServeError.WrongDish));
            Assert.That(result.CoinsEarned, Is.EqualTo(0));
            Assert.That(level.Combo, Is.EqualTo(0));
            Assert.That(second.IsServed, Is.False);
            Assert.That(plate.Items, Has.Count.EqualTo(1), "plate is kept so the player can fix it");
        }

        [Test]
        public void Serve_CustomerWhosePatienceRanOut_ReturnsCustomerGone() // UC-2 E2
        {
            var level = NewLevel();
            var customer = level.AddCustomer(new Customer("c1", Burger, patienceSeconds: 5));
            level.Tick(5);
            var result = level.Serve(customer, PlateOf("bun", "patty"));
            Assert.That(result.Error, Is.EqualTo(ServeError.CustomerGone));
            Assert.That(level.LostCustomers, Is.EqualTo(1));
        }

        [Test]
        public void Serve_SameCustomerTwice_ReturnsAlreadyServed()
        {
            var level = NewLevel();
            var customer = level.AddCustomer(new Customer("c1", Fries, 20));
            level.Serve(customer, PlateOf("fries"));
            Assert.That(level.Serve(customer, PlateOf("fries")).Error, Is.EqualTo(ServeError.AlreadyServed));
        }

        [Test]
        public void Serve_ConsecutiveCorrectServes_AddComboBonus()
        {
            var level = NewLevel();
            var c1 = level.AddCustomer(new Customer("c1", Fries, 20));
            var c2 = level.AddCustomer(new Customer("c2", Fries, 20));
            level.Serve(c1, PlateOf("fries"));
            var second = level.Serve(c2, PlateOf("fries"));
            // price 4 + tip floor(4 * 0.5 * 1.0) = 2 + combo bonus 1
            Assert.That(second.CoinsEarned, Is.EqualTo(7));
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
            var happy = level.AddCustomer(new Customer("c1", Fries, 20));
            level.AddCustomer(new Customer("c2", Burger, 2));
            level.Serve(happy, PlateOf("fries"));
            level.Tick(2);
            Assert.That(level.Combo, Is.EqualTo(0));
        }

        [Test]
        public void TimeRunsOut_WithGoalReached_LevelWonWithOneStar() // UC-4 main
        {
            var level = NewLevel(goal: 6, time: 30);
            var customer = level.AddCustomer(new Customer("c1", Fries, 20));
            level.Serve(customer, PlateOf("fries")); // 6 coins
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
            var customer = level.AddCustomer(new Customer("c1", Fries, 60));
            level.Tick(10);
            Assert.That(level.Status, Is.EqualTo(LevelStatus.Lost));
            Assert.That(level.Stars, Is.EqualTo(0));
            Assert.That(level.Serve(customer, PlateOf("fries")).Error, Is.EqualTo(ServeError.LevelOver));
        }
    }
}
