package com.appquest3s.media;

import android.content.Intent;
import com.unity3d.player.UnityPlayer;

public final class MediaPicker {
    private MediaPicker() {
    }

    public static void openAudioPicker() {
        if (UnityPlayer.currentActivity == null) {
            return;
        }

        Intent intent = new Intent(UnityPlayer.currentActivity, MediaPickerActivity.class);
        UnityPlayer.currentActivity.startActivity(intent);
    }
}
