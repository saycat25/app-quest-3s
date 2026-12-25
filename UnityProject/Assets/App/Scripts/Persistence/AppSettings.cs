using UnityEngine;

namespace QuestApp.Persistence
{
    [System.Serializable]
    public sealed class AppSettings
    {
        public int schemaVersion = 1;
        public int themeIndex = 0;
        public float uiScale = 1f;
        public bool showHints = true;
        public bool hapticsEnabled = true;

        public void Normalize()
        {
            schemaVersion = 1;
            themeIndex = Mathf.Clamp(themeIndex, 0, 1);
            uiScale = Mathf.Clamp(uiScale, 0.85f, 1.2f);
        }
    }
}
