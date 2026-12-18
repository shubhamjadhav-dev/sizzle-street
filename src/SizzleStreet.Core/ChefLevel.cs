#nullable enable
using System;

namespace SizzleStreet.Core
{
    /// <summary>How experience (XP) turns into the player's level: 100 for level 2, then 100 more for each next step than for the last one.</summary>
    public static class ChefLevel
    {
        private const int StepXp = 100;

        /// <summary>Total experience needed to reach a level.</summary>
        public static int XpFor(int level)
        {
            if (level < 1) throw new ArgumentOutOfRangeException(nameof(level));
            return (int)Math.Min(int.MaxValue, StepXp / 2L * level * (level - 1L));
        }

        public static int FromXp(int xp)
        {
            if (xp < 0) throw new ArgumentOutOfRangeException(nameof(xp));
            var level = 1;
            while (XpFor(level + 1) <= xp && XpFor(level + 1) < int.MaxValue) level++;
            return level;
        }

        /// <summary>How far the player is from their level to the next one, from 0 to 1.</summary>
        public static double Progress(int xp)
        {
            var level = FromXp(xp);
            double from = XpFor(level), to = XpFor(level + 1);
            return (xp - from) / (to - from);
        }
    }
}
