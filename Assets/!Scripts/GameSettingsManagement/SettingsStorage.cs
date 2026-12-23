
using System;
using System.IO;
using UnityEngine;

public static class SettingsStorage
{
    private const string SettingsDirectory = "Settings";
    private const string SettingsFileName = "client_settings.json";

    private static string SettingsPath
    {
        get
        {
            return Path.Combine(
                Application.persistentDataPath,
                SettingsDirectory,
                SettingsFileName);
        }
    }

    public static SettingsData Load()
    {
        if (!File.Exists(SettingsPath))
        {
            return CreateDefaultSettings();
        }

        try
        {
            return ReadSettingsFromFile();
        }

        catch (Exception exception)
        {
            Debug.LogWarning(
                $"Failed to load settings. Default settings will be used. {exception.Message}");

            return CreateDefaultSettings();
        }
    }

    public static void SaveLanguage(string languageCode)
    {
        if (string.IsNullOrWhiteSpace(languageCode))
            return;

        var settings = Load();
        if (string.Equals(settings.language, languageCode, StringComparison.OrdinalIgnoreCase))
            return;

        settings.language = languageCode;
        Save(settings);
    }

    public static void Save(SettingsData settings)
    {
        try
        {
            CreateSettingsDirectory();
            WriteSettingsToFile(settings);
        }

        catch (Exception exception)
        {
            Debug.LogError($"Failed to save settings. {exception.Message}");
        }
    }

    private static SettingsData ReadSettingsFromFile()
    {
        var json = File.ReadAllText(SettingsPath);
        var settings = JsonUtility.FromJson<SettingsData>(json);

        return settings ?? CreateDefaultSettings();
    }

    private static void WriteSettingsToFile(SettingsData settings)
    {
        var json = JsonUtility.ToJson(settings, true);

        File.WriteAllText(SettingsPath, json);
    }

    private static void CreateSettingsDirectory()
    {
        var directoryPath = Path.Combine(
            Application.persistentDataPath,
            SettingsDirectory);

        Directory.CreateDirectory(directoryPath);
    }

    private static SettingsData CreateDefaultSettings()
    {
        return new SettingsData();
    }
}
