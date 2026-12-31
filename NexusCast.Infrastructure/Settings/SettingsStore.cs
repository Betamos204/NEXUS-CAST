using System.Text.Json;
using NexusCast.Core.Models;

namespace NexusCast.Infrastructure.Settings;

public sealed class SettingsStore
{
    private readonly string _settingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NEXUS CAST", "settings.json");

    public async Task<ReceiverSettings> LoadAsync()
    {
        try
        {
            if (!File.Exists(_settingsPath)) return new ReceiverSettings();
            var json = await File.ReadAllTextAsync(_settingsPath);
            return JsonSerializer.Deserialize<ReceiverSettings>(json) ?? new ReceiverSettings();
        }
        catch
        {
            return new ReceiverSettings();
        }
    }

    public async Task SaveAsync(ReceiverSettings settings)
    {
        var directory = Path.GetDirectoryName(_settingsPath)!;
        Directory.CreateDirectory(directory);
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_settingsPath, json);
    }
}
