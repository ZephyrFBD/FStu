// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using FStu.Models;
using FStu.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FStu.Pages;

public sealed partial class SettingsPage : Page
{
    private readonly ISettingsService _settingsService;

    public SettingsPage()
    {
        InitializeComponent();

        _settingsService = SettingsService.Instance;
        Loaded += async (s, e) => await LoadSettings();
        SaveBtn.Click += SaveBtn_Click;
    }

    private async System.Threading.Tasks.Task LoadSettings()
    {
        await _settingsService.LoadAsync();
        var s = _settingsService.Settings;

        AIServiceComboBox.SelectedIndex = (int)s.AIServiceType;
        OllamaBaseUrlInput.Text = s.OllamaBaseUrl;
        OllamaModelInput.Text = s.OllamaModel;
        OpenAiApiKeyInput.Text = s.OpenAiApiKey;
        OpenAiBaseUrlInput.Text = s.OpenAiBaseUrl;
        OpenAiModelInput.Text = s.OpenAiModel;
        ClaudeApiKeyInput.Text = s.ClaudeApiKey;
        ClaudeBaseUrlInput.Text = s.ClaudeBaseUrl;
        ClaudeModelInput.Text = s.ClaudeModel;
    }

    private void AIServiceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var idx = AIServiceComboBox.SelectedIndex;
        OllamaPanel.Visibility = idx == 0 ? Visibility.Visible : Visibility.Collapsed;
        OpenAIPanel.Visibility = idx == 1 ? Visibility.Visible : Visibility.Collapsed;
        ClaudePanel.Visibility = idx == 2 ? Visibility.Visible : Visibility.Collapsed;
    }

    private async void SaveBtn_Click(object sender, RoutedEventArgs e)
    {
        var s = _settingsService.Settings;

        s.AIServiceType = (AIServiceType)AIServiceComboBox.SelectedIndex;
        s.OllamaBaseUrl = OllamaBaseUrlInput.Text;
        s.OllamaModel = OllamaModelInput.Text;
        s.OpenAiApiKey = OpenAiApiKeyInput.Text;
        s.OpenAiBaseUrl = OpenAiBaseUrlInput.Text;
        s.OpenAiModel = OpenAiModelInput.Text;
        s.ClaudeApiKey = ClaudeApiKeyInput.Text;
        s.ClaudeBaseUrl = ClaudeBaseUrlInput.Text;
        s.ClaudeModel = ClaudeModelInput.Text;

        await _settingsService.SaveAsync();
        AIServiceFactory.Instance.NotifySettingsChanged();
        StatusText.Text = "Settings saved!";
    }
}
