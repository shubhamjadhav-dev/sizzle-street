#nullable enable
using System;

namespace SizzleStreet.Core
{
    public sealed class Wallet
    {
        public Wallet(int startingCoins = 0, int startingDiamonds = 0)
        {
            if (startingCoins < 0) throw new ArgumentOutOfRangeException(nameof(startingCoins));
            if (startingDiamonds < 0) throw new ArgumentOutOfRangeException(nameof(startingDiamonds));
            Coins = startingCoins;
            Diamonds = startingDiamonds;
        }

        public int Coins { get; private set; }
        public int Diamonds { get; private set; }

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

        public void AddDiamonds(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            checked { Diamonds += amount; }
        }

        public bool TrySpendDiamonds(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (amount > Diamonds) return false;
            Diamonds -= amount;
            return true;
        }
    }
}
