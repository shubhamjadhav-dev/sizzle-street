#nullable enable
using System;

namespace SizzleStreet.Core
{
    /// <summary>One optional goal of a shift. Reaching it gives a star; missing it costs nothing.</summary>
    public sealed class ShiftGoal
    {
        /// <param name="target">The amount to reach. Goals without an amount ignore it.</param>
        public ShiftGoal(GoalKind kind, int target = 1)
        {
            if (target < 1) throw new ArgumentOutOfRangeException(nameof(target));
            Kind = kind;
            Target = target;
        }

        public GoalKind Kind { get; }
        public int Target { get; }

        /// <summary>False for the goals that are about avoiding something.</summary>
        public bool HasAmount => Kind != GoalKind.BurnNothing && Kind != GoalKind.LoseNobody;

        /// <summary>How much of the target is done, never more than the target. 0 for goals without an amount.</summary>
        public int AmountIn(Shift shift)
        {
            if (shift is null) throw new ArgumentNullException(nameof(shift));
            switch (Kind)
            {
                case GoalKind.EarnCoins: return Math.Min(Target, shift.EarnedCoins);
                case GoalKind.ServeDishes: return Math.Min(Target, shift.DishesServed);
                case GoalKind.ReachCombo: return Math.Min(Target, shift.BestCombo);
                default: return 0;
            }
        }

        /// <param name="kitchen">The kitchen of the same shift; it knows what burnt.</param>
        public GoalState StateIn(Shift shift, Kitchen kitchen)
        {
            if (shift is null) throw new ArgumentNullException(nameof(shift));
            if (kitchen is null) throw new ArgumentNullException(nameof(kitchen));
            if (HasAmount)
                return AmountIn(shift) >= Target ? GoalState.Reached : shift.IsOver ? GoalState.Missed : GoalState.Open;
            if ((Kind == GoalKind.BurnNothing ? kitchen.BurntFood : shift.LostCustomers) > 0) return GoalState.Missed;
            if (!shift.IsOver) return GoalState.Open;
            return shift.DishesServed > 0 ? GoalState.Reached : GoalState.Missed; // no star for doing nothing
        }
    }
}
