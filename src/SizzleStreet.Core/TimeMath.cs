#nullable enable
using System;

namespace SizzleStreet.Core
{
    /// <summary>Shared helpers for time values passed into Tick().</summary>
    public static class TimeMath
    {
        /// <summary>Tolerance for comparing accumulated seconds (many 0.1s ticks never sum to exactly 3.0).</summary>
        public const double Epsilon = 1e-6;

        public static void ValidateDelta(double deltaSeconds, string paramName)
        {
            if (double.IsNaN(deltaSeconds) || double.IsInfinity(deltaSeconds) || deltaSeconds < 0)
                throw new ArgumentOutOfRangeException(paramName, deltaSeconds, "Delta time must be a finite, non-negative number of seconds.");
        }

        public static bool Reached(double elapsed, double target) => elapsed >= target - Epsilon;
    }
}
