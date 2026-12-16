#nullable enable
using System;
using System.IO;
using SizzleStreet.Core;
using UnityEngine;

namespace SizzleStreet.Game
{
    /// <summary>
    /// Keeps the save on the device. The new save is written completely before it replaces the old one,
    /// and the old one is kept as a backup, so a crash or empty battery never costs more than the last save.
    /// </summary>
    internal sealed class SaveStore
    {
        private readonly string _main, _backup, _temp, _damaged;
        private bool _canSave = true;

        public SaveStore(string folder)
        {
            _main = Path.Combine(folder, "progress.save");
            _backup = _main + ".backup";
            _temp = _main + ".new";
            _damaged = _main + ".damaged";
        }

        public LoadResult Load()
        {
            var result = SaveFile.Load(Read(_main), Read(_backup));
            _canSave = result.CanSave;
            if (result.Outcome == LoadOutcome.RestoredFromBackup || result.Outcome == LoadOutcome.StartedOver) SetDamagedAside();
            return result;
        }

        /// <summary>Returns false if nothing was saved.</summary>
        public bool Save(PlayerProgress progress)
        {
            if (!_canSave) return false;
            try
            {
                File.WriteAllText(_temp, SaveFile.Write(progress));
                if (File.Exists(_main))
                {
                    File.Copy(_main, _backup, overwrite: true);
                    File.Delete(_main);
                }
                File.Move(_temp, _main);
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning("Could not save progress: " + e.Message);
                return false;
            }
        }

        private static string? Read(string path)
        {
            try
            {
                return File.Exists(path) ? File.ReadAllText(path) : null;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning("Could not read the save: " + e.Message);
                return ""; // treated as damaged, so the backup is used
            }
        }

        /// <summary>Otherwise the next save would copy the damaged file over the good backup.</summary>
        private void SetDamagedAside()
        {
            try
            {
                if (!File.Exists(_main)) return;
                File.Copy(_main, _damaged, overwrite: true);
                File.Delete(_main);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning("Could not move the damaged save: " + e.Message);
            }
        }
    }
}
