using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-4, UC-5 and UC-10: what a finished shift changes, and what is kept between sessions
    public class PlayerProgressTests
    {
        private static Shift Finished(int xp)
        {
            var dish = new Recipe("fries", "Fries", new[] { "fries" }, price: xp);
            var shift = new Shift(30);
            shift.AddCustomer(new Customer("c1", new[] { dish }, 20));
            var tray = new ServingTray(dish);
            tray.Add("fries");
            shift.Serve(tray); // pays 1.5 times the price
            shift.Tick(30);
            return shift;
        }

        [Test]
        public void New_StartsAsABeginnerWithNothing()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.Xp, Is.EqualTo(0));
            Assert.That(progress.ChefLevel, Is.EqualTo(1));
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
        public void FinishShift_AddsCoinsAndExperience()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.FinishShift(Finished(xp: 60)), Is.Empty);
            Assert.That(progress.Xp, Is.EqualTo(60));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(90));
            Assert.That(progress.ChefLevel, Is.EqualTo(1));
        }

        [TestCase(60, 0)]    // still level 1
        [TestCase(100, 5)]   // level 2
        [TestCase(350, 10)]  // straight to level 3: both levels count
        public void FinishShift_NewChefLevel_GivesFiveDiamondsEach(int xp, int diamonds)
        {
            var progress = new PlayerProgress();
            progress.FinishShift(Finished(xp));
            Assert.That(progress.LevelDiamonds, Is.EqualTo(diamonds));
            Assert.That(progress.Wallet.Diamonds, Is.EqualTo(diamonds));
        }

        [Test]
        public void FinishShift_NoNewLevelNextTime_GivesNoMoreDiamonds()
        {
            var progress = new PlayerProgress();
            progress.FinishShift(Finished(xp: 100));
            progress.FinishShift(Finished(xp: 10));
            Assert.That(progress.LevelDiamonds, Is.EqualTo(0));
            Assert.That(progress.Wallet.Diamonds, Is.EqualTo(PlayerProgress.DiamondsPerChefLevel));
        }

        [Test]
        public void FinishShift_NewChefLevel_ReportsTheNewFood()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.FinishShift(Finished(xp: 100)).Select(d => d.Id), Is.EqualTo(new[] { "hotdog" }));
            Assert.That(progress.ChefLevel, Is.EqualTo(2));
        }

        [Test]
        public void FinishShift_SeveralLevelsAtOnce_ReportsAllNewFood()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.FinishShift(Finished(xp: 1000)).Select(d => d.Id), Is.EqualTo(new[] { "hotdog", "cola", "smoothie" }));
        }

        [Test]
        public void FinishShift_HighestPossibleExperience_StaysThere()
        {
            var progress = new PlayerProgress(int.MaxValue, 0, new Dictionary<string, int>());
            progress.FinishShift(Finished(xp: 10));
            Assert.That(progress.Xp, Is.EqualTo(int.MaxValue));
        }

        [Test]
        public void FinishShift_StillRunning_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => new PlayerProgress().FinishShift(new Shift(30)));
        }

        [Test]
        public void FinishShift_SameShiftTwice_ThrowsAndPaysOnce()
        {
            var progress = new PlayerProgress();
            var shift = Finished(xp: 10);
            progress.FinishShift(shift);
            Assert.Throws<InvalidOperationException>(() => progress.FinishShift(shift));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(15));
            Assert.That(progress.Xp, Is.EqualTo(10));
        }

        [Test]
        public void Constructor_UpgradeLevelAboveMax_IsLimitedToMax()
        {
            // An upgrade may lose levels in a later version of the game.
            var progress = new PlayerProgress(0, 0, new Dictionary<string, int> { [UpgradeIds.FasterStove] = 99 });
            Assert.That(progress.Shop.GetLevel(UpgradeIds.FasterStove), Is.EqualTo(5));
            Assert.That(progress.Shop.GetNextCost(UpgradeIds.FasterStove), Is.Null);
        }

        [Test]
        public void Constructor_UpgradeNoLongerInGame_IsIgnored()
        {
            var progress = new PlayerProgress(4, 20, new Dictionary<string, int> { ["rocket-oven"] = 2 });
            Assert.That(progress.Xp, Is.EqualTo(4));
            Assert.That(progress.Shop.GetLevel("rocket-oven"), Is.EqualTo(0));
        }

        [TestCase(-1, 0, 0)]
        [TestCase(0, -1, 0)]
        [TestCase(0, 0, -1)]
        public void Constructor_ImpossibleValues_Throws(int xp, int coins, int stove)
        {
            var upgrades = new Dictionary<string, int> { [UpgradeIds.FasterStove] = stove };
            Assert.Throws<ArgumentOutOfRangeException>(() => new PlayerProgress(xp, coins, upgrades));
        }
    }
}
