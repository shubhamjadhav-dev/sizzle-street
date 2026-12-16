#nullable enable
using System;
using SizzleStreet.Core;
using UnityEngine;

namespace SizzleStreet.Prototype
{
    /// <summary>
    /// Grey-box playable prototype. Draws the whole game with Unity's built-in immediate-mode GUI (OnGUI),
    /// so it needs no art, prefabs or scene setup: it creates itself when you press Play.
    /// All rules come from SizzleStreet.Core; this class only reads taps and draws state.
    /// To stop it auto-starting (e.g. once the real UI exists), set AutoStart to false.
    /// </summary>
    public sealed class PrototypeGame : MonoBehaviour
    {
        public static bool AutoStart = true;

        private const float ReferenceHeight = 720f;
        private const int SeatCount = 3;
        private const int GrillA = 0, GrillB = 1, Fryer = 2;

        private static readonly Recipe[] Menu =
        {
            new Recipe("burger", "Burger", new[] { "bun", "patty" }, price: 10),
            new Recipe("hotdog", "Hot Dog", new[] { "bun", "sausage" }, price: 8),
            new Recipe("fries", "Fries", new[] { "fries" }, price: 5),
            new Recipe("burger-meal", "Burger Meal", new[] { "bun", "patty", "fries" }, price: 16),
        };

        private enum Phase { Shop, Playing, Results }

        private static PrototypeGame? _instance;

        private readonly Wallet _wallet = new Wallet();
        private readonly UpgradeShop _shop = UpgradeShop.CreateDefault();
        private readonly System.Random _random = new System.Random();
        private readonly Customer?[] _seats = new Customer?[SeatCount];
        private readonly Plate _plate = new Plate();

        private Phase _phase = Phase.Shop;
        private Level? _level;
        private CookingStation[] _stations = Array.Empty<CookingStation>();
        private int _levelNumber = 1;
        private int _customerCount;
        private double _nextCustomerIn;
        private string _message = "";
        private float _messageTimer;

        private GUIStyle? _label, _button, _title;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateOnPlay()
        {
            if (!AutoStart || _instance != null) return;
            new GameObject("Sizzle Street Prototype").AddComponent<PrototypeGame>();
        }

        private void Awake()
        {
            _instance = this;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Application.targetFrameRate = 60;
        }

        // ---------- game flow ----------

        private void StartLevel()
        {
            var goal = 40 + 15 * (_levelNumber - 1);
            _level = new Level(new LevelConfig(timeLimitSeconds: 90, goalCoins: goal));
            var speed = _shop.CookSpeedMultiplier;
            _stations = new[]
            {
                new CookingStation("grill-1", cookSeconds: 3, burnAfterSeconds: 4) { SpeedMultiplier = speed },
                new CookingStation("grill-2", cookSeconds: 3, burnAfterSeconds: 4) { SpeedMultiplier = speed },
                new CookingStation("fryer", cookSeconds: 4, burnAfterSeconds: 5) { SpeedMultiplier = speed },
            };
            Array.Clear(_seats, 0, _seats.Length);
            _plate.Clear();
            _nextCustomerIn = 1;
            _phase = Phase.Playing;
            Flash("Customers are coming!");
        }

        private void Update()
        {
            if (_messageTimer > 0) _messageTimer -= Time.deltaTime;
            if (_phase != Phase.Playing || _level == null) return;

            var dt = Time.deltaTime;
            _level.Tick(dt);
            foreach (var station in _stations) station.Tick(dt);

            for (var i = 0; i < _seats.Length; i++)
            {
                var customer = _seats[i];
                if (customer != null && customer.HasLeft)
                {
                    _seats[i] = null;
                    Flash("A customer got tired of waiting and left. Combo lost!");
                }
            }

            _nextCustomerIn -= dt;
            if (_nextCustomerIn <= 0)
            {
                SpawnCustomer();
                _nextCustomerIn = 5 + _random.NextDouble() * 4;
            }

            if (_level.Status != LevelStatus.InProgress)
            {
                _wallet.Add(_level.EarnedCoins);
                if (_level.Status == LevelStatus.Won) _levelNumber++;
                _phase = Phase.Results;
            }
        }

