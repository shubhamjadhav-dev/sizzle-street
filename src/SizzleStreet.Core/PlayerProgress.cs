#nullable enable
using System;
using System.Collections.Generic;

namespace SizzleStreet.Core
{
    /// <summary>Everything a player keeps between levels and between sessions.</summary>
    public sealed class PlayerProgress
    {
        private Level? _lastFinished;

        public PlayerProgress() : this(1, 0, new Dictionary<string, int>()) { }

        public PlayerProgress(int levelNumber, int coins, IReadOnlyDictionary<string, int> upgradeLevels, bool tutorialSeen = false)
        {
            if (levelNumber < 1) throw new ArgumentOutOfRangeException(nameof(levelNumber));
            if (upgradeLevels is null) throw new ArgumentNullException(nameof(upgradeLevels));
            LevelNumber = levelNumber;
            Wallet = new Wallet(coins);
            Shop = UpgradeShop.CreateDefault(upgradeLevels);
            TutorialSeen = tutorialSeen;
        }

        /// <summary>The next level to play.</summary>
        public int LevelNumber { get; private set; }
        public Wallet Wallet { get; }
        public UpgradeShop Shop { get; }

        /// <summary>True once the player finished or skipped the tutorial.</summary>
        public bool TutorialSeen { get; private set; }

        public void MarkTutorialSeen() => TutorialSeen = true;

        /// <summary>Pays out a finished level. Coins are kept even if it was lost; only a win unlocks the next level.</summary>
        public void FinishLevel(Level level)
        {
            if (level is null) throw new ArgumentNullException(nameof(level));
            if (level.Status == LevelStatus.InProgress) throw new InvalidOperationException("The level is not finished yet.");
            if (ReferenceEquals(level, _lastFinished)) throw new InvalidOperationException("This level was already paid out.");
            _lastFinished = level;
            Wallet.Add(level.EarnedCoins);
            if (level.Status == LevelStatus.Won) LevelNumber++;
        }
    }
}
