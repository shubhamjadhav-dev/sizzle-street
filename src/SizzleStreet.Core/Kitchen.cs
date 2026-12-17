#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>The kitchen for one shift: only the ingredients, stations and places that the menu needs.</summary>
    public sealed class Kitchen
    {
        private const int PlacesPerDish = 2;

        public Kitchen(IReadOnlyList<Recipe> menu, UpgradeShop upgrades)
        {
            if (menu is null) throw new ArgumentNullException(nameof(menu));
            if (upgrades is null) throw new ArgumentNullException(nameof(upgrades));
            if (menu.Count == 0) throw new ArgumentException("The menu needs at least one dish.", nameof(menu));
            Menu = menu;
            Pantry = menu.SelectMany(dish => dish.Ingredients).Distinct().ToList().AsReadOnly();
            Counter = new ServingCounter(menu.SelectMany(dish => Enumerable.Range(0, PlacesPerDish).Select(_ => new ServingTray(dish))));
            Stations = CreateStations(upgrades).Where(s => Pantry.Any(item => Fits(s, item))).ToList().AsReadOnly();
            foreach (var station in Stations) station.SpeedMultiplier = upgrades.CookSpeedMultiplier;
        }

        public IReadOnlyList<Recipe> Menu { get; }

        /// <summary>Every raw ingredient the player can take.</summary>
        public IReadOnlyList<string> Pantry { get; }
        public IReadOnlyList<CookingStation> Stations { get; }
        public ServingCounter Counter { get; }

        public void Tick(double deltaSeconds)
        {
            foreach (var station in Stations) station.Tick(deltaSeconds);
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

        /// <summary>Moves ready food to its place. Without a free place it stays where it is; burnt food is thrown away.</summary>
        public StationResult Collect(int stationIndex)
        {
            var station = Stations[stationIndex];
            if (station.State == StationState.Ready && !Counter.HasRoomFor(station.Item!)) return StationResult.Fail(StationError.NoRoom);
            var result = station.Collect();
            if (result.Success) Counter.Place(result.Item!);
            if (result.Error == StationError.Burnt) station.Discard();
            return result;
        }

        private static IEnumerable<CookingStation> CreateStations(UpgradeShop upgrades) => new[]
        {
            new CookingStation("grill-1", cookSeconds: 3, burnAfterSeconds: 4 * upgrades.BurnTimeMultiplier),
            new CookingStation("grill-2", cookSeconds: 3, burnAfterSeconds: 4 * upgrades.BurnTimeMultiplier),
            new CookingStation("fryer", cookSeconds: 4, burnAfterSeconds: 5 * upgrades.BurnTimeMultiplier),
            new CookingStation("blender", cookSeconds: 5),
        };

        /// <summary>A station id is its kind, with a number behind it if there is more than one.</summary>
        private static bool Fits(CookingStation station, string item) => station.Id.Split('-')[0] == KitchenRules.StationFor(item);
    }
}
