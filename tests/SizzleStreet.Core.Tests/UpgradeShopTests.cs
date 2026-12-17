using System;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-3: Buy a kitchen upgrade
    public class UpgradeShopTests
    {
        [Test]
        public void Purchase_WithEnoughCoins_DeductsCostAndRaisesLevel()
        {
            var shop = UpgradeShop.CreateDefault();
            var wallet = new Wallet(100);
            var result = shop.Purchase(UpgradeIds.FasterStove, wallet);
            Assert.That(result.Success, Is.True);
            Assert.That(shop.GetLevel(UpgradeIds.FasterStove), Is.EqualTo(1));
            Assert.That(wallet.Coins, Is.EqualTo(100 - 50));
        }

        [Test]
        public void Purchase_WithoutEnoughCoins_IsRejectedAndNothingChanges() // UC-3 E1
        {
            var shop = UpgradeShop.CreateDefault();
            var wallet = new Wallet(10);
            var result = shop.Purchase(UpgradeIds.FasterStove, wallet);
            Assert.That(result.Success, Is.False);
            Assert.That(result.Error, Is.EqualTo(PurchaseError.InsufficientCoins));
            Assert.That(wallet.Coins, Is.EqualTo(10));
            Assert.That(shop.GetLevel(UpgradeIds.FasterStove), Is.EqualTo(0));
        }

        [Test]
        public void Purchase_BeyondMaxLevel_ReturnsMaxLevelReached() // UC-3 E2
        {
            var shop = new UpgradeShop(new[] { new UpgradeDefinition("pan", new[] { 5 }) });
            var wallet = new Wallet(100);
            shop.Purchase("pan", wallet);
            var result = shop.Purchase("pan", wallet);
            Assert.That(result.Error, Is.EqualTo(PurchaseError.MaxLevelReached));
            Assert.That(wallet.Coins, Is.EqualTo(95));
        }

        [Test]
        public void Purchase_UnknownUpgrade_ReturnsUnknownUpgrade()
        {
            var result = UpgradeShop.CreateDefault().Purchase("rocket-oven", new Wallet(1000));
            Assert.That(result.Error, Is.EqualTo(PurchaseError.UnknownUpgrade));
        }

        [Test]
        public void Upgrades_ChangeKitchenMultipliers()
        {
            var shop = UpgradeShop.CreateDefault();
            var wallet = new Wallet(1000);
            foreach (var id in shop.Ids) shop.Purchase(id, wallet);
            Assert.That(shop.CookSpeedMultiplier, Is.EqualTo(1.25).Within(1e-9));
            Assert.That(shop.PatienceMultiplier, Is.EqualTo(1.2).Within(1e-9));
            Assert.That(shop.BurnTimeMultiplier, Is.EqualTo(1.25).Within(1e-9));
            Assert.That(shop.ExtraPerDish, Is.EqualTo(1));
        }

        [Test]
        public void GetNextCost_ReturnsCostOfNextLevel_OrNullWhenMaxedOrUnknown()
        {
            var shop = new UpgradeShop(new[] { new UpgradeDefinition("pan", new[] { 5, 9 }) });
            var wallet = new Wallet(100);
            Assert.That(shop.GetNextCost("pan"), Is.EqualTo(5));
            shop.Purchase("pan", wallet);
            Assert.That(shop.GetNextCost("pan"), Is.EqualTo(9));
            shop.Purchase("pan", wallet);
            Assert.That(shop.GetNextCost("pan"), Is.Null);
            Assert.That(shop.GetNextCost("rocket-oven"), Is.Null);
        }

        [Test]
        public void Wallet_WrongDiamondAmounts_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Wallet(0, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Wallet().AddDiamonds(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Wallet().TrySpendDiamonds(-1));
        }

        [Test]
        public void Wallet_AddNegative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Wallet().Add(-1));
        }
    }
}
