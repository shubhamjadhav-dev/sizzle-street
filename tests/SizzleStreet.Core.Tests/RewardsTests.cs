using System.Collections.Generic;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-8: Watch an ad for a reward. Rewards are small extras: the coins are about a quarter of a shift, the diamonds one part in forty of an elite upgrade.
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
            progress.ClaimFreeDiamonds();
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
        public void ClaimFreeDiamonds_AddsTheAdvertisedAmountOncePerShift()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.FreeDiamondsAvailable, Is.True);
            Assert.That(progress.ClaimFreeDiamonds(), Is.EqualTo(PlayerProgress.FreeDiamonds));
            Assert.That(progress.FreeDiamondsAvailable, Is.False);
            Assert.That(progress.ClaimFreeDiamonds(), Is.EqualTo(0));
            Assert.That(progress.Wallet.Diamonds, Is.EqualTo(PlayerProgress.FreeDiamonds));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(0));

            progress.FinishShift(Finished(0));
            Assert.That(progress.FreeDiamondsAvailable, Is.True);
        }

        [Test]
        public void ClaimFreeDiamonds_RestartingTheGame_DoesNotBringItBack()
        {
            var progress = new PlayerProgress();
            progress.ClaimFreeDiamonds();
            progress = SaveFile.Load(SaveFile.Write(progress), null).Progress;
            Assert.That(progress.FreeDiamondsAvailable, Is.False);
        }

        [Test]
        public void BonusReward_IsLessThanAThirdOfANormalShift()
        {
            var shift = FairPlayTests.Play(new PlayerProgress(), seed: 1);
            var progress = new PlayerProgress();
            progress.FinishShift(shift);
            Assert.That(progress.BonusReward, Is.LessThan(shift.EarnedCoins / 3.0));
        }

        [Test]
        public void PlayingAlone_EarnsAnEliteUpgradeInTheEnd() // diamonds for new chef levels, without ads or money
        {
            var progress = new PlayerProgress();
            for (var shift = 0; shift < 200 && progress.Wallet.Diamonds < 80; shift++)
                progress.FinishShift(FairPlayTests.Play(progress, seed: shift));
            Assert.That(progress.Wallet.Diamonds, Is.GreaterThanOrEqualTo(80));
        }

        [Test]
        public void FreeDiamonds_AreFewButEnoughForAnEliteUpgradeInTheEnd() // Constitution Art. 1: no money needed
        {
            var progress = new PlayerProgress();
            var ads = 0;
            while (ads < 1000 && !progress.Shop.Purchase(UpgradeIds.SmartStove, progress.Wallet).Success)
            {
                progress.ClaimFreeDiamonds();
                progress.FinishShift(Finished(0));
                ads++;
            }
            Assert.That(ads, Is.EqualTo(40));
        }
    }
}
