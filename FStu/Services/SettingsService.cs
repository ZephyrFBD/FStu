// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using FStu.Models;

namespace FStu.Services;

public interface ISettingsService
{
    AppSettings Settings { get; }
    Task LoadAsync();
    Task SaveAsync();
}

public class SettingsService : ISettingsService
{
    private static SettingsService? _instance;
    private static readonly object _lock = new();

    private readonly string _settingsPath;

    public AppSettings Settings { get; private set; } = new();

    public static SettingsService Instance
    {
        get
        {
            lock (_lock)
            {
                _instance ??= new SettingsService();
                return _instance;
            }
        }
    }

    public SettingsService()
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FStu");
        Directory.CreateDirectory(folder);
        _settingsPath = Path.Combine(folder, "settings.json");
        _ = LoadAsync(); // Fire and forget - settings will be loaded in background
    }

    public async Task LoadAsync()
    {
        try
        {
            if (File.Exists(_settingsPath))
            {
                var json = await File.ReadAllTextAsync(_settingsPath);
                Settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch
        {
            Settings = new AppSettings();
        }
    }

    public async Task SaveAsync()
    {
        var json = JsonSerializer.Serialize(Settings, new JsonSerializerOptions { WriteIndented = true });
        for (int i = 0; i < 3; i++)
        {
            try
            {
                await File.WriteAllTextAsync(_settingsPath, json);
                return;
            }
            catch (IOException)
            {
                await Task.Delay(100);
            }
        }
    }
}
