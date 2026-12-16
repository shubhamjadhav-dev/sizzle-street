#if ADS_AND_SHOP // switched off for now, see D-015 in DECISIONS.md
#nullable enable
using System;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>A question with two answers, drawn over everything else. It can also show just a text while the player waits.</summary>
    internal sealed class AskPanel
    {
        private readonly GameObject _root, _yes, _no;
        private readonly Text _title, _text, _yesText, _noText;
        private Action? _onYes, _onNo;

        public AskPanel(Ui ui, Transform parent)
        {
            var shade = ui.Block(parent, "Ask", 0, 0, 4000, 3000, new Color(0.15f, 0.07f, 0.05f, 0.65f));
            shade.raycastTarget = true; // nothing behind it can be tapped
            _root = shade.gameObject;
            var card = ui.Picture(_root.transform, "panel", 0, 0, 1240, 720).transform;
            _title = ui.Label(card, "", 0, 265, 1060, 100, 72, Ui.Ink);
            _text = ui.Label(card, "", 0, 40, 1080, 320, 44, Ui.Ink);
            _no = ui.TextButton(card, "btn_grey", "", -280, -235, 480, 140, 56, () => Answer(_onNo), out _noText).gameObject;
            _yes = ui.TextButton(card, "btn_green", "", 280, -235, 480, 140, 56, () => Answer(_onYes), out _yesText).gameObject;
            Hide();
        }

        public void Ask(string title, string text, string yes, Action onYes, string no, Action onNo)
        {
            Fill(title, text, buttons: true);
            _yesText.text = yes;
            _noText.text = no;
            _onYes = onYes;
            _onNo = onNo;
        }

        public void Wait(string title, string text) => Fill(title, text, buttons: false);

        public void Hide() => _root.SetActive(false);

        private void Fill(string title, string text, bool buttons)
        {
            _title.text = title;
            _text.text = text;
            _yes.SetActive(buttons);
            _no.SetActive(buttons);
            _root.SetActive(true);
        }

        private void Answer(Action? action)
        {
            Hide();
            action?.Invoke();
        }
    }
}
#endif
