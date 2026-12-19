using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-15: Improve a recipe or a machine.
    public class RecipeAndMachineUpgradeTests
    {
        private static Recipe Dish(string id) => KitchenRules.Dishes.Single(d => d.Id == id);

        private static PlayerProgress Chef(int level, int coins = 0, params (string id, int level)[] upgrades) =>
            new PlayerProgress(ChefLevel.XpFor(level), coins, upgrades.ToDictionary(u => u.id, u => u.level));

        [TestCase("burger", 1, 2)]
        [TestCase("burger", 5, 10)]
        [TestCase("cola", 1, 1)] // a fifth of 4 is 0.8, rounded up
        public void ExtraFor_RecipeLevel_AddsAFifthOfThePrice(string dish, int level, int extra)
        {
            var shop = Chef(1, 0, (UpgradeIds.Recipe(dish), level)).Shop;
            Assert.That(shop.ExtraFor(Dish(dish)), Is.EqualTo(extra));
            Assert.That(shop.ExtraFor(Dish("fries")), Is.EqualTo(0), "other dishes stay the same");
        }

        [TestCase("burger", 3)]
        [TestCase("hotdog", 3)]
        [TestCase("taco", 3)]
        [TestCase("fries", 0)]
        [TestCase("cola", 0)]
        public void ExtraFor_BetterGrill_CountsForEverythingFromTheGrill(string dish, int extra)
        {
            Assert.That(Chef(1, 0, (UpgradeIds.Machine("grill"), 3)).Shop.ExtraFor(Dish(dish)), Is.EqualTo(extra));
        }

        [Test]
        public void Kitchen_BetterFryer_OnlyTheFryerIsFaster()
        {
            var kitchen = Chef(1, 0, (UpgradeIds.Machine("fryer"), 5), (UpgradeIds.FasterStove, 1)).NewKitchen(new Booster[0]);
            Assert.That(kitchen.Stations.Single(s => s.Id == "fryer").SpeedMultiplier, Is.EqualTo(1.75).Within(1e-9));
            Assert.That(kitchen.Stations.Single(s => s.Id == "grill-1").SpeedMultiplier, Is.EqualTo(1.25).Within(1e-9));
        }

        [Test]
        public void Serve_BetterRecipe_PaysMoreButGivesTheSameExperience()
        {
            var shift = Chef(1, 0, (UpgradeIds.Recipe("fries"), 2)).NewShift(new Booster[0]);
            shift.AddCustomer(new Customer("c", new[] { Dish("fries") }, 20));
            var tray = new ServingTray(Dish("fries"));
            tray.Add("fries");
            Assert.That(shift.Serve(tray).CoinsEarned, Is.EqualTo(5 + 2 + 2)); // price, tip, two recipe levels
            Assert.That(shift.EarnedXp, Is.EqualTo(5));
        }

        [Test]
        public void BuyUpgrade_Recipe_TakesCoinsAndRaisesTheLevel()
        {
            var progress = Chef(1, 10000);
            var price = progress.Shop.GetNextCost(UpgradeIds.Recipe("burger"))!.Value;
            Assert.That(progress.BuyUpgrade(UpgradeIds.Recipe("burger")).NewLevel, Is.EqualTo(1));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(10000 - price));
        }

        [Test]
        public void BuyUpgrade_NotEnoughCoins_ChangesNothing() // E1
        {
            var progress = Chef(1, 1);
            Assert.That(progress.BuyUpgrade(UpgradeIds.Recipe("burger")).Error, Is.EqualTo(PurchaseError.InsufficientCoins));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(1));
        }

        [TestCase("recipe-smoothie", 4, 5)]
        [TestCase("machine-blender", 4, 5)]
        [TestCase("machine-oven", 12, 13)]
        [TestCase("recipe-onionrings", 6, 7)]
        public void BuyUpgrade_FoodStillLocked_IsRejected(string id, int level, int needed) // E2
        {
            var progress = Chef(level, 100000);
            Assert.That(progress.UnlockLevelOf(id), Is.EqualTo(needed));
            Assert.That(progress.BuyUpgrade(id).Error, Is.EqualTo(PurchaseError.Locked));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(100000));
            Assert.That(Chef(needed, 100000).BuyUpgrade(id).Success, Is.True);
        }

        [Test]
        public void BuyUpgrade_LevelFive_IsTheLast() // E3
        {
            var progress = Chef(1, 100000, (UpgradeIds.Machine("grill"), 5));
            Assert.That(progress.BuyUpgrade(UpgradeIds.Machine("grill")).Error, Is.EqualTo(PurchaseError.MaxLevelReached));
        }

        [Test]
        public void BuyUpgrade_Unknown_IsRejected() =>
            Assert.That(Chef(1, 1000).BuyUpgrade("golden-spoon").Error, Is.EqualTo(PurchaseError.UnknownUpgrade));

        [Test]
        public void SaveAndLoad_KeepsRecipesAndMachines()
        {
            var saved = SaveFile.Write(Chef(13, 5, (UpgradeIds.Recipe("pizza"), 2), (UpgradeIds.Machine("oven"), 4)));
            var shop = SaveFile.Load(saved, null).Progress.Shop;
            Assert.That(shop.GetLevel(UpgradeIds.Recipe("pizza")), Is.EqualTo(2));
            Assert.That(shop.GetLevel(UpgradeIds.Machine("oven")), Is.EqualTo(4));
        }

        [Test]
        public void Machines_AreExactlyTheOnesTheDishesNeed() // a new dish cannot forget its machine
        {
            var used = KitchenRules.Dishes.SelectMany(d => d.Ingredients).Select(KitchenRules.StationFor).Where(s => s != null).Distinct();
            Assert.That(KitchenRules.Machines, Is.EquivalentTo(used));
            var kitchen = new Kitchen(KitchenRules.Dishes, UpgradeShop.CreateDefault());
            foreach (var machine in KitchenRules.Machines) Assert.That(kitchen.Stations.Any(s => s.Id.StartsWith(machine)), Is.True, machine);
        }

        [TestCase("grill")]
        [TestCase("fryer")]
        [TestCase("blender")]
        [TestCase("oven")]
        public void Machine_Maxed_EarnsMore(string machine) // nobody pays for something that does nothing
        {
            double Average(int level) => Enumerable.Range(1, 60).Average(seed =>
            {
                var progress = new PlayerProgress(ChefLevel.XpFor(13), 0, new Dictionary<string, int> { [UpgradeIds.Machine(machine)] = level }, dishesOff: new[] { "fries", "hotdog", "cola" });
                return FairPlayTests.Play(progress, seed).EarnedCoins;
            });
            Assert.That(Average(5), Is.GreaterThan(Average(0) * 1.04));
        }

        [TestCase("onionrings", "fries")] // both need the fryer
        [TestCase("taco", "hotdog")]
        [TestCase("pizza", "fries")]
        public void NewDish_InsteadOfAnOldOne_EarnsMore(string added, string removed) // a reward, not just another picture
        {
            double Average(params string[] menu) => Enumerable.Range(1, 60).Average(seed =>
                FairPlayTests.Play(new PlayerProgress(ChefLevel.XpFor(13), 0, new Dictionary<string, int>(), dishesOff: KitchenRules.Dishes.Select(d => d.Id).Except(menu)), seed).EarnedCoins);
            var old = new[] { "burger", "fries", "hotdog", "cola", "smoothie" };
            Assert.That(Average(old.Except(new[] { removed }).Append(added).ToArray()), Is.GreaterThan(Average(old) * 1.03));
        }
    }
}
