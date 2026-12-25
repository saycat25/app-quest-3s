using System;
using System.IO;
using NUnit.Framework;
using QuestApp.Persistence;

namespace QuestApp.Tests
{
    public sealed class AppSettingsTests
    {
        private string _testDirectory;
        private string _settingsPath;
        private SettingsStore _store;

        [SetUp]
        public void SetUp()
        {
            _testDirectory = Path.Combine(
                Path.GetTempPath(),
                "AppQuest3STests_" + Guid.NewGuid().ToString("N"));

            _settingsPath = Path.Combine(_testDirectory, "settings.json");
            _store = new SettingsStore(_settingsPath);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_testDirectory))
                Directory.Delete(_testDirectory, true);
        }

        [Test]
        public void Normalize_ClampsThemeAndScale_AndUpgradesSchema()
        {
            var settings = new AppSettings
            {
                schemaVersion = 1,
                themeIndex = 99,
                uiScale = 3.5f,
                hapticsEnabled = false
            };

            settings.Normalize();

            Assert.That(settings.schemaVersion, Is.EqualTo(2));
            Assert.That(settings.themeIndex, Is.EqualTo(1));
            Assert.That(settings.uiScale, Is.EqualTo(1.2f).Within(0.0001f));
            Assert.That(settings.hapticsEnabled, Is.False);
        }

        [Test]
        public void Normalize_ClampsUiScaleToMinimum()
        {
            var settings = new AppSettings
            {
                uiScale = 0.1f
            };

            settings.Normalize();

            Assert.That(settings.uiScale, Is.EqualTo(0.85f).Within(0.0001f));
        }

        [Test]
        public void Normalize_RepairsNonFiniteUiScale()
        {
            var settings = new AppSettings { uiScale = float.NaN };
            settings.Normalize();
            Assert.That(settings.uiScale, Is.EqualTo(1f).Within(0.0001f));

            settings.uiScale = float.PositiveInfinity;
            settings.Normalize();
            Assert.That(settings.uiScale, Is.EqualTo(1f).Within(0.0001f));
        }

        [Test]
        public void SaveAndLoad_PreservesUserPreferences()
        {
            var settings = new AppSettings
            {
                themeIndex = 1,
                uiScale = 1.15f,
                hapticsEnabled = false
            };

            Assert.That(_store.Save(settings), Is.True);

            AppSettings loaded = _store.Load();

            Assert.That(loaded.themeIndex, Is.EqualTo(1));
            Assert.That(loaded.uiScale, Is.EqualTo(1.15f).Within(0.0001f));
            Assert.That(loaded.hapticsEnabled, Is.False);
            Assert.That(loaded.schemaVersion, Is.EqualTo(2));
        }

        [Test]
        public void Load_LegacySchema_EnablesHapticsByDefault()
        {
            Directory.CreateDirectory(_testDirectory);
            File.WriteAllText(
                _settingsPath,
                "{\"schemaVersion\":1,\"themeIndex\":0,\"uiScale\":1.0}");

            AppSettings loaded = _store.Load();

            Assert.That(loaded.schemaVersion, Is.EqualTo(2));
            Assert.That(loaded.hapticsEnabled, Is.True);
        }

        [Test]
        public void Load_MissingFile_ReturnsSafeDefaults()
        {
            AppSettings loaded = _store.Load();

            Assert.That(loaded, Is.Not.Null);
            Assert.That(loaded.themeIndex, Is.EqualTo(0));
            Assert.That(loaded.uiScale, Is.EqualTo(1f).Within(0.0001f));
            Assert.That(loaded.hapticsEnabled, Is.True);
        }

        [Test]
        public void Save_NullSettings_ReturnsFalse()
        {
            Assert.That(_store.Save(null), Is.False);
        }
    }
}
