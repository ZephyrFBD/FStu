// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Net.Http;
using FStu.Models;

namespace FStu.Services;

public class AIServiceFactory
{
    private static AIServiceFactory? _instance;
    private static readonly object _lock = new();

    private readonly HttpClient _httpClient;
    private readonly ISettingsService _settingsService;

    public event EventHandler? SettingsChanged;

    public static event EventHandler? InstanceSettingsChanged;

    public static void Initialize(HttpClient httpClient)
    {
        lock (_lock)
        {
            _instance = new AIServiceFactory(httpClient, SettingsService.Instance);
        }
    }

    public static AIServiceFactory Instance
    {
        get
        {
            lock (_lock)
            {
                return _instance ?? throw new InvalidOperationException("Factory not initialized");
            }
        }
    }

    private AIServiceFactory(HttpClient httpClient, ISettingsService settingsService)
    {
        _httpClient = httpClient;
        _settingsService = settingsService;
    }

    public IAIService Create()
    {
        var settings = _settingsService.Settings;
        // Create a fresh HttpClient for each request to avoid concurrency issues
        var httpClient = new HttpClient();
        System.Diagnostics.Debug.WriteLine($"[AIServiceFactory] Creating service for type: {settings.AIServiceType}");
        return settings.AIServiceType switch
        {
            AIServiceType.OpenAI => new OpenAIService(httpClient, settings),
            AIServiceType.Claude => new ClaudeService(httpClient, settings),
            _ => new OllamaService(httpClient, settings)
        };
    }

    public void NotifySettingsChanged()
    {
        SettingsChanged?.Invoke(this, EventArgs.Empty);
        InstanceSettingsChanged?.Invoke(this, EventArgs.Empty);
    }
}
