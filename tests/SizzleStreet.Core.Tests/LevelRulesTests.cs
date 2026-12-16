using System;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    public class LevelRulesTests
    {
        [TestCase(1, 40)]
        [TestCase(2, 55)]
        [TestCase(5, 100)]
        public void CreateLevel_GoalGrowsWithLevelNumber(int number, int goal)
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
    }
}
