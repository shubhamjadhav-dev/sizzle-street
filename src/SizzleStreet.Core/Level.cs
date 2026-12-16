#nullable enable
using System;
using System.Collections.Generic;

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

        public ServeResult Serve(Customer customer, Plate plate)
        {
            if (customer is null) throw new ArgumentNullException(nameof(customer));
            if (plate is null) throw new ArgumentNullException(nameof(plate));

            if (Status != LevelStatus.InProgress) return ServeResult.Fail(ServeError.LevelOver);
            if (!_customers.Contains(customer)) return ServeResult.Fail(ServeError.UnknownCustomer);
            if (customer.HasLeft) return ServeResult.Fail(ServeError.CustomerGone);
            if (customer.IsServed) return ServeResult.Fail(ServeError.AlreadyServed);
            if (!plate.Matches(customer.Order))
            {
                Combo = 0;
                return ServeResult.Fail(ServeError.WrongDish);
            }

            var coins = Payout.Calculate(customer.Order.Price, customer.PatienceRatio, Combo);
            customer.MarkServed();
            plate.Clear();
            EarnedCoins += coins;
            Combo++;
            return ServeResult.Ok(coins);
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
