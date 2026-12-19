#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>
    /// Runs the game: passes taps and time to SizzleStreet.Core and shows the right screen.
    /// It builds its own screens when you press Play, so the scene needs no setup.
    /// </summary>
    internal sealed class SizzleStreetGame : MonoBehaviour
    {
        private const int SeatCount = 3;
        private const float MessageY = 488;
        private const float MenuTitleY = 440; // the menu is a full panel, so there a message takes the place of its title

        private enum Phase { Shop, Tutorial, Playing, Results }

        private readonly Customer?[] _seats = new Customer?[SeatCount];
        private readonly int[] _looks = new int[SeatCount];

        private Phase _phase = Phase.Shop;
        private Shift? _shift;
        private Kitchen? _cooking;
        private IReadOnlyList<ShiftGoal> _goals = Array.Empty<ShiftGoal>();
        private readonly HashSet<Booster> _boosters = new HashSet<Booster>();
        private int _stars;
        private int _customerCount;
        private float _messageTimer;
        private Tutorial? _tutorial;
        private bool _playAfterTutorial;
        private int _giftShownOn;
        private float _tipsTimer;

        private SaveStore _store = null!;
        private PlayerProgress _progress = null!;
        private CustomerArrivals _arrivals = null!;
        private Sounds _sounds = null!;
#if ADS_AND_SHOP
        private Ads _ads = null!;
        private Purchases _purchases = null!;
        private DiamondShopScreen _diamondShop = null!;
        private AskPanel _ask = null!;
#endif
        private TutorialView _tutorialView = null!;
        private ShopScreen _shopScreen = null!;
        private MenuScreen _menu = null!;
        private DailyScreen _daily = null!;
        private PrepareScreen _prepare = null!;
        private KitchenScreen _kitchen = null!;
        private ResultsScreen _results = null!;
        private GameObject _beam = null!;
        private GameObject _messageRoot = null!;
        private Text _message = null!;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateOnPlay() => new GameObject("Sizzle Street").AddComponent<SizzleStreetGame>();

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _store = new SaveStore(Application.persistentDataPath);
            var loaded = _store.Load();
            _progress = loaded.Progress;
            _sounds = new Sounds(gameObject);
            BuildScreens();
            GoTo(Phase.Shop);
            ShowGiftOnce();
            TellAboutLoading(loaded.Outcome);
#if ADS_AND_SHOP
            _ads = new Ads();
            _purchases = new Purchases(DeliverPurchase, text => Flash(text, 5), ShowWallet);
            // If nothing can be saved (the save is from a newer version), nothing may be sold either.
            if (_store.CanSave) _purchases.Connect();
#endif
        }

        private void TellAboutLoading(LoadOutcome outcome)
        {
            switch (outcome)
            {
                case LoadOutcome.RestoredFromBackup: Flash("Your last save was damaged, so we used the one before it.", 6); break;
                case LoadOutcome.StartedOver: Flash("Sorry, your save was damaged and could not be opened. Starting from the beginning.", 8); break;
                case LoadOutcome.NewerVersion: Flash("Your save is from a newer version. Please update the game to continue it.", 8); break;
            }
        }

        private bool Save()
        {
            if (_store.Save(_progress)) return true;
            Flash("Your progress could not be saved.", 4);
            return false;
        }

        private void BuildScreens()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            gameObject.AddComponent<GraphicRaycaster>();

            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var input = new GameObject("Input", typeof(EventSystem)).AddComponent<InputSystemUIInputModule>();
                input.AssignDefaultActions();
            }

            var ui = new Ui(new Art());
            var background = ui.Picture(transform, "background", 0, 0, 2400, 1350);
            var fitter = background.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectRatio = 2400f / 1350f;
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;

            var beam = ui.Picture(transform, "beam", 0, -60, 0, 120);
            beam.preserveAspect = false;
            beam.type = Image.Type.Tiled;
            beam.rectTransform.anchorMin = new Vector2(0, 1);
            beam.rectTransform.anchorMax = new Vector2(1, 1);
            _beam = beam.gameObject;

            var safe = ui.Fill(transform, "SafeArea");
            safe.gameObject.AddComponent<SafeArea>();
            _shopScreen = new ShopScreen(ui, safe, Buy, Play, OpenMenu, ShowMachines, ShowElite, OpenDaily, () => StartTutorial(thenPlay: false), ToggleSound, ToggleMusic, OnDiamonds);
            _shopScreen.ShowSound(_sounds.SoundOn, _sounds.MusicOn);
            _kitchen = new KitchenScreen(ui, safe, ServeCustomer, TapStation, TapPantry, TapTray, OfferCookies);
            _tutorialView = new TutorialView(ui, safe, _kitchen, EndTutorial, EndTutorial);
            _results = new ResultsScreen(ui, safe, Continue, OnBonus);
            _menu = new MenuScreen(ui, safe, ToggleDish, Buy, CloseMenu);
            _daily = new DailyScreen(ui, safe, CollectGift, CloseDaily);
            _prepare = new PrepareScreen(ui, safe, ToggleBooster, StartShift, ClosePrepare);
