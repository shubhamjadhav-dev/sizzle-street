#nullable enable
using System;
using System.Collections.Generic;

namespace SizzleStreet.Core
{
    /// <summary>What each level contains: the menu, the coin goal and the stations.</summary>
    public static class LevelRules
    {
        private const double TimeLimitSeconds = 90;
        private const int FirstGoal = 40;
        private const int GoalStep = 15;

        public static IReadOnlyList<Recipe> Menu { get; } = Array.AsReadOnly(new[]
        {
            new Recipe("burger", "Burger", new[] { "bun", "patty" }, price: 10),
            new Recipe("hotdog", "Hot Dog", new[] { "bun", "sausage" }, price: 8),
            new Recipe("fries", "Fries", new[] { "fries" }, price: 5),
            new Recipe("burger-meal", "Burger Meal", new[] { "bun", "patty", "fries" }, price: 16),
        });

        public static Level CreateLevel(int levelNumber)
        {
            if (levelNumber < 1) throw new ArgumentOutOfRangeException(nameof(levelNumber));
            return new Level(new LevelConfig(TimeLimitSeconds, FirstGoal + GoalStep * (levelNumber - 1)));
        }

        /// <summary>Two grills and a fryer, in that order.</summary>
        public static CookingStation[] CreateStations(double cookSpeedMultiplier) => new[]
        {
            new CookingStation("grill-1", cookSeconds: 3, burnAfterSeconds: 4) { SpeedMultiplier = cookSpeedMultiplier },
            new CookingStation("grill-2", cookSeconds: 3, burnAfterSeconds: 4) { SpeedMultiplier = cookSpeedMultiplier },
            new CookingStation("fryer", cookSeconds: 4, burnAfterSeconds: 5) { SpeedMultiplier = cookSpeedMultiplier },
        };
    }
}
