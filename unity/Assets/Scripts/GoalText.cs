#nullable enable
using SizzleStreet.Core;

namespace SizzleStreet.Game
{
    /// <summary>How a shift goal is written and which picture it has.</summary>
    internal static class GoalText
    {
        public static string Icon(ShiftGoal goal) => goal.Kind switch
        {
            GoalKind.EarnCoins => "coin",
            GoalKind.ServeDishes => "dish_burger",
            GoalKind.ReachCombo => "flame",
            GoalKind.BurnNothing => "patty_burnt",
            _ => "customer0_happy",
        };

        public static string Long(ShiftGoal goal) => goal.Kind switch
        {
            GoalKind.EarnCoins => "Earn " + goal.Target + " coins",
            GoalKind.ServeDishes => "Serve " + goal.Target + " dishes",
            GoalKind.ReachCombo => "Reach combo x" + goal.Target,
            GoalKind.BurnNothing => "Burn nothing",
            _ => "Lose no customer",
        };

        /// <summary>For the small boxes in the bar along the top.</summary>
        public static string Short(ShiftGoal goal, Shift shift) =>
            goal.HasAmount ? goal.AmountIn(shift) + "/" + goal.Target : goal.Kind == GoalKind.BurnNothing ? "No burns" : "All stay";
    }
}