#if ADS_AND_SHOP
            _diamondShop = new DiamondShopScreen(ui, safe, GetFreeDiamonds, BuyDiamonds, AskAboutAds, CloseDiamondShop);
            _ask = new AskPanel(ui, safe);
#endif

            var message = ui.Picture(safe, "panel_dark", 0, MessageY, 780, 92);
            _messageRoot = message.gameObject;
            _message = ui.Label(message.transform, "", 0, 0, 720, 74, 42, new Color(1f, 0.95f, 0.82f));
            _messageRoot.SetActive(false);
        }

        private void GoTo(Phase phase)
        {
            _phase = phase;
            _shopScreen.SetVisible(phase == Phase.Shop);
            _prepare.SetVisible(false);
            var inKitchen = phase == Phase.Playing || phase == Phase.Tutorial;
            _kitchen.SetVisible(inKitchen);
            _tutorialView.SetVisible(phase == Phase.Tutorial);
            _results.SetVisible(phase == Phase.Results);
            _beam.SetActive(inKitchen);
            if (!inKitchen) _sounds.StopCooking();
            _messageTimer = 0;
            _messageRoot.SetActive(false);
            // In the kitchen, messages sit between the customers and the food; after a shift below the buttons, elsewhere above them. They never cover what you tap.
            PlaceMessages(inKitchen ? 6 : phase == Phase.Results ? -MessageY + 20 : MessageY);
            if (phase == Phase.Shop) StartDay();
        }

        /// <summary>Asks the phone for the date; the rules never read a clock themselves. Never called during a shift, so that one counts for the tasks shown before it.</summary>
        private void StartDay()
        {
            _progress.Daily.BeginDay((int)(DateTime.Today.Ticks / TimeSpan.TicksPerDay), _progress.ChefLevel);
            _shopScreen.Show(_progress);
            _daily.Show(_progress);
        }

        /// <summary>The game was in the background, maybe over midnight.</summary>
        private void OnApplicationPause(bool paused)
        {
            if (!paused && _phase == Phase.Shop && _daily != null) StartDay();
        }

        /// <summary>Opens the gifts by themselves once a day, but not before the player knows the game.</summary>
        private void ShowGiftOnce()
        {
            if (!_progress.TutorialSeen || !_progress.Daily.BonusReady || _giftShownOn == _progress.Daily.Today) return;
            _giftShownOn = _progress.Daily.Today;
            ShowDaily(true);
        }

        private void OpenDaily()
        {
            _sounds.Play("tap");
            StartDay();
            ShowDaily(true);
        }

        private void CloseDaily()
        {
            _sounds.Play("tap");
            ShowDaily(false);
        }

        private void ShowDaily(bool visible)
        {
            _daily.SetVisible(visible);
            PlaceMessages(visible ? MenuTitleY : MessageY);
        }

        private void CollectGift()
        {
            var gift = _progress.ClaimDailyBonus();
            _sounds.Play(gift != null ? "buy" : "wrong");
            if (gift == null) return; // the button already says when the next one comes
            _shopScreen.Show(_progress);
            _daily.Show(_progress);
            Save();
        }

        private void Update()
        {
#if ADS_AND_SHOP
            _ads.Tick();
#endif
            _messageTimer -= Time.deltaTime;
            _messageRoot.SetActive(_messageTimer > 0);
            var dt = Time.deltaTime;
            if (_phase == Phase.Tutorial) UpdateTutorial(dt);
            if (_phase != Phase.Playing || _shift == null || _cooking == null) return;

            _shift.Tick(dt);
            if (_cooking.Tick(dt) > 0) _sounds.Play("take");

            for (var i = 0; i < _seats.Length; i++)
            {
                if (_seats[i]?.HasLeft != true) continue;
                _seats[i] = null;
                _sounds.Play("leave");
                Flash("A customer got tired of waiting and left. Combo lost!");
            }

            var seat = Array.IndexOf(_seats, null);
            var customer = _arrivals.Tick(dt, hasFreeSeat: seat >= 0);
            if (customer != null)
            {
                _looks[seat] = _customerCount++;
                _seats[seat] = _shift.AddCustomer(customer);
                _sounds.Play("arrive");
            }

            _kitchen.Show(_shift, _progress.Xp, _seats, _looks, _cooking, dt);
            _sounds.Cooking(_cooking.Stations, dt);
            _sounds.Countdown(_shift.TimeRemaining);
            var stars = ShiftGoals.CountStars(_goals, _shift, _cooking);
            if (stars > _stars && !_shift.IsOver) _sounds.Play("buy");
            _stars = stars;

            if (!_shift.IsOver) return;
            var unlocked = _progress.FinishShift(_shift, stars);
            GoTo(Phase.Results);
            _results.Show(_shift, _cooking, _goals, _progress, unlocked, showBonus: OnBonus != null);
            _sounds.Play(_shift.DishesServed > 0 ? "win" : "lose");
            Save();
        }

        private void Play()
        {
            _sounds.Play("tap");
            if (_progress.TutorialSeen) OpenPrepare();
            else StartTutorial(thenPlay: true);
        }

        private void Continue()
        {
            _sounds.Play("tap");
            GoTo(Phase.Shop);
            ShowGiftOnce();
        }

        private void StartTutorial(bool thenPlay)
        {
            if (!thenPlay) _sounds.Play("tap");
            _tutorial = new Tutorial();
            _kitchen.Build(_tutorial.Kitchen, Array.Empty<ShiftGoal>());
            _playAfterTutorial = thenPlay;
            _tipsTimer = 1.2f;
            Array.Clear(_seats, 0, _seats.Length);
            _seats[0] = _tutorial.Customer;
            _looks[0] = 0;
            GoTo(Phase.Tutorial);
            _tutorialView.Begin(thenPlay ? "Start cooking!" : "Got it!");
            _sounds.Play("arrive");
        }

        private void UpdateTutorial(float dt)
        {
            if (_tutorial == null) return;
            _tutorial.Tick(dt);
            _kitchen.Show(_tutorial.Shift, 0, _seats, _looks, _tutorial.Kitchen, dt);
            _tutorialView.Show(_tutorial.Step, dt);
            _sounds.Cooking(_tutorial.Kitchen.Stations, dt);
            if (_tutorial.Step != TutorialStep.Finished || _tipsTimer <= 0) return;
            _tipsTimer -= dt; // let the coins fly before the card covers them
            if (_tipsTimer <= 0) _tutorialView.ShowTips();
        }

        /// <summary>Answers a tap in the practice round: a sound when it was the right one, a shaking hint when not.</summary>
        private bool TutorialTap(bool accepted, string sound)
        {
            if (accepted) _sounds.Play(sound);
            else if (_tutorial?.Step != TutorialStep.Finished)
            {
                _sounds.Play("wrong");
                _tutorialView.DrawAttention();
            }
            return accepted;
        }

        private void EndTutorial()
        {
            _sounds.Play("tap");
            _tutorial = null;
            var firstTime = !_progress.TutorialSeen;
            _progress.MarkTutorialSeen();
            GoTo(Phase.Shop);
            if (firstTime) Save();
            if (_playAfterTutorial) OpenPrepare();
        }

        private void ToggleSound()
        {
            _sounds.ToggleSound();
            _shopScreen.ShowSound(_sounds.SoundOn, _sounds.MusicOn);
        }

        private void ToggleMusic()
        {
            _sounds.Play("tap");
            _sounds.ToggleMusic();
            _shopScreen.ShowSound(_sounds.SoundOn, _sounds.MusicOn);
        }

        /// <summary>Shows the goals of the next shift and the boosters.</summary>
        private void OpenPrepare()
        {
            _boosters.Clear();
            _prepare.Show(_progress, _boosters);
            _prepare.SetVisible(true);
        }

        private void ClosePrepare()
        {
            _sounds.Play("tap");
            _prepare.SetVisible(false);
        }

        private void ToggleBooster(Booster booster)
        {
            if (!_boosters.Remove(booster))
            {
                if (!_progress.Needs(booster))
                {
                    Complain("Your Smart Stove never burns food.");
                    return;
                }
                if (_boosters.Sum(Boosters.PriceOf) + Boosters.PriceOf(booster) > _progress.Wallet.Coins)
                {
                    Complain(NotEnoughForBoosters);
                    return;
                }
                _boosters.Add(booster);
            }
            _sounds.Play("place");
            _prepare.Show(_progress, _boosters);
        }

        private const string NotEnoughForBoosters = "Not enough coins for this. You can play without it.";

        private void StartShift()
        {
            _goals = _progress.NextGoals;
            // Not saved here: if the game is closed during the shift, the coins for the boosters come back.
            if (_progress.BuyBoosters(_boosters) != BoosterOutcome.Bought)
            {
                Complain(NotEnoughForBoosters);
                return;
            }
            _sounds.Play("tap");
            _stars = 0;
            _shift = _progress.NewShift(_boosters);
            _cooking = _progress.NewKitchen(_boosters);
            _arrivals = _progress.NewArrivals(Environment.TickCount);
            _kitchen.Build(_cooking, _goals);
            Array.Clear(_seats, 0, _seats.Length);
            GoTo(Phase.Playing);
#if ADS_AND_SHOP
            _ads.Prepare();
#endif
            Flash("Customers are coming!");
        }

        private void OfferCookies()
        {
            switch (_shift?.OfferCookies())
            {
                case CookieOutcome.Served:
                    _kitchen.OfferCookies(_seats);
                    _sounds.Play("buy");
                    Flash("Cookies for everyone! Your guests are patient again.");
                    break;
                case CookieOutcome.NobodyWaiting: Complain("Nobody is waiting. Keep the cookies for later."); break;
            }
        }

        private void TapPantry(string item)
        {
            if (_tutorial != null)
            {
                TutorialTap(_tutorial.TapPantry(item), "place");
                return;
            }
            if (_cooking == null) return;
            var result = _cooking.Take(item);
            if (result.Success) _sounds.Play("place");
            else if (result.Error == StationError.NoRoom) Complain(NoRoomFor(item));
            else Complain(KitchenRules.StationFor(item) switch
            {
                "fryer" => "The fryer is busy.",
                "blender" => "The blender is busy.",
                "oven" => "The oven is busy.",
                _ => "Both grills are busy.",
            });
        }

        private static string NoRoomFor(string item) => item switch
        {
            "fries" => "All three fries plates are full. Serve one first.",
            "bun" => "All three burger plates already have a bun.",
            "patty" => "All three burger plates already have a patty.",
            "cola" => "All three cola cups are full. Serve one first.",
            "fruit" => "All three smoothie glasses are full. Serve one first.",
            "roll" => "All three hot dog plates already have a roll.",
            "onion" => "All three onion ring plates are full. Serve one first.",
            "shell" => "All three taco plates already have a shell.",
            "chicken" => "All three taco plates already have chicken.",
            "pizza" => "All three pizza plates are full. Serve one first.",
            _ => "All three hot dog plates already have a sausage.",
        };

        private void TapStation(int index)
        {
            if (_tutorial != null)
            {
                TutorialTap(_tutorial.TapStation(index), "take");
                return;
            }
            if (_cooking == null) return;
            var station = _cooking.Stations[index];
            var result = _cooking.Collect(index);
            if (result.Success)
            {
                _sounds.Play("take");
                return;
            }
            switch (result.Error)
            {
                case StationError.NoRoom:
                    Complain(NoRoomFor(station.Item!) + (station.Id == "blender" ? "" : " It can still burn!"));
                    break;
                case StationError.Burnt:
                    _sounds.Play("tap");
                    Flash("Burnt! Thrown in the bin.");
                    break;
                case StationError.StillCooking: Complain("Still cooking..."); break;
                default: Complain("Empty. Tap the food below to make something."); break;
            }
        }

        private void TapTray(int index)
        {
            if (_tutorial != null)
            {
                ServeInTutorial(_tutorial.Kitchen.Counter.Trays[index].IsFinished);
                return;
            }
            if (_shift == null || _cooking == null) return;
            var tray = _cooking.Counter.Trays[index];
            AfterServing(_shift.Serve(tray), tray.Items.Count == 0 ? HowToMake(tray.Dish) : "Not finished yet. " + HowToMake(tray.Dish));
        }

        private void ServeCustomer(int seat)
        {
            if (_tutorial != null)
            {
                ServeInTutorial(seat == 0);
                return;
            }
            var customer = _seats[seat];
            if (_shift != null && _cooking != null && customer != null) AfterServing(_shift.ServeAll(customer, _cooking.Counter.Trays), "Nothing is ready for this customer yet.");
        }

        private void ServeInTutorial(bool rightPlace)
        {
            if (_tutorial == null || !TutorialTap(rightPlace && _tutorial.Serve(), "coins")) return;
            _seats[0] = null;
            _kitchen.Celebrate(0, _tutorial.Shift.EarnedCoins);
        }

        private void AfterServing(ServeResult result, string notFinished)
        {
            if (result.Success)
            {
                var seat = Array.IndexOf(_seats, result.Customer);
                if (result.Customer!.IsServed) _seats[seat] = null;
                _kitchen.Celebrate(seat, result.CoinsEarned);
                _sounds.Play("coins");
                return;
            }
            Complain(result.Error switch
            {
                ServeError.NotFinished => notFinished,
                ServeError.NobodyWants => "Nobody is waiting for this. It stays here until someone orders it.",
                ServeError.CustomerGone => "Too late, they left.",
                ServeError.AlreadyServed => "Already served.",
                ServeError.ShiftOver => "Time's up!",
                _ => result.Error.ToString(),
            });
        }

        private static string HowToMake(Recipe dish) => dish.Id switch
        {
            "burger" => "A burger needs a patty and a bun.",
            "hotdog" => "A hot dog needs a sausage and a roll.",
            "cola" => "Tap the cola machine to pour one.",
            "smoothie" => "Tap the fruit to blend a smoothie.",
            "onionrings" => "Fry an onion to fill this plate.",
            "taco" => "A taco needs chicken and a shell.",
            "pizza" => "Tap the pizza box to bake one.",
            _ => "Fry a potato to fill this plate.",
        };

        // Without ADS_AND_SHOP (D-015) these two are null, and the buttons for diamonds, elite upgrades and ads are not shown.
