#nullable enable
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>
    /// A practice round: one customer, one burger, one action at a time. It uses the real rules, but time only
    /// passes for food that is still cooking, so nothing burns and nobody leaves while the player reads.
    /// Every action returns false, and changes nothing, unless it is the one being asked for.
    /// </summary>
    public sealed class Tutorial
    {
        public Tutorial()
        {
            Level = LevelRules.CreateLevel(1);
            Stations = LevelRules.CreateStations(cookSpeedMultiplier: 1);
            Customer = Level.AddCustomer(new Customer("tutorial", LevelRules.Menu.Where(r => r.Id == "burger"), patienceSeconds: 25));
        }

        public TutorialStep Step { get; private set; } = TutorialStep.CookPatty;
        public Level Level { get; }
        public CookingStation[] Stations { get; }
        public Customer Customer { get; }
        public ServingCounter Counter { get; } = LevelRules.CreateCounter();

        public void Tick(double deltaSeconds)
        {
            TimeMath.ValidateDelta(deltaSeconds, nameof(deltaSeconds));
            var grill = Stations[0];
            if (Step != TutorialStep.WaitUntilReady) return;
            // Small steps, so that one very long frame cannot carry the patty from raw straight to burnt.
            const double step = 0.5;
            while (deltaSeconds > 0 && grill.State == StationState.Cooking)
            {
                grill.Tick(deltaSeconds < step ? deltaSeconds : step);
                deltaSeconds -= step;
            }
            if (grill.State == StationState.Ready) Step = TutorialStep.TakePatty;
        }

        public bool TapPantry(string item)
        {
            if (Step == TutorialStep.CookPatty && item == "patty" && Stations[0].Start(item).Success)
            {
                Step = TutorialStep.WaitUntilReady;
                return true;
            }
            if (Step == TutorialStep.AddBun && item == "bun")
            {
                Counter.Place(item);
                Step = TutorialStep.Serve;
                return true;
            }
            return false;
        }

        public bool TapStation(int index)
        {
            if (Step != TutorialStep.TakePatty || index != 0) return false;
            var result = Stations[0].Collect();
            if (!result.Success || result.Item is null) return false;
            Counter.Place(result.Item);
            Step = TutorialStep.AddBun;
            return true;
        }

        public bool Serve()
        {
            if (Step != TutorialStep.Serve || !Level.ServeAll(Customer, Counter.Trays).Success) return false;
            Step = TutorialStep.Finished;
            return true;
        }
    }
}
