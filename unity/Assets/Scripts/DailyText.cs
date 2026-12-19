#nullable enable
using SizzleStreet.Core;

namespace SizzleStreet.Game
{
    /// <summary>How a daily task is written and which picture it has.</summary>
    internal static class DailyText
    {
        public static string Icon(DailyTask task) => task.Kind switch
        {
            DailyTaskKind.ServeDish => "dish_" + task.Dish!.Id,
            DailyTaskKind.ServeDishes => "dish_burger",
            DailyTaskKind.EarnCoins => "coin",
            DailyTaskKind.EarnStars => "star_on",
            _ => "clock",
        };

        public static string Name(DailyTask task) => task.Kind switch
        {
            DailyTaskKind.ServeDish => "Serve " + task.Dish!.Name + " " + task.Target + " times",
            DailyTaskKind.ServeDishes => "Serve " + task.Target + " dishes",
            DailyTaskKind.EarnCoins => "Earn " + task.Target + " coins in shifts",
            DailyTaskKind.EarnStars => "Get " + task.Target + " stars",
            _ => "Finish " + task.Target + " shifts",
        };
    }
}
