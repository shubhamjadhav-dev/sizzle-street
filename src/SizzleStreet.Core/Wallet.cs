#nullable enable
using System;

namespace SizzleStreet.Core
{
    public sealed class Wallet
    {
        public Wallet(int startingCoins = 0)
        {
            if (startingCoins < 0) throw new ArgumentOutOfRangeException(nameof(startingCoins));
            Coins = startingCoins;
        }

        public int Coins { get; private set; }

        public void Add(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            checked { Coins += amount; }
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (amount > Coins) return false;
            Coins -= amount;
            return true;
        }
    }
}
