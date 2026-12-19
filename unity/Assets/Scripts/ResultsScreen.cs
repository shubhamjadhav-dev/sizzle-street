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
        private const float ButtonY = -340;

        private readonly Ui _ui;
        private readonly GameObject _root;
        private readonly Text _coins, _xp, _news, _detail, _tasks;
        private readonly Image _dish;
        private readonly Image[] _stars;
        private readonly Text[] _goalTexts;
        private readonly ChefBar _chef;
        private readonly RectTransform _continue;
        private readonly GameObject? _bonus;
        private readonly Text? _bonusText;

        /// <param name="onBonus">Plays an ad for a few extra coins; null if there are no ads.</param>
        public ResultsScreen(Ui ui, Transform parent, Action onContinue, Action? onBonus)
        {
            _ui = ui;
            _root = ui.Fill(parent, "Results").gameObject;
            var panel = ui.Picture(_root.transform, "panel", 0, 0, 1080, 1030).transform;
            ui.Label(panel, "Shift over!", 0, 428, 860, 100, 80, Ui.Ink);
            var goals = Enumerable.Range(0, ShiftGoals.PerShift).Select(i => ui.Group(panel, "Goal", (i - 1) * 310, 275, 300, 200)).ToArray();
            _stars = goals.Select((goal, i) => ui.Picture(goal, "star_on", 0, i == 1 ? 45 : 30, 130, 130)).ToArray();
            _goalTexts = goals.Select(goal => ui.Label(goal, "", 0, -62, 296, 50, 36, Ui.Ink)).ToArray();
            ui.Picture(panel, "coin", -330, 130, 84, 84);
            _coins = ui.Label(panel, "", -130, 130, 290, 84, 60, Ui.Ink);
            ui.Picture(panel, "star_on", 130, 130, 84, 84);
            _xp = ui.Label(panel, "", 310, 130, 270, 84, 60, Ui.Ink);
            _chef = new ChefBar(ui, panel, 0, 48, 640);
            _dish = ui.Picture(panel, "dish_burger", -310, -82, 150, 150);
            _news = ui.Label(panel, "", 95, -82, 620, 110, 48, Ui.Ink);
            _detail = ui.Label(panel, "", 0, -192, 900, 56, 38, Ui.Ink);
            _tasks = ui.Label(panel, "", 0, -238, 900, 46, 36, new Color(0.16f, 0.5f, 0.2f));
            _continue = ui.TextButton(panel, "btn_green", "Continue", 0, ButtonY, 440, 150, 62, onContinue, out _).rectTransform;
            if (onBonus == null) return;
            var bonus = ui.TextButton(panel, "btn_orange", "", -240, ButtonY, 440, 150, 50, onBonus, out _bonusText);
            bonus.name = "Bonus";
            _bonusText.rectTransform.anchoredPosition = new Vector2(50, 6);
            _bonusText.rectTransform.sizeDelta = new Vector2(270, 116);
            ui.Picture(bonus.transform, "ad", -140, 6, 100, 78);
            _bonus = bonus.gameObject;
        }

        public void SetVisible(bool visible) => _root.SetActive(visible);

        public void Show(Shift shift, Kitchen kitchen, IReadOnlyList<ShiftGoal> goals, PlayerProgress progress, IReadOnlyList<Recipe> unlocked, bool showBonus)
        {
            var stars = 0;
            for (var i = 0; i < goals.Count; i++)
            {
                var reached = goals[i].StateIn(shift, kitchen) == GoalState.Reached;
                _stars[i].color = reached ? Color.white : new Color(0.25f, 0.15f, 0.12f, 0.35f);
                _goalTexts[i].text = GoalText.Long(goals[i]);
                if (reached) Fx.Punch(_stars[i].transform, 0.25f + 0.15f * stars++);
            }
            _coins.text = "+" + shift.EarnedCoins + (stars > 0 ? " +" + stars * ShiftGoals.StarCoins : "");
            _xp.text = "+" + shift.EarnedXp + " XP";
            _chef.Show(progress.Xp);
            var next = progress.NextUnlock;
            var dish = unlocked.Count > 0 ? unlocked[0] : next;
            _dish.gameObject.SetActive(dish != null);
            if (dish != null) _dish.sprite = _ui.Art.Get("dish_" + dish.Id);
            _dish.color = unlocked.Count > 0 ? Color.white : new Color(0.2f, 0.1f, 0.1f, 0.4f);
            _news.rectTransform.anchoredPosition = new Vector2(dish != null ? 95 : 0, -82);
            _news.text = unlocked.Count > 0 ? (unlocked.All(d => progress.Menu.Contains(d)) ? "New on your menu:\n" : "New food, put it on your menu:\n") + string.Join(", ", unlocked.Select(d => d.Name)) + "!"
                : next != null ? next.Name + " at chef level " + next.UnlockLevel
                : "You have unlocked all food!";
            _detail.text = (progress.LevelDiamonds > 0 ? "Chef level " + progress.ChefLevel + "! +" + progress.LevelDiamonds + " diamonds.  " : "") + "Dishes served: " + shift.DishesServed + ".  " +
                (shift.LostCustomers == 0 ? "No customers lost." : "Customers who left: " + shift.LostCustomers + ".");
            var tasks = progress.TaskReward;
            _tasks.text = tasks.Coins == 0 ? "" : tasks.Diamonds > 0 ? "All daily tasks done! +" + tasks.Coins + " coins, +" + tasks.Diamonds + " diamonds"
                : "Daily task done! +" + tasks.Coins + " coins";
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
            _continue.anchoredPosition = new Vector2(coins > 0 ? 240 : 0, ButtonY);
        }
    }
}
