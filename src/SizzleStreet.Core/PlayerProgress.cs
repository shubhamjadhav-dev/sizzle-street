#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>Everything a player keeps between levels and between sessions.</summary>
    public sealed class PlayerProgress
    {
        /// <summary>Coins for one "Free coins" ad.</summary>
        public const int FreeCoins = 25;

        /// <summary>The store reports a purchase again only while it is unconfirmed, so remembering the latest ones is enough.</summary>
        private const int RememberedPurchases = 100;

        private readonly List<string> _deliveredPurchases;
        private Level? _lastFinished;

        public PlayerProgress() : this(1, 0, new Dictionary<string, int>()) { }

        public PlayerProgress(int levelNumber, int coins, IReadOnlyDictionary<string, int> upgradeLevels, bool tutorialSeen = false,
            IEnumerable<string>? deliveredPurchases = null)
        {
            if (levelNumber < 1) throw new ArgumentOutOfRangeException(nameof(levelNumber));
            if (upgradeLevels is null) throw new ArgumentNullException(nameof(upgradeLevels));
            LevelNumber = levelNumber;
            Wallet = new Wallet(coins);
            Shop = UpgradeShop.CreateDefault(upgradeLevels);
            TutorialSeen = tutorialSeen;
            _deliveredPurchases = deliveredPurchases?.ToList() ?? new List<string>();
        }

        /// <summary>The next level to play.</summary>
        public int LevelNumber { get; private set; }
        public Wallet Wallet { get; }
        public UpgradeShop Shop { get; }

        /// <summary>True once the player finished or skipped the tutorial.</summary>
        public bool TutorialSeen { get; private set; }

        /// <summary>Coins the player would get for doubling the level that just ended; 0 if there is nothing to double.</summary>
        public int DoubleReward { get; private set; }

        /// <summary>Fingerprints of the purchases already paid out, oldest first.</summary>
        public IReadOnlyList<string> DeliveredPurchases => _deliveredPurchases;

        public void MarkTutorialSeen() => TutorialSeen = true;

        /// <summary>Pays out a finished level. Coins are kept even if it was lost; only a win unlocks the next level.</summary>
        public void FinishLevel(Level level)
        {
            if (level is null) throw new ArgumentNullException(nameof(level));
            if (level.Status == LevelStatus.InProgress) throw new InvalidOperationException("The level is not finished yet.");
            if (ReferenceEquals(level, _lastFinished)) throw new InvalidOperationException("This level was already paid out.");
            _lastFinished = level;
            Wallet.Add(level.EarnedCoins);
            DoubleReward = level.EarnedCoins;
            if (level.Status == LevelStatus.Won) LevelNumber++;
        }

        /// <summary>Pays out the "Double my coins" ad, once per level. Returns the coins added.</summary>
        public int ClaimDouble()
        {
            var coins = DoubleReward;
            DoubleReward = 0;
            Wallet.Add(coins);
            return coins;
        }

        /// <summary>Pays out the "Free coins" ad. Returns the coins added.</summary>
        public int ClaimFreeCoins()
        {
            Wallet.Add(FreeCoins);
            return FreeCoins;
        }

        /// <summary>
        /// Pays out a coin pack that the store says was paid for. The same purchase can be reported more than once
        /// (after a crash, for example) and is paid out only the first time. Save before confirming it to the store.
        /// </summary>
        public DeliveryOutcome Deliver(string productId, string transactionId)
        {
            if (string.IsNullOrWhiteSpace(transactionId)) throw new ArgumentException("Transaction id is required.", nameof(transactionId));
            var pack = CoinPack.All.FirstOrDefault(p => p.Id == productId);
            if (pack is null) return DeliveryOutcome.UnknownProduct;
            var fingerprint = Fnv.Hash64(transactionId).ToString("x16", CultureInfo.InvariantCulture);
            if (_deliveredPurchases.Contains(fingerprint)) return DeliveryOutcome.AlreadyDelivered;
            Wallet.Add(pack.Coins);
            _deliveredPurchases.Add(fingerprint);
            if (_deliveredPurchases.Count > RememberedPurchases) _deliveredPurchases.RemoveAt(0);
            return DeliveryOutcome.Delivered;
        }
    }
}