#if ADS_AND_SHOP
        private Action? OnDiamonds => OpenDiamondShop;
        private Action? OnBonus => GetBonus;

        private void OpenDiamondShop()
        {
            _sounds.Play("tap");
            if (_store.CanSave) _purchases.Connect();
            _diamondShop.SetVisible(true);
            ShowWallet();
        }

        private void CloseDiamondShop()
        {
            _sounds.Play("tap");
            _diamondShop.SetVisible(false);
        }

        private void ShowWallet()
        {
            if (_phase == Phase.Shop) _shopScreen.Show(_progress);
            if (_diamondShop.Visible) _diamondShop.Show(_progress, _purchases);
        }

        /// <summary>Returns true once the purchase is paid out and safely on the device.</summary>
        private bool DeliverPurchase(string productId, string transactionId)
        {
            var outcome = _progress.Deliver(productId, transactionId);
            if (outcome == DeliveryOutcome.UnknownProduct) return false;
            // Saved twice, so that the backup copy has the paid diamonds too.
            if (!Save() || !Save()) return false;
            if (outcome == DeliveryOutcome.Delivered)
            {
                _sounds.Play("buy");
                Flash("Thank you! Your diamonds were added.", 4);
            }
            ShowWallet();
            return true;
        }

        private void GetBonus() => WatchAd(() =>
        {
            var added = _progress.ClaimBonus();
            _results.ShowBonusAdded(added);
            return "+" + added + " coins!";
        });

        private void GetFreeDiamonds()
        {
            if (_progress.DiamondsNeeded == 0) Complain("You have enough diamonds for every elite upgrade.");
            else if (_progress.FreeDiamondsAvailable) WatchAd(() => "+" + _progress.ClaimFreeDiamonds() + " diamonds!");
            else Complain("You already had these. They come back after your next shift.");
        }

        private void BuyDiamonds(DiamondPack pack)
        {
            if (_progress.DiamondsNeeded == 0) Complain("You have enough diamonds for every elite upgrade.");
            else _purchases.Buy(pack);
        }

        /// <param name="reward">Pays out the reward and says what it was.</param>
        private void WatchAd(Func<string> reward)
        {
            if (_ads.Busy) return;
            _sounds.Play("tap");
            if (!_ads.Agreed)
            {
                AskAboutAds(() => WatchAd(reward));
                return;
            }
            _ask.Wait("One moment", "Your ad is loading...");
            _ads.Show(outcome =>
            {
                _ask.Hide();
                switch (outcome)
                {
                    case AdOutcome.Earned:
                        var added = reward();
                        Save();
                        ShowWallet();
                        _sounds.Play("coins");
                        Flash(added, 3);
                        break;
                    case AdOutcome.ClosedEarly: Flash("The ad was closed early, so there is no reward. You can try again.", 5); break;
                    default: Flash("No ad is available right now. Please try again later.", 5); break;
                }
            });
        }

        private void AskAboutAds() => AskAboutAds(_ads.ShowPrivacyOptions);

        private void AskAboutAds(Action whenAgreed) => _ask.Ask("Ads for rewards",
            "Ads only play when you ask for one. They come from Google AdMob, which uses data from this device, such as its advertising ID, to choose and count ads.\nYou can change this in the diamond shop. The whole game works without ads.",
            "Allow ads", () =>
            {
                _ads.SetAgreed(true);
                whenAgreed();
            },
            "No ads", () =>
            {
                _sounds.Play("tap");
                _ads.SetAgreed(false);
            });
