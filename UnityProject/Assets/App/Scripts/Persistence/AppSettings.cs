using UnityEngine;

namespace QuestApp.Persistence
{
    [System.Serializable]
    public sealed class AppSettings
    {
        public int schemaVersion = 2;
        public int themeIndex = 0;
        public float uiScale = 1f;
        public bool hapticsEnabled = true;

        public void Normalize()
        {
            schemaVersion = 2;
            themeIndex = Mathf.Clamp(themeIndex, 0, 1);
            if (float.IsNaN(uiScale) || float.IsInfinity(uiScale))
                uiScale = 1f;

            uiScale = Mathf.Clamp(uiScale, 0.85f, 1.2f);
        }
    }
}
