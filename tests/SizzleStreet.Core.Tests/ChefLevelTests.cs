using System;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-10: Gain experience and unlock food
    public class ChefLevelTests
    {
        [TestCase(0, 1)]
        [TestCase(99, 1)]
        [TestCase(100, 2)]
        [TestCase(299, 2)]
        [TestCase(300, 3)]
        [TestCase(1000, 5)]
        public void FromXp_EveryLevelTakesMoreThanTheOneBefore(int xp, int level)
        {
            Assert.That(ChefLevel.FromXp(xp), Is.EqualTo(level));
        }

        [Test]
        public void XpFor_IsWhereFromXpChanges()
        {
            for (var level = 2; level < 200; level++)
            {
                Assert.That(ChefLevel.FromXp(ChefLevel.XpFor(level)), Is.EqualTo(level));
                Assert.That(ChefLevel.FromXp(ChefLevel.XpFor(level) - 1), Is.EqualTo(level - 1));
            }
        }

        [Test]
        public void FromXp_HighestPossibleNumber_StillWorks()
        {
            Assert.That(ChefLevel.FromXp(int.MaxValue), Is.GreaterThan(1000));
            Assert.That(ChefLevel.Progress(int.MaxValue), Is.InRange(0, 1));
        }

        [TestCase(0, 0)]
        [TestCase(50, 0.5)]
        [TestCase(100, 0)]
        [TestCase(200, 0.5)]
        public void Progress_GoesFromZeroToOneWithinALevel(int xp, double progress)
        {
            Assert.That(ChefLevel.Progress(xp), Is.EqualTo(progress).Within(1e-9));
        }

        [Test]
        public void ImpossibleValues_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => ChefLevel.FromXp(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => ChefLevel.XpFor(0));
        }
    }
}