#else
        private Action? OnDiamonds => null;
        private Action? OnBonus => null;
#endif

        private void Buy(string upgradeId)
        {
            var result = _progress.BuyUpgrade(upgradeId);
            _sounds.Play(result.Success ? "buy" : "wrong");
            Flash(result.Error switch
            {
                PurchaseError.None => "Upgraded!",
                PurchaseError.Locked => "Cook more: this opens at chef level " + _progress.UnlockLevelOf(upgradeId) + ".",
                PurchaseError.InsufficientCoins => "Not enough coins yet. Open the kitchen to earn more.",
                PurchaseError.InsufficientDiamonds => "Not enough diamonds yet. Tap + to get some.",
                _ => "You already have this.",
            });
            _shopScreen.Show(_progress);
            _menu.Show(_progress);
            if (result.Success) Save();
        }

        private void ShowMachines()
        {
            _sounds.Play("tap");
            _shopScreen.ToggleMachines();
        }

        private void ShowElite()
        {
            _sounds.Play("tap");
            _shopScreen.ToggleElite();
        }

        private void OpenMenu()
        {
            _sounds.Play("tap");
            _menu.Show(_progress);
            _menu.SetVisible(true);
            PlaceMessages(MenuTitleY);
        }

        private void CloseMenu()
        {
            _sounds.Play("tap");
            _menu.SetVisible(false);
            PlaceMessages(MessageY);
        }

        private void ToggleDish(string dishId)
        {
            switch (_progress.ToggleDish(dishId))
            {
                case MenuOutcome.Changed:
                    _sounds.Play("place");
                    Save();
                    break;
                case MenuOutcome.MenuFull: Complain("Your menu is full (" + KitchenRules.MenuSize + " dishes). Take one off first."); break;
                case MenuOutcome.LastDish: Complain("Your restaurant has to sell something."); break;
                default: Complain("Cook more to reach the chef level for this dish."); break;
            }
            _menu.Show(_progress);
        }

        private void PlaceMessages(float y) => ((RectTransform)_messageRoot.transform).anchoredPosition = new Vector2(0, y);

        private void Complain(string text)
        {
            _sounds.Play("wrong");
            Flash(text);
        }

        private void Flash(string text, float seconds = 2.5f)
        {
            _message.text = text;
            _messageTimer = seconds;
        }
    }
}
