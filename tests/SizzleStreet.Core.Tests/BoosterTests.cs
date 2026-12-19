using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-14: Use a booster.
    public class BoosterTests
    {
        private static readonly Recipe Fries = new Recipe("fries", "Fries", new[] { "fries" }, 5);

        private static PlayerProgress Owner(int coins, bool smartStove = false) =>
            new PlayerProgress(0, coins, new Dictionary<string, int> { [UpgradeIds.SmartStove] = smartStove ? 1 : 0 });

        [Test]
        public void BuyBoosters_EnoughCoins_TakesThePriceOfAll()
        {
            var price = Boosters.PriceOf(Booster.ExtraTime) + Boosters.PriceOf(Booster.Cookies);
            var progress = Owner(price + 7);
            Assert.That(progress.BuyBoosters(new[] { Booster.ExtraTime, Booster.Cookies }), Is.EqualTo(BoosterOutcome.Bought));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(7));
        }

        [Test]
        public void BuyBoosters_None_IsFree()
        {
            var progress = Owner(5);
            Assert.That(progress.BuyBoosters(new Booster[0]), Is.EqualTo(BoosterOutcome.Bought));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(5));
        }

        [Test]
        public void BuyBoosters_EnoughForOneOfTwo_TakesNothing() // E1
        {
            var progress = Owner(Boosters.PriceOf(Booster.ExtraTime));
            Assert.That(progress.BuyBoosters(new[] { Booster.ExtraTime, Booster.Cookies }), Is.EqualTo(BoosterOutcome.NotEnoughCoins));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(Boosters.PriceOf(Booster.ExtraTime)));
        }

        [Test]
        public void BuyBoosters_SameOneTwice_IsPaidOnce()
        {
            var progress = Owner(1000);
            progress.BuyBoosters(new[] { Booster.Cookies, Booster.Cookies });
            Assert.That(progress.Wallet.Coins, Is.EqualTo(1000 - Boosters.PriceOf(Booster.Cookies)));
        }

        [Test]
        public void BuyBoosters_CoolStoveWithSmartStove_IsNotNeeded() // E2
        {
            var progress = Owner(1000, smartStove: true);
            Assert.That(progress.Needs(Booster.CoolStove), Is.False);
            Assert.That(progress.BuyBoosters(new[] { Booster.CoolStove }), Is.EqualTo(BoosterOutcome.NotNeeded));
            Assert.That(progress.Wallet.Coins, Is.EqualTo(1000));
            Assert.That(Owner(0).Needs(Booster.CoolStove), Is.True);
        }

        [Test]
        public void SecondsWith_ExtraTime_IsTwentyMore()
        {
            Assert.That(Boosters.SecondsWith(new Booster[0]), Is.EqualTo(90));
            Assert.That(Boosters.SecondsWith(new[] { Booster.ExtraTime }), Is.EqualTo(110));
        }

        [TestCase(false, StationState.Burnt, 1)]
        [TestCase(true, StationState.Ready, 0)]
        public void Kitchen_CoolStove_FoodNeverBurns(bool coolStove, StationState expected, int burnt)
        {
            var kitchen = new Kitchen(new[] { Fries }, UpgradeShop.CreateDefault(), neverBurns: coolStove);
            kitchen.Take("fries");
            kitchen.Tick(60);
            Assert.That(kitchen.Stations[0].State, Is.EqualTo(expected));
            Assert.That(kitchen.BurntFood, Is.EqualTo(burnt));
        }

        [Test]
        public void OfferCookies_WaitingCustomers_GetFullPatienceOnce()
        {
            var shift = new Shift(cookiePlates: 1);
            var first = shift.AddCustomer(new Customer("a", new[] { Fries }, 20));
            var second = shift.AddCustomer(new Customer("b", new[] { Fries }, 30));
            shift.Tick(15);
            Assert.That(shift.OfferCookies(), Is.EqualTo(CookieOutcome.Served));
            Assert.That(first.PatienceRatio, Is.EqualTo(1));
            Assert.That(second.PatienceRatio, Is.EqualTo(1));
            Assert.That(shift.CookiePlates, Is.EqualTo(0));
            shift.Tick(5);
            Assert.That(shift.OfferCookies(), Is.EqualTo(CookieOutcome.NoPlate));
            Assert.That(first.PatienceRemaining, Is.EqualTo(15));
        }

        [Test]
        public void OfferCookies_NobodyWaiting_KeepsThePlate() // E3
        {
            var shift = new Shift(cookiePlates: 1);
            shift.AddCustomer(new Customer("gone", new[] { Fries }, 1));
            shift.Tick(1);
            Assert.That(shift.OfferCookies(), Is.EqualTo(CookieOutcome.NobodyWaiting));
            Assert.That(shift.CookiePlates, Is.EqualTo(1));
            Assert.That(shift.Customers[0].HasLeft, Is.True, "cookies do not bring anyone back");
        }

        [Test]
        public void OfferCookies_AfterTheEnd_IsRejected()
        {
            var shift = new Shift(10, cookiePlates: 1);
            shift.AddCustomer(new Customer("a", new[] { Fries }, 20));
            shift.Tick(10);
            Assert.That(shift.OfferCookies(), Is.EqualTo(CookieOutcome.ShiftOver));
        }

        [Test]
        public void Shift_NegativeCookiePlates_Throws() => Assert.Throws<ArgumentOutOfRangeException>(() => new Shift(cookiePlates: -1));

        [TestCase(0)]
        [TestCase(5)]
        public void ExtraTime_CalmPlayer_DoesNotEarnMoreThanItCosts(int upgradeLevel) // a booster is help, not something you must buy every time
        {
            PlayerProgress Player() => new PlayerProgress(ChefLevel.XpFor(8), 0, new Dictionary<string, int>
            {
                [UpgradeIds.FasterStove] = upgradeLevel, [UpgradeIds.ComfyChairs] = upgradeLevel,
                [UpgradeIds.SturdyPans] = upgradeLevel, [UpgradeIds.FreshIngredients] = upgradeLevel,
            });
            double Average(params Booster[] boosters) => Enumerable.Range(1, 100).Average(seed => FairPlayTests.Play(Player(), seed, boosters: boosters).EarnedCoins);
            var extra = Average(Booster.ExtraTime) - Average();
            Assert.That(extra, Is.GreaterThan(0.4 * Boosters.PriceOf(Booster.ExtraTime)).And.LessThan(Boosters.PriceOf(Booster.ExtraTime)));
        }
    }
}
