package com.robotvr.plugin;

import android.app.Activity;
import android.net.Uri;
import android.view.Surface;
import android.graphics.SurfaceTexture;
import android.media.MediaPlayer;
import java.io.IOException;

public class VideoPlayerPlugin {
    private MediaPlayer mediaPlayer;
    private Activity activity;

    public VideoPlayerPlugin(Activity activity) {
        this.activity = activity;
    }

    public void play(String url, Surface surface) {
        activity.runOnUiThread(() -> {
            try {
                if (mediaPlayer != null) {
                    mediaPlayer.release();
                }
                mediaPlayer = new MediaPlayer();
                mediaPlayer.setDataSource(activity, Uri.parse(url));
                mediaPlayer.setSurface(surface);
                mediaPlayer.setLooping(true);
                mediaPlayer.prepareAsync();
                mediaPlayer.setOnPreparedListener(mp -> mp.start());
            } catch (IOException e) {
                e.printStackTrace();
            }
        });
    }

    public void stop() {
        if (mediaPlayer != null) {
            mediaPlayer.release();
            mediaPlayer = null;
        }
    }
}
