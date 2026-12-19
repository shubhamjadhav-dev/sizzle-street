#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>Chooses the goals of a shift. They depend on the chef level only, so every upgrade makes them easier.</summary>
    public static class ShiftGoals
    {
        public const int PerShift = 3;

        /// <summary>Coins for every star.</summary>
        public const int StarCoins = 15;

        // Targets grow up to a limit that a calm player reaches with the coin upgrades, without elite upgrades or boosters.
        private const int FirstCoins = 100, CoinsPerLevel = 25, MostCoins = 450;
        private const int FirstDishes = 9, MostDishes = 17;
        private const int FirstCombo = 5, MostCombo = 12;

        /// <summary>The same level and seed always give the same goals.</summary>
        public static IReadOnlyList<ShiftGoal> Choose(int chefLevel, int seed)
        {
            if (chefLevel < 1) throw new ArgumentOutOfRangeException(nameof(chefLevel));
            var random = new Random(seed);
            return Array.AsReadOnly(new[]
            {
                new ShiftGoal(GoalKind.EarnCoins, Target(FirstCoins, CoinsPerLevel, MostCoins)),
                random.Next(2) == 0
                    ? new ShiftGoal(GoalKind.ServeDishes, Target(FirstDishes, 1, MostDishes))
                    : new ShiftGoal(GoalKind.ReachCombo, Target(FirstCombo, 1, MostCombo)),
                new ShiftGoal(random.Next(2) == 0 ? GoalKind.BurnNothing : GoalKind.LoseNobody),
            });

            int Target(int first, int perLevel, int most) => (int)Math.Min(most, first + (long)perLevel * chefLevel);
        }

        public static int CountStars(IEnumerable<ShiftGoal> goals, Shift shift, Kitchen kitchen)
        {
            if (goals is null) throw new ArgumentNullException(nameof(goals));
            return goals.Count(goal => goal.StateIn(shift, kitchen) == GoalState.Reached);
        }
    }
}
