using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    // UC-5: Keep progress between sessions
    public class SaveFileTests
    {
        private static PlayerProgress Sample(int level = 7, int coins = 123) =>
            new PlayerProgress(level, coins, new Dictionary<string, int> { [UpgradeIds.FasterStove] = 2, [UpgradeIds.ComfyChairs] = 1 });

        private static string Saved(int level = 7, int coins = 123) => SaveFile.Write(Sample(level, coins));

        [Test]
        public void Load_WhatWasWritten_RestoresEverything()
        {
            var result = SaveFile.Load(Saved(), null);
            Assert.That(result.Outcome, Is.EqualTo(LoadOutcome.Loaded));
            Assert.That(result.Progress.LevelNumber, Is.EqualTo(7));
            Assert.That(result.Progress.Wallet.Coins, Is.EqualTo(123));
            Assert.That(result.Progress.Shop.GetLevel(UpgradeIds.FasterStove), Is.EqualTo(2));
            Assert.That(result.Progress.Shop.GetLevel(UpgradeIds.ComfyChairs), Is.EqualTo(1));
            Assert.That(result.CanSave, Is.True);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Load_TutorialSeen_IsRemembered(bool seen) // UC-6 E2 and E3
        {
            var progress = new PlayerProgress();
            if (seen) progress.MarkTutorialSeen();
            Assert.That(SaveFile.Load(SaveFile.Write(progress), null).Progress.TutorialSeen, Is.EqualTo(seen));
        }

        [TestCase(1, false)]
        [TestCase(2, true)]
        public void Load_SaveFromBeforeTheTutorial_OnlyShowsItToBeginners(int level, bool seen)
        {
            var old = SaveFile.Seal("version=1\nlevel=" + level + "\ncoins=5\nupgrade.faster-stove=0\n");
            var result = SaveFile.Load(old, null);
            Assert.That(result.Outcome, Is.EqualTo(LoadOutcome.Loaded));
            Assert.That(result.Progress.TutorialSeen, Is.EqualTo(seen));
        }

        [Test]
        public void Load_NoFiles_StartsNewGame()
        {
            var result = SaveFile.Load(null, null);
            Assert.That(result.Outcome, Is.EqualTo(LoadOutcome.NewGame));
            Assert.That(result.Progress.LevelNumber, Is.EqualTo(1));
            Assert.That(result.CanSave, Is.True);
        }

        [Test]
        public void Load_WindowsLineEndings_StillLoads()
        {
            Assert.That(SaveFile.Load(Saved().Replace("\n", "\r\n"), null).Outcome, Is.EqualTo(LoadOutcome.Loaded));
        }

        [Test]
        public void Load_CutOffAnywhere_IsNeverAccepted() // UC-5 E1: phone died while writing
        {
            var text = Saved().TrimEnd('\n');
            for (var length = 0; length < text.Length; length++)
                Assert.That(SaveFile.Load(text.Substring(0, length), null).Outcome, Is.EqualTo(LoadOutcome.StartedOver), "cut at " + length);
        }

        [Test]
        public void Load_ChangedCoins_IsNotAccepted()
        {
            var text = Saved().Replace("coins=123", "coins=999");
            Assert.That(text, Does.Contain("coins=999"));
            Assert.That(SaveFile.Load(text, null).Outcome, Is.EqualTo(LoadOutcome.StartedOver));
        }

        [Test]
        public void Load_DamagedSaveWithGoodBackup_UsesBackup() // UC-5 E1
        {
            var result = SaveFile.Load("garbage", Saved(level: 6));
            Assert.That(result.Outcome, Is.EqualTo(LoadOutcome.RestoredFromBackup));
            Assert.That(result.Progress.LevelNumber, Is.EqualTo(6));
            Assert.That(result.CanSave, Is.True);
        }

        [Test]
        public void Load_MissingSaveWithGoodBackup_UsesBackup()
        {
            Assert.That(SaveFile.Load(null, Saved(level: 6)).Outcome, Is.EqualTo(LoadOutcome.RestoredFromBackup));
        }

        [Test]
        public void Load_BothDamaged_StartsOver() // UC-5 E2
        {
            var result = SaveFile.Load("garbage", "\0\0\0");
            Assert.That(result.Outcome, Is.EqualTo(LoadOutcome.StartedOver));
            Assert.That(result.Progress.LevelNumber, Is.EqualTo(1));
            Assert.That(result.CanSave, Is.True);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Load_FromNewerVersion_DoesNotAllowSaving(bool inMainFile) // UC-5 E3
        {
            var newer = Saved().Replace("version=1", "version=2");
            var result = inMainFile ? SaveFile.Load(newer, Saved()) : SaveFile.Load("garbage", newer);
            Assert.That(result.Outcome, Is.EqualTo(LoadOutcome.NewerVersion));
            Assert.That(result.CanSave, Is.False);
        }

        [TestCase("level=0\ncoins=5")]
        [TestCase("level=2\ncoins=-5")]
        [TestCase("level=2\ncoins=99999999999")]
        [TestCase("level=2\ncoins=5\nupgrade.faster-stove=-1")]
        [TestCase("level=2\ncoins=5\ncoins=6")]
        [TestCase("level=2")]
        [TestCase("level=2\ncoins=5\nno equals sign")]
        public void Load_ImpossibleContentWithCorrectChecksum_IsNotAccepted(string body)
        {
            Assert.That(SaveFile.Load(SaveFile.Seal("version=1\n" + body + "\n"), null).Outcome, Is.EqualTo(LoadOutcome.StartedOver));
        }

        [Test]
        public void Seal_ValidBody_IsAccepted() // proves the test above fails for the right reason
        {
            Assert.That(SaveFile.Load(SaveFile.Seal("version=1\nlevel=2\ncoins=5\n"), null).Outcome, Is.EqualTo(LoadOutcome.Loaded));
        }

        [Test]
        public void Write_PhoneSetToAnotherLanguage_IsTheSame()
        {
            var expected = Saved();
            var before = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
                Assert.That(Saved(), Is.EqualTo(expected));
                Assert.That(SaveFile.Load(expected, null).Outcome, Is.EqualTo(LoadOutcome.Loaded));
            }
            finally { Thread.CurrentThread.CurrentCulture = before; }
        }
    }
}
