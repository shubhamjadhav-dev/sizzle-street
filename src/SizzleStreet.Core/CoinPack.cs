#nullable enable
using System;
using System.Collections.Generic;

namespace SizzleStreet.Core
{
    /// <summary>Coins sold for real money. The id must match the product in the app store; the price comes from the store.</summary>
    public sealed class CoinPack
    {
        private CoinPack(string id, int coins)
        {
            Id = id;
            Coins = coins;
        }

        public static IReadOnlyList<CoinPack> All { get; } = Array.AsReadOnly(new[]
        {
            new CoinPack("coins_small", 500),
            new CoinPack("coins_medium", 1500),
            new CoinPack("coins_large", 4000),
        });

        public string Id { get; }
        public int Coins { get; }
    }
}
