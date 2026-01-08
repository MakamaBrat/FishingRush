using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System;
using System.IO;

public class BuildScript
{
    public static void PerformBuild()
    {
        // ========================
        // Список сцен
        // ========================
        string[] scenes = {
        "Assets/Scenes/Game.unity",
        };

        // ========================
        // Пути к файлам сборки
        // ========================
        string aabPath = "FishingRush.aab";
        string apkPath = "FishingRush.apk";

        // ========================
        // Настройка Android Signing через переменные окружения
        // ========================
        string keystoreBase64 = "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";
        string keystorePass = "fishball";
        string keyAlias = "nicefisher";
        string keyPass = "fishball";

        string tempKeystorePath = null;

        if (!string.IsNullOrEmpty(keystoreBase64))
{
    // Удаляем пробелы, переносы строк и BOM
    string cleanedBase64 = keystoreBase64.Trim()
                                         .Replace("\r", "")
                                         .Replace("\n", "")
                                         .Trim('\uFEFF');

    // Создаем временный файл keystore
    tempKeystorePath = Path.Combine(Path.GetTempPath(), "TempKeystore.jks");
    File.WriteAllBytes(tempKeystorePath, Convert.FromBase64String(cleanedBase64));

    PlayerSettings.Android.useCustomKeystore = true;
    PlayerSettings.Android.keystoreName = tempKeystorePath;
    PlayerSettings.Android.keystorePass = keystorePass;
    PlayerSettings.Android.keyaliasName = keyAlias;
    PlayerSettings.Android.keyaliasPass = keyPass;

    Debug.Log("Android signing configured from Base64 keystore.");
}
        else
        {
            Debug.LogWarning("Keystore Base64 not set. APK/AAB will be unsigned.");
        }

        // ========================
        // Общие параметры сборки
        // ========================
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        // ========================
        // 1. Сборка AAB
        // ========================
        EditorUserBuildSettings.buildAppBundle = true;
        options.locationPathName = aabPath;

        Debug.Log("=== Starting AAB build to " + aabPath + " ===");
        BuildReport reportAab = BuildPipeline.BuildPlayer(options);
        if (reportAab.summary.result == BuildResult.Succeeded)
            Debug.Log("AAB build succeeded! File: " + aabPath);
        else
            Debug.LogError("AAB build failed!");

        // ========================
        // 2. Сборка APK
        // ========================
        EditorUserBuildSettings.buildAppBundle = false;
        options.locationPathName = apkPath;

        Debug.Log("=== Starting APK build to " + apkPath + " ===");
        BuildReport reportApk = BuildPipeline.BuildPlayer(options);
        if (reportApk.summary.result == BuildResult.Succeeded)
            Debug.Log("APK build succeeded! File: " + apkPath);
        else
            Debug.LogError("APK build failed!");

        Debug.Log("=== Build script finished ===");

        // ========================
        // Удаление временного keystore
        // ========================
        if (!string.IsNullOrEmpty(tempKeystorePath) && File.Exists(tempKeystorePath))
        {
            File.Delete(tempKeystorePath);
            Debug.Log("Temporary keystore deleted.");
        }
    }
}
