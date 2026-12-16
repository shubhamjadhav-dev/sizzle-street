#nullable enable
using System;

namespace SizzleStreet.Core
{
    public sealed class LevelConfig
    {
        public LevelConfig(double timeLimitSeconds, int goalCoins)
        {
            if (!(timeLimitSeconds > 0) || double.IsInfinity(timeLimitSeconds)) throw new ArgumentOutOfRangeException(nameof(timeLimitSeconds));
            if (goalCoins <= 0) throw new ArgumentOutOfRangeException(nameof(goalCoins));
            TimeLimitSeconds = timeLimitSeconds;
            GoalCoins = goalCoins;
        }

        public double TimeLimitSeconds { get; }
        public int GoalCoins { get; }
    }
}
