#nullable enable
using System;

namespace SizzleStreet.Core
{
    /// <summary>What a daily gift or finished daily tasks pay.</summary>
    public sealed class DailyReward
    {
        public DailyReward(int coins, int diamonds)
        {
            if (coins < 0) throw new ArgumentOutOfRangeException(nameof(coins));
            if (diamonds < 0) throw new ArgumentOutOfRangeException(nameof(diamonds));
            Coins = coins;
            Diamonds = diamonds;
        }

        public int Coins { get; }
        public int Diamonds { get; }
    }
}
