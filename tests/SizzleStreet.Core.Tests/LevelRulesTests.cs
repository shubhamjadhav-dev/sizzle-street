using System;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    public class LevelRulesTests
    {
        [TestCase(1, 70)]
        [TestCase(2, 85)]
        [TestCase(5, 130)]
        [TestCase(9, 190)]
        [TestCase(10, 190)]
        [TestCase(500, 190)]
        public void CreateLevel_GoalGrowsUntilItReachesItsLimit(int number, int goal)
        {
            var level = LevelRules.CreateLevel(number);
            Assert.That(level.Config.GoalCoins, Is.EqualTo(goal));
            Assert.That(level.Config.TimeLimitSeconds, Is.EqualTo(90));
        }

        [Test]
        public void CreateLevel_NumberBelowOne_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => LevelRules.CreateLevel(0));
        }

        [Test]
        public void CreateStations_FasterStove_CooksFaster()
        {
            var stations = LevelRules.CreateStations(cookSpeedMultiplier: 1.5);
            Assert.That(stations.Select(s => s.Id), Is.EqualTo(new[] { "grill-1", "grill-2", "fryer" }));
            stations[0].Start("patty");
            stations[0].Tick(2); // 3 seconds of cooking at 1.5x speed
            Assert.That(stations[0].State, Is.EqualTo(StationState.Ready));
        }

        [TestCase(1, 2)]
        [TestCase(3, 2)]
        [TestCase(4, 3)]
        [TestCase(50, 3)]
        public void MaxDishes_FirstLevelsHaveSmallerOrders(int number, int dishes)
        {
            Assert.That(LevelRules.MaxDishes(number), Is.EqualTo(dishes));
        }
    }
}
