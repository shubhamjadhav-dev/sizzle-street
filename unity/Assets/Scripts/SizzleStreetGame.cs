#nullable enable
using System;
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

        private enum Phase { Shop, Tutorial, Playing, Results }

        private readonly Customer?[] _seats = new Customer?[SeatCount];
        private readonly int[] _looks = new int[SeatCount];
        private ServingCounter _counter = LevelRules.CreateCounter();

        private Phase _phase = Phase.Shop;
        private Level? _level;
        private CookingStation[] _stations = Array.Empty<CookingStation>();
        private int _customerCount;
        private float _messageTimer;
        private Tutorial? _tutorial;
        private bool _playAfterTutorial;
        private float _tipsTimer;

        private SaveStore _store = null!;
        private PlayerProgress _progress = null!;
        private CustomerArrivals _arrivals = null!;
        private Sounds _sounds = null!;
#if ADS_AND_SHOP
        private Ads _ads = null!;
        private Purchases _purchases = null!;
        private CoinShopScreen _coinShop = null!;
        private AskPanel _ask = null!;
#endif
        private TutorialView _tutorialView = null!;
        private ShopScreen _shopScreen = null!;
        private KitchenScreen _kitchen = null!;
        private ResultsScreen _results = null!;
        private GameObject _awning = null!;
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
            TellAboutLoading(loaded.Outcome);
#if ADS_AND_SHOP
            _ads = new Ads();
            _purchases = new Purchases(DeliverPurchase, text => Flash(text, 5), ShowCoins);
            // If nothing can be saved (the save is from a newer version), nothing may be sold either.
            if (_store.CanSave) _purchases.Connect();
