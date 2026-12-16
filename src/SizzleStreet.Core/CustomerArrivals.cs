#nullable enable
using System;
using System.Collections.Generic;

namespace SizzleStreet.Core
{
    /// <summary>Decides when a customer walks in and what they order. The same seed always gives the same customers.</summary>
    public sealed class CustomerArrivals
    {
        private const double FirstAfterSeconds = 1;
        private const double ShortestGapSeconds = 5;
        private const double ExtraGapSeconds = 4;
        private const double BasePatienceSeconds = 25;

        private readonly IReadOnlyList<Recipe> _menu;
        private readonly Random _random;
        private readonly double _patienceSeconds;
        private double _waited;
        private double _nextAfter = FirstAfterSeconds;
        private int _count;

        public CustomerArrivals(IReadOnlyList<Recipe> menu, int seed, double patienceMultiplier)
        {
            if (menu is null) throw new ArgumentNullException(nameof(menu));
            if (menu.Count == 0) throw new ArgumentException("The menu needs at least one recipe.", nameof(menu));
            if (!(patienceMultiplier > 0) || double.IsInfinity(patienceMultiplier)) throw new ArgumentOutOfRangeException(nameof(patienceMultiplier));
            _menu = menu;
            _random = new Random(seed);
            _patienceSeconds = BasePatienceSeconds * patienceMultiplier;
        }

        /// <summary>Returns the customer who arrives during this tick, or null. With no free seat they walk past.</summary>
        public Customer? Tick(double deltaSeconds, bool hasFreeSeat)
        {
            TimeMath.ValidateDelta(deltaSeconds, nameof(deltaSeconds));
            _waited += deltaSeconds;
            if (!TimeMath.Reached(_waited, _nextAfter)) return null;
            _waited = 0;
            _nextAfter = ShortestGapSeconds + _random.NextDouble() * ExtraGapSeconds;
            if (!hasFreeSeat) return null;
            _count++;
            return new Customer("c" + _count, _menu[_random.Next(_menu.Count)], _patienceSeconds);
        }
    }
}
