#if ADS_AND_SHOP // see D-015 in DECISIONS.md
#nullable enable
using System;
using System.Collections.Generic;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>The diamond shop: one rewarded ad and the diamond packs. Opens over the start screen.</summary>
    internal sealed class DiamondShopScreen
    {
        private readonly Ui _ui;
        private readonly GameObject _root;
        private readonly Text _purse, _note, _watch;
        private readonly Image _watchButton;
        private readonly List<(DiamondPack pack, Image button, Text price)> _packs = new List<(DiamondPack, Image, Text)>();

        public DiamondShopScreen(Ui ui, Transform parent, Action onFreeDiamonds, Action<DiamondPack> onBuy, Action onAdPrivacy, Action onClose)
        {
            _ui = ui;
            var shade = ui.Block(parent, "DiamondShop", 0, 0, 4000, 3000, new Color(0.15f, 0.07f, 0.05f, 0.65f));
            shade.raycastTarget = true; // nothing behind it can be tapped
            _root = shade.gameObject;
            var card = ui.Picture(_root.transform, "panel", 0, 0, 1640, 900).transform;
            ui.Label(card, "Diamonds", 0, 360, 700, 110, 88, Ui.Ink);
            ui.Picture(card, "diamond", -700, 360, 74, 74);
            _purse = ui.Label(card, "", -545, 360, 220, 76, 56, Ui.Ink);
            var close = ui.TextButton(card, "btn_orange", "", 715, 355, 120, 120, 10, onClose, out _);
            close.name = "Close";
            ui.Picture(close.transform, "close", 0, 5, 76, 76);

            _watchButton = Card(card, -570, "ad", "Free diamonds", PlayerProgress.FreeDiamonds, "btn_green", onFreeDiamonds, out _watch);
            _watchButton.name = "FreeDiamonds";
            for (var i = 0; i < DiamondPack.All.Count; i++)
            {
                var pack = DiamondPack.All[i];
                var button = Card(card, -190 + i * 380, pack.Id, "", pack.Diamonds, "btn_orange", () => onBuy(pack), out var price);
                _packs.Add((pack, button, price));
            }

            _note = ui.Label(card, "", 0, -312, 1400, 50, 34, Ui.Ink);
            var privacy = ui.Label(card, "Ad privacy", 0, -370, 300, 60, 34, new Color(0.2f, 0.36f, 0.68f));
            ui.MakeButton(privacy, onAdPrivacy);
            SetVisible(false);
        }

        public bool Visible => _root.activeSelf;

        public void SetVisible(bool visible) => _root.SetActive(visible);

        public void Show(PlayerProgress progress, Purchases purchases)
        {
            var useful = progress.DiamondsNeeded > 0; // never sell what the player cannot use
            var freeNow = useful && progress.FreeDiamondsAvailable;
            _purse.text = progress.Wallet.Diamonds.ToString();
            _watchButton.sprite = _ui.Art.Get(freeNow ? "btn_green" : "btn_grey");
            _watch.text = !useful ? "Not needed" : freeNow ? "Watch an ad" : "After next shift";
            var open = false;
            foreach (var (pack, button, price) in _packs)
            {
                var text = purchases.PriceOf(pack);
                open |= text != null;
                price.text = !useful ? "Not needed" : text ?? "Not now";
                button.sprite = _ui.Art.Get(useful && text != null && !purchases.Busy ? "btn_orange" : "btn_grey");
            }
            _note.text = purchases.Busy ? "Waiting for the app store..."
                : !useful ? "You have enough diamonds for every elite upgrade. You do not need more."
                : open ? "Diamonds are only for elite upgrades. Food and all other upgrades are earned by playing."
                : "The app store is not available right now. You can still play and earn coins.";
        }

        private Image Card(Transform parent, float x, string picture, string title, int diamonds, string button, Action onTap, out Text label)
        {
            var panel = _ui.Picture(parent, "panel_wood", x, 15, 360, 560).transform;
            _ui.Picture(panel, picture, 0, title == "" ? 120 : 95, 250, title == "" ? 212 : 160);
            if (title != "") _ui.Label(panel, title, 0, 215, 300, 60, 46, Color.white, outlined: true);
            _ui.Picture(panel, "diamond", -88, -55, 70, 70);
            _ui.Label(panel, diamonds.ToString(), 38, -55, 190, 80, 64, Color.white, outlined: true);
            return _ui.TextButton(panel, button, "", 0, -175, 300, 130, 46, onTap, out label);
        }
    }
}
#endif
