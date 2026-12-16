#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>All serving trays. Food finds its own place, so the player never has to choose a tray.</summary>
    public sealed class ServingCounter
    {
        public ServingCounter(IEnumerable<ServingTray> trays)
        {
            if (trays is null) throw new ArgumentNullException(nameof(trays));
            Trays = trays.ToList().AsReadOnly();
        }

        public IReadOnlyList<ServingTray> Trays { get; }

        public bool HasRoomFor(string item) => Trays.Any(t => t.Needs(item));

        /// <summary>Puts the item on a tray that needs it, a dish that is already started first. Returns false if every place is full.</summary>
        public bool Place(string item)
        {
            var tray = Trays.Where(t => t.Needs(item)).OrderByDescending(t => t.Items.Count).FirstOrDefault();
            return tray != null && tray.Add(item);
        }
    }
}
