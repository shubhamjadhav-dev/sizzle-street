using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    public class CustomerArrivalsTests
    {
        private static List<string> Run(int seed, int seconds)
        {
            var arrivals = new CustomerArrivals(LevelRules.Menu, seed, patienceMultiplier: 1);
            var log = new List<string>();
            for (var t = 1; t <= seconds * 10; t++)
            {
                var customer = arrivals.Tick(0.1, hasFreeSeat: true);
                if (customer != null) log.Add(t + ":" + customer.Id + ":" + customer.Order.Id);
            }
            return log;
        }

        [Test]
        public void Tick_FirstCustomer_ArrivesAfterOneSecond()
        {
            var arrivals = new CustomerArrivals(LevelRules.Menu, 1, 1);
            Assert.That(arrivals.Tick(0.9, true), Is.Null);
            Assert.That(arrivals.Tick(0.1, true), Is.Not.Null);
        }

        [Test]
        public void Tick_SameSeed_GivesSameCustomers()
        {
            Assert.That(Run(42, 90), Is.EqualTo(Run(42, 90)));
            Assert.That(Run(42, 90), Is.Not.EqualTo(Run(43, 90)));
        }

        [Test]
        public void Tick_LaterCustomers_ArriveFiveToNineSecondsApart()
        {
            var times = Run(7, 300).Select(x => int.Parse(x.Split(':')[0])).ToList();
            Assert.That(times, Has.Count.GreaterThan(30));
            for (var i = 1; i < times.Count; i++) Assert.That(times[i] - times[i - 1], Is.InRange(50, 91));
        }

        [Test]
        public void Tick_NoFreeSeat_NobodyArrives()
        {
            var arrivals = new CustomerArrivals(LevelRules.Menu, 1, 1);
            Assert.That(arrivals.Tick(1, hasFreeSeat: false), Is.Null);
        }

        [Test]
        public void Tick_ComfyChairs_CustomersWaitLonger()
        {
            var customer = new CustomerArrivals(LevelRules.Menu, 1, patienceMultiplier: 1.2).Tick(1, true);
            Assert.That(customer!.PatienceSeconds, Is.EqualTo(30).Within(1e-9));
        }

        [Test]
        public void Constructor_EmptyMenu_Throws()
        {
            Assert.Throws<ArgumentException>(() => new CustomerArrivals(Array.Empty<Recipe>(), 1, 1));
        }
    }
}
