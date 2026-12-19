#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>What the restaurant can sell, and where each ingredient is prepared.</summary>
    public static class KitchenRules
    {
        /// <summary>Every dish in the game, in the order they are unlocked. An ingredient belongs to one dish only, so food always knows where to go.</summary>
        public static IReadOnlyList<Recipe> Dishes { get; } = Array.AsReadOnly(new[]
        {
            new Recipe("burger", "Burger", new[] { "bun", "patty" }, price: 10),
            new Recipe("fries", "Fries", new[] { "fries" }, price: 5),
            new Recipe("hotdog", "Hot Dog", new[] { "roll", "sausage" }, price: 8, unlockLevel: 2),
            new Recipe("cola", "Cola", new[] { "cola" }, price: 4, unlockLevel: 3),
            new Recipe("smoothie", "Smoothie", new[] { "fruit" }, price: 9, unlockLevel: 5),
            new Recipe("onionrings", "Onion Rings", new[] { "onion" }, price: 10, unlockLevel: 7),
            new Recipe("taco", "Taco", new[] { "shell", "chicken" }, price: 14, unlockLevel: 10),
            new Recipe("pizza", "Pizza", new[] { "pizza" }, price: 16, unlockLevel: 13),
        });

        /// <summary>The kinds of stations that can be improved.</summary>
        public static IReadOnlyList<string> Machines { get; } = Array.AsReadOnly(new[] { "grill", "fryer", "blender", "oven" });

        /// <summary>How many dishes the restaurant can sell at once; the counter has no room for more.</summary>
        public const int MenuSize = 5;

        /// <summary>How many dishes one customer may order at once.</summary>
        public static int MaxDishes(int chefLevel) => chefLevel < 3 ? 2 : 3;

        /// <summary>The kind of station that prepares an ingredient, or null if it goes straight to its place.</summary>
        public static string? StationFor(string ingredient)
        {
            switch (ingredient)
            {
                case "patty":
                case "sausage":
                case "chicken": return "grill";
                case "fries":
                case "onion": return "fryer";
                case "fruit": return "blender";
                case "pizza": return "oven";
                default: return null;
            }
        }

        /// <summary>True if some part of the dish is made on this kind of station.</summary>
        public static bool IsMadeOn(Recipe dish, string machine)
        {
            if (dish is null) throw new ArgumentNullException(nameof(dish));
            return dish.Ingredients.Any(item => StationFor(item) == machine);
        }
    }
}
