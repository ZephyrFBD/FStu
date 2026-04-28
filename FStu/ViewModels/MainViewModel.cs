// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FStu.Models;
using FStu.Services;

namespace FStu.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private IAIService _aiService;
    private readonly IStorageService _storageService;
    private readonly AIServiceFactory _aiServiceFactory;

    [ObservableProperty]
    private string _inputText = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private KnowledgeTree? _currentTree;

    [ObservableProperty]
    private KnowledgeNode? _selectedNode;

    [ObservableProperty]
    private string _renderedHtml = string.Empty;

    [ObservableProperty]
    private string _mermaidCode = string.Empty;

    [ObservableProperty]
    private ObservableCollection<ExampleQuestion> _currentQuestions = [];

    [ObservableProperty]
    private ExampleQuestion? _currentQuestion;

    [ObservableProperty]
    private string _userAnswer = string.Empty;

    [ObservableProperty]
    private string _feedbackText = string.Empty;

    [ObservableProperty]
    private bool _showFeedback;

    [ObservableProperty]
    private ObservableCollection<KnowledgeTree> _savedTrees = [];

    public MainViewModel(AIServiceFactory aiServiceFactory, IStorageService storageService)
    {
        _aiServiceFactory = aiServiceFactory;
        _aiService = aiServiceFactory.Create();
        _storageService = storageService;
        _ = LoadSavedTreesAsync();

        AIServiceFactory.InstanceSettingsChanged += (s, e) => RefreshAIService();
    }

    public void RefreshAIService()
    {
        System.Diagnostics.Debug.WriteLine("[MainViewModel] RefreshAIService called");
        if (_aiServiceFactory is AIServiceFactory factory)
            _aiService = factory.Create();
    }

    public async Task LoadSavedTreesAsync()
    {
        try
        {
            var trees = await _storageService.GetAllKnowledgeTreesAsync();
            SavedTrees = new ObservableCollection<KnowledgeTree>(trees);
        }
        catch { }
    }

    [RelayCommand]
    private async Task GenerateFromPromptAsync()
    {
        System.Diagnostics.Debug.WriteLine("[GenerateFromPromptAsync] Started");
        if (string.IsNullOrWhiteSpace(InputText)) { StatusMessage = "Please enter content"; return; }
        IsLoading = true; StatusMessage = "Generating knowledge tree...";
        try
        {
            // Refresh service before each request to pick up settings changes
            RefreshAIService();
            System.Diagnostics.Debug.WriteLine($"[GenerateFromPromptAsync] Using service: {_aiService.ServiceName}");
            System.Diagnostics.Debug.WriteLine($"[GenerateFromPromptAsync] Input length: {InputText.Length}");
            CurrentTree = await _aiService.GenerateFromPromptAsync(InputText);
            System.Diagnostics.Debug.WriteLine("[GenerateFromPromptAsync] Completed successfully");
            CurrentTree.SourceContent = InputText;
            CurrentTree.SourceType = "Prompt";
            await _storageService.SaveKnowledgeTreeAsync(CurrentTree);
            await LoadSavedTreesAsync();
            StatusMessage = "Knowledge tree generated";
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; System.Diagnostics.Debug.WriteLine($"[GenerateFromPromptAsync] Exception: {ex}"); }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private async Task GenerateFromPdfAsync()
    {
        IsLoading = true; StatusMessage = "PDF feature coming soon...";
        await Task.Delay(100);
        IsLoading = false;
    }

    [RelayCommand]
    private async Task SelectNodeAsync(KnowledgeNode? node)
    {
        if (node == null) return;
        SelectedNode = node;
        StatusMessage = $"Selected: {node.Title}";
        RenderedHtml = RenderMarkdownToHtml(node.Content);
        MermaidCode = node.MermaidDiagram;
        await GenerateQuestionsForNodeAsync(node);
    }

    private async Task GenerateQuestionsForNodeAsync(KnowledgeNode node)
    {
        if (CurrentTree == null) return;
        IsLoading = true;
        try
        {
            var types = new[] { QuestionType.Choice, QuestionType.FillBlank, QuestionType.ShortAnswer };
            var questions = await _aiService.GenerateQuestionsAsync(node, types);
            CurrentQuestions = new ObservableCollection<ExampleQuestion>(questions);
            if (CurrentQuestions.Count > 0) CurrentQuestion = CurrentQuestions[0];
        }
        catch { CurrentQuestions = []; }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private async Task SubmitAnswerAsync()
    {
        if (CurrentQuestion == null || string.IsNullOrWhiteSpace(UserAnswer)) return;
        IsLoading = true;
        try
        {
            FeedbackText = await _aiService.JudgeAnswerAsync(CurrentQuestion, UserAnswer);
            ShowFeedback = true;
        }
        catch (Exception ex) { FeedbackText = $"Judge failed: {ex.Message}"; }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private void NextQuestion()
    {
        if (CurrentQuestions.Count == 0) return;
        var currentIndex = CurrentQuestions.IndexOf(CurrentQuestion!);
        var nextIndex = (currentIndex + 1) % CurrentQuestions.Count;
        CurrentQuestion = CurrentQuestions[nextIndex];
        UserAnswer = string.Empty;
        ShowFeedback = false;
        FeedbackText = string.Empty;
    }

    [RelayCommand]
    private void LoadTree(KnowledgeTree? tree)
    {
        if (tree == null) return;
        CurrentTree = tree;
        StatusMessage = $"已加载: {tree.Title}";
    }

    public void UpdateAIService(IAIService newService)
    {
        _aiService = newService;
    }

    private string RenderMarkdownToHtml(string markdown)
    {
        if (string.IsNullOrEmpty(markdown)) return string.Empty;
        var html = markdown.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
            .Replace("# ", "<h1>").Replace("\n## ", "</h1>\n<h2>").Replace("\n# ", "</h1>\n<h1>")
            .Replace("\n", "<br/>\n");
        return $@"<!DOCTYPE html><html><head><style>
body {{ font-family: 'Segoe UI', sans-serif; line-height: 1.6; padding: 16px; }}
h1 {{ color: #0078d4; }} h2 {{ color: #106ebe; }} h3 {{ color: #005a9e; }}
code {{ background: #f0f0f0; padding: 2px 6px; border-radius: 3px; }}
pre {{ background: #f5f5f5; padding: 12px; border-radius: 6px; overflow-x: auto; }}
</style></head><body>{html}</body></html>";
    }
}
