using System;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-9: Buy a coin pack
    public class CoinPackTests
    {
        private static PlayerProgress Reopen(PlayerProgress progress) => SaveFile.Load(SaveFile.Write(progress), null).Progress;

        [Test]
        public void All_PacksHaveDifferentIdsAndGrowInSize()
        {
            Assert.That(CoinPack.All.Select(p => p.Id), Is.Unique);
            Assert.That(CoinPack.All.Select(p => p.Coins), Is.Ordered.Ascending);
            Assert.That(CoinPack.All[0].Coins, Is.GreaterThan(0));
        }

        [Test]
        public void Deliver_PaidPack_AddsItsCoins()
        {
            var progress = new PlayerProgress();
            var pack = CoinPack.All[0];
            Assert.That(progress.Deliver(pack.Id, "GPA.1"), Is.EqualTo(DeliveryOutcome.Delivered));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(pack.Coins));
        }

        [Test]
        public void Deliver_SamePurchaseReportedAgain_AddsNothing() // UC-9 E4
        {
            var progress = new PlayerProgress();
            progress.Deliver(CoinPack.All[0].Id, "GPA.1");
            Assert.That(progress.Deliver(CoinPack.All[0].Id, "GPA.1"), Is.EqualTo(DeliveryOutcome.AlreadyDelivered));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(CoinPack.All[0].Coins));
        }

        [Test]
        public void Deliver_SamePurchaseAfterRestart_AddsNothing() // UC-9 E4
        {
            var progress = new PlayerProgress();
            progress.Deliver(CoinPack.All[0].Id, "GPA.1=x\nlevel=99");
            progress = Reopen(Reopen(progress));
            Assert.That(progress.Deliver(CoinPack.All[0].Id, "GPA.1=x\nlevel=99"), Is.EqualTo(DeliveryOutcome.AlreadyDelivered));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(CoinPack.All[0].Coins));
            Assert.That(progress.LevelNumber, Is.EqualTo(1));
        }

        [Test]
        public void Deliver_CrashBeforeSaving_IsDeliveredNextTime() // UC-9 E4, E5
        {
            var saved = SaveFile.Write(new PlayerProgress());
            new PlayerProgress().Deliver(CoinPack.All[0].Id, "GPA.1"); // never saved
            var progress = SaveFile.Load(saved, null).Progress;
            Assert.That(progress.Deliver(CoinPack.All[0].Id, "GPA.1"), Is.EqualTo(DeliveryOutcome.Delivered));
        }

        [Test]
        public void Deliver_SamePackBoughtTwice_AddsBoth()
        {
            var progress = new PlayerProgress();
            progress.Deliver(CoinPack.All[0].Id, "GPA.1");
            progress.Deliver(CoinPack.All[0].Id, "GPA.2");
            Assert.That(progress.Wallet.Coins, Is.EqualTo(CoinPack.All[0].Coins * 2));
        }

        [Test]
        public void Deliver_UnknownProduct_AddsNothingAndIsNotMarkedDelivered()
        {
            var progress = new PlayerProgress();
            Assert.That(progress.Deliver("something-else", "GPA.1"), Is.EqualTo(DeliveryOutcome.UnknownProduct));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(0));
            Assert.That(progress.Deliver(CoinPack.All[0].Id, "GPA.1"), Is.EqualTo(DeliveryOutcome.Delivered));
        }

        [Test]
        public void Deliver_ManyPurchases_RemembersTheLatestAndKeepsTheSaveSmall()
        {
            var progress = new PlayerProgress();
            for (var i = 0; i < 500; i++) progress.Deliver(CoinPack.All[0].Id, "GPA." + i);
            progress = Reopen(progress);
            progress.Deliver(CoinPack.All[0].Id, "GPA.500"); // pushes out the oldest one, not the newest
            Assert.That(progress.Deliver(CoinPack.All[0].Id, "GPA.499"), Is.EqualTo(DeliveryOutcome.AlreadyDelivered));
            Assert.That(progress.Deliver(CoinPack.All[0].Id, "GPA.401"), Is.EqualTo(DeliveryOutcome.AlreadyDelivered));
            Assert.That(SaveFile.Write(progress).Length, Is.LessThan(5000));
        }

        [Test]
        public void Deliver_NoTransactionId_Throws()
        {
            Assert.Throws<ArgumentException>(() => new PlayerProgress().Deliver(CoinPack.All[0].Id, ""));
        }
    }
}
