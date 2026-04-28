// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Net.Http;
using FStu.Pages;
using FStu.Services;
using FStu.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FStu;

public sealed partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();

        // Initialize services
        var services = new ServiceCollection();
        services.AddSingleton<IStorageService, StorageService>();
        var sp = services.BuildServiceProvider();

        // Note: HttpClient is created fresh per request in ClaudeService to avoid concurrency issues
        AIServiceFactory.Initialize(new HttpClient());
        var storageService = sp.GetRequiredService<IStorageService>();
        _viewModel = new MainViewModel(AIServiceFactory.Instance, storageService);

        navView.SelectionChanged += NavView_SelectionChanged;
        navView.SelectedItem = navView.MenuItems[0];
        contentFrame.Navigate(typeof(HomePage), _viewModel);
    }

    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem item)
        {
            var tag = item.Tag?.ToString();
            switch (tag)
            {
                case "HomePage":
                    contentFrame.Navigate(typeof(HomePage), _viewModel);
                    break;
                case "TreePage":
                    contentFrame.Navigate(typeof(TreePage), _viewModel);
                    break;
                case "SettingsPage":
                    contentFrame.Navigate(typeof(SettingsPage));
                    break;
            }
        }
    }
}
