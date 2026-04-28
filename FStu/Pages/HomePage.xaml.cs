// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using FStu.Models;
using FStu.ViewModels;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;

namespace FStu.Pages;

public class KnowledgeTreeItem
{
    public string Title { get; set; } = "";
    public string CreatedAt { get; set; } = "";
    public KnowledgeTree? Tree { get; set; }
}

public sealed partial class HomePage : Page
{
    private MainViewModel? _viewModel;

    public HomePage()
    {
        InitializeComponent();
        GeneratePromptBtn.Click += GeneratePromptBtn_Click;
        GeneratePdfBtn.Click += GeneratePdfBtn_Click;
        animatedScrollRepeater.ElementPrepared += OnElementPrepared;
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is MainViewModel vm)
        {
            _viewModel = vm;
            Loaded += HomePage_Loaded;
        }
    }

    private async void HomePage_Loaded(object sender, RoutedEventArgs e)
    {
        if (_viewModel != null)
        {
            await _viewModel.LoadSavedTreesAsync();
            UpdateAnimatedList();
        }
    }

    private void UpdateAnimatedList()
    {
        if (_viewModel?.SavedTrees == null) return;
        var items = new ObservableCollection<KnowledgeTreeItem>();
        foreach (var tree in _viewModel.SavedTrees)
        {
            items.Add(new KnowledgeTreeItem
            {
                Title = tree.Title,
                CreatedAt = tree.CreatedAt.ToString("yyyy-MM-dd"),
                Tree = tree
            });
        }
        animatedScrollRepeater.ItemsSource = items;
    }

    private void Animated_GotItem(object sender, RoutedEventArgs e)
    {
        if (sender is not Button senderBtn) return;
        senderBtn.StartBringIntoView(new BringIntoViewOptions
        {
            VerticalAlignmentRatio = 0.5,
            AnimationDesired = true
        });

        if (senderBtn.DataContext is KnowledgeTreeItem item)
        {
            SelectedTreeTitle.Text = item.Title;
            SelectedTreeDate.Text = item.CreatedAt;
        }
    }

    private void Animated_ScrollViewer_ViewChanging(object sender, ScrollViewerViewChangingEventArgs e)
    {
        if (GetSelectedItemFromViewport() is not Button selectedItem) return;
        if (selectedItem.DataContext is KnowledgeTreeItem item)
        {
            SelectedTreeTitle.Text = item.Title;
            SelectedTreeDate.Text = item.CreatedAt;
        }
    }

    private double CenterPointOfViewportInExtent() =>
        Animated_ScrollViewer.VerticalOffset + Animated_ScrollViewer.ViewportHeight / 2;

    private int GetSelectedIndexFromViewport()
    {
        const double itemHeight = 44; // Approximate button height + margin
        int selectedIndex = (int)Math.Floor(CenterPointOfViewportInExtent() / itemHeight);
        if (animatedScrollRepeater.ItemsSource != null)
            selectedIndex %= animatedScrollRepeater.ItemsSourceView.Count;
        return Math.Max(0, selectedIndex);
    }

    private object? GetSelectedItemFromViewport()
    {
        var selectedIndex = GetSelectedIndexFromViewport();
        return animatedScrollRepeater.TryGetElement(selectedIndex) as Button;
    }

    private void OnElementPrepared(Microsoft.UI.Xaml.Controls.ItemsRepeater sender,
                                   Microsoft.UI.Xaml.Controls.ItemsRepeaterElementPreparedEventArgs args)
    {
        var item = ElementCompositionPreview.GetElementVisual(args.Element);
        var svVisual = ElementCompositionPreview.GetElementVisual(Animated_ScrollViewer);
        var scrollProperties = ElementCompositionPreview.GetScrollViewerManipulationPropertySet(Animated_ScrollViewer);
        if (scrollProperties == null) return;

        try
        {
            var compositor = svVisual.Compositor;
            var scaleExpression = compositor.CreateExpressionAnimation();
            scaleExpression.SetReferenceParameter("svVisual", svVisual);
            scaleExpression.SetReferenceParameter("scrollProperties", scrollProperties);
            scaleExpression.SetReferenceParameter("item", item);
            scaleExpression.Expression = "1 - abs((svVisual.Size.Y/2 - scrollProperties.Translation.Y) - (item.Offset.Y + item.Size.Y/2))*(.25/(svVisual.Size.Y/2))";

            item.StartAnimation("Scale.X", scaleExpression);
            item.StartAnimation("Scale.Y", scaleExpression);

            var centerPointExpression = compositor.CreateExpressionAnimation();
            centerPointExpression.SetReferenceParameter("item", item);
            centerPointExpression.Expression = "Vector3(item.Size.X/2, item.Size.Y/2, 0)";
            item.StartAnimation("CenterPoint", centerPointExpression);
        }
        catch { }
    }

    private async void GeneratePromptBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel == null) return;

        var inputText = PromptInput.Text;
        if (string.IsNullOrWhiteSpace(inputText)) { StatusText.Text = "Please enter content"; return; }

        StatusText.Text = "Generating knowledge tree...";
        GeneratePromptBtn.IsEnabled = false;

        try
        {
            _viewModel.InputText = inputText;
            await _viewModel.GenerateFromPromptCommand.ExecuteAsync(null);
            StatusText.Text = _viewModel.StatusMessage;
            UpdateAnimatedList();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
            System.Diagnostics.Debug.WriteLine($"[GeneratePromptBtn] Exception: {ex}");
        }
        finally
        {
            GeneratePromptBtn.IsEnabled = true;
        }
    }

    private async void GeneratePdfBtn_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "PDF feature coming soon...";
        await Task.Delay(100);
    }
}
