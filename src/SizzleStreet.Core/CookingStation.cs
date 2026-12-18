#nullable enable
using System;

namespace SizzleStreet.Core
{
    /// <summary>A grill, fryer or pot. Item goes Cooking → Ready → Burnt as time passes.</summary>
    public sealed class CookingStation
    {
        private readonly double _cookSeconds;
        private readonly double _burnAfterSeconds;
        private double _elapsed;   // cook progress in seconds, scaled by SpeedMultiplier
        private double _readyFor;  // real seconds since the item became Ready
        private double _speedMultiplier = 1.0;

        public CookingStation(string id, double cookSeconds, double burnAfterSeconds)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Station id is required.", nameof(id));
            if (!(cookSeconds > 0) || double.IsInfinity(cookSeconds)) throw new ArgumentOutOfRangeException(nameof(cookSeconds));
            if (!(burnAfterSeconds > 0) || double.IsInfinity(burnAfterSeconds)) throw new ArgumentOutOfRangeException(nameof(burnAfterSeconds));
            Id = id;
            _cookSeconds = cookSeconds;
            _burnAfterSeconds = burnAfterSeconds;
        }

        /// <summary>A station where food never burns, such as a blender.</summary>
        public CookingStation(string id, double cookSeconds) : this(id, cookSeconds, burnAfterSeconds: 1) => _burnAfterSeconds = double.PositiveInfinity;

        public string Id { get; }
        public StationState State { get; private set; } = StationState.Empty;
        public string? Item { get; private set; }

        /// <summary>Cooking progress from 0 to 1.</summary>
        public double Progress => State == StationState.Empty ? 0 : Math.Min(1.0, _elapsed / _cookSeconds);

        /// <summary>How close ready food is to burning, from 0 (just ready) to 1 (burnt). Always 0 where food never burns.</summary>
        public double BurnProgress => State == StationState.Burnt ? 1
            : State == StationState.Ready && !double.IsPositiveInfinity(_burnAfterSeconds) ? Math.Min(1.0, _readyFor / _burnAfterSeconds) : 0;

        /// <summary>Set by upgrades; 2.0 cooks twice as fast. Burn time is not affected.</summary>
        public double SpeedMultiplier
        {
            get => _speedMultiplier;
            set
            {
                if (!(value > 0) || double.IsInfinity(value)) throw new ArgumentOutOfRangeException(nameof(value));
                _speedMultiplier = value;
            }
        }

        public StationResult Start(string item)
        {
            if (string.IsNullOrWhiteSpace(item)) throw new ArgumentException("Item is required.", nameof(item));
            if (State != StationState.Empty) return StationResult.Fail(StationError.StationBusy);
            Item = item;
            _elapsed = 0;
            State = StationState.Cooking;
            return StationResult.Ok(item);
        }

        public void Tick(double deltaSeconds)
        {
            TimeMath.ValidateDelta(deltaSeconds, nameof(deltaSeconds));
            if (State == StationState.Empty || State == StationState.Burnt) return;

            if (State == StationState.Cooking)
            {
                _elapsed += deltaSeconds * _speedMultiplier;
                if (!TimeMath.Reached(_elapsed, _cookSeconds)) return;
                // Carry leftover time into the burn phase at normal speed.
                var overflow = Math.Max(0, (_elapsed - _cookSeconds) / _speedMultiplier);
                _elapsed = _cookSeconds;
                State = StationState.Ready;
                _readyFor = overflow;
            }
            else
            {
                _readyFor += deltaSeconds;
            }

            if (TimeMath.Reached(_readyFor, _burnAfterSeconds)) State = StationState.Burnt;
        }

        public StationResult Collect()
        {
            switch (State)
            {
                case StationState.Empty: return StationResult.Fail(StationError.Empty);
                case StationState.Cooking: return StationResult.Fail(StationError.StillCooking);
                case StationState.Burnt: return StationResult.Fail(StationError.Burnt);
            }
            var item = Item;
            Reset();
            return StationResult.Ok(item);
        }

        /// <summary>Throw away whatever is on the station (used for burnt food).</summary>
        public void Discard() => Reset();

        private void Reset()
        {
            Item = null;
            _elapsed = 0;
            _readyFor = 0;
            State = StationState.Empty;
        }
    }
}
