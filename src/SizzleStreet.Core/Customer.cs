#nullable enable
using System;

namespace SizzleStreet.Core
{
    public sealed class Customer
    {
        public Customer(string id, Recipe order, double patienceSeconds)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Customer id is required.", nameof(id));
            if (!(patienceSeconds > 0) || double.IsInfinity(patienceSeconds)) throw new ArgumentOutOfRangeException(nameof(patienceSeconds));
            Id = id;
            Order = order ?? throw new ArgumentNullException(nameof(order));
            PatienceSeconds = patienceSeconds;
            PatienceRemaining = patienceSeconds;
        }

        public string Id { get; }
        public Recipe Order { get; }
        public double PatienceSeconds { get; }
        public double PatienceRemaining { get; private set; }
        public double PatienceRatio => PatienceRemaining / PatienceSeconds;
        public bool IsServed { get; private set; }
        public bool HasLeft { get; private set; }
        public bool IsWaiting => !IsServed && !HasLeft;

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

        internal void MarkServed() => IsServed = true;
    }
}
