#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>One timed level: customers, serving, combo, earnings and the final result.</summary>
    public sealed class Level
    {
        private readonly List<Customer> _customers = new List<Customer>();

        public Level(LevelConfig config)
        {
            Config = config ?? throw new ArgumentNullException(nameof(config));
            TimeRemaining = config.TimeLimitSeconds;
        }

        public LevelConfig Config { get; }
        public LevelStatus Status { get; private set; } = LevelStatus.InProgress;
        public double TimeRemaining { get; private set; }
        public int EarnedCoins { get; private set; }
        public int Combo { get; private set; }
        public int LostCustomers { get; private set; }
        public int Stars => Status == LevelStatus.Won ? CalculateStars(EarnedCoins, Config.GoalCoins) : 0;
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
            if (Status != LevelStatus.InProgress) return;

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
                Status = EarnedCoins >= Config.GoalCoins ? LevelStatus.Won : LevelStatus.Lost;
            }
        }

        /// <summary>Gives a finished dish to the waiting customer who ordered it and has the least patience left.</summary>
        public ServeResult Serve(ServingTray tray)
        {
            if (tray is null) throw new ArgumentNullException(nameof(tray));
            if (Status != LevelStatus.InProgress) return ServeResult.Fail(ServeError.LevelOver);
            if (!tray.IsFinished) return ServeResult.Fail(ServeError.NotFinished);
            var customer = _customers.Where(c => c.Wants(tray.Dish)).OrderBy(c => c.PatienceRemaining).FirstOrDefault();
            return customer is null ? ServeResult.Fail(ServeError.NobodyWants) : ServeResult.Ok(HandOver(customer, tray), customer);
        }

        /// <summary>Gives one customer every finished dish they still want.</summary>
        public ServeResult ServeAll(Customer customer, IEnumerable<ServingTray> trays)
        {
            if (customer is null) throw new ArgumentNullException(nameof(customer));
            if (trays is null) throw new ArgumentNullException(nameof(trays));
            if (Status != LevelStatus.InProgress) return ServeResult.Fail(ServeError.LevelOver);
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

        private int HandOver(Customer customer, ServingTray tray)
        {
            var coins = Payout.Calculate(tray.Dish.Price, customer.PatienceRatio, Combo);
            customer.Deliver(tray.Dish);
            tray.Clear();
            EarnedCoins += coins;
            Combo++;
            return coins;
        }

        /// <summary>0 below goal, 1 at goal, 2 at 1.5× goal, 3 at 2× goal.</summary>
        public static int CalculateStars(int earned, int goal)
        {
            if (goal <= 0) throw new ArgumentOutOfRangeException(nameof(goal));
            if (earned >= goal * 2) return 3;
            if (earned * 2 >= goal * 3) return 2;
            return earned >= goal ? 1 : 0;
        }
    }
}
