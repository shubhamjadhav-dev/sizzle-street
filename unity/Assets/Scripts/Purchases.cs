#if ADS_AND_SHOP // see D-015 in DECISIONS.md
#nullable enable
using System;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.Purchasing;

namespace SizzleStreet.Game
{
    /// <summary>
    /// Diamond packs from the phone's app store (UC-9). The store is told "delivered" only after the diamonds are saved;
    /// until then it reports the purchase again at every start, so a paid purchase cannot get lost.
    /// </summary>
    internal sealed class Purchases
    {
        private readonly Func<string, string, bool> _deliver;
        private readonly Action<string> _tell;
        private readonly Action _changed;
        private StoreController? _store;
        private bool _connecting;

        /// <param name="deliver">Gets product id and transaction id; returns true once the diamonds are safely saved.</param>
        /// <param name="tell">Shows a message to the player.</param>
        /// <param name="changed">Prices arrived, or a purchase started or ended.</param>
        public Purchases(Func<string, string, bool> deliver, Action<string> tell, Action changed)
        {
            _deliver = deliver;
            _tell = tell;
            _changed = changed;
        }

        /// <summary>True while the store's own window is open.</summary>
        public bool Busy { get; private set; }

        /// <summary>The price in the player's currency, or null if the store does not offer this pack now.</summary>
        public string? PriceOf(DiamondPack pack)
        {
            var product = _store?.GetProductById(pack.Id);
            return product != null && product.availableToPurchase ? product.metadata.localizedPriceString : null;
        }

        /// <summary>Safe to call again: it only tries if the store was not reachable before.</summary>
        public async void Connect()
        {
            if (_connecting || DiamondPack.All.Any(p => PriceOf(p) != null)) return;
            _connecting = true;
            try
            {
                if (_store == null) Listen();
                await _store!.Connect();
                _store.FetchProducts(DiamondPack.All.Select(p => new ProductDefinition(p.Id, ProductType.Consumable)).ToList());
            }
            catch (Exception e) // the store library has no common error type, and a missing store must never stop the game
            {
                Debug.LogWarning("App store not available: " + e.Message);
            }
            finally
            {
                _connecting = false;
            }
        }

        public void Buy(DiamondPack pack)
        {
            if (Busy) return;
            if (PriceOf(pack) == null)
            {
                _tell("The app store is not available right now. Nothing was charged.");
                return;
            }
            Busy = true;
            _changed();
            _store!.PurchaseProduct(pack.Id);
        }

        private void Listen()
        {
            _store = UnityIAPServices.StoreController();
            _store.OnStoreDisconnected += problem => Debug.LogWarning("App store disconnected: " + problem.Message);
            _store.OnProductsFetchFailed += problem => Debug.LogWarning("App store has no prices: " + problem.FailureReason);
            _store.OnProductsFetched += _ =>
            {
                _changed();
                _store.FetchPurchases(); // brings back anything paid but not delivered yet
            };
            _store.OnPurchasesFetchFailed += problem => Debug.LogWarning("Could not check earlier purchases: " + problem.Message);
            _store.OnPurchasePending += Deliver;
            _store.OnPurchaseConfirmed += order =>
            {
                if (order is FailedOrder failed) Debug.LogWarning("The store will report this purchase again: " + failed.FailureReason);
            };
            _store.OnPurchaseDeferred += _ => End("Your payment is waiting for approval. The diamonds arrive as soon as it is approved.");
            _store.OnPurchaseFailed += order =>
                End(order.FailureReason == PurchaseFailureReason.UserCancelled ? null : "The purchase did not go through. No diamonds were added.");
        }

        private void Deliver(PendingOrder order)
        {
            var delivered = true;
            foreach (var item in order.CartOrdered.Items())
                delivered &= _deliver(item.Product.definition.id, order.Info.TransactionID);
            if (delivered) _store!.ConfirmPurchase(order);
            End(null);
        }

        private void End(string? message)
        {
            Busy = false;
            _changed();
            if (message != null) _tell(message);
        }
    }
}
#endif
