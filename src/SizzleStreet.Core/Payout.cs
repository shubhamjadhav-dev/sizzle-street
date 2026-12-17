#nullable enable
using System;

namespace SizzleStreet.Core
{
    public static class Payout
    {
        public const double TipRate = 0.5;
        public const int MaxComboBonus = 5;

        /// <summary>Price + tip (up to half the price, scaled by remaining patience) + 1 coin per previous serve in the streak, capped.</summary>
        public static int Calculate(int price, double patienceRatio, int streakBefore, int tipMultiplier = 1)
        {
            if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));
            if (streakBefore < 0) throw new ArgumentOutOfRangeException(nameof(streakBefore));
            if (tipMultiplier < 1) throw new ArgumentOutOfRangeException(nameof(tipMultiplier));
            var ratio = Math.Max(0, Math.Min(1, patienceRatio));
            var tip = (int)Math.Floor(price * TipRate * ratio);
            return price + tip * tipMultiplier + Math.Min(streakBefore, MaxComboBonus);
        }
    }
}
