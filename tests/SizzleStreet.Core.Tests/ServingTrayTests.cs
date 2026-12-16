using System;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-2: every kind of dish has its own places
    public class ServingTrayTests
    {
        private static readonly Recipe Burger = new Recipe("burger", "Burger", new[] { "bun", "patty" }, price: 10);

        [TestCase("bun", "patty")]
        [TestCase("patty", "bun")]
        public void Add_AllIngredientsInAnyOrder_FinishesTheDish(string first, string second)
        {
            var tray = new ServingTray(Burger);
            Assert.That(tray.Add(first), Is.True);
            Assert.That(tray.IsFinished, Is.False);
            Assert.That(tray.Add(second), Is.True);
            Assert.That(tray.IsFinished, Is.True);
        }

        [Test]
        public void Add_ItemOfAnotherDish_IsRefused()
        {
            var tray = new ServingTray(Burger);
            Assert.That(tray.Add("sausage"), Is.False);
            Assert.That(tray.Items, Is.Empty);
        }

        [Test]
        public void Add_SameItemTwice_IsRefused()
        {
            var tray = new ServingTray(Burger);
            tray.Add("bun");
            Assert.That(tray.Add("bun"), Is.False);
            Assert.That(tray.Items, Has.Count.EqualTo(1));
        }

        [Test]
        public void Add_DishThatNeedsTwoPatties_TakesExactlyTwo()
        {
            var tray = new ServingTray(new Recipe("double", "Double Burger", new[] { "bun", "patty", "patty" }, price: 15));
            Assert.That(tray.Add("patty"), Is.True);
            Assert.That(tray.Add("patty"), Is.True);
            Assert.That(tray.Add("patty"), Is.False);
            Assert.That(tray.IsFinished, Is.False);
        }

        [Test]
        public void Constructor_NoDish_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new ServingTray(null!));
        }
    }
}
