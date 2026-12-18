using System;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-9: Buy a diamond pack
    public class DiamondPackTests
    {
        private static PlayerProgress Reopen(PlayerProgress progress) => SaveFile.Load(SaveFile.Write(progress), null).Progress;

        [Test]
        public void All_PacksHaveDifferentIdsAndGrowInSize()
        {
            Assert.That(DiamondPack.All.Select(p => p.Id), Is.Unique);
            Assert.That(DiamondPack.All.Select(p => p.Diamonds), Is.Ordered.Ascending);
            Assert.That(DiamondPack.All[0].Diamonds, Is.GreaterThan(0));
        }

        [Test]
        public void SmallestPack_BuysOneEliteUpgradeWithSomeToSpare()
        {
            var shop = new PlayerProgress().Shop;
            foreach (var id in shop.IdsFor(Currency.Diamonds))
                Assert.That(DiamondPack.All[0].Diamonds, Is.GreaterThan(shop.GetNextCost(id)!.Value), id);
        }

        [Test]
        public void LargestPack_BuysEveryEliteUpgradeButNotMuchMore() // nobody should pay for diamonds they cannot use
        {
            var needed = new PlayerProgress().DiamondsNeeded;
            Assert.That(DiamondPack.All[DiamondPack.All.Count - 1].Diamonds, Is.InRange(needed, needed * 1.1));
        }

        [Test]
        public void DiamondsNeeded_CountsWhatIsLeftToBuyMinusWhatThePlayerHas() // UC-9 E6
        {
            var progress = new PlayerProgress();
            Assert.That(progress.DiamondsNeeded, Is.EqualTo(320));
            progress.Deliver(DiamondPack.All[0].Id, "GPA.1");
            Assert.That(progress.DiamondsNeeded, Is.EqualTo(220));
            progress.Shop.Purchase(UpgradeIds.SmartStove, progress.Wallet);
            Assert.That(progress.DiamondsNeeded, Is.EqualTo(220));
            for (var i = 2; i < 9; i++) progress.Deliver(DiamondPack.All[0].Id, "GPA." + i);
            Assert.That(progress.DiamondsNeeded, Is.EqualTo(0)); // never negative
        }

        [Test]
        public void Deliver_PaidPack_AddsItsDiamondsOnly()
        {
            var progress = new PlayerProgress();
            var pack = DiamondPack.All[0];
            Assert.That(progress.Deliver(pack.Id, "GPA.1"), Is.EqualTo(DeliveryOutcome.Delivered));
            Assert.That(progress.Wallet.Diamonds, Is.EqualTo(pack.Diamonds));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(0)); // coins are only earned by playing
        }

        [Test]
        public void Deliver_SamePurchaseReportedAgain_AddsNothing() // UC-9 E4
        {
            var progress = new PlayerProgress();
            progress.Deliver(DiamondPack.All[0].Id, "GPA.1");
            Assert.That(progress.Deliver(DiamondPack.All[0].Id, "GPA.1"), Is.EqualTo(DeliveryOutcome.AlreadyDelivered));
            Assert.That(progress.Wallet.Diamonds, Is.EqualTo(DiamondPack.All[0].Diamonds));
        }

        [Test]
        public void Deliver_SamePurchaseAfterRestart_AddsNothing() // UC-9 E4
        {
            var progress = new PlayerProgress();
            progress.Deliver(DiamondPack.All[0].Id, "GPA.1=x\nxp=99");
            progress = Reopen(Reopen(progress));
            Assert.That(progress.Deliver(DiamondPack.All[0].Id, "GPA.1=x\nxp=99"), Is.EqualTo(DeliveryOutcome.AlreadyDelivered));
            Assert.That(progress.Wallet.Diamonds, Is.EqualTo(DiamondPack.All[0].Diamonds));
            Assert.That(progress.Xp, Is.EqualTo(0));
        }

        [Test]
        public void Deliver_CrashBeforeSaving_IsDeliveredNextTime() // UC-9 E4, E5
        {
            var saved = SaveFile.Write(new PlayerProgress());
            new PlayerProgress().Deliver(DiamondPack.All[0].Id, "GPA.1"); // never saved
            var progress = SaveFile.Load(saved, null).Progress;
            Assert.That(progress.Deliver(DiamondPack.All[0].Id, "GPA.1"), Is.EqualTo(DeliveryOutcome.Delivered));
        }

        [Test]
        public void Deliver_SamePackBoughtTwice_AddsBoth()
        {
            var progress = new PlayerProgress();
            progress.Deliver(DiamondPack.All[0].Id, "GPA.1");
            progress.Deliver(DiamondPack.All[0].Id, "GPA.2");
            Assert.That(progress.Wallet.Diamonds, Is.EqualTo(DiamondPack.All[0].Diamonds * 2));
        }

        [Test]
        public void Deliver_UnknownProduct_AddsNothingAndIsNotMarkedDelivered()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.Deliver("something-else", "GPA.1"), Is.EqualTo(DeliveryOutcome.UnknownProduct));
            Assert.That(progress.Wallet.Diamonds, Is.EqualTo(0));
            Assert.That(progress.Deliver(DiamondPack.All[0].Id, "GPA.1"), Is.EqualTo(DeliveryOutcome.Delivered));
        }

        [Test]
        public void Deliver_ManyPurchases_RemembersTheLatestAndKeepsTheSaveSmall()
        {
            var progress = new PlayerProgress();
            for (var i = 0; i < 500; i++) progress.Deliver(DiamondPack.All[0].Id, "GPA." + i);
            progress = Reopen(progress);
            progress.Deliver(DiamondPack.All[0].Id, "GPA.500"); // pushes out the oldest one, not the newest
            Assert.That(progress.Deliver(DiamondPack.All[0].Id, "GPA.499"), Is.EqualTo(DeliveryOutcome.AlreadyDelivered));
            Assert.That(progress.Deliver(DiamondPack.All[0].Id, "GPA.401"), Is.EqualTo(DeliveryOutcome.AlreadyDelivered));
            Assert.That(SaveFile.Write(progress).Length, Is.LessThan(5000));
        }

        [Test]
        public void Deliver_NoTransactionId_Throws()
        {
            Assert.Throws<ArgumentException>(() => new PlayerProgress().Deliver(DiamondPack.All[0].Id, ""));
        }
    }
}
