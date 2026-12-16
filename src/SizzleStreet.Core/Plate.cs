#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    public sealed class Plate
    {
        private readonly List<string> _items = new List<string>();

        public IReadOnlyList<string> Items => _items;

        public void Add(string item)
        {
            if (string.IsNullOrWhiteSpace(item)) throw new ArgumentException("Item is required.", nameof(item));
            _items.Add(item);
        }

        public void Clear() => _items.Clear();

        /// <summary>Order does not matter, but counts do (a double burger needs two patties).</summary>
        public bool Matches(Recipe recipe)
        {
            if (recipe is null) throw new ArgumentNullException(nameof(recipe));
            if (_items.Count != recipe.Ingredients.Count) return false;
            return _items.OrderBy(i => i, StringComparer.Ordinal)
                .SequenceEqual(recipe.Ingredients.OrderBy(i => i, StringComparer.Ordinal), StringComparer.Ordinal);
        }
    }
}