        private void SpawnCustomer()
        {
            if (_level == null) return;
            var seat = Array.IndexOf(_seats, null);
            if (seat < 0) return;
            var recipe = Menu[_random.Next(Menu.Length)];
            _customerCount++;
            _seats[seat] = _level.AddCustomer(new Customer("c" + _customerCount, recipe, 25 * _shop.PatienceMultiplier));
        }

        private void PutOnStation(string item, params int[] stationIndexes)
        {
            foreach (var index in stationIndexes)
            {
                if (_stations[index].State != StationState.Empty) continue;
                _stations[index].Start(item);
                return;
            }
            Flash(stationIndexes.Length > 1 ? "Both grills are busy." : "The fryer is busy.");
        }

        private void TapStation(int index)
        {
            var station = _stations[index];
            switch (station.State)
            {
                case StationState.Ready:
                    var result = station.Collect();
                    if (result.Success && result.Item != null) _plate.Add(result.Item);
                    break;
                case StationState.Burnt:
                    station.Discard();
                    Flash("Burnt! Thrown in the bin.");
                    break;
                case StationState.Cooking:
                    Flash("Still cooking...");
                    break;
                default:
                    Flash("Empty. Use the pantry buttons below.");
                    break;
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
                Flash("+" + result.CoinsEarned + " coins!");
                return;
            }
            Flash(result.Error switch
            {
                ServeError.WrongDish => "Wrong dish! Combo lost. Fix the plate or trash it.",
                ServeError.CustomerGone => "Too late, they left.",
                ServeError.AlreadyServed => "Already served.",
                ServeError.LevelOver => "Time's up!",
                _ => result.Error.ToString(),
            });
        }

        private void Flash(string text)
        {
            _message = text;
            _messageTimer = 2.5f;
        }

        // ---------- drawing ----------

        private void OnGUI()
        {
            EnsureStyles();
            var scale = Screen.height / ReferenceHeight;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
            var width = Screen.width / scale;

            switch (_phase)
            {
                case Phase.Shop: DrawShop(width); break;
                case Phase.Playing: DrawKitchen(width); break;
                case Phase.Results: DrawResults(width); break;
            }

            if (_messageTimer > 0)
                GUI.Label(new Rect(20, ReferenceHeight - 60, width - 40, 50), _message, _label);
        }

        private void DrawShop(float width)
        {
            GUI.Label(new Rect(0, 30, width, 70), "Sizzle Street", _title);
            GUI.Label(new Rect(0, 110, width, 40), "Coins: " + _wallet.Coins + "    Next level: " + _levelNumber, Centered(_label!));

            var x = width / 2 - 300;
            DrawUpgradeButton(new Rect(x, 180, 600, 80), UpgradeIds.FasterStove, "Faster Stove (+25% cook speed)");
            DrawUpgradeButton(new Rect(x, 280, 600, 80), UpgradeIds.ComfyChairs, "Comfy Chairs (+20% patience)");

            if (GUI.Button(new Rect(x, 420, 600, 100), "Start level " + _levelNumber, _button)) StartLevel();
        }

        private void DrawUpgradeButton(Rect rect, string id, string name)
        {
            var cost = _shop.GetNextCost(id);
            var text = name + "   Lv " + _shop.GetLevel(id) + (cost.HasValue ? "   Buy: " + cost.Value + " coins" : "   MAX");
            if (!GUI.Button(rect, text, _button)) return;
            var result = _shop.Purchase(id, _wallet);
            Flash(result.Success ? "Upgraded!" : result.Error == PurchaseError.InsufficientCoins ? "Not enough coins." : "Already at max level.");
        }

