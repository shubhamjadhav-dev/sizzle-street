#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    public sealed class Recipe
    {
        public Recipe(string id, string name, IEnumerable<string> ingredients, int price, int unlockLevel = 1)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Recipe id is required.", nameof(id));
            if (ingredients is null) throw new ArgumentNullException(nameof(ingredients));
            var list = ingredients.ToList();
            if (list.Count == 0 || list.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException("A recipe needs at least one non-empty ingredient.", nameof(ingredients));
            if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));
            if (unlockLevel < 1) throw new ArgumentOutOfRangeException(nameof(unlockLevel));
            Id = id;
            Name = name ?? id;
            Ingredients = list.AsReadOnly();
            Price = price;
            UnlockLevel = unlockLevel;
        }

        public string Id { get; }
        public string Name { get; }
        public IReadOnlyList<string> Ingredients { get; }
        public int Price { get; }

        /// <summary>The chef level that may cook this dish.</summary>
        public int UnlockLevel { get; }
    }
}