#endif
        }

        private void TellAboutLoading(LoadOutcome outcome)
        {
            switch (outcome)
            {
                case LoadOutcome.RestoredFromBackup: Flash("Your last save was damaged, so we used the one before it.", 6); break;
                case LoadOutcome.StartedOver: Flash("Sorry, your save was damaged and could not be opened. Starting from level 1.", 8); break;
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

            var awning = ui.Picture(transform, "awning", 0, -75, 0, 150);
            awning.preserveAspect = false;
            awning.type = Image.Type.Tiled;
            awning.rectTransform.anchorMin = new Vector2(0, 1);
            awning.rectTransform.anchorMax = new Vector2(1, 1);
            _awning = awning.gameObject;

            var safe = ui.Fill(transform, "SafeArea");
            safe.gameObject.AddComponent<SafeArea>();
            _shopScreen = new ShopScreen(ui, safe, Buy, Play, () => StartTutorial(thenPlay: false), ToggleSound, ToggleMusic, OnCoins);
            _shopScreen.ShowSound(_sounds.SoundOn, _sounds.MusicOn);
            _kitchen = new KitchenScreen(ui, safe, _counter.Trays, ServeCustomer, TapStation, TapPantry, TapTray);
            _tutorialView = new TutorialView(ui, safe, _kitchen, EndTutorial, EndTutorial);
            _results = new ResultsScreen(ui, safe, Continue, OnDouble);
#if ADS_AND_SHOP
            _coinShop = new CoinShopScreen(ui, safe, GetFreeCoins, pack => _purchases.Buy(pack), AskAboutAds, CloseCoinShop);
            _ask = new AskPanel(ui, safe);
#endif

            var message = ui.Picture(safe, "panel_dark", 0, -300, 1000, 92);
            _messageRoot = message.gameObject;
            _message = ui.Label(message.transform, "", 0, 0, 920, 70, 42, new Color(1f, 0.95f, 0.82f));
            _messageRoot.SetActive(false);
        }

        private void GoTo(Phase phase)
        {
            _phase = phase;
            _shopScreen.SetVisible(phase == Phase.Shop);
            var inKitchen = phase == Phase.Playing || phase == Phase.Tutorial;
            _kitchen.SetVisible(inKitchen);
            _tutorialView.SetVisible(phase == Phase.Tutorial);
            _results.SetVisible(phase == Phase.Results);
            _awning.SetActive(inKitchen);
            if (!inKitchen) _sounds.StopCooking();
            _messageTimer = 0;
            // In the kitchen, messages sit between the customers and the food so they cover neither.
            ((RectTransform)_messageRoot.transform).anchoredPosition = new Vector2(0, inKitchen ? 6 : -300);
            if (phase == Phase.Shop) _shopScreen.Show(_progress.Shop, _progress.Wallet, _progress.LevelNumber);
            if (phase == Phase.Results && _level != null) _results.Show(_level, OnDouble == null ? 0 : _progress.DoubleReward);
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
            if (_phase != Phase.Playing || _level == null) return;

            _level.Tick(dt);
            foreach (var station in _stations) station.Tick(dt);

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
                _seats[seat] = _level.AddCustomer(customer);
                _sounds.Play("arrive");
            }

            _kitchen.Show(_level, _progress.LevelNumber, _seats, _looks, _stations, _counter, dt);
            _sounds.Cooking(_stations, dt);
            _sounds.Countdown(_level.TimeRemaining);

            if (_level.Status == LevelStatus.InProgress) return;
            _progress.FinishLevel(_level);
            GoTo(Phase.Results);
            _sounds.Play(_level.Status == LevelStatus.Won ? "win" : "lose");
            Save();
        }

        private void Play()
        {
            _sounds.Play("tap");
            if (_progress.TutorialSeen) StartLevel();
            else StartTutorial(thenPlay: true);
        }

        private void Continue()
        {
            _sounds.Play("tap");
            GoTo(Phase.Shop);
        }

        private void StartTutorial(bool thenPlay)
        {
            if (!thenPlay) _sounds.Play("tap");
            _tutorial = new Tutorial();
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
            _kitchen.Show(_tutorial.Level, 0, _seats, _looks, _tutorial.Stations, _tutorial.Counter, dt);
            _tutorialView.Show(_tutorial.Step, dt);
            _sounds.Cooking(_tutorial.Stations, dt);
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
            if (_playAfterTutorial) StartLevel();
            else GoTo(Phase.Shop);
            if (firstTime) Save();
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

        private void StartLevel()
        {
            _level = LevelRules.CreateLevel(_progress.LevelNumber);
            _stations = LevelRules.CreateStations(_progress.Shop.CookSpeedMultiplier);
            _arrivals = new CustomerArrivals(LevelRules.Menu, Environment.TickCount, _progress.Shop.PatienceMultiplier, LevelRules.MaxDishes(_progress.LevelNumber));
            Array.Clear(_seats, 0, _seats.Length);
            _counter = LevelRules.CreateCounter();
            GoTo(Phase.Playing);
#if ADS_AND_SHOP
            _ads.Prepare();
#endif
            Flash("Customers are coming!");
        }

        private void TapPantry(string item)
        {
            if (_tutorial != null)
            {
                TutorialTap(_tutorial.TapPantry(item), "place");
                return;
            }
            switch (item)
            {
                case "bun":
                case "roll":
                    if (_counter.Place(item)) _sounds.Play("place");
                    else Complain(NoRoomFor(item));
                    break;
                case "fries": PutOnStation(item, "The fryer is busy.", 2); break;
                default: PutOnStation(item, "Both grills are busy.", 0, 1); break;
            }
        }

        private void PutOnStation(string item, string busyMessage, params int[] stationIndexes)
        {
            foreach (var index in stationIndexes)
            {
                if (!_stations[index].Start(item).Success) continue;
                _sounds.Play("place");
                return;
            }
            Complain(busyMessage);
        }

        private static string NoRoomFor(string item) => item switch
        {
            "fries" => "Both fries stands are full. Serve one first.",
            "bun" => "Both burger trays already have a bun.",
            "patty" => "Both burger trays already have a patty.",
            "roll" => "Both hot dog trays already have a roll.",
            _ => "Both hot dog trays already have a sausage.",
        };

        private void TapStation(int index)
        {
            if (_tutorial != null)
            {
                TutorialTap(_tutorial.TapStation(index), "take");
                return;
            }
            var station = _stations[index];
            if (station.State == StationState.Ready && !_counter.HasRoomFor(station.Item!))
            {
                Complain(NoRoomFor(station.Item!) + " It can still burn!");
                return;
            }
            var result = station.Collect();
            if (result.Success && result.Item != null)
            {
                _counter.Place(result.Item);
                _sounds.Play("take");
                return;
            }
            switch (result.Error)
            {
                case StationError.Burnt:
                    station.Discard();
                    _sounds.Play("tap");
                    Flash("Burnt! Thrown in the bin.");
                    break;
                case StationError.StillCooking: Complain("Still cooking..."); break;
                default: Complain("Empty. Tap a crate below to cook something."); break;
            }
        }

        private void TapTray(int index)
        {
            if (_tutorial != null)
            {
                ServeInTutorial(_tutorial.Counter.Trays[index].IsFinished);
                return;
            }
            if (_level == null) return;
            var tray = _counter.Trays[index];
            AfterServing(_level.Serve(tray), tray.Items.Count == 0 ? HowToMake(tray.Dish) : "Not finished yet. " + HowToMake(tray.Dish));
        }

        private void ServeCustomer(int seat)
        {
            if (_tutorial != null)
            {
                ServeInTutorial(seat == 0);
                return;
            }
            var customer = _seats[seat];
            if (_level != null && customer != null) AfterServing(_level.ServeAll(customer, _counter.Trays), "Nothing is ready for this customer yet.");
        }

        private void ServeInTutorial(bool rightPlace)
        {
            if (_tutorial == null || !TutorialTap(rightPlace && _tutorial.Serve(), "coins")) return;
            _seats[0] = null;
            _kitchen.Celebrate(0, _tutorial.Level.EarnedCoins);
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
                ServeError.LevelOver => "Time's up!",
                _ => result.Error.ToString(),
            });
        }

        private static string HowToMake(Recipe dish) => dish.Id switch
        {
            "burger" => "A burger needs a patty and a bun.",
            "hotdog" => "A hot dog needs a sausage and a roll.",
            _ => "Fry a potato to fill this stand.",
        };

        // Ads and the coin shop are switched off for now (D-015). Without these two, their buttons are not shown.
