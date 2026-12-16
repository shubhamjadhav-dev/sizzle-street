using System;
using System.Collections.Generic;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-4 and UC-5: what a finished level changes, and what is kept between sessions
    public class PlayerProgressTests
    {
        private static readonly Recipe Fries = new Recipe("fries", "Fries", new[] { "fries" }, price: 10);

        private static Level FinishedLevel(int goal)
        {
            var level = new Level(new LevelConfig(30, goal));
            var customer = level.AddCustomer(new Customer("c1", Fries, 20));
            var plate = new Plate();
            plate.Add("fries");
            level.Serve(customer, plate); // 15 coins
            level.Tick(30);
            return level;
        }

        [Test]
        public void New_StartsAtLevelOneWithNothing()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.LevelNumber, Is.EqualTo(1));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(0));
            Assert.That(progress.Shop.GetLevel(UpgradeIds.FasterStove), Is.EqualTo(0));
        }

        [Test]
        public void TutorialSeen_IsFalseUntilMarked()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.TutorialSeen, Is.False);
            progress.MarkTutorialSeen();
            Assert.That(progress.TutorialSeen, Is.True);
        }

        [Test]
        public void FinishLevel_Won_AddsCoinsAndMovesToNextLevel()
        {
            var progress = new PlayerProgress();
            progress.FinishLevel(FinishedLevel(goal: 10));
            Assert.That(progress.LevelNumber, Is.EqualTo(2));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(15));
        }

        [Test]
        public void FinishLevel_Lost_KeepsCoinsButRepeatsLevel()
        {
            var progress = new PlayerProgress();
            progress.FinishLevel(FinishedLevel(goal: 100));
            Assert.That(progress.LevelNumber, Is.EqualTo(1));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(15));
        }

        [Test]
        public void FinishLevel_StillInProgress_Throws()
        {
            var level = new Level(new LevelConfig(30, 10));
            Assert.Throws<InvalidOperationException>(() => new PlayerProgress().FinishLevel(level));
        }

        [Test]
        public void FinishLevel_SameLevelTwice_ThrowsAndPaysOnce()
        {
            var progress = new PlayerProgress();
            var level = FinishedLevel(goal: 10);
            progress.FinishLevel(level);
            Assert.Throws<InvalidOperationException>(() => progress.FinishLevel(level));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(15));
        }

        [Test]
        public void Constructor_UpgradeLevelAboveMax_IsLimitedToMax()
        {
            // An upgrade may lose levels in a later version of the game.
            var progress = new PlayerProgress(1, 0, new Dictionary<string, int> { [UpgradeIds.FasterStove] = 99 });
            Assert.That(progress.Shop.GetLevel(UpgradeIds.FasterStove), Is.EqualTo(3));
            Assert.That(progress.Shop.GetNextCost(UpgradeIds.FasterStove), Is.Null);
        }

        [Test]
        public void Constructor_UpgradeNoLongerInGame_IsIgnored()
        {
            var progress = new PlayerProgress(4, 20, new Dictionary<string, int> { ["rocket-oven"] = 2 });
            Assert.That(progress.LevelNumber, Is.EqualTo(4));
            Assert.That(progress.Shop.GetLevel("rocket-oven"), Is.EqualTo(0));
        }

        [TestCase(0, 0, 0)]
        [TestCase(1, -1, 0)]
        [TestCase(1, 0, -1)]
        public void Constructor_ImpossibleValues_Throws(int level, int coins, int stove)
        {
            var upgrades = new Dictionary<string, int> { [UpgradeIds.FasterStove] = stove };
            Assert.Throws<ArgumentOutOfRangeException>(() => new PlayerProgress(level, coins, upgrades));
        }
    }
}
