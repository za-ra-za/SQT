// Models/AppSettings.cs
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TacticalSketcherApp.Models;

public class AppSettings
{
    public string? LastOpenedProjectPath { get; set; }
    public bool AutoSaveEnabled { get; set; } = true;
    public int AutoSaveIntervalMinutes { get; set; } = 5;
    public string SettingsFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "TacticalSketcher",
        "settings.json");

    [JsonIgnore]
    public string SettingsDirectory => Path.GetDirectoryName(SettingsFilePath)!;

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(SettingsDirectory);
            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsFilePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving settings: {ex.Message}");
        }
    }

    public static AppSettings Load()
    {
        try
        {
            var settings = new AppSettings();
            if (File.Exists(settings.SettingsFilePath))
            {
                var json = File.ReadAllText(settings.SettingsFilePath);
                var loaded = JsonSerializer.Deserialize<AppSettings>(json);
                if (loaded != null)
                {
                    return loaded;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading settings: {ex.Message}");
        }

        return new AppSettings();
    }
}
