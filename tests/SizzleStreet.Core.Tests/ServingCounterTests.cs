using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-2: food goes to a free place of its own kind by itself
    public class ServingCounterTests
    {
        [Test]
        public void Place_CookedPatty_GoesToABurgerTray()
        {
            var counter = new Kitchen(KitchenRules.Dishes, UpgradeShop.CreateDefault()).Counter;
            Assert.That(counter.Place("patty"), Is.True);
            Assert.That(counter.Trays.Single(t => t.Items.Count > 0).Dish.Id, Is.EqualTo("burger"));
        }

        [Test]
        public void Place_MissingPart_CompletesTheStartedDishFirst()
        {
            var counter = new Kitchen(KitchenRules.Dishes, UpgradeShop.CreateDefault()).Counter;
            counter.Place("bun");
            counter.Place("bun");
            counter.Place("patty");
            Assert.That(counter.Trays.Count(t => t.IsFinished), Is.EqualTo(1));
            counter.Place("patty");
            Assert.That(counter.Trays.Count(t => t.IsFinished), Is.EqualTo(2));
        }

        [Test]
        public void Place_StartedDishIsNotTheFirstTray_IsStillCompletedFirst()
        {
            var burger = KitchenRules.Dishes.First(r => r.Id == "burger");
            var first = new ServingTray(burger);
            var second = new ServingTray(burger);
            second.Add("bun");
            new ServingCounter(new[] { first, second }).Place("patty");
            Assert.That(second.IsFinished, Is.True);
            Assert.That(first.Items, Is.Empty);
        }

        [Test]
        public void Place_AllPlacesOfThatKindFull_IsRefusedButOthersStillWork() // UC-2 E3
        {
            var counter = new Kitchen(KitchenRules.Dishes, UpgradeShop.CreateDefault()).Counter;
            counter.Place("fries");
            counter.Place("fries");
            Assert.That(counter.HasRoomFor("fries"), Is.False);
            Assert.That(counter.Place("fries"), Is.False);
            Assert.That(counter.HasRoomFor("patty"), Is.True);
        }

        [Test]
        public void CreateCounter_HasTwoPlacesForEveryDishOnTheMenu()
        {
            var counter = new Kitchen(KitchenRules.Dishes, UpgradeShop.CreateDefault()).Counter;
            foreach (var dish in KitchenRules.Dishes) Assert.That(counter.Trays.Count(t => t.Dish == dish), Is.EqualTo(2), dish.Id);
        }

        [Test]
        public void Menu_EveryIngredientBelongsToOneDish() // otherwise food would not know where to go
        {
            var all = KitchenRules.Dishes.SelectMany(r => r.Ingredients).ToList();
            Assert.That(all, Is.Unique);
        }
    }
}
