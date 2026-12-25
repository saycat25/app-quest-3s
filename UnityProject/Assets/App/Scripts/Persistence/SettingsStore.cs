using System;
using System.IO;
using UnityEngine;

namespace QuestApp.Persistence
{
    public sealed class SettingsStore
    {
        private readonly string _settingsPath;

        public SettingsStore(string pathOverride = null)
        {
            _settingsPath = string.IsNullOrWhiteSpace(pathOverride)
                ? Path.Combine(Application.persistentDataPath, "settings.json")
                : pathOverride;
        }

        public AppSettings Load()
        {
            try
            {
                if (!File.Exists(_settingsPath))
                    return new AppSettings();

                string json = File.ReadAllText(_settingsPath);
                AppSettings settings = JsonUtility.FromJson<AppSettings>(json);
                if (settings == null)
                    return new AppSettings();

                int loadedSchemaVersion = settings.schemaVersion;
                if (loadedSchemaVersion < 2)
                    settings.hapticsEnabled = true;

                settings.Normalize();
                return settings;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not load settings. Defaults will be used. " + exception.Message);
                return new AppSettings();
            }
        }

        public bool Save(AppSettings settings)
        {
            if (settings == null)
                return false;

            string temporaryPath = _settingsPath + ".tmp";

            try
            {
                settings.Normalize();

                string directory = Path.GetDirectoryName(_settingsPath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                File.WriteAllText(temporaryPath, JsonUtility.ToJson(settings, true));

                File.Copy(temporaryPath, _settingsPath, true);
                File.Delete(temporaryPath);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("Could not save settings. " + exception.Message);

                try
                {
                    if (File.Exists(temporaryPath))
                        File.Delete(temporaryPath);
                }
                catch (Exception cleanupException)
                {
                    Debug.LogWarning("Settings temporary-file cleanup failed. " + cleanupException.Message);
                }

                return false;
            }
        }
    }
}
