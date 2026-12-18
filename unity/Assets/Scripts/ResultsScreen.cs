#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>End of a shift: what was earned, the chef level and what comes next.</summary>
    internal sealed class ResultsScreen
    {
        private readonly Ui _ui;
        private readonly GameObject _root;
        private readonly Text _coins, _xp, _news, _detail;
        private readonly Image _dish;
        private readonly ChefBar _chef;
        private readonly RectTransform _continue;
        private readonly GameObject? _bonus;
        private readonly Text? _bonusText;

        /// <param name="onBonus">Plays an ad for a few extra coins; null if there are no ads.</param>
        public ResultsScreen(Ui ui, Transform parent, Action onContinue, Action? onBonus)
        {
            _ui = ui;
            _root = ui.Fill(parent, "Results").gameObject;
            var panel = ui.Picture(_root.transform, "panel", 0, 0, 1080, 900).transform;
            ui.Label(panel, "Shift over!", 0, 345, 860, 120, 92, Ui.Ink);
            ui.Picture(panel, "coin", -330, 225, 96, 96);
            _coins = ui.Label(panel, "", -140, 225, 270, 96, 68, Ui.Ink);
            ui.Picture(panel, "star_on", 130, 225, 100, 100);
            _xp = ui.Label(panel, "", 320, 225, 270, 96, 68, Ui.Ink);
            _chef = new ChefBar(ui, panel, 0, 115, 640);
            _dish = ui.Picture(panel, "dish_burger", -310, -35, 170, 170);
            _news = ui.Label(panel, "", 95, -35, 620, 120, 50, Ui.Ink);
            _detail = ui.Label(panel, "", 0, -165, 860, 60, 40, Ui.Ink);
            _continue = ui.TextButton(panel, "btn_green", "Continue", 0, -310, 440, 150, 62, onContinue, out _).rectTransform;
            if (onBonus == null) return;
            var bonus = ui.TextButton(panel, "btn_orange", "", -240, -310, 440, 150, 50, onBonus, out _bonusText);
            bonus.name = "Bonus";
            _bonusText.rectTransform.anchoredPosition = new Vector2(50, 6);
            _bonusText.rectTransform.sizeDelta = new Vector2(270, 116);
            ui.Picture(bonus.transform, "ad", -140, 6, 100, 78);
            _bonus = bonus.gameObject;
        }

        public void SetVisible(bool visible) => _root.SetActive(visible);

        public void Show(Shift shift, PlayerProgress progress, IReadOnlyList<Recipe> unlocked, bool showBonus)
        {
            _coins.text = "+" + shift.EarnedCoins;
            _xp.text = "+" + shift.EarnedXp + " XP";
            _chef.Show(progress.Xp);
            var next = progress.NextUnlock;
            var dish = unlocked.Count > 0 ? unlocked[0] : next;
            _dish.gameObject.SetActive(dish != null);
            if (dish != null) _dish.sprite = _ui.Art.Get("dish_" + dish.Id);
            _dish.color = unlocked.Count > 0 ? Color.white : new Color(0.2f, 0.1f, 0.1f, 0.4f);
            _news.rectTransform.anchoredPosition = new Vector2(dish != null ? 95 : 0, -35);
            _news.text = unlocked.Count > 0 ? "New on your menu:\n" + string.Join(", ", unlocked.Select(d => d.Name)) + "!"
                : next != null ? next.Name + " at chef level " + next.UnlockLevel
                : "You have unlocked all food!";
            _detail.text = (progress.LevelDiamonds > 0 ? "Chef level " + progress.ChefLevel + "! +" + progress.LevelDiamonds + " diamonds.  " : "") + "Dishes served: " + shift.DishesServed + ".  " +
                (shift.LostCustomers == 0 ? "No customers lost." : "Customers who left: " + shift.LostCustomers + ".");
            ShowBonus(showBonus ? progress.BonusReward : 0);
        }

        public void ShowBonusAdded(int added)
        {
            _coins.text += " +" + added;
            ShowBonus(0);
        }

        private void ShowBonus(int coins)
        {
            _bonus?.SetActive(coins > 0);
            if (_bonusText != null) _bonusText.text = "Watch an ad:\n+" + coins + " coins";
            _continue.anchoredPosition = new Vector2(coins > 0 ? 240 : 0, -310);
        }
    }
}
