#nullable enable
using System;
using System.Collections.Generic;

namespace SizzleStreet.Core
{
    /// <summary>Diamonds sold for real money, sized to what the elite upgrades cost. The id must match the product in the app store; the price comes from the store.</summary>
    public sealed class DiamondPack
    {
        private DiamondPack(string id, int diamonds)
        {
            Id = id;
            Diamonds = diamonds;
        }

        public static IReadOnlyList<DiamondPack> All { get; } = Array.AsReadOnly(new[]
        {
            new DiamondPack("diamonds_small", 100),
            new DiamondPack("diamonds_medium", 220),
            new DiamondPack("diamonds_large", 340),
        });

        public string Id { get; }
        public int Diamonds { get; }
    }
}
