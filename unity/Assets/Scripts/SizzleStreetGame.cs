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

        private enum Phase { Shop, Playing, Results }

        private readonly Customer?[] _seats = new Customer?[SeatCount];
        private readonly int[] _looks = new int[SeatCount];
        private readonly Plate _plate = new Plate();

        private Phase _phase = Phase.Shop;
        private Level? _level;
        private CookingStation[] _stations = Array.Empty<CookingStation>();
        private int _customerCount;
        private float _messageTimer;

        private SaveStore _store = null!;
        private PlayerProgress _progress = null!;
        private CustomerArrivals _arrivals = null!;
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
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Application.targetFrameRate = 60;
            _store = new SaveStore(Application.persistentDataPath);
            var loaded = _store.Load();
            _progress = loaded.Progress;
            BuildScreens();
            GoTo(Phase.Shop);
            TellAboutLoading(loaded.Outcome);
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

        private void Save()
        {
            if (!_store.Save(_progress)) Flash("Your progress could not be saved.", 4);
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
            _shopScreen = new ShopScreen(ui, safe, Buy, StartLevel);
            _kitchen = new KitchenScreen(ui, safe, LevelRules.Menu, Serve, TapStation, TapPantry, _plate.Clear);
            _results = new ResultsScreen(ui, safe, () => GoTo(Phase.Shop));

            var message = ui.Picture(safe, "panel_dark", 0, -300, 1000, 92);
            _messageRoot = message.gameObject;
            _message = ui.Label(message.transform, "", 0, 0, 920, 70, 42, new Color(1f, 0.95f, 0.82f));
            _messageRoot.SetActive(false);
        }

        private void GoTo(Phase phase)
        {
            _phase = phase;
            _shopScreen.SetVisible(phase == Phase.Shop);
            _kitchen.SetVisible(phase == Phase.Playing);
            _results.SetVisible(phase == Phase.Results);
            _awning.SetActive(phase == Phase.Playing);
            _messageTimer = 0;
            if (phase == Phase.Shop) _shopScreen.Show(_progress.Shop, _progress.Wallet, _progress.LevelNumber);
            if (phase == Phase.Results && _level != null) _results.Show(_level);
        }

        private void Update()
        {
            _messageTimer -= Time.deltaTime;
            _messageRoot.SetActive(_messageTimer > 0);
            if (_phase != Phase.Playing || _level == null) return;

            var dt = Time.deltaTime;
            _level.Tick(dt);
            foreach (var station in _stations) station.Tick(dt);

            for (var i = 0; i < _seats.Length; i++)
            {
                if (_seats[i]?.HasLeft != true) continue;
                _seats[i] = null;
                Flash("A customer got tired of waiting and left. Combo lost!");
            }

            var seat = Array.IndexOf(_seats, null);
            var customer = _arrivals.Tick(dt, hasFreeSeat: seat >= 0);
            if (customer != null)
            {
                _looks[seat] = _customerCount++;
                _seats[seat] = _level.AddCustomer(customer);
            }

            _kitchen.Show(_level, _progress.LevelNumber, _seats, _looks, _stations, _plate, dt);

            if (_level.Status == LevelStatus.InProgress) return;
            _progress.FinishLevel(_level);
            GoTo(Phase.Results);
            Save();
        }

        private void StartLevel()
        {
            _level = LevelRules.CreateLevel(_progress.LevelNumber);
            _stations = LevelRules.CreateStations(_progress.Shop.CookSpeedMultiplier);
            _arrivals = new CustomerArrivals(LevelRules.Menu, Environment.TickCount, _progress.Shop.PatienceMultiplier);
            Array.Clear(_seats, 0, _seats.Length);
            _plate.Clear();
            GoTo(Phase.Playing);
            Flash("Customers are coming!");
        }

        private void TapPantry(string item)
        {
            switch (item)
            {
                case "bun": _plate.Add(item); break;
                case "fries": PutOnStation(item, "The fryer is busy.", 2); break;
                default: PutOnStation(item, "Both grills are busy.", 0, 1); break;
            }
        }

        private void PutOnStation(string item, string busyMessage, params int[] stationIndexes)
        {
            foreach (var index in stationIndexes)
                if (_stations[index].Start(item).Success) return;
            Flash(busyMessage);
        }

        private void TapStation(int index)
        {
            var station = _stations[index];
            var result = station.Collect();
            if (result.Success && result.Item != null)
            {
                _plate.Add(result.Item);
                return;
            }
            switch (result.Error)
            {
                case StationError.Burnt:
                    station.Discard();
                    Flash("Burnt! Thrown in the bin.");
                    break;
                case StationError.StillCooking: Flash("Still cooking..."); break;
                default: Flash("Empty. Tap a crate below to cook something."); break;
            }
        }

        private void Serve(int seat)
        {
            var customer = _seats[seat];
            if (_level == null || customer == null) return;
            var result = _level.Serve(customer, _plate);
            if (result.Success)
            {
                _seats[seat] = null;
                _kitchen.Celebrate(seat, result.CoinsEarned);
                return;
            }
            Flash(result.Error switch
            {
                ServeError.WrongDish => "Wrong dish! Combo lost. Fix the plate or clear it.",
                ServeError.CustomerGone => "Too late, they left.",
                ServeError.AlreadyServed => "Already served.",
                ServeError.LevelOver => "Time's up!",
                _ => result.Error.ToString(),
            });
        }

        private void Buy(string upgradeId)
        {
            var result = _progress.Shop.Purchase(upgradeId, _progress.Wallet);
            Flash(result.Success ? "Upgraded!" : result.Error == PurchaseError.InsufficientCoins ? "Not enough coins yet. Play a level to earn more." : "Already at the top level.");
            _shopScreen.Show(_progress.Shop, _progress.Wallet, _progress.LevelNumber);
            if (result.Success) Save();
        }

        private void Flash(string text, float seconds = 2.5f)
        {
            _message.text = text;
            _messageTimer = seconds;
        }
    }
}
