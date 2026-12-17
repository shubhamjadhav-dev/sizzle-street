using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-2: Serve a customer, UC-4: Finish a shift
    public class ShiftTests
    {
        private static readonly Recipe Burger = new Recipe("burger", "Burger", new[] { "bun", "patty" }, price: 10);
        private static readonly Recipe Fries = new Recipe("fries", "Fries", new[] { "fries" }, price: 4);

        private static ServingTray Ready(Recipe dish)
        {
            var tray = new ServingTray(dish);
            foreach (var item in dish.Ingredients) tray.Add(item);
            return tray;
        }

        private static Customer Guest(Shift shift, double patience, params Recipe[] order) =>
            shift.AddCustomer(new Customer("c" + shift.Customers.Count, order, patience));

        private static Shift NewShift(double time = 60, int extraPerDish = 0) => new Shift(time, extraPerDish);

        [Test]
        public void Serve_FinishedDishAtFullPatience_PaysPricePlusHalfTip()
        {
            var shift = NewShift();
            var customer = Guest(shift, 20, Burger);
            var result = shift.Serve(Ready(Burger));
            Assert.That(result.Success, Is.True);
            Assert.That(result.CoinsEarned, Is.EqualTo(10 + 5));
            Assert.That(result.Customer, Is.SameAs(customer));
            Assert.That(shift.EarnedCoins, Is.EqualTo(15));
            Assert.That(customer.IsServed, Is.True);
        }

        [Test]
        public void Serve_FinishedDish_EmptiesTheTray()
        {
            var shift = NewShift();
            Guest(shift, 20, Burger);
            var tray = Ready(Burger);
            shift.Serve(tray);
            Assert.That(tray.Items, Is.Empty);
        }

        [Test]
        public void Serve_PartOfAnOrder_PaysForItAndKeepsTheRestOpen()
        {
            var shift = NewShift();
            var customer = Guest(shift, 20, Burger, Fries);
            var result = shift.Serve(Ready(Fries));
            Assert.That(result.CoinsEarned, Is.EqualTo(4 + 2));
            Assert.That(customer.IsServed, Is.False);
            Assert.That(customer.IsWaiting, Is.True);
            Assert.That(customer.IsDelivered(0), Is.False);
            Assert.That(customer.IsDelivered(1), Is.True);
            Assert.That(customer.Wants(Fries), Is.False);

            shift.Serve(Ready(Burger));
            Assert.That(customer.IsServed, Is.True);
        }

        [Test]
        public void Serve_SameDishOrderedTwice_NeedsTwo()
        {
            var shift = NewShift();
            var customer = Guest(shift, 20, Fries, Fries);
            shift.Serve(Ready(Fries));
            Assert.That(customer.Wants(Fries), Is.True);
            shift.Serve(Ready(Fries));
            Assert.That(customer.IsServed, Is.True);
        }

        [Test]
        public void Serve_TwoCustomersWantIt_GoesToTheOneWithLeastPatience()
        {
            var shift = NewShift();
            Guest(shift, 20, Fries);
            var hurried = Guest(shift, 12, Fries);
            shift.Tick(5);
            Assert.That(shift.Serve(Ready(Fries)).Customer, Is.SameAs(hurried));
        }

        [Test]
        public void Serve_NobodyOrderedIt_IsRejectedAndNothingIsLost() // UC-2 E1
        {
            var shift = NewShift();
            Guest(shift, 20, Fries);
            var waiting = Guest(shift, 20, Burger);
            shift.Serve(Ready(Fries));
            var tray = Ready(Fries);

            var result = shift.Serve(tray);

            Assert.That(result.Success, Is.False);
            Assert.That(result.Error, Is.EqualTo(ServeError.NobodyWants));
            Assert.That(result.CoinsEarned, Is.EqualTo(0));
            Assert.That(shift.Combo, Is.EqualTo(1));
            Assert.That(tray.IsFinished, Is.True);
            Assert.That(waiting.IsWaiting, Is.True);
        }

        [Test]
        public void Serve_DishNotFinished_ReturnsNotFinished() // UC-2 E4
        {
            var shift = NewShift();
            Guest(shift, 20, Burger);
            var tray = new ServingTray(Burger);
            tray.Add("bun");
            Assert.That(shift.Serve(tray).Error, Is.EqualTo(ServeError.NotFinished));
            Assert.That(tray.Items, Has.Count.EqualTo(1));
        }

        [Test]
        public void ServeAll_HandsOverEverythingReadyThatTheyWant()
        {
            var shift = NewShift();
            var customer = Guest(shift, 20, Burger, Fries, Fries);
            var trays = new[] { Ready(Fries), Ready(Fries), new ServingTray(Burger) };
            var result = shift.ServeAll(customer, trays);
            Assert.That(result.CoinsEarned, Is.EqualTo((4 + 2) + (4 + 2 + 1)));
            Assert.That(customer.Wants(Fries), Is.False);
            Assert.That(customer.Wants(Burger), Is.True);
        }

        [Test]
        public void ServeAll_NothingReadyForThem_ReturnsNotFinishedAndKeepsTheCombo()
        {
            var shift = NewShift();
            var first = Guest(shift, 20, Fries);
            shift.ServeAll(first, new[] { Ready(Fries) });
            var other = Ready(Fries);
            Assert.That(shift.ServeAll(Guest(shift, 20, Burger), new[] { other }).Error, Is.EqualTo(ServeError.NotFinished));
            Assert.That(shift.Combo, Is.EqualTo(1));
            Assert.That(other.IsFinished, Is.True);
        }

        [Test]
        public void ServeAll_CustomerWhosePatienceRanOut_ReturnsCustomerGone() // UC-2 E2
        {
            var shift = NewShift();
            var customer = Guest(shift, 5, Burger);
            shift.Tick(5);
            Assert.That(shift.ServeAll(customer, new[] { Ready(Burger) }).Error, Is.EqualTo(ServeError.CustomerGone));
            Assert.That(shift.Serve(Ready(Burger)).Error, Is.EqualTo(ServeError.NobodyWants));
            Assert.That(shift.LostCustomers, Is.EqualTo(1));
        }

        [Test]
        public void CustomerLeavesAfterPartOfTheOrder_CoinsStayButComboResets() // UC-2 E2
        {
            var shift = NewShift();
            Guest(shift, 5, Burger, Fries);
            shift.Serve(Ready(Fries));
            shift.Tick(5);
            Assert.That(shift.EarnedCoins, Is.EqualTo(6));
            Assert.That(shift.LostCustomers, Is.EqualTo(1));
            Assert.That(shift.Combo, Is.EqualTo(0));
        }

        [Test]
        public void ServeAll_SameCustomerTwice_ReturnsAlreadyServed()
        {
            var shift = NewShift();
            var customer = Guest(shift, 20, Fries);
            shift.Serve(Ready(Fries));
            Assert.That(shift.ServeAll(customer, new[] { Ready(Fries) }).Error, Is.EqualTo(ServeError.AlreadyServed));
        }

        [Test]
        public void ServeAll_CustomerOfAnotherShift_ReturnsUnknownCustomer()
        {
            var stranger = new Customer("x", new[] { Fries }, 20);
            Assert.That(NewShift().ServeAll(stranger, new[] { Ready(Fries) }).Error, Is.EqualTo(ServeError.UnknownCustomer));
        }

        [Test]
        public void Customer_WithEmptyOrder_Throws()
        {
            Assert.Throws<System.ArgumentException>(() => new Customer("c", new Recipe[0], 20));
        }

        [Test]
        public void Serve_ConsecutiveServes_AddComboBonus()
        {
            var shift = NewShift();
            Guest(shift, 20, Fries);
            Guest(shift, 20, Fries);
            shift.Serve(Ready(Fries));
            // price 4 + tip floor(4 * 0.5 * 1.0) = 2 + combo bonus 1
            Assert.That(shift.Serve(Ready(Fries)).CoinsEarned, Is.EqualTo(7));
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
            var shift = NewShift();
            Guest(shift, 20, Fries);
            Guest(shift, 2, Burger);
            shift.Serve(Ready(Fries));
            shift.Tick(2);
            Assert.That(shift.Combo, Is.EqualTo(0));
        }

        [Test]
        public void Serve_FreshIngredients_AddCoinsToEveryDish()
        {
            var shift = NewShift(extraPerDish: 2);
            Guest(shift, 20, Fries, Fries);
            Assert.That(shift.Serve(Ready(Fries)).CoinsEarned, Is.EqualTo(4 + 2 + 2));
            Assert.That(shift.Serve(Ready(Fries)).CoinsEarned, Is.EqualTo(4 + 2 + 1 + 2));
        }

        [Test]
        public void Serve_AnyDish_GivesExperienceEqualToItsPrice() // not more for tips or upgrades
        {
            var shift = NewShift(extraPerDish: 2);
            var customer = Guest(shift, 20, Burger, Fries);
            Assert.That(shift.EarnedXp, Is.EqualTo(0));
            shift.ServeAll(customer, new[] { Ready(Burger), Ready(Fries) });
            Assert.That(shift.EarnedXp, Is.EqualTo(10 + 4));
            Assert.That(shift.DishesServed, Is.EqualTo(2));
        }

        [Test]
        public void TimeRunsOut_ShiftIsOverAndCoinsAreKept() // UC-4 main
        {
            var shift = NewShift(time: 30);
            Guest(shift, 20, Fries);
            shift.Serve(Ready(Fries));
            shift.Tick(29);
            Assert.That(shift.IsOver, Is.False);
            shift.Tick(1);
            Assert.That(shift.IsOver, Is.True);
            Assert.That(shift.EarnedCoins, Is.EqualTo(6));
        }

        [Test]
        public void TimeRunsOut_AfterManySmallTicks_ShiftIsOver()
        {
            var shift = NewShift(time: 1);
            for (var i = 0; i < 10; i++) shift.Tick(0.1);
            Assert.That(shift.IsOver, Is.True);
        }

        [Test]
        public void TimeRunsOut_FurtherServesAreRejected() // UC-4 E1
        {
            var shift = NewShift(time: 10);
            var customer = Guest(shift, 60, Fries);
            shift.Tick(10);
            Assert.That(shift.Serve(Ready(Fries)).Error, Is.EqualTo(ServeError.ShiftOver));
            Assert.That(shift.ServeAll(customer, new[] { Ready(Fries) }).Error, Is.EqualTo(ServeError.ShiftOver));
            Assert.That(shift.EarnedCoins, Is.EqualTo(0));
        }

        [TestCase(0, 0)]
        [TestCase(double.NaN, 0)]
        [TestCase(double.PositiveInfinity, 0)]
        [TestCase(60, -1)]
        public void Constructor_ImpossibleValues_Throws(double seconds, int extraPerDish)
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new Shift(seconds, extraPerDish));
        }
    }
}
