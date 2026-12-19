#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>Chooses the three tasks of a day.</summary>
    public static class DailyTasks
    {
        public const int PerDay = 3;

        // About three shifts of a calm player. Coins and dishes follow the goals of one shift.
        private const double ShiftsOfWork = 2.5;
        private const int SameDish = 8, Stars = 5, ShiftsToFinish = 3;

        /// <summary>The same day and chef level always give the same tasks.</summary>
        public static IReadOnlyList<DailyTask> Choose(int day, int chefLevel)
        {
            if (day < 1) throw new ArgumentOutOfRangeException(nameof(day));
            if (chefLevel < 1) throw new ArgumentOutOfRangeException(nameof(chefLevel));
            // Hashed, because neighbouring seeds give similar random numbers.
            var random = new Random(unchecked((int)Fnv.Hash32("day" + day.ToString(CultureInfo.InvariantCulture))));
            var dishes = KitchenRules.Dishes.Where(d => d.UnlockLevel <= chefLevel).ToList();
            return Array.AsReadOnly(new[]
            {
                new DailyTask(DailyTaskKind.ServeDish, SameDish, dishes[random.Next(dishes.Count)]),
                random.Next(2) == 0
                    ? new DailyTask(DailyTaskKind.ServeDishes, (int)(ShiftGoals.DishesAt(chefLevel) * ShiftsOfWork))
                    : new DailyTask(DailyTaskKind.EarnCoins, (int)(ShiftGoals.CoinsAt(chefLevel) * ShiftsOfWork) / 10 * 10),
                random.Next(2) == 0 ? new DailyTask(DailyTaskKind.EarnStars, Stars) : new DailyTask(DailyTaskKind.FinishShifts, ShiftsToFinish),
            });
        }
    }
}
