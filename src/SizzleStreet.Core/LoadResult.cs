#nullable enable
using System;

namespace SizzleStreet.Core
{
    public sealed class LoadResult
    {
        public LoadResult(LoadOutcome outcome, PlayerProgress progress)
        {
            Outcome = outcome;
            Progress = progress ?? throw new ArgumentNullException(nameof(progress));
        }

        public LoadOutcome Outcome { get; }
        public PlayerProgress Progress { get; }

        /// <summary>False when saving would overwrite progress made in a newer version of the game.</summary>
        public bool CanSave => Outcome != LoadOutcome.NewerVersion;
    }
}
