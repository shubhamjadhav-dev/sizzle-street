using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-1: Cook an ingredient at a station, UC-11: The kitchen grows with the menu
    public class KitchenTests
    {
        private static Recipe Dish(string id) => KitchenRules.Dishes.Single(d => d.Id == id);

        private static Kitchen With(params string[] dishes) => new Kitchen(dishes.Select(Dish).ToList(), UpgradeShop.CreateDefault());

        private static Kitchen Upgraded(string upgrade, params string[] dishes) =>
            new Kitchen(dishes.Select(Dish).ToList(), UpgradeShop.CreateDefault(new Dictionary<string, int> { [upgrade] = 2 }));

        [TestCase("burger", "grill-1,grill-2")]
        [TestCase("fries", "fryer")]
        [TestCase("cola", "")]
        [TestCase("smoothie", "blender")]
        public void New_OnlyHasTheStationsItsMenuNeeds(string dish, string stations)
        {
            Assert.That(string.Join(",", With(dish).Stations.Select(s => s.Id)), Is.EqualTo(stations));
        }

        [Test]
        public void New_PantryHoldsTheIngredientsOfTheMenu()
        {
            Assert.That(With("burger", "cola").Pantry, Is.EquivalentTo(new[] { "bun", "patty", "cola" }));
            Assert.That(With("burger", "cola").Counter.Trays.Select(t => t.Dish.Id).Distinct(), Is.EquivalentTo(new[] { "burger", "cola" }));
        }

        [Test]
        public void New_EmptyMenu_Throws()
        {
            Assert.Throws<ArgumentException>(() => With());
        }

        [Test]
        public void Take_FoodThatNeedsCooking_GoesToAFreeStation()
        {
            var kitchen = With("burger", "hotdog");
            Assert.That(kitchen.Take("patty").Success, Is.True);
            Assert.That(kitchen.Take("sausage").Success, Is.True);
            Assert.That(kitchen.Stations.Select(s => s.Item), Is.EqualTo(new[] { "patty", "sausage" }));
        }

        [Test]
        public void Take_AllStationsOfThatKindBusy_ReturnsStationBusy() // UC-1 E1
        {
            var kitchen = With("fries", "smoothie");
            kitchen.Take("fries");
            Assert.That(kitchen.Take("fries").Error, Is.EqualTo(StationError.StationBusy));
            Assert.That(kitchen.Take("fruit").Success, Is.True);
        }

        [TestCase("bun")]
        [TestCase("roll")]
        [TestCase("cola")]
        public void Take_FoodThatNeedsNoCooking_GoesStraightToItsPlace(string item)
        {
            var kitchen = With("burger", "hotdog", "cola");
            Assert.That(kitchen.Take(item).Success, Is.True);
            Assert.That(kitchen.Counter.Trays.Single(t => t.Items.Count > 0).Items, Is.EqualTo(new[] { item }));
            Assert.That(kitchen.Stations.All(s => s.State == StationState.Empty), Is.True);
        }

        [Test]
        public void Take_NoFreePlace_ReturnsNoRoom() // UC-2 E3
        {
            var kitchen = With("cola");
            for (var i = 0; i < 3; i++) Assert.That(kitchen.Take("cola").Success, Is.True);
            Assert.That(kitchen.Take("cola").Error, Is.EqualTo(StationError.NoRoom));
        }

        [Test]
        public void Collect_ReadyFood_GoesToItsPlaceAndFreesTheStation()
        {
            var kitchen = With("fries");
            kitchen.Take("fries");
            kitchen.Tick(4);
            Assert.That(kitchen.Collect(0).Success, Is.True);
            Assert.That(kitchen.Stations[0].State, Is.EqualTo(StationState.Empty));
            Assert.That(kitchen.Counter.Trays.Count(t => t.IsFinished), Is.EqualTo(1));
        }

        [Test]
        public void Collect_NoFreePlace_LeavesTheFoodWhereItIs() // UC-2 E3
        {
            var kitchen = With("fries");
            for (var i = 0; i < 4; i++)
            {
                kitchen.Take("fries");
                kitchen.Tick(4);
                if (i < 3) kitchen.Collect(0);
            }
            Assert.That(kitchen.Collect(0).Error, Is.EqualTo(StationError.NoRoom));
            Assert.That(kitchen.Stations[0].State, Is.EqualTo(StationState.Ready));
        }

        [Test]
        public void Collect_BurntFood_IsThrownAway() // UC-1 E2
        {
            var kitchen = With("fries");
            kitchen.Take("fries");
            kitchen.Tick(60);
            Assert.That(kitchen.Collect(0).Error, Is.EqualTo(StationError.Burnt));
            Assert.That(kitchen.Stations[0].State, Is.EqualTo(StationState.Empty));
            Assert.That(kitchen.Counter.Trays.All(t => t.Items.Count == 0), Is.True);
        }

        [Test]
        public void Tick_Smoothie_NeverSpoils()
        {
            var kitchen = With("smoothie");
            kitchen.Take("fruit");
            kitchen.Tick(600);
            Assert.That(kitchen.Stations[0].State, Is.EqualTo(StationState.Ready));
        }

        [Test]
        public void Tick_FasterStove_CooksFaster()
        {
            var kitchen = Upgraded(UpgradeIds.FasterStove, "burger");
            kitchen.Take("patty");
            kitchen.Tick(2); // 3 seconds of cooking at 1.5x speed
            Assert.That(kitchen.Stations[0].State, Is.EqualTo(StationState.Ready));
        }

        [Test]
        public void Tick_SturdyPans_GiveMoreTimeBeforeFoodBurns()
        {
            var plain = With("burger");
            var sturdy = Upgraded(UpgradeIds.SturdyPans, "burger");
            foreach (var kitchen in new[] { plain, sturdy })
            {
                kitchen.Take("patty");
                kitchen.Tick(3);
                kitchen.Tick(5);
            }
            Assert.That(plain.Stations[0].State, Is.EqualTo(StationState.Burnt));
            Assert.That(sturdy.Stations[0].State, Is.EqualTo(StationState.Ready));
        }

        [TestCase(1, 2)]
        [TestCase(2, 2)]
        [TestCase(3, 3)]
        [TestCase(50, 3)]
        public void MaxDishes_BeginnersGetSmallerOrders(int chefLevel, int dishes)
        {
            Assert.That(KitchenRules.MaxDishes(chefLevel), Is.EqualTo(dishes));
        }
    }
}
