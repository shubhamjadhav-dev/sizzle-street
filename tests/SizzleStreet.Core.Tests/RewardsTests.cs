using System;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-8: Watch an ad for a reward
    public class RewardsTests
    {
        private static readonly Recipe Fries = new Recipe("fries", "Fries", new[] { "fries" }, price: 10);

        private static Level Finished(bool served)
        {
            var level = new Level(new LevelConfig(30, 10));
            if (served)
            {
                level.AddCustomer(new Customer("c", new[] { Fries }, 20));
                var tray = new ServingTray(Fries);
                tray.Add("fries");
                level.Serve(tray); // 15 coins
            }
            level.Tick(30);
            return level;
        }

        [Test]
        public void ClaimDouble_AfterALevel_AddsItsCoinsAgain()
        {
            var progress = new PlayerProgress();
            progress.FinishLevel(Finished(served: true));
            Assert.That(progress.DoubleReward, Is.EqualTo(15));
            Assert.That(progress.ClaimDouble(), Is.EqualTo(15));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(30));
        }

        [Test]
        public void ClaimDouble_Twice_AddsNothingTheSecondTime()
        {
            var progress = new PlayerProgress();
            progress.FinishLevel(Finished(served: true));
            progress.ClaimDouble();
            Assert.That(progress.DoubleReward, Is.EqualTo(0));
            Assert.That(progress.ClaimDouble(), Is.EqualTo(0));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(30));
        }

        [Test]
        public void ClaimDouble_NextLevel_CanBeDoubledAgain()
        {
            var progress = new PlayerProgress();
            progress.FinishLevel(Finished(served: true));
            progress.ClaimDouble();
            progress.FinishLevel(Finished(served: true));
            Assert.That(progress.ClaimDouble(), Is.EqualTo(15));
        }

        [Test]
        public void DoubleReward_NoLevelOrNoCoins_IsZero()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.DoubleReward, Is.EqualTo(0));
            progress.FinishLevel(Finished(served: false));
            Assert.That(progress.DoubleReward, Is.EqualTo(0));
        }

        [Test]
        public void ClaimFreeCoins_AddsTheAdvertisedAmount()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.ClaimFreeCoins(), Is.EqualTo(PlayerProgress.FreeCoins));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(PlayerProgress.FreeCoins));
        }
    }
}
