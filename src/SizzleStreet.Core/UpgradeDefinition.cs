#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    public sealed class UpgradeDefinition
    {
        public UpgradeDefinition(string id, IEnumerable<int> costPerLevel)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Upgrade id is required.", nameof(id));
            if (costPerLevel is null) throw new ArgumentNullException(nameof(costPerLevel));
            var costs = costPerLevel.ToList();
            if (costs.Count == 0 || costs.Any(c => c < 0)) throw new ArgumentException("Costs must be non-empty and non-negative.", nameof(costPerLevel));
            Id = id;
            CostPerLevel = costs.AsReadOnly();
        }

        public string Id { get; }
        public IReadOnlyList<int> CostPerLevel { get; }
        public int MaxLevel => CostPerLevel.Count;
    }
}
