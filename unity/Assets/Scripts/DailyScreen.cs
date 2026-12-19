#nullable enable
using System;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>Today: the row of daily gifts and the three tasks. Opens over the start screen.</summary>
    internal sealed class DailyScreen
    {
        private readonly Ui _ui;
        private readonly GameObject _root;
        private readonly Gift[] _gifts;
        private readonly TaskRow[] _tasks;
        private readonly Image _collect;
        private readonly Text _collectText;

        public DailyScreen(Ui ui, Transform parent, Action onCollect, Action onClose)
        {
            _ui = ui;
            var shade = ui.Block(parent, "Daily", 0, 0, 4000, 3000, new Color(0.15f, 0.07f, 0.05f, 0.65f));
            shade.raycastTarget = true; // nothing behind it can be tapped
            _root = shade.gameObject;
            var panel = ui.Picture(_root.transform, "panel", 0, 0, 1780, 1050).transform;
            ui.Label(panel, "A gift every day", 0, 442, 900, 90, 74, Ui.Ink);
            var close = ui.TextButton(panel, "btn_orange", "", 795, 430, 112, 112, 10, onClose, out _);
            close.name = "Close";
            ui.Picture(close.transform, "close", 0, 5, 70, 70);

            _gifts = Daily.Gifts.Select((gift, i) => new Gift(ui, panel, (i - (Daily.Gifts.Count - 1) / 2f) * 236, gift, i)).ToArray();
            _collect = ui.TextButton(panel, "btn_green", "", 0, 62, 620, 132, 60, onCollect, out _collectText);
            _collect.name = "Collect";

            ui.Label(panel, "Today's tasks", -560, -62, 500, 70, 54, Ui.Ink);
            ui.Label(panel, "+" + Daily.TaskCoins + " coins each, all three +" + Daily.AllTasksDiamonds + " diamonds", 330, -62, 960, 56, 40, Ui.Ink);
            _tasks = Enumerable.Range(0, DailyTasks.PerDay).Select(i => new TaskRow(ui, panel, -162 - i * 122)).ToArray();
            SetVisible(false);
        }

        public bool Visible => _root.activeSelf;

        public void SetVisible(bool visible) => _root.SetActive(visible);

        public void Show(PlayerProgress progress)
        {
            var daily = progress.Daily;
            var next = daily.BonusStep;
            // After the seventh gift the row only starts again when the next one can be taken.
            var taken = daily.BonusReady || next > 0 ? next : _gifts.Length;
            for (var i = 0; i < _gifts.Length; i++) _gifts[i].Show(taken: i < taken, next: daily.BonusReady && i == next);
            _collect.sprite = _ui.Art.Get(daily.BonusReady ? "btn_green" : "btn_grey");
            _collectText.text = daily.BonusReady ? "Collect" : "Next gift tomorrow";
            for (var i = 0; i < daily.Tasks.Count; i++) _tasks[i].Show(_ui, progress, i);
        }

        private sealed class Gift
        {
            private readonly Image _panel;
            private readonly GameObject _tick;

            public Gift(Ui ui, Transform parent, float x, DailyReward reward, int index)
            {
                _panel = ui.Picture(parent, "panel_wood", x, 254, 226, 232);
                _panel.name = "gift_" + (index + 1);
                var card = _panel.transform;
                ui.Label(card, "Gift " + (index + 1), 0, 72, 180, 48, 36, Color.white, outlined: true);
                var both = reward.Diamonds > 0;
                ui.Picture(card, "coin", both ? -44 : 0, 4, 78, 78);
                if (both) ui.Picture(card, "diamond", 44, 4, 72, 72);
                ui.Label(card, "+" + reward.Coins, both ? -42 : 0, -66, both ? 88 : 170, 54, 42, Color.white, outlined: true);
                if (both) ui.Label(card, "+" + reward.Diamonds, 46, -66, 72, 54, 42, Color.white, outlined: true);
                _tick = ui.Picture(card, "tick", 74, 78, 72, 72).gameObject;
            }

            public void Show(bool taken, bool next)
            {
                _tick.SetActive(taken);
                _panel.color = next ? new Color(1f, 0.95f, 0.55f) : taken ? new Color(0.75f, 0.9f, 0.7f) : Color.white;
                _panel.transform.localScale = Vector3.one * (next ? 1.06f : 1f);
            }
        }

        private sealed class TaskRow
        {
            private const float BarWidth = 420, BarHeight = 40;

            private readonly Image _icon, _bar;
            private readonly Text _name, _amount, _hint;
            private readonly GameObject _tick;

            public TaskRow(Ui ui, Transform parent, float y)
            {
                var row = ui.Group(parent, "Task", 0, y, 1600, 110);
                _icon = ui.Picture(row, "coin", -740, 0, 96, 96);
                _name = ui.Label(row, "", -330, 0, 680, 60, 44, Ui.Ink);
                _name.alignment = TextAnchor.MiddleLeft;
                _hint = ui.Label(row, "Put it on your menu first", -330, -36, 680, 40, 30, new Color(0.79f, 0.26f, 0.23f));
                _hint.alignment = TextAnchor.MiddleLeft;
                var back = ui.Pill(row, "Back", 340, 0, BarWidth + 8, BarHeight + 8, Ui.Ink).transform;
                _bar = ui.Pill(back, "Bar", -BarWidth / 2, 0, BarWidth, BarHeight, new Color(0.35f, 0.76f, 0.33f));
                _bar.rectTransform.pivot = new Vector2(0, 0.5f);
                _amount = ui.Label(back, "", 0, 1, BarWidth - 40, BarHeight, 32, Color.white, outlined: true);
                _tick = ui.Picture(row, "tick", 640, 0, 84, 84).gameObject;
            }

            public void Show(Ui ui, PlayerProgress progress, int index)
            {
                var task = progress.Daily.Tasks[index];
                var done = progress.Daily.DoneOf(index);
                var finished = progress.Daily.IsFinished(index);
                var offMenu = !finished && task.Dish != null && !progress.Menu.Contains(task.Dish);
                _icon.sprite = ui.Art.Get(DailyText.Icon(task));
                _name.text = DailyText.Name(task);
                _name.rectTransform.anchoredPosition = new Vector2(-330, offMenu ? 16 : 0);
                _hint.gameObject.SetActive(offMenu);
                _amount.text = done + " / " + task.Target;
                _bar.enabled = done > 0;
                _bar.rectTransform.sizeDelta = new Vector2(Mathf.Max(BarHeight, BarWidth * done / task.Target), BarHeight); // a pill cannot be narrower than it is high
                _tick.SetActive(finished);
            }
        }
    }
}
