#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>One shift in the kitchen: the time left, customers, serving, combo and what was earned. Nothing can be lost; see ShiftGoals for the optional goals.</summary>
    public sealed class Shift
    {
        public const double DefaultSeconds = 90;

        private readonly List<Customer> _customers = new List<Customer>();
        private readonly Dictionary<string, int> _served = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly int _extraPerDish, _extraPercent, _tipMultiplier;
        private readonly Func<Recipe, int> _extraFor;

        /// <param name="extraPerDish">Coins added to every dish, from the Fresh Ingredients upgrade.</param>
        /// <param name="extraPercent">Raises everything a dish pays, from the Golden Plates upgrade.</param>
        /// <param name="tipMultiplier">2 doubles the tips, from the VIP Lounge upgrade.</param>
        /// <param name="cookiePlates">How often OfferCookies works, from the Cookies booster.</param>
        /// <param name="extraFor">Coins added to one kind of dish, from recipe and machine upgrades.</param>
        public Shift(double seconds = DefaultSeconds, int extraPerDish = 0, int extraPercent = 0, int tipMultiplier = 1, int cookiePlates = 0,
            Func<Recipe, int>? extraFor = null)
        {
            if (!(seconds > 0) || double.IsInfinity(seconds)) throw new ArgumentOutOfRangeException(nameof(seconds));
            if (extraPerDish < 0) throw new ArgumentOutOfRangeException(nameof(extraPerDish));
            if (extraPercent < 0) throw new ArgumentOutOfRangeException(nameof(extraPercent));
            if (tipMultiplier < 1) throw new ArgumentOutOfRangeException(nameof(tipMultiplier));
            if (cookiePlates < 0) throw new ArgumentOutOfRangeException(nameof(cookiePlates));
            TimeRemaining = seconds;
            CookiePlates = cookiePlates;
            _extraPerDish = extraPerDish;
            _extraFor = extraFor ?? (_ => 0);
            _extraPercent = extraPercent;
            _tipMultiplier = tipMultiplier;
        }

        public bool IsOver { get; private set; }
        public double TimeRemaining { get; private set; }
        public int EarnedCoins { get; private set; }

        /// <summary>Experience: the prices of the dishes served, without tips and extras.</summary>
        public int EarnedXp { get; private set; }
        public int DishesServed { get; private set; }

        /// <summary>How many of one dish were served.</summary>
        public int ServedOf(string dishId) => _served.TryGetValue(dishId, out var count) ? count : 0;

        public int Combo { get; private set; }

        /// <summary>The longest combo of this shift.</summary>
        public int BestCombo { get; private set; }
        public int LostCustomers { get; private set; }

        /// <summary>Plates of cookies left to offer.</summary>
        public int CookiePlates { get; private set; }
        public IReadOnlyList<Customer> Customers => _customers;

        public Customer AddCustomer(Customer customer)
        {
            if (customer is null) throw new ArgumentNullException(nameof(customer));
            _customers.Add(customer);
            return customer;
        }

        public void Tick(double deltaSeconds)
        {
            TimeMath.ValidateDelta(deltaSeconds, nameof(deltaSeconds));
            if (IsOver) return;

            foreach (var customer in _customers)
            {
                if (customer.Tick(deltaSeconds))
                {
                    LostCustomers++;
                    Combo = 0;
                }
            }

            TimeRemaining = Math.Max(0, TimeRemaining - deltaSeconds);
            if (TimeRemaining <= TimeMath.Epsilon)
            {
                TimeRemaining = 0;
                IsOver = true;
            }
        }

        /// <summary>Gives a finished dish to the waiting customer who ordered it and has the least patience left.</summary>
        public ServeResult Serve(ServingTray tray)
        {
            if (tray is null) throw new ArgumentNullException(nameof(tray));
            if (IsOver) return ServeResult.Fail(ServeError.ShiftOver);
            if (!tray.IsFinished) return ServeResult.Fail(ServeError.NotFinished);
            var customer = _customers.Where(c => c.Wants(tray.Dish)).OrderBy(c => c.PatienceRemaining).FirstOrDefault();
            return customer is null ? ServeResult.Fail(ServeError.NobodyWants) : ServeResult.Ok(HandOver(customer, tray), customer);
        }

        /// <summary>Gives one customer every finished dish they still want.</summary>
        public ServeResult ServeAll(Customer customer, IEnumerable<ServingTray> trays)
        {
            if (customer is null) throw new ArgumentNullException(nameof(customer));
            if (trays is null) throw new ArgumentNullException(nameof(trays));
            if (IsOver) return ServeResult.Fail(ServeError.ShiftOver);
            if (!_customers.Contains(customer)) return ServeResult.Fail(ServeError.UnknownCustomer);
            if (customer.HasLeft) return ServeResult.Fail(ServeError.CustomerGone);
            if (customer.IsServed) return ServeResult.Fail(ServeError.AlreadyServed);

            var coins = 0;
            var served = false;
            foreach (var tray in trays)
            {
                if (!tray.IsFinished || !customer.Wants(tray.Dish)) continue;
                coins += HandOver(customer, tray);
                served = true;
            }
            return served ? ServeResult.Ok(coins, customer) : ServeResult.Fail(ServeError.NotFinished);
        }

        /// <summary>Gives every waiting customer their full patience back, for one plate. With nobody waiting the plate is kept.</summary>
        public CookieOutcome OfferCookies()
        {
            if (IsOver) return CookieOutcome.ShiftOver;
            if (CookiePlates == 0) return CookieOutcome.NoPlate;
            var waiting = _customers.Where(c => c.IsWaiting).ToList();
            if (waiting.Count == 0) return CookieOutcome.NobodyWaiting;
            foreach (var customer in waiting) customer.CalmDown();
            CookiePlates--;
            return CookieOutcome.Served;
        }

        private int HandOver(Customer customer, ServingTray tray)
        {
            var coins = Payout.Calculate(tray.Dish.Price, customer.PatienceRatio, Combo, _tipMultiplier) + _extraPerDish + _extraFor(tray.Dish);
            coins += (coins * _extraPercent + 99) / 100; // rounded up
            customer.Deliver(tray.Dish);
            tray.Clear();
            EarnedCoins += coins;
            EarnedXp += tray.Dish.Price;
            DishesServed++;
            _served[tray.Dish.Id] = ServedOf(tray.Dish.Id) + 1;
            Combo++;
            BestCombo = Math.Max(BestCombo, Combo);
            return coins;
        }
    }
}
