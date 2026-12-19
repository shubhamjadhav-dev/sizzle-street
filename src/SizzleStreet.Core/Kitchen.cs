#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>The kitchen for one shift: only the ingredients, stations and places that the menu needs.</summary>
    public sealed class Kitchen
    {
        private const int PlacesPerDish = 3;

        private readonly bool _movesFoodByItself;
        private readonly int _portionsPerCook;

        /// <param name="neverBurns">True with the Cool Stove booster.</param>
        public Kitchen(IReadOnlyList<Recipe> menu, UpgradeShop upgrades, bool neverBurns = false)
        {
            if (menu is null) throw new ArgumentNullException(nameof(menu));
            if (upgrades is null) throw new ArgumentNullException(nameof(upgrades));
            if (menu.Count == 0) throw new ArgumentException("The menu needs at least one dish.", nameof(menu));
            Menu = menu;
            _movesFoodByItself = upgrades.MovesFoodByItself;
            _portionsPerCook = upgrades.PortionsPerCook;
            Pantry = menu.SelectMany(dish => dish.Ingredients).Distinct().ToList().AsReadOnly();
            Counter = new ServingCounter(menu.SelectMany(dish => Enumerable.Range(0, PlacesPerDish).Select(_ => new ServingTray(dish))));
            Stations = CreateStations(upgrades, neverBurns || upgrades.MovesFoodByItself).Where(s => Pantry.Any(item => Fits(s, item))).ToList().AsReadOnly();
            foreach (var station in Stations) station.SpeedMultiplier = upgrades.CookSpeedOf(Kind(station));
        }

        public IReadOnlyList<Recipe> Menu { get; }

        /// <summary>Every raw ingredient the player can take.</summary>
        public IReadOnlyList<string> Pantry { get; }
        public IReadOnlyList<CookingStation> Stations { get; }
        public ServingCounter Counter { get; }

        /// <summary>How many pieces of food burnt so far, thrown away or not.</summary>
        public int BurntFood { get; private set; }

        /// <summary>Lets the food cook. Returns how many pieces the Smart Stove moved to their places.</summary>
        public int Tick(double deltaSeconds)
        {
            var moved = 0;
            for (var i = 0; i < Stations.Count; i++)
            {
                var wasBurnt = Stations[i].State == StationState.Burnt;
                Stations[i].Tick(deltaSeconds);
                if (!wasBurnt && Stations[i].State == StationState.Burnt) BurntFood++;
                if (_movesFoodByItself && Stations[i].State == StationState.Ready && Collect(i).Success) moved++;
            }
            return moved;
        }

        /// <summary>Takes an ingredient: onto a free station if it must be prepared, otherwise straight to its place.</summary>
        public StationResult Take(string item)
        {
            if (string.IsNullOrWhiteSpace(item)) throw new ArgumentException("Item is required.", nameof(item));
            if (KitchenRules.StationFor(item) is null)
                return Counter.Place(item) ? StationResult.Ok(item) : StationResult.Fail(StationError.NoRoom);
            var station = Stations.FirstOrDefault(s => s.State == StationState.Empty && Fits(s, item));
            return station is null ? StationResult.Fail(StationError.StationBusy) : station.Start(item);
        }

        /// <summary>Moves ready food to its place; with the Double Stove also a second portion, if there is room. Without a free place it stays where it is; burnt food is thrown away.</summary>
        public StationResult Collect(int stationIndex)
        {
            var station = Stations[stationIndex];
            if (station.State == StationState.Ready && !Counter.HasRoomFor(station.Item!)) return StationResult.Fail(StationError.NoRoom);
            var result = station.Collect();
            if (result.Success)
                for (var i = 0; i < _portionsPerCook; i++) Counter.Place(result.Item!);
            if (result.Error == StationError.Burnt) station.Discard();
            return result;
        }

        private static IEnumerable<CookingStation> CreateStations(UpgradeShop upgrades, bool neverBurns)
        {
            CookingStation Hot(string id, double cookSeconds, double burnAfterSeconds) => neverBurns
                ? new CookingStation(id, cookSeconds)
                : new CookingStation(id, cookSeconds, burnAfterSeconds * upgrades.BurnTimeMultiplier);
            return new[]
            {
                Hot("grill-1", cookSeconds: 3, burnAfterSeconds: 4),
                Hot("grill-2", cookSeconds: 3, burnAfterSeconds: 4),
                Hot("fryer", cookSeconds: 4, burnAfterSeconds: 5),
                new CookingStation("blender", cookSeconds: 5),
                Hot("oven", cookSeconds: 6, burnAfterSeconds: 6),
            };
        }

        /// <summary>A station id is its kind, with a number behind it if there is more than one.</summary>
        private static string Kind(CookingStation station) => station.Id.Split('-')[0];

        private static bool Fits(CookingStation station, string item) => Kind(station) == KitchenRules.StationFor(item);
    }
}
