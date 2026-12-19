#nullable enable
using System;

namespace SizzleStreet.Core
{
    /// <summary>One optional task of a day. It counts over all shifts of that day; not finishing it costs nothing.</summary>
    public sealed class DailyTask
    {
        /// <param name="dish">The dish to serve, only for ServeDish.</param>
        public DailyTask(DailyTaskKind kind, int target, Recipe? dish = null)
        {
            if (target < 1) throw new ArgumentOutOfRangeException(nameof(target));
            if (kind == DailyTaskKind.ServeDish && dish is null) throw new ArgumentNullException(nameof(dish));
            Kind = kind;
            Target = target;
            Dish = dish;
        }

        public DailyTaskKind Kind { get; }
        public int Target { get; }
        public Recipe? Dish { get; }

        /// <summary>How much one finished shift adds.</summary>
        public int AmountIn(Shift shift, int stars)
        {
            if (shift is null) throw new ArgumentNullException(nameof(shift));
            switch (Kind)
            {
                case DailyTaskKind.ServeDish: return shift.ServedOf(Dish!.Id);
                case DailyTaskKind.ServeDishes: return shift.DishesServed;
                case DailyTaskKind.EarnCoins: return shift.EarnedCoins;
                case DailyTaskKind.EarnStars: return stars;
                default: return shift.DishesServed > 0 ? 1 : 0; // nothing for doing nothing
            }
        }
    }
}
