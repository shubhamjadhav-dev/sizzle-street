#nullable enable
using System.Collections.Generic;
using System.Linq;
using SizzleStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>The three goals in the bar along the top: how far each one is, a star when it is reached, a cross when it is missed.</summary>
    internal sealed class GoalBar
    {
        private const float Step = 112;

        private readonly Ui _ui;
        private readonly Fx _fx;
        private readonly GameObject _root;
        private readonly Image[] _icons;
        private readonly Text[] _texts;
        private readonly GameObject[] _crosses;
        private readonly GoalState[] _last = new GoalState[ShiftGoals.PerShift];

        public GoalBar(Ui ui, Fx fx, Transform parent, float x)
        {
            _ui = ui;
            _fx = fx;
            var panel = ui.Picture(parent, "panel", x, 0, 378, 96);
            panel.name = "Goals";
            _root = panel.gameObject;
            var cells = Enumerable.Range(0, ShiftGoals.PerShift).Select(i => ui.Group(panel.transform, "Goal", (i - 1) * Step, 0, Step, 96)).ToArray();
            _icons = cells.Select(cell => ui.Picture(cell, "coin", 0, 14, 42, 42)).ToArray();
            _crosses = cells.Select(cell => ui.Label(cell, "X", 0, 14, 50, 50, 44, new Color(0.89f, 0.25f, 0.23f), outlined: true).gameObject).ToArray();
            _texts = cells.Select(cell => ui.Label(cell, "", 0, -19, Step - 24, 28, 24, Ui.Ink)).ToArray();
        }

        /// <param name="goals">Empty in the practice round: then there is no bar.</param>
        public void Begin(IReadOnlyList<ShiftGoal> goals)
        {
            _root.SetActive(goals.Count > 0);
            for (var i = 0; i < goals.Count; i++)
            {
                _last[i] = GoalState.Open;
                _icons[i].sprite = _ui.Art.Get(GoalText.Icon(goals[i]));
                _icons[i].color = Color.white;
                _crosses[i].SetActive(false);
            }
        }

        public void Show(IReadOnlyList<ShiftGoal> goals, Shift shift, Kitchen kitchen)
        {
            for (var i = 0; i < goals.Count; i++)
            {
                _texts[i].text = GoalText.Short(goals[i], shift);
                var state = goals[i].StateIn(shift, kitchen);
                if (state == _last[i]) continue;
                _last[i] = state;
                _crosses[i].SetActive(state == GoalState.Missed);
                if (state == GoalState.Missed) _icons[i].color = new Color(1, 1, 1, 0.4f);
                if (state != GoalState.Reached) continue;
                _icons[i].sprite = _ui.Art.Get("star_on");
                Fx.Punch(_icons[i].transform, 0.6f);
                _fx.Burst("sparkle", _fx.Local(_icons[i].transform), 8, 40);
                _fx.Text("Goal reached!", new Vector2(0, 250), 80, new Color(1f, 0.85f, 0.3f));
            }
        }
    }
}
