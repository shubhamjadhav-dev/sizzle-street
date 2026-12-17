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
            var menu = KitchenRules.Dishes.Where(d => d.UnlockLevel == 1).ToList();
            Kitchen = new Kitchen(menu, UpgradeShop.CreateDefault());
            Customer = Shift.AddCustomer(new Customer("tutorial", menu.Where(r => r.Id == "burger"), patienceSeconds: 25));
        }

        public TutorialStep Step { get; private set; } = TutorialStep.CookPatty;
        public Shift Shift { get; } = new Shift();
        public Kitchen Kitchen { get; }
        public Customer Customer { get; }

        public void Tick(double deltaSeconds)
        {
            TimeMath.ValidateDelta(deltaSeconds, nameof(deltaSeconds));
            var grill = Kitchen.Stations[0];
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
            if (Step == TutorialStep.CookPatty && item == "patty" && Kitchen.Take(item).Success)
            {
                Step = TutorialStep.WaitUntilReady;
                return true;
            }
            if (Step == TutorialStep.AddBun && item == "bun")
            {
                Kitchen.Take(item);
                Step = TutorialStep.Serve;
                return true;
            }
            return false;
        }

        public bool TapStation(int index)
        {
            if (Step != TutorialStep.TakePatty || index != 0) return false;
            if (!Kitchen.Collect(0).Success) return false;
            Step = TutorialStep.AddBun;
            return true;
        }

        public bool Serve()
        {
            if (Step != TutorialStep.Serve || !Shift.ServeAll(Customer, Kitchen.Counter.Trays).Success) return false;
            Step = TutorialStep.Finished;
            return true;
        }
    }
}
