#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>Someone waiting for one or more dishes, which can be handed over one at a time.</summary>
    public sealed class Customer
    {
        private readonly bool[] _delivered;

        public Customer(string id, IEnumerable<Recipe> order, double patienceSeconds)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Customer id is required.", nameof(id));
            if (!(patienceSeconds > 0) || double.IsInfinity(patienceSeconds)) throw new ArgumentOutOfRangeException(nameof(patienceSeconds));
            if (order is null) throw new ArgumentNullException(nameof(order));
            var dishes = order.ToList();
            if (dishes.Count == 0 || dishes.Contains(null!)) throw new ArgumentException("An order needs at least one dish.", nameof(order));
            Id = id;
            Order = dishes.AsReadOnly();
            _delivered = new bool[dishes.Count];
            PatienceSeconds = patienceSeconds;
            PatienceRemaining = patienceSeconds;
        }

        public string Id { get; }
        public IReadOnlyList<Recipe> Order { get; }
        public double PatienceSeconds { get; }
        public double PatienceRemaining { get; private set; }
        public double PatienceRatio => PatienceRemaining / PatienceSeconds;
        public bool IsServed => Array.TrueForAll(_delivered, d => d);
        public bool HasLeft { get; private set; }
        public bool IsWaiting => !IsServed && !HasLeft;

        public bool IsDelivered(int orderIndex) => _delivered[orderIndex];

        /// <summary>True while they are waiting and have not received (all of) this dish.</summary>
        public bool Wants(Recipe dish) => IsWaiting && IndexOfOpen(dish) >= 0;

        /// <summary>Returns true if the customer left during this tick.</summary>
        public bool Tick(double deltaSeconds)
        {
            TimeMath.ValidateDelta(deltaSeconds, nameof(deltaSeconds));
            if (!IsWaiting) return false;
            PatienceRemaining = Math.Max(0, PatienceRemaining - deltaSeconds);
            if (PatienceRemaining > TimeMath.Epsilon) return false;
            PatienceRemaining = 0;
            HasLeft = true;
            return true;
        }

        internal void CalmDown() => PatienceRemaining = PatienceSeconds;

        internal void Deliver(Recipe dish) => _delivered[IndexOfOpen(dish)] = true;

        private int IndexOfOpen(Recipe dish)
        {
            for (var i = 0; i < _delivered.Length; i++)
                if (!_delivered[i] && Order[i].Id == dish.Id) return i;
            return -1;
        }
    }
}
