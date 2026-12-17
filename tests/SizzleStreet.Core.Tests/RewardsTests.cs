using System.Collections.Generic;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-8: Watch an ad for a reward. Rewards are small extras: both together are less than half of a normal shift.
    public class RewardsTests
    {
        /// <param name="price">The shift earns 1.5 times this.</param>
        private static Shift Finished(int price)
        {
            var dish = new Recipe("fries", "Fries", new[] { "fries" }, price);
            var shift = new Shift(30);
            if (price > 0)
            {
                shift.AddCustomer(new Customer("c", new[] { dish }, 20));
                var tray = new ServingTray(dish);
                tray.Add("fries");
                shift.Serve(tray);
            }
            shift.Tick(30);
            return shift;
        }

        private static PlayerProgress After(int price)
        {
            var progress = new PlayerProgress();
            progress.FinishShift(Finished(price));
            return progress;
        }

        [TestCase(80, 30)] // a quarter of 120 coins
        [TestCase(82, 31)] // 123 / 4 = 30.75, rounded up
        [TestCase(10, 10)] // never less than 10, or watching would not be worth it
        public void BonusReward_IsAQuarterOfTheShiftButAtLeastTen(int price, int bonus)
        {
            Assert.That(After(price).BonusReward, Is.EqualTo(bonus));
        }

        [Test]
        public void ClaimBonus_AddsItOnce()
        {
            var progress = After(80);
            Assert.That(progress.ClaimBonus(), Is.EqualTo(30));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(150));
            Assert.That(progress.BonusReward, Is.EqualTo(0));
            Assert.That(progress.ClaimBonus(), Is.EqualTo(0));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(150));
        }

        [Test]
        public void ClaimBonus_GivesNoExperience() // food is unlocked by cooking, not by watching
        {
            var progress = After(80);
            progress.ClaimBonus();
            progress.ClaimFreeCoins();
            Assert.That(progress.Xp, Is.EqualTo(80));
        }

        [Test]
        public void ClaimBonus_NextShift_CanBeClaimedAgain()
        {
            var progress = After(80);
            progress.ClaimBonus();
            progress.FinishShift(Finished(80));
            Assert.That(progress.ClaimBonus(), Is.EqualTo(30));
        }

        [Test]
        public void BonusReward_NoShiftOrNoCoins_IsZero()
        {
            Assert.That(new PlayerProgress().BonusReward, Is.EqualTo(0));
            Assert.That(After(0).BonusReward, Is.EqualTo(0));
        }

        [Test]
        public void ClaimFreeCoins_AddsTheAdvertisedAmountOncePerShift()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.FreeCoinsAvailable, Is.True);
            Assert.That(progress.ClaimFreeCoins(), Is.EqualTo(PlayerProgress.FreeCoins));
            Assert.That(progress.FreeCoinsAvailable, Is.False);
            Assert.That(progress.ClaimFreeCoins(), Is.EqualTo(0));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(PlayerProgress.FreeCoins));

            progress.FinishShift(Finished(0));
            Assert.That(progress.FreeCoinsAvailable, Is.True);
        }

        [Test]
        public void ClaimFreeCoins_RestartingTheGame_DoesNotBringItBack()
        {
            var progress = new PlayerProgress();
            progress.ClaimFreeCoins();
            progress = SaveFile.Load(SaveFile.Write(progress), null).Progress;
            Assert.That(progress.FreeCoinsAvailable, Is.False);
        }

        [Test]
        public void Rewards_TogetherAreLessThanHalfOfANormalShift()
        {
            var shift = FairPlayTests.Play(new PlayerProgress(), seed: 1);
            var progress = new PlayerProgress();
            progress.FinishShift(shift);
            Assert.That(progress.BonusReward + PlayerProgress.FreeCoins, Is.LessThan(shift.EarnedCoins / 2.0));
        }
    }
}
