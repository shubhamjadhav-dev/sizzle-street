using System;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // Constitution Article 1: every level must be winnable without spending money.
    public class WinnableLevelsTests
    {
        /// <summary>Plays a level like an unhurried person: one tap every 1.2 seconds, no upgrades.</summary>
        internal static Level Play(int number, int seed, double secondsPerTap = 1.2)
        {
            var level = LevelRules.CreateLevel(number);
            var stations = LevelRules.CreateStations(1);
            var counter = LevelRules.CreateCounter();
            var arrivals = new CustomerArrivals(LevelRules.Menu, seed, 1, LevelRules.MaxDishes(number));
            while (level.Status == LevelStatus.InProgress)
            {
                level.Tick(secondsPerTap);
                foreach (var s in stations) s.Tick(secondsPerTap);
                var guest = arrivals.Tick(secondsPerTap, level.Customers.Count(c => c.IsWaiting) < 3);
                if (guest != null) level.AddCustomer(guest);
                Tap(level, stations, counter);
            }
            return level;
        }

        private static void Tap(Level level, CookingStation[] stations, ServingCounter counter)
        {
            if (counter.Trays.Any(t => t.IsFinished && level.Serve(t).Success)) return;
            foreach (var s in stations)
            {
                if (s.State == StationState.Burnt) { s.Discard(); return; }
                if (s.State == StationState.Ready && counter.Place(s.Item!)) { s.Collect(); return; }
            }
            foreach (var dish in level.Customers.Where(c => c.IsWaiting).SelectMany(c => c.Order.Where(c.Wants)))
            {
                foreach (var item in dish.Ingredients)
                {
                    if (!counter.HasRoomFor(item) || stations.Any(s => s.Item == item)) continue;
                    if (item == "bun" || item == "roll") { counter.Place(item); return; }
                    var free = item == "fries" ? stations.Skip(2) : stations.Take(2);
                    if (free.Any(s => s.Start(item).Success)) return;
                }
            }
        }

        [TestCase(1)]
        [TestCase(5)]
        [TestCase(10)]
        [TestCase(30)]
        [TestCase(500)]
        public void Level_PlayedCalmlyWithoutUpgrades_IsWonInAtLeastNineOfTenTries(int number)
        {
            var won = Enumerable.Range(1, 100).Count(seed => Play(number, seed).Status == LevelStatus.Won);
            Assert.That(won, Is.GreaterThanOrEqualTo(90));
        }
    }
}
