using System;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    public class PlateTests
    {
        private static readonly Recipe Burger = new Recipe("burger", "Burger", new[] { "bun", "patty", "lettuce" }, price: 10);

        [Test]
        public void Matches_SameItemsInDifferentOrder_IsTrue()
        {
            var plate = new Plate();
            plate.Add("lettuce");
            plate.Add("bun");
            plate.Add("patty");
            Assert.That(plate.Matches(Burger), Is.True);
        }

        [Test]
        public void Matches_MissingItem_IsFalse()
        {
            var plate = new Plate();
            plate.Add("bun");
            plate.Add("patty");
            Assert.That(plate.Matches(Burger), Is.False);
        }

        [Test]
        public void Matches_DuplicateCountsDiffer_IsFalse()
        {
            // A double burger needs two patties; one patty plus an extra bun must not match.
            var doubleBurger = new Recipe("double", "Double Burger", new[] { "bun", "patty", "patty" }, price: 15);
            var plate = new Plate();
            plate.Add("bun");
            plate.Add("bun");
            plate.Add("patty");
            Assert.That(plate.Matches(doubleBurger), Is.False);
        }

        [Test]
        public void Clear_RemovesAllItems()
        {
            var plate = new Plate();
            plate.Add("bun");
            plate.Clear();
            Assert.That(plate.Items, Is.Empty);
        }

        [Test]
        public void Recipe_WithNoIngredients_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Recipe("x", "Nothing", Array.Empty<string>(), 5));
        }
    }
}
