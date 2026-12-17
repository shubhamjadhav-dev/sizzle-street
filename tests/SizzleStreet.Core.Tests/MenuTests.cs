#nullable enable
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-10: Gain experience and unlock food, UC-11: Choose what the restaurant sells
    public class MenuTests
    {
        private static PlayerProgress Chef(int level, params string[] off) =>
            new PlayerProgress(ChefLevel.XpFor(level), 0, new Dictionary<string, int>(), dishesOff: off);

        private static string Menu(PlayerProgress progress) => string.Join(",", progress.Menu.Select(d => d.Id));

        [TestCase(1, "burger,fries")]
        [TestCase(2, "burger,fries,hotdog")]
        [TestCase(3, "burger,fries,hotdog,cola")]
        [TestCase(4, "burger,fries,hotdog,cola")]
        [TestCase(5, "burger,fries,hotdog,cola,smoothie")]
        public void Menu_GrowsWithTheChefLevel(int level, string dishes)
        {
            Assert.That(Menu(Chef(level)), Is.EqualTo(dishes));
        }

        [Test]
        public void NextUnlock_IsTheNextLockedDish_OrNull()
        {
            Assert.That(Chef(1).NextUnlock!.Id, Is.EqualTo("hotdog"));
            Assert.That(Chef(4).NextUnlock!.Id, Is.EqualTo("smoothie"));
            Assert.That(Chef(5).NextUnlock, Is.Null);
        }

        [Test]
        public void ToggleDish_TakesItOffTheMenuAndBackOn()
        {
            var progress = Chef(2);
            Assert.That(progress.ToggleDish("burger"), Is.EqualTo(MenuOutcome.Changed));
            Assert.That(Menu(progress), Is.EqualTo("fries,hotdog"));
            Assert.That(progress.ToggleDish("burger"), Is.EqualTo(MenuOutcome.Changed));
            Assert.That(Menu(progress), Is.EqualTo("burger,fries,hotdog"));
        }

        [Test]
        public void ToggleDish_StillLocked_IsRefused() // UC-11 E1
        {
            var progress = Chef(1);
            Assert.That(progress.ToggleDish("smoothie"), Is.EqualTo(MenuOutcome.Locked));
            Assert.That(progress.ToggleDish("caviar"), Is.EqualTo(MenuOutcome.Locked));
            Assert.That(Menu(progress), Is.EqualTo("burger,fries"));
        }

        [Test]
        public void ToggleDish_LastDish_IsRefused() // UC-11 E2
        {
            var progress = Chef(1, "burger");
            Assert.That(progress.ToggleDish("fries"), Is.EqualTo(MenuOutcome.LastDish));
            Assert.That(Menu(progress), Is.EqualTo("fries"));
        }

        [Test]
        public void Constructor_EverythingSwitchedOff_SellsEverything() // a damaged or odd save must not leave an empty kitchen
        {
            Assert.That(Menu(Chef(1, "burger", "fries", "caviar")), Is.EqualTo("burger,fries"));
        }

        [Test]
        public void Dishes_NewOnesArriveOneAtATime() // the results screen can say exactly what is new
        {
            var later = KitchenRules.Dishes.Where(d => d.UnlockLevel > 1).Select(d => d.UnlockLevel).ToList();
            Assert.That(later, Is.Unique);
            Assert.That(later, Is.Ordered);
        }
    }
}