#if ADS_AND_SHOP
        private Action? OnCoins => OpenCoinShop;
        private Action? OnDouble => DoubleCoins;

        private void OpenCoinShop()
        {
            _sounds.Play("tap");
            if (_store.CanSave) _purchases.Connect();
            _coinShop.SetVisible(true);
            ShowCoins();
        }

        private void CloseCoinShop()
        {
            _sounds.Play("tap");
            _coinShop.SetVisible(false);
        }

        private void ShowCoins()
        {
            if (_phase == Phase.Shop) _shopScreen.Show(_progress.Shop, _progress.Wallet, _progress.LevelNumber);
            if (_coinShop.Visible) _coinShop.Show(_progress.Wallet, _purchases);
        }

        /// <summary>Returns true once the purchase is paid out and safely on the device.</summary>
        private bool DeliverPurchase(string productId, string transactionId)
        {
            var outcome = _progress.Deliver(productId, transactionId);
            if (outcome == DeliveryOutcome.UnknownProduct) return false;
            // Saved twice, so that the backup copy has the paid coins too.
            if (!Save() || !Save()) return false;
            if (outcome == DeliveryOutcome.Delivered)
            {
                _sounds.Play("buy");
                Flash("Thank you! Your coins were added.", 4);
            }
            ShowCoins();
            return true;
        }

        private void DoubleCoins() => WatchAd(() =>
        {
            var added = _progress.ClaimDouble();
            _results.ShowDoubled(added);
            return added;
        });

        private void GetFreeCoins() => WatchAd(_progress.ClaimFreeCoins);

        private void WatchAd(Func<int> reward)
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
                        ShowCoins();
                        _sounds.Play("coins");
                        Flash("+" + added + " coins!", 3);
                        break;
                    case AdOutcome.ClosedEarly: Flash("The ad was closed early, so there is no reward. You can try again.", 5); break;
                    default: Flash("No ad is available right now. Please try again later.", 5); break;
                }
            });
        }

        private void AskAboutAds() => AskAboutAds(_ads.ShowPrivacyOptions);

        private void AskAboutAds(Action whenAgreed) => _ask.Ask("Ads for rewards",
            "Ads only play when you ask for one. They come from Google AdMob, which uses data from this device, such as its advertising ID, to choose and count ads.\nYou can change this in the coin shop. The whole game works without ads.",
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
        private Action? OnCoins => null;
        private Action? OnDouble => null;
#endif

        private void Buy(string upgradeId)
        {
            var result = _progress.Shop.Purchase(upgradeId, _progress.Wallet);
            _sounds.Play(result.Success ? "buy" : "wrong");
            Flash(result.Success ? "Upgraded!" : result.Error == PurchaseError.InsufficientCoins ? "Not enough coins yet. Play a level to earn more." : "Already at the top level.");
            _shopScreen.Show(_progress.Shop, _progress.Wallet, _progress.LevelNumber);
            if (result.Success) Save();
        }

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
