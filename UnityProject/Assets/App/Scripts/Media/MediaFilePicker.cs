using System;
using UnityEngine;

namespace QuestApp.Media
{
    public static class MediaFilePicker
    {
        public static bool OpenAudioPicker()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (AndroidJavaClass picker = new AndroidJavaClass("com.appquest3s.media.MediaPicker"))
                    picker.CallStatic("openAudioPicker");

                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("Could not open the Android audio picker. " + exception.Message);
                return false;
            }
#else
            Debug.Log("The Android audio picker is available in an Android/Quest build.");
            return false;
#endif
        }
    }
}
