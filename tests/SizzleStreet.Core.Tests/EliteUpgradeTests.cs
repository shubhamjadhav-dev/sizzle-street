using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-12: Buy an elite upgrade
    public class EliteUpgradeTests
    {
        private static UpgradeShop With(params string[] ids) => UpgradeShop.CreateDefault(ids.ToDictionary(id => id, _ => 1));
        private static IReadOnlyList<Recipe> Only(string dish) => KitchenRules.Dishes.Where(d => d.Id == dish).ToList();

        [Test]
        public void Purchase_WithDiamonds_TakesDiamondsAndLeavesCoins()
        {
            var shop = UpgradeShop.CreateDefault();
            var wallet = new Wallet(500, 100);
            Assert.That(shop.Purchase(UpgradeIds.SmartStove, wallet).Success, Is.True);
            Assert.That(shop.GetLevel(UpgradeIds.SmartStove), Is.EqualTo(1));
            Assert.That(wallet.Diamonds, Is.EqualTo(20));
            Assert.That(wallet.Coins, Is.EqualTo(500));
        }

        [Test]
        public void Purchase_WithoutEnoughDiamonds_IsRejectedHoweverManyCoins() // UC-12 E1
        {
            var shop = UpgradeShop.CreateDefault();
            var wallet = new Wallet(1000000, 79);
            Assert.That(shop.Purchase(UpgradeIds.SmartStove, wallet).Error, Is.EqualTo(PurchaseError.InsufficientDiamonds));
            Assert.That(shop.GetLevel(UpgradeIds.SmartStove), Is.EqualTo(0));
            Assert.That(wallet.Coins, Is.EqualTo(1000000));
            Assert.That(wallet.Diamonds, Is.EqualTo(79));
        }

        [Test]
        public void Purchase_Again_IsRejected() // UC-12 E2
        {
            var wallet = new Wallet(0, 200);
            var shop = With(UpgradeIds.SmartStove);
            Assert.That(shop.Purchase(UpgradeIds.SmartStove, wallet).Error, Is.EqualTo(PurchaseError.MaxLevelReached));
            Assert.That(wallet.Diamonds, Is.EqualTo(200));
        }

        [Test]
        public void Purchase_CoinUpgrade_NeverTakesDiamonds()
        {
            var wallet = new Wallet(0, 1000);
            Assert.That(UpgradeShop.CreateDefault().Purchase(UpgradeIds.FasterStove, wallet).Error, Is.EqualTo(PurchaseError.InsufficientCoins));
            Assert.That(wallet.Diamonds, Is.EqualTo(1000));
        }

        [Test]
        public void IdsFor_SplitsTheShopByCurrency()
        {
            var shop = UpgradeShop.CreateDefault();
            Assert.That(shop.IdsFor(Currency.Coins).Take(4), Is.EqualTo(new[] { UpgradeIds.FasterStove, UpgradeIds.ComfyChairs, UpgradeIds.SturdyPans, UpgradeIds.FreshIngredients }));
            Assert.That(shop.IdsFor(Currency.Coins).Count(), Is.EqualTo(4 + KitchenRules.Dishes.Count + KitchenRules.Machines.Count));
            Assert.That(shop.IdsFor(Currency.Diamonds), Is.EqualTo(new[] { UpgradeIds.SmartStove, UpgradeIds.DoubleStove, UpgradeIds.VipLounge, UpgradeIds.GoldenPlates }));
        }

        [Test]
        public void SmartStove_MovesFinishedFoodToItsPlaceByItself()
        {
            var kitchen = new Kitchen(Only("fries"), With(UpgradeIds.SmartStove));
            kitchen.Take("fries");
            Assert.That(kitchen.Tick(3.9), Is.EqualTo(0));
            Assert.That(kitchen.Tick(0.1), Is.EqualTo(1));
            Assert.That(kitchen.Stations[0].State, Is.EqualTo(StationState.Empty));
            Assert.That(kitchen.Counter.Trays.Count(t => t.IsFinished), Is.EqualTo(1));
        }

        [Test]
        public void SmartStove_NoFreePlace_KeepsFoodReadyAndMovesItLater()
        {
            var kitchen = new Kitchen(Only("fries"), With(UpgradeIds.SmartStove));
            for (var i = 0; i < 4; i++)
            {
                kitchen.Take("fries");
                kitchen.Tick(4);
            }
            kitchen.Tick(1000);
            Assert.That(kitchen.Stations[0].State, Is.EqualTo(StationState.Ready)); // it never burns
            var shift = new Shift();
            shift.AddCustomer(new Customer("c", Only("fries"), 20));
            shift.Serve(kitchen.Counter.Trays[0]);
            Assert.That(kitchen.Tick(0.1), Is.EqualTo(1));
            Assert.That(kitchen.Counter.Trays.All(t => t.IsFinished), Is.True);
        }

        [Test]
        public void WithoutSmartStove_FoodWaitsForThePlayer()
        {
            var kitchen = new Kitchen(Only("fries"), UpgradeShop.CreateDefault());
            kitchen.Take("fries");
            Assert.That(kitchen.Tick(4), Is.EqualTo(0));
            Assert.That(kitchen.Stations[0].State, Is.EqualTo(StationState.Ready));
        }

        [Test]
        public void DoubleStove_OneCookFillsTwoPlaces()
        {
            var kitchen = new Kitchen(Only("fries"), With(UpgradeIds.DoubleStove));
            kitchen.Take("fries");
            kitchen.Tick(4);
            Assert.That(kitchen.Collect(0).Success, Is.True);
            Assert.That(kitchen.Counter.Trays.Count(t => t.IsFinished), Is.EqualTo(2));
        }

        [Test]
        public void DoubleStove_RoomForOne_GivesOne()
        {
            var kitchen = new Kitchen(Only("fries"), With(UpgradeIds.DoubleStove));
            kitchen.Counter.Place("fries");
            kitchen.Take("fries");
            kitchen.Tick(4);
            Assert.That(kitchen.Collect(0).Success, Is.True);
            Assert.That(kitchen.Counter.Trays.All(t => t.IsFinished), Is.True);
            Assert.That(kitchen.Stations[0].State, Is.EqualTo(StationState.Empty));
        }

        [Test]
        public void VipLounge_DoublesPatienceOnTopOfComfyChairs()
        {
            Assert.That(With(UpgradeIds.VipLounge).PatienceMultiplier, Is.EqualTo(2).Within(1e-9));
            Assert.That(With(UpgradeIds.VipLounge, UpgradeIds.ComfyChairs).PatienceMultiplier, Is.EqualTo(2.4).Within(1e-9));
        }

        [Test]
        public void VipLounge_DoublesTheTipOnly()
        {
            Assert.That(UpgradeShop.CreateDefault().TipMultiplier, Is.EqualTo(1));
            Assert.That(With(UpgradeIds.VipLounge).TipMultiplier, Is.EqualTo(2));
            Assert.That(Payout.Calculate(10, 1.0, 3, tipMultiplier: 2), Is.EqualTo(10 + 2 * 5 + 3));
        }

        [Test]
        public void GoldenPlates_AddHalfToEveryDish()
        {
            Assert.That(UpgradeShop.CreateDefault().ExtraPercent, Is.EqualTo(0));
            Assert.That(With(UpgradeIds.GoldenPlates).ExtraPercent, Is.EqualTo(50));
        }

        [TestCase(0, 0, 15)]
        [TestCase(0, 50, 23)] // 22.5, rounded up
        [TestCase(1, 50, 24)]
        public void Shift_ExtraPercent_RaisesCoinsButNotExperience(int extraPerDish, int percent, int coins)
        {
            var dish = new Recipe("fries", "Fries", new[] { "fries" }, 10);
            var shift = new Shift(90, extraPerDish, percent);
            shift.AddCustomer(new Customer("c", new[] { dish }, 20));
            var tray = new ServingTray(dish);
            tray.Add("fries");
            Assert.That(shift.Serve(tray).CoinsEarned, Is.EqualTo(coins));
            Assert.That(shift.EarnedCoins, Is.EqualTo(coins));
            Assert.That(shift.EarnedXp, Is.EqualTo(10));
        }

        [TestCase(UpgradeIds.SmartStove)]
        [TestCase(UpgradeIds.DoubleStove)]
        [TestCase(UpgradeIds.VipLounge)]
        [TestCase(UpgradeIds.GoldenPlates)]
        public void EveryElite_MakesAClearDifference(string id) // players pay for these
        {
            Assert.That(Average(With(id)), Is.GreaterThan(Average(With()) * 1.1));
        }

        private static double Average(UpgradeShop shop)
        {
            var levels = shop.Ids.ToDictionary(id => id, shop.GetLevel);
            return Enumerable.Range(1, 100).Average(seed => FairPlayTests.Play(new PlayerProgress(ChefLevel.XpFor(5), 0, levels), seed).EarnedCoins);
        }
    }
}
