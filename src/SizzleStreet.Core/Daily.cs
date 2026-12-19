#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace SizzleStreet.Core
{
    /// <summary>The daily bonus and the daily tasks. It never reads a clock: the game tells it which day it is.</summary>
    public sealed class Daily
    {
        /// <summary>Coins for every finished task, and diamonds for finishing all of a day.</summary>
        public const int TaskCoins = 40, AllTasksDiamonds = 2;

        private static readonly IReadOnlyList<DailyReward> Week = Array.AsReadOnly(new[]
        {
            new DailyReward(30, 0), new DailyReward(40, 0), new DailyReward(50, 0), new DailyReward(60, 0),
            new DailyReward(80, 0), new DailyReward(100, 0), new DailyReward(150, 5),
        });

        private readonly int[] _done = new int[DailyTasks.PerDay];

        public Daily() : this(0, 1, 0, 0, Array.Empty<int>()) { }

        /// <param name="today">The last day that began; 0 if none did.</param>
        /// <param name="taskLevel">The chef level at the start of that day.</param>
        /// <param name="bonusDay">The day the last gift was taken; 0 if none was.</param>
        /// <param name="bonusStep">Which gift of the row comes next, from 0.</param>
        /// <param name="done">How far each task is.</param>
        public Daily(int today, int taskLevel, int bonusDay, int bonusStep, IReadOnlyList<int> done)
        {
            if (today < 0) throw new ArgumentOutOfRangeException(nameof(today));
            if (taskLevel < 1) throw new ArgumentOutOfRangeException(nameof(taskLevel));
            if (bonusStep < 0) throw new ArgumentOutOfRangeException(nameof(bonusStep));
            if (done is null) throw new ArgumentNullException(nameof(done));
            Today = today;
            TaskLevel = taskLevel;
            BonusDay = bonusDay;
            BonusStep = bonusStep % Week.Count;
            Tasks = today == 0 ? Array.Empty<DailyTask>() : DailyTasks.Choose(today, taskLevel);
            for (var i = 0; i < Tasks.Count && i < done.Count; i++) _done[i] = Math.Max(0, Math.Min(Tasks[i].Target, done[i]));
        }

        /// <summary>The gifts of the row, in order.</summary>
        public static IReadOnlyList<DailyReward> Gifts => Week;

        public int Today { get; private set; }
        public int TaskLevel { get; private set; }
        public int BonusDay { get; private set; }
        public int BonusStep { get; private set; }

        /// <summary>Empty until the first day begins.</summary>
        public IReadOnlyList<DailyTask> Tasks { get; private set; }

        /// <summary>Any other date than that of the last gift counts, so a wrong date never locks the player out.</summary>
        public bool BonusReady => Today != 0 && BonusDay != Today;
        public int FinishedCount => Enumerable.Range(0, Tasks.Count).Count(IsFinished);

        public int DoneOf(int task) => _done[task];
        public bool IsFinished(int task) => _done[task] >= Tasks[task].Target;

        /// <summary>Call this when the start screen is shown. Returns true if it is a new day, with new tasks.</summary>
        /// <param name="today">A number for the date that is one higher every day.</param>
        public bool BeginDay(int today, int chefLevel)
        {
            if (today < 1) throw new ArgumentOutOfRangeException(nameof(today));
            if (today == Today) return false;
            Tasks = DailyTasks.Choose(today, chefLevel);
            Today = today;
            TaskLevel = chefLevel;
            Array.Clear(_done, 0, _done.Length);
            return true;
        }

        /// <summary>Takes the gift of today, or null if it was already taken.</summary>
        internal DailyReward? TakeBonus()
        {
            if (!BonusReady) return null;
            var gift = Week[BonusStep];
            BonusDay = Today;
            BonusStep = (BonusStep + 1) % Week.Count;
            return gift;
        }

        /// <summary>Counts a finished shift and returns what newly finished tasks pay.</summary>
        internal DailyReward Count(Shift shift, int stars)
        {
            var before = FinishedCount;
            for (var i = 0; i < Tasks.Count; i++)
                _done[i] = (int)Math.Min(Tasks[i].Target, (long)_done[i] + Tasks[i].AmountIn(shift, stars));
            var finished = FinishedCount - before;
            return new DailyReward(finished * TaskCoins, finished > 0 && FinishedCount == Tasks.Count ? AllTasksDiamonds : 0);
        }
    }
}
