using Avalonia;
using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace TacticalSketcherApp.Models;

public class RecentMapEntry
{
    public string Path { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ThumbnailPath { get; set; }
    public DateTime LastUsed { get; set; }
}

public static class RecentMapsStore
{
    private const int MaxItems = 12;

    private static readonly string BaseDir =
        System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TacticalSketcher");

    private static readonly string JsonPath = System.IO.Path.Combine(BaseDir, "recent_maps.json");
    private static readonly string ThumbsDir = System.IO.Path.Combine(BaseDir, "thumbnails");

    public static List<RecentMapEntry> Load()
    {
        try
        {
            if (!File.Exists(JsonPath))
                return new List<RecentMapEntry>();

            var json = File.ReadAllText(JsonPath);
            var list = JsonSerializer.Deserialize<List<RecentMapEntry>>(json) ?? new List<RecentMapEntry>();
            // Отбрасываем записи без существующих файлов
            return list.Where(e => File.Exists(e.Path)).OrderByDescending(e => e.LastUsed).Take(MaxItems).ToList();
        }
        catch
        {
            return new List<RecentMapEntry>();
        }
    }

    public static async Task<List<RecentMapEntry>> LoadAsync()
    {
        try
        {
            if (!File.Exists(JsonPath))
                return new List<RecentMapEntry>();

            var json = await File.ReadAllTextAsync(JsonPath);
            var list = JsonSerializer.Deserialize<List<RecentMapEntry>>(json) ?? new List<RecentMapEntry>();
            // Отбрасываем записи без существующих файлов асинхронно
            var validEntries = new List<RecentMapEntry>();
            foreach (var entry in list)
            {
                if (await Task.Run(() => File.Exists(entry.Path)))
                {
                    validEntries.Add(entry);
                }
            }
            return validEntries.OrderByDescending(e => e.LastUsed).Take(MaxItems).ToList();
        }
        catch
        {
            return new List<RecentMapEntry>();
        }
    }

    public static void Clear()
    {
        try
        {
            if (File.Exists(JsonPath))
                File.Delete(JsonPath);
        }
        catch
        {
            // ignore
        }
    }

    public static List<RecentMapEntry> AddOrUpdate(string filePath)
    {
        Directory.CreateDirectory(BaseDir);
        Directory.CreateDirectory(ThumbsDir);

        var list = Load();
        var existing = list.FirstOrDefault(e => string.Equals(e.Path, filePath, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
            list.Remove(existing);

        var entry = new RecentMapEntry
        {
            Path = filePath,
            Name = System.IO.Path.GetFileName(filePath),
            LastUsed = DateTime.Now
        };

        entry.ThumbnailPath = GenerateThumbnail(filePath);

        list.Insert(0, entry);
        if (list.Count > MaxItems)
            list = list.Take(MaxItems).ToList();

        try
        {
            var json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(JsonPath, json);
        }
        catch
        {
            // ignore
        }

        return list;
    }

    private static string? GenerateThumbnail(string filePath)
    {
        try
        {
            using var bitmap = new Bitmap(filePath);
            var resized = bitmap.CreateScaledBitmap(new PixelSize(128, 128));
            var safeName = System.IO.Path.GetFileNameWithoutExtension(filePath)
                .Replace(':', '_').Replace(System.IO.Path.DirectorySeparatorChar, '_');
            var thumbPath = System.IO.Path.Combine(ThumbsDir, $"{safeName}.png");

            using (var fs = File.Open(thumbPath, FileMode.Create, FileAccess.Write))
            {
                resized.Save(fs);
            }

            return thumbPath;
        }
        catch
        {
            return null;
        }
    }
}


