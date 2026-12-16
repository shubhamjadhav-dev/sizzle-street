#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>A place on the counter for one kind of dish. It only accepts what that dish still needs.</summary>
    public sealed class ServingTray
    {
        private readonly List<string> _items = new List<string>();

        public ServingTray(Recipe dish) => Dish = dish ?? throw new ArgumentNullException(nameof(dish));

        public Recipe Dish { get; }
        public IReadOnlyList<string> Items => _items;
        public bool IsFinished => _items.Count == Dish.Ingredients.Count;

        /// <summary>Counts matter: a double burger needs two patties.</summary>
        public bool Needs(string item) => Dish.Ingredients.Count(i => i == item) > _items.Count(i => i == item);

        /// <summary>Returns false, and changes nothing, if the dish does not need this item.</summary>
        public bool Add(string item)
        {
            if (!Needs(item)) return false;
            _items.Add(item);
            return true;
        }

        internal void Clear() => _items.Clear();
    }
}
