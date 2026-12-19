#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace SizzleStreet.Core
{
    /// <summary>
    /// Turns progress into text and back. The last line is a checksum, so a file that was cut off or changed is noticed.
    /// The checksum detects damage; it does not stop a determined cheater.
    /// </summary>
    public static class SaveFile
    {
        private const int Version = 2;
        private const int XpPerOldLevel = 100; // version 1 had numbered levels instead of experience
        private const string UpgradePrefix = "upgrade.";
        private const string DishOffPrefix = "off.";
        private const string TaskPrefix = "daytask.";
        private const string PurchasePrefix = "paid.";
        private const string ChecksumPrefix = "checksum=";

        public static string Write(PlayerProgress progress)
        {
            if (progress is null) throw new ArgumentNullException(nameof(progress));
            var body = new StringBuilder();
            AppendLine(body, "version", Version);
            AppendLine(body, "xp", progress.Xp);
            AppendLine(body, "coins", progress.Wallet.Coins);
            AppendLine(body, "diamonds", progress.Wallet.Diamonds);
            AppendLine(body, "tutorial", progress.TutorialSeen ? 1 : 0);
            AppendLine(body, "freediamonds", progress.FreeDiamondsAvailable ? 1 : 0);
            var daily = progress.Daily;
            AppendLine(body, "day", daily.Today);
            AppendLine(body, "daylevel", daily.TaskLevel);
            for (var i = 0; i < daily.Tasks.Count; i++) AppendLine(body, TaskPrefix + i.ToString(CultureInfo.InvariantCulture), daily.DoneOf(i));
            AppendLine(body, "bonusday", daily.BonusDay);
            AppendLine(body, "bonusstep", daily.BonusStep);
            foreach (var id in progress.DishesOff) AppendLine(body, DishOffPrefix + id, 1);
            foreach (var id in progress.Shop.Ids) AppendLine(body, UpgradePrefix + id, progress.Shop.GetLevel(id));
            for (var i = 0; i < progress.DeliveredPurchases.Count; i++) AppendLine(body, PurchasePrefix + progress.DeliveredPurchases[i], i);
            return Seal(body.ToString());
        }

        /// <summary>Adds the checksum line to a save body.</summary>
        public static string Seal(string body)
        {
            if (body is null) throw new ArgumentNullException(nameof(body));
            return body + ChecksumPrefix + Checksum(body) + "\n";
        }

        /// <summary>Picks the best of the save and its backup. Pass null for a file that does not exist.</summary>
        public static LoadResult Load(string? main, string? backup)
        {
            if (main is null && backup is null) return new LoadResult(LoadOutcome.NewGame, new PlayerProgress());

            if (IsNewer(main)) return new LoadResult(LoadOutcome.NewerVersion, new PlayerProgress());
            var progress = TryRead(main);
            if (progress != null) return new LoadResult(LoadOutcome.Loaded, progress);

            if (IsNewer(backup)) return new LoadResult(LoadOutcome.NewerVersion, new PlayerProgress());
            progress = TryRead(backup);
            return progress != null
                ? new LoadResult(LoadOutcome.RestoredFromBackup, progress)
                : new LoadResult(LoadOutcome.StartedOver, new PlayerProgress());
        }

        /// <summary>Checked before the checksum, because a newer version may calculate it differently.</summary>
        private static bool IsNewer(string? text)
        {
            if (text is null || !text.StartsWith("version=", StringComparison.Ordinal)) return false;
            var firstLine = text.Split('\n')[0].TrimEnd('\r');
            return TryNumber(firstLine.Substring("version=".Length), out var version) && version > Version;
        }

        private static PlayerProgress? TryRead(string? text)
        {
            if (text is null) return null;
            text = text.Replace("\r\n", "\n");
            var split = text.LastIndexOf("\n" + ChecksumPrefix, StringComparison.Ordinal);
            if (split < 0) return null;
            var body = text.Substring(0, split + 1);
            if (text.Substring(split + 1).TrimEnd('\n') != ChecksumPrefix + Checksum(body)) return null;

            var values = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var line in body.TrimEnd('\n').Split('\n'))
            {
                var equals = line.IndexOf('=');
                if (equals <= 0 || !TryNumber(line.Substring(equals + 1), out var value)) return null;
                if (!values.TryAdd(line.Substring(0, equals), value)) return null;
            }

            if (!values.TryGetValue("version", out var version) || !TryReadXp(values, version, out var xp)) return null;
            if (!values.TryGetValue("coins", out var coins)) return null;

            var upgrades = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var pair in values)
                if (pair.Key.StartsWith(UpgradePrefix, StringComparison.Ordinal)) upgrades.Add(pair.Key.Substring(UpgradePrefix.Length), pair.Value);
            // The oldest saves do not say whether the tutorial was seen: only someone who never won a level needs it.
            var tutorialSeen = values.TryGetValue("tutorial", out var seen) ? seen > 0 : xp > 0;
            var diamonds = values.TryGetValue("diamonds", out var saved) ? saved : 0;
            var freeDiamonds = !values.TryGetValue("freediamonds", out var free) || free > 0;
            var dishesOff = values.Keys.Where(k => k.StartsWith(DishOffPrefix, StringComparison.Ordinal)).Select(k => k.Substring(DishOffPrefix.Length));
            var purchases = values.Where(v => v.Key.StartsWith(PurchasePrefix, StringComparison.Ordinal))
                .OrderBy(v => v.Value).Select(v => v.Key.Substring(PurchasePrefix.Length));
            return new PlayerProgress(xp, coins, upgrades, tutorialSeen, purchases, freeDiamonds, dishesOff, diamonds, ReadDaily(values));
        }

        /// <summary>Saves from before the daily rewards have none of these values.</summary>
        private static Daily ReadDaily(IReadOnlyDictionary<string, int> values)
        {
            return new Daily(Get("day"), Math.Max(1, Get("daylevel")), Get("bonusday"), Get("bonusstep"),
                Enumerable.Range(0, DailyTasks.PerDay).Select(i => Get(TaskPrefix + i.ToString(CultureInfo.InvariantCulture))).ToList());

            int Get(string key) => values.TryGetValue(key, out var value) ? value : 0;
        }

        private static bool TryReadXp(IReadOnlyDictionary<string, int> values, int version, out int xp)
        {
            if (version == Version) return values.TryGetValue("xp", out xp);
            xp = 0;
            if (version != 1 || !values.TryGetValue("level", out var level) || level < 1) return false;
            xp = (int)Math.Min(int.MaxValue, (level - 1L) * XpPerOldLevel);
            return true;
        }

        /// <summary>Whole numbers from 0 up, written the same way whatever language the phone uses.</summary>
        private static bool TryNumber(string text, out int value) =>
            int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value);

        private static void AppendLine(StringBuilder body, string key, int value) =>
            body.Append(key).Append('=').Append(value.ToString(CultureInfo.InvariantCulture)).Append('\n');

        private static string Checksum(string text) => Fnv.Hash32(text).ToString("x8", CultureInfo.InvariantCulture);
    }
}
