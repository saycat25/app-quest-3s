package com.appquest3s.media;

import android.app.Activity;
import android.content.Intent;
import android.database.Cursor;
import android.net.Uri;
import android.os.Bundle;
import android.provider.OpenableColumns;

import android.util.Log;
import java.lang.reflect.Method;

import java.io.File;
import java.io.FileOutputStream;
import java.io.InputStream;
import java.io.IOException;

public final class MediaPickerActivity extends Activity {
    private static final int REQUEST_PICK_AUDIO = 7301;
    private static final String RECEIVER_OBJECT = "MediaImportReceiver";

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        Intent picker = new Intent(Intent.ACTION_OPEN_DOCUMENT);
        picker.addCategory(Intent.CATEGORY_OPENABLE);
        picker.setType("audio/*");
        picker.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);

        try {
            startActivityForResult(picker, REQUEST_PICK_AUDIO);
        } catch (Exception exception) {
            sendError(exception.getMessage());
            finish();
        }
    }

    @Override
    protected void onActivityResult(int requestCode, int resultCode, Intent data) {
        super.onActivityResult(requestCode, resultCode, data);

        if (requestCode != REQUEST_PICK_AUDIO) {
            finish();
            return;
        }

        if (resultCode != RESULT_OK || data == null || data.getData() == null) {
            sendUnityMessage("OnMediaImportCancelled", "");
            finish();
            return;
        }

        Uri uri = data.getData();
        try {
            File imported = copyIntoPrivateMediaFolder(uri);
            sendUnityMessage("OnMediaImported", imported.getAbsolutePath());
        } catch (Exception exception) {
            sendError(exception.getMessage());
        }

        finish();
    }

    private File copyIntoPrivateMediaFolder(Uri uri) throws IOException {
        String originalName = readDisplayName(uri);
        String safeName = sanitizeFileName(originalName);
        String extension = extensionOf(safeName);

        if (!".mp3".equalsIgnoreCase(extension) &&
            !".wav".equalsIgnoreCase(extension) &&
            !".ogg".equalsIgnoreCase(extension)) {
            throw new IOException("Formato não suportado. Escolha MP3, WAV ou OGG.");
        }

        File base = getExternalFilesDir(null);
        if (base == null) {
            throw new IOException("Armazenamento privado do aplicativo indisponível.");
        }

        File mediaFolder = new File(base, "Media");
        if (!mediaFolder.exists() && !mediaFolder.mkdirs()) {
            throw new IOException("Não foi possível criar a biblioteca local.");
        }

        String nameWithoutExtension = safeName.substring(0, safeName.length() - extension.length());
        File destination = new File(mediaFolder, nameWithoutExtension + "_" + System.currentTimeMillis() + extension);

        try (InputStream input = getContentResolver().openInputStream(uri);
             FileOutputStream output = new FileOutputStream(destination)) {
            if (input == null) {
                throw new IOException("O provedor não forneceu acesso ao arquivo.");
            }

            byte[] buffer = new byte[64 * 1024];
            int read;
            long totalBytes = 0L;
            final long maxImportBytes = 100L * 1024L * 1024L;

            while ((read = input.read(buffer)) != -1) {
                totalBytes += read;
                if (totalBytes > maxImportBytes) {
                    throw new IOException("O arquivo ultrapassa o limite de importação de 100 MB.");
                }
                output.write(buffer, 0, read);
            }
            output.flush();
        } catch (Exception exception) {
            if (destination.exists()) {
                destination.delete();
            }
            if (exception instanceof IOException) {
                throw (IOException) exception;
            }
            throw new IOException("Falha ao copiar o áudio.", exception);
        }

        return destination;
    }

    private String readDisplayName(Uri uri) {
        String name = null;
        try (Cursor cursor = getContentResolver().query(uri, null, null, null, null)) {
            if (cursor != null && cursor.moveToFirst()) {
                int index = cursor.getColumnIndex(OpenableColumns.DISPLAY_NAME);
                if (index >= 0) {
                    name = cursor.getString(index);
                }
            }
        } catch (Exception ignored) {
            // Fall back to the URI path when metadata is unavailable.
        }

        if (name == null || name.trim().isEmpty()) {
            name = "audio_" + System.currentTimeMillis() + ".mp3";
        }

        return name;
    }

    private static String sanitizeFileName(String value) {
        String cleaned = value.replaceAll("[^A-Za-z0-9._-]", "_");
        if (cleaned.isEmpty() || ".".equals(cleaned) || "..".equals(cleaned)) {
            return "audio_" + System.currentTimeMillis() + ".mp3";
        }
        return cleaned;
    }

    private static String extensionOf(String value) {
        int dot = value.lastIndexOf('.');
        if (dot < 0) {
            return "";
        }
        return value.substring(dot).toLowerCase();
    }

    private void sendError(String message) {
        String safeMessage = message == null ? "Erro desconhecido" : message;
        sendUnityMessage("OnMediaImportError", safeMessage);
    }

    private static void sendUnityMessage(String methodName, String message) {
        try {
            Class<?> unityPlayer = Class.forName("com.unity3d.player.UnityPlayer");
            Method sendMessage = unityPlayer.getMethod(
                "UnitySendMessage", String.class, String.class, String.class);
            sendMessage.invoke(null, RECEIVER_OBJECT, methodName, message);
        } catch (Exception exception) {
            Log.e("QuestMediaPicker", "Could not notify Unity about media import.", exception);
        }
    }
}
