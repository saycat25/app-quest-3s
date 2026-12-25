package com.appquest3s.media;

import android.app.Activity;
import android.content.Intent;
import android.util.Log;

import java.lang.reflect.Field;

public final class MediaPicker {
    private static final String TAG = "QuestMediaPicker";

    private MediaPicker() {
    }

    public static void openAudioPicker() {
        try {
            Class<?> unityPlayer = Class.forName("com.unity3d.player.UnityPlayer");
            Field activityField = unityPlayer.getField("currentActivity");
            Object activityObject = activityField.get(null);

            if (!(activityObject instanceof Activity)) {
                throw new IllegalStateException("Unity currentActivity is unavailable.");
            }

            Activity activity = (Activity) activityObject;
            Intent intent = new Intent(activity, MediaPickerActivity.class);
            activity.startActivity(intent);
        } catch (Exception exception) {
            Log.e(TAG, "Could not start the audio picker.", exception);
            throw new IllegalStateException("Could not start the audio picker.", exception);
        }
    }
}
