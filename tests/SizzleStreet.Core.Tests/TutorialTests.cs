using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-6: Learn the game in a practice round
    public class TutorialTests
    {
        private static Tutorial At(TutorialStep step)
        {
            var t = new Tutorial();
            if (step >= TutorialStep.WaitUntilReady) t.TapPantry("patty");
            if (step >= TutorialStep.TakePatty) t.Tick(3);
            if (step >= TutorialStep.AddBun) t.TapStation(0);
            if (step >= TutorialStep.Serve) t.TapPantry("bun");
            if (step >= TutorialStep.Finished) t.Serve();
            Assert.That(t.Step, Is.EqualTo(step), "test set-up");
            return t;
        }

        [Test]
        public void New_AsksToCookAPattyForAWaitingCustomer()
        {
            var t = new Tutorial();
            Assert.That(t.Step, Is.EqualTo(TutorialStep.CookPatty));
            Assert.That(t.Customer.Order.Single().Id, Is.EqualTo("burger"));
            Assert.That(t.Customer.IsWaiting, Is.True);
        }

        [Test]
        public void TapPantry_Patty_StartsCooking()
        {
            var t = new Tutorial();
            Assert.That(t.TapPantry("patty"), Is.True);
            Assert.That(t.Step, Is.EqualTo(TutorialStep.WaitUntilReady));
            Assert.That(t.Kitchen.Stations[0].State, Is.EqualTo(StationState.Cooking));
        }

        [Test]
        public void Tick_CookTimePassed_AsksToTakePatty()
        {
            var t = At(TutorialStep.WaitUntilReady);
            t.Tick(2.9);
            Assert.That(t.Step, Is.EqualTo(TutorialStep.WaitUntilReady));
            t.Tick(0.1);
            Assert.That(t.Step, Is.EqualTo(TutorialStep.TakePatty));
        }

        [Test]
        public void TapStation_WhenReady_PutsPattyOnABurgerTray()
        {
            var t = At(TutorialStep.TakePatty);
            Assert.That(t.TapStation(0), Is.True);
            Assert.That(t.Step, Is.EqualTo(TutorialStep.AddBun));
            Assert.That(t.Kitchen.Counter.Trays.Single(x => x.Items.Count > 0).Items, Is.EqualTo(new[] { "patty" }));
        }

        [Test]
        public void Serve_FinishedBurger_FinishesTutorialAndShowsCoins()
        {
            var t = At(TutorialStep.Serve);
            Assert.That(t.Serve(), Is.True);
            Assert.That(t.Step, Is.EqualTo(TutorialStep.Finished));
            Assert.That(t.Shift.EarnedCoins, Is.EqualTo(15));
            Assert.That(t.Customer.IsServed, Is.True);
        }

        [Test]
        public void Tick_PlayerReadsForTenMinutes_NothingBurnsAndNobodyLeaves()
        {
            foreach (var step in new[] { TutorialStep.CookPatty, TutorialStep.TakePatty, TutorialStep.AddBun, TutorialStep.Serve })
            {
                var t = At(step);
                for (var i = 0; i < 600; i++) t.Tick(1);
                Assert.That(t.Step, Is.EqualTo(step));
                Assert.That(t.Kitchen.Stations[0].State, Is.Not.EqualTo(StationState.Burnt));
                Assert.That(t.Customer.IsWaiting, Is.True);
                Assert.That(t.Shift.IsOver, Is.False);
            }
        }

        [Test]
        public void Tick_OneLongFrameWhileCooking_StillDoesNotBurn() // e.g. the player answers a phone call
        {
            var t = At(TutorialStep.WaitUntilReady);
            t.Tick(500);
            Assert.That(t.Step, Is.EqualTo(TutorialStep.TakePatty));
            Assert.That(t.TapStation(0), Is.True);
        }

        [Test]
        public void WrongTaps_AtEveryStep_ChangeNothing() // UC-6 E1
        {
            for (var step = TutorialStep.CookPatty; step <= TutorialStep.Finished; step++)
            {
                var t = At(step);
                var food = t.Kitchen.Counter.Trays.Sum(x => x.Items.Count);
                var grill = t.Kitchen.Stations[0].State;
                Assert.That(t.TapPantry("sausage"), Is.False);
                Assert.That(t.TapPantry("fries"), Is.False);
                Assert.That(t.TapStation(1), Is.False);
                if (step != TutorialStep.CookPatty) Assert.That(t.TapPantry("patty"), Is.False);
                if (step != TutorialStep.AddBun) Assert.That(t.TapPantry("bun"), Is.False);
                if (step != TutorialStep.TakePatty) Assert.That(t.TapStation(0), Is.False);
                if (step != TutorialStep.Serve) Assert.That(t.Serve(), Is.False);
                Assert.That(t.Step, Is.EqualTo(step));
                Assert.That(t.Kitchen.Counter.Trays.Sum(x => x.Items.Count), Is.EqualTo(food));
                Assert.That(t.Kitchen.Stations[0].State, Is.EqualTo(grill));
            }
        }
    }
}
