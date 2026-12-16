#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>What each level contains: the menu, the coin goal, the size of orders, the stations and the serving trays.</summary>
    public static class LevelRules
    {
        private const double TimeLimitSeconds = 90;
        private const int FirstGoal = 70;
        private const int GoalStep = 15;
        private const int HighestGoal = 190; // a calm player without upgrades can still earn this (WinnableLevelsTests)

        private const int TraysPerDish = 2;

        /// <summary>Every ingredient belongs to one dish only, so food always knows which tray to go to.</summary>
        public static IReadOnlyList<Recipe> Menu { get; } = Array.AsReadOnly(new[]
        {
            new Recipe("burger", "Burger", new[] { "bun", "patty" }, price: 10),
            new Recipe("hotdog", "Hot Dog", new[] { "roll", "sausage" }, price: 8),
            new Recipe("fries", "Fries", new[] { "fries" }, price: 5),
        });

        public static Level CreateLevel(int levelNumber)
        {
            if (levelNumber < 1) throw new ArgumentOutOfRangeException(nameof(levelNumber));
            var goal = Math.Min(HighestGoal, FirstGoal + GoalStep * (levelNumber - 1L)); // long: a huge level number must not overflow
            return new Level(new LevelConfig(TimeLimitSeconds, (int)goal));
        }

        /// <summary>How many dishes one customer may order at once.</summary>
        public static int MaxDishes(int levelNumber) => levelNumber < 4 ? 2 : 3;

        /// <summary>Two trays for every dish, in the order of the menu.</summary>
        public static ServingCounter CreateCounter() =>
            new ServingCounter(Menu.SelectMany(dish => Enumerable.Range(0, TraysPerDish).Select(_ => new ServingTray(dish))));

        /// <summary>Two grills and a fryer, in that order.</summary>
        public static CookingStation[] CreateStations(double cookSpeedMultiplier) => new[]
        {
            new CookingStation("grill-1", cookSeconds: 3, burnAfterSeconds: 4) { SpeedMultiplier = cookSpeedMultiplier },
            new CookingStation("grill-2", cookSeconds: 3, burnAfterSeconds: 4) { SpeedMultiplier = cookSpeedMultiplier },
            new CookingStation("fryer", cookSeconds: 4, burnAfterSeconds: 5) { SpeedMultiplier = cookSpeedMultiplier },
        };
    }
}
