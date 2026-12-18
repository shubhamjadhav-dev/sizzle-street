using System;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-1: Cook an ingredient at a station
    public class CookingStationTests
    {
        private static CookingStation NewGrill() => new CookingStation("grill", cookSeconds: 3, burnAfterSeconds: 2);

        [Test]
        public void NewStation_IsEmpty()
        {
            var station = NewGrill();
            Assert.That(station.State, Is.EqualTo(StationState.Empty));
            Assert.That(station.Item, Is.Null);
        }

        [Test]
        public void Start_OnEmptyStation_StartsCooking()
        {
            var station = NewGrill();
            var result = station.Start("patty");
            Assert.That(result.Success, Is.True);
            Assert.That(station.State, Is.EqualTo(StationState.Cooking));
            Assert.That(station.Item, Is.EqualTo("patty"));
        }

        [Test]
        public void Start_WhenStationBusy_ReturnsStationBusyAndKeepsItem() // UC-1 E1
        {
            var station = NewGrill();
            station.Start("patty");
            var result = station.Start("sausage");
            Assert.That(result.Success, Is.False);
            Assert.That(result.Error, Is.EqualTo(StationError.StationBusy));
            Assert.That(station.Item, Is.EqualTo("patty"));
        }

        [Test]
        public void Tick_UntilCookTime_MakesItemReady()
        {
            var station = NewGrill();
            station.Start("patty");
            station.Tick(3);
            Assert.That(station.State, Is.EqualTo(StationState.Ready));
        }

        [Test]
        public void Tick_ManySmallSteps_BehavesLikeOneBigStep()
        {
            // 10 ticks of 0.1s sum to 0.9999999999999999 in double, not 1.0.
            // (30 ticks happen to round up to >= 3.0, so they would NOT catch a missing tolerance.)
            var station = new CookingStation("grill", cookSeconds: 1, burnAfterSeconds: 2);
            station.Start("patty");
            for (var i = 0; i < 10; i++) station.Tick(0.1);
            Assert.That(station.State, Is.EqualTo(StationState.Ready));
        }

        [Test]
        public void Progress_HalfwayThroughCooking_IsHalf()
        {
            var station = NewGrill();
            station.Start("patty");
            station.Tick(1.5);
            Assert.That(station.Progress, Is.EqualTo(0.5).Within(1e-9));
        }

        [Test]
        public void Collect_WhenReady_ReturnsItemAndEmptiesStation()
        {
            var station = NewGrill();
            station.Start("patty");
            station.Tick(3);
            var result = station.Collect();
            Assert.That(result.Success, Is.True);
            Assert.That(result.Item, Is.EqualTo("patty"));
            Assert.That(station.State, Is.EqualTo(StationState.Empty));
        }

        [Test]
        public void Collect_WhileStillCooking_ReturnsStillCooking()
        {
            var station = NewGrill();
            station.Start("patty");
            station.Tick(1);
            var result = station.Collect();
            Assert.That(result.Error, Is.EqualTo(StationError.StillCooking));
            Assert.That(station.State, Is.EqualTo(StationState.Cooking));
        }

        [Test]
        public void Collect_WhenEmpty_ReturnsEmpty()
        {
            Assert.That(NewGrill().Collect().Error, Is.EqualTo(StationError.Empty));
        }

        [Test]
        public void Tick_PastBurnTime_BurnsFoodAndCollectFails() // UC-1 E2
        {
            var station = NewGrill();
            station.Start("patty");
            station.Tick(3 + 2);
            Assert.That(station.State, Is.EqualTo(StationState.Burnt));
            var result = station.Collect();
            Assert.That(result.Success, Is.False);
            Assert.That(result.Error, Is.EqualTo(StationError.Burnt));
            Assert.That(result.Item, Is.Null);
        }

        [Test]
        public void Discard_BurntFood_FreesStation() // UC-1 E2 recovery
        {
            var station = NewGrill();
            station.Start("patty");
            station.Tick(10);
            station.Discard();
            Assert.That(station.State, Is.EqualTo(StationState.Empty));
            Assert.That(station.Start("patty").Success, Is.True);
        }

        [Test]
        public void SpeedMultiplier_Doubled_HalvesCookTime()
        {
            var station = NewGrill();
            station.SpeedMultiplier = 2.0;
            station.Start("patty");
            station.Tick(1.5);
            Assert.That(station.State, Is.EqualTo(StationState.Ready));
        }

        [TestCase(-1.0)]
        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        public void Tick_InvalidDelta_Throws(double delta)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => NewGrill().Tick(delta));
        }

        [Test]
        public void Constructor_NonPositiveCookTime_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CookingStation("grill", 0, 2));
        }
        [Test]
        public void BurnProgress_GrowsFromReadyUntilBurnt() // UC-1: the player sees it coming
        {
            var station = new CookingStation("grill", cookSeconds: 2, burnAfterSeconds: 4);
            Assert.That(station.BurnProgress, Is.EqualTo(0));
            station.Start("patty");
            station.Tick(2);
            Assert.That(station.BurnProgress, Is.EqualTo(0).Within(1e-9));
            station.Tick(3);
            Assert.That(station.BurnProgress, Is.EqualTo(0.75).Within(1e-9));
            station.Tick(5);
            Assert.That(station.BurnProgress, Is.EqualTo(1));
            station.Discard();
            Assert.That(station.BurnProgress, Is.EqualTo(0));
        }

        [Test]
        public void BurnProgress_StationWithoutBurnTime_StaysZero()
        {
            var station = new CookingStation("blender", cookSeconds: 1);
            station.Start("fruit");
            station.Tick(100);
            Assert.That(station.BurnProgress, Is.EqualTo(0));
        }

        [Test]
        public void Tick_StationWithoutBurnTime_NeverBurns()
        {
            var blender = new CookingStation("blender", cookSeconds: 5);
            blender.Start("fruit");
            blender.Tick(100000);
            blender.Tick(100000);
            Assert.That(blender.State, Is.EqualTo(StationState.Ready));
        }
    }
}
