#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>Prices and effects of the boosters.</summary>
    public static class Boosters
    {
        public const int ExtraSeconds = 20;

        /// <summary>Price in coins. Extra Time costs more than a calm player earns with it, so nobody has to buy it every shift.</summary>
        public static int PriceOf(Booster booster)
        {
            switch (booster)
            {
                case Booster.ExtraTime: return 120;
                case Booster.CoolStove: return 60;
                case Booster.Cookies: return 60;
                default: throw new ArgumentOutOfRangeException(nameof(booster));
            }
        }

        /// <summary>How long a shift with these boosters takes.</summary>
        public static double SecondsWith(IEnumerable<Booster> boosters)
        {
            if (boosters is null) throw new ArgumentNullException(nameof(boosters));
            return Shift.DefaultSeconds + (boosters.Contains(Booster.ExtraTime) ? ExtraSeconds : 0);
        }
    }
}