        private void DrawKitchen(float width)
        {
            if (_level == null) return;
            GUI.Label(new Rect(20, 10, width - 40, 40),
                "Time " + Mathf.CeilToInt((float)_level.TimeRemaining) + "s     Coins " + _level.EarnedCoins + " / " + _level.Config.GoalCoins +
                "     Combo x" + _level.Combo, _label);

            // Customers
            var seatWidth = (width - 40 - 20 * (SeatCount - 1)) / SeatCount;
            for (var i = 0; i < SeatCount; i++)
            {
                var rect = new Rect(20 + i * (seatWidth + 20), 60, seatWidth, 200);
                GUI.Box(rect, GUIContent.none);
                var customer = _seats[i];
                if (customer == null)
                {
                    GUI.Label(Inset(rect, 10), "(empty seat)", _label);
                    continue;
                }
                GUI.Label(new Rect(rect.x + 10, rect.y + 5, rect.width - 20, 40), customer.Order.Name, _label);
                GUI.Label(new Rect(rect.x + 10, rect.y + 40, rect.width - 20, 40), string.Join(" + ", customer.Order.Ingredients), _label);
                var ratio = (float)customer.PatienceRatio;
                Bar(new Rect(rect.x + 10, rect.y + 90, rect.width - 20, 20), ratio, Color.Lerp(Color.red, Color.green, ratio));
                if (GUI.Button(new Rect(rect.x + 10, rect.y + 125, rect.width - 20, 65), "Serve plate", _button)) Serve(i);
            }

            // Stations
            var stationWidth = (width - 80) / 3;
            string[] names = { "Grill 1", "Grill 2", "Fryer" };
            for (var i = 0; i < _stations.Length; i++)
            {
                var station = _stations[i];
                var rect = new Rect(20 + i * (stationWidth + 20), 280, stationWidth, 140);
                var oldColor = GUI.backgroundColor;
                GUI.backgroundColor = station.State switch
                {
                    StationState.Cooking => new Color(1f, 0.8f, 0.3f),
                    StationState.Ready => Color.green,
                    StationState.Burnt => new Color(0.3f, 0.3f, 0.3f),
                    _ => Color.white,
                };
                var status = station.State switch
                {
                    StationState.Cooking => "Cooking " + station.Item + " " + Mathf.RoundToInt((float)station.Progress * 100) + "%",
                    StationState.Ready => station.Item + " READY - tap to plate",
                    StationState.Burnt => "BURNT - tap to bin",
                    _ => "empty",
                };
                if (GUI.Button(rect, names[i] + "\n" + status, _button)) TapStation(i);
                GUI.backgroundColor = oldColor;
            }

            // Pantry
            var pantryWidth = (width - 100) / 4;
            if (GUI.Button(new Rect(20, 440, pantryWidth, 80), "Patty > Grill", _button)) PutOnStation("patty", GrillA, GrillB);
            if (GUI.Button(new Rect(40 + pantryWidth, 440, pantryWidth, 80), "Sausage > Grill", _button)) PutOnStation("sausage", GrillA, GrillB);
            if (GUI.Button(new Rect(60 + 2 * pantryWidth, 440, pantryWidth, 80), "Potato > Fryer", _button)) PutOnStation("fries", Fryer);
            if (GUI.Button(new Rect(80 + 3 * pantryWidth, 440, pantryWidth, 80), "Add bun to plate", _button)) _plate.Add("bun");

            // Plate
            var plateText = _plate.Items.Count == 0 ? "(empty)" : string.Join(" + ", _plate.Items);
            GUI.Label(new Rect(20, 540, width - 280, 60), "Plate: " + plateText, _label);
            if (GUI.Button(new Rect(width - 240, 535, 220, 70), "Trash plate", _button)) _plate.Clear();
        }

        private void DrawResults(float width)
        {
            if (_level == null) return;
            var won = _level.Status == LevelStatus.Won;
            GUI.Label(new Rect(0, 60, width, 80), won ? "Level complete!" : "Level failed", _title);
            GUI.Label(new Rect(0, 170, width, 160),
                "Earned " + _level.EarnedCoins + " / " + _level.Config.GoalCoins + " coins\n" +
                "Stars: " + _level.Stars + " / 3\n" +
                "Customers lost: " + _level.LostCustomers, Centered(_label!));
            if (GUI.Button(new Rect(width / 2 - 250, 380, 500, 100), "Continue to shop", _button)) _phase = Phase.Shop;
        }

        // ---------- helpers ----------

        private void EnsureStyles()
        {
            if (_label != null) return;
            _label = new GUIStyle(GUI.skin.label) { fontSize = 24, wordWrap = true };
            _button = new GUIStyle(GUI.skin.button) { fontSize = 24, wordWrap = true };
            _title = new GUIStyle(GUI.skin.label) { fontSize = 56, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        }

        private static GUIStyle Centered(GUIStyle style) => new GUIStyle(style) { alignment = TextAnchor.UpperCenter };

        private static Rect Inset(Rect rect, float by) => new Rect(rect.x + by, rect.y + by, rect.width - 2 * by, rect.height - 2 * by);

        private static void Bar(Rect rect, float fill, Color color)
        {
            var old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.4f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = color;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(fill), rect.height), Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
