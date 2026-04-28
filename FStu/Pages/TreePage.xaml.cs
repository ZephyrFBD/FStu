// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.ObjectModel;
using System.Linq;
using FStu.Models;
using FStu.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace FStu.Pages;

public sealed partial class TreePage : Page
{
    private MainViewModel? _viewModel;

    public TreePage()
    {
        InitializeComponent();
        SubmitAnswerBtn.Click += SubmitAnswerBtn_Click;
        NextQuestionBtn.Click += NextQuestionBtn_Click;
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is MainViewModel vm)
        {
            _viewModel = vm;
            UpdateTreeView();
        }
    }

    private void UpdateTreeView()
    {
        sampleTreeView.RootNodes.Clear();
        if (_viewModel?.CurrentTree == null) return;

        foreach (var node in _viewModel.CurrentTree.RootNodes)
        {
            var treeNode = CreateTreeViewNode(node);
            sampleTreeView.RootNodes.Add(treeNode);
        }
    }

    private TreeViewNode CreateTreeViewNode(KnowledgeNode node)
    {
        var treeNode = new TreeViewNode { Content = node.Title, IsExpanded = true };
        foreach (var child in node.Children)
        {
            treeNode.Children.Add(CreateTreeViewNode(child));
        }
        return treeNode;
    }

    private async void SampleTreeView_SelectionChanged(TreeView sender, TreeViewSelectionChangedEventArgs args)
    {
        if (sampleTreeView.SelectedNode != null && _viewModel != null)
        {
            var selectedTitle = sampleTreeView.SelectedNode.Content?.ToString();
            var node = FindNodeByTitle(_viewModel.CurrentTree.RootNodes, selectedTitle);
            if (node != null)
            {
                await _viewModel.SelectNodeCommand.ExecuteAsync(node);
                ContentText.Text = node.Content;
                UpdateQuestionDisplay();
            }
        }
    }

    private KnowledgeNode? FindNodeByTitle(ObservableCollection<KnowledgeNode> nodes, string? title)
    {
        foreach (var node in nodes)
        {
            if (node.Title == title) return node;
            var found = FindNodeByTitle(node.Children, title);
            if (found != null) return found;
        }
        return null;
    }

    private async void SubmitAnswerBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel?.CurrentQuestion == null) return;

        string userAnswer;
        if (_viewModel.CurrentQuestion.Type == QuestionType.Choice)
        {
            var selected = new[] { Option1, Option2, Option3, Option4 }
                .FirstOrDefault(r => r.IsChecked == true);
            userAnswer = selected?.Content?.ToString() ?? "";
        }
        else
        {
            userAnswer = AnswerInput.Text;
        }

        if (string.IsNullOrWhiteSpace(userAnswer)) return;

        _viewModel.UserAnswer = userAnswer;
        await _viewModel.SubmitAnswerCommand.ExecuteAsync(null);

        FeedbackBorder.Visibility = Visibility.Visible;
        FeedbackText.Text = _viewModel.FeedbackText;
    }

    private void NextQuestionBtn_Click(object sender, RoutedEventArgs e)
    {
        _viewModel?.NextQuestionCommand.Execute(null);
        UpdateQuestionDisplay();
    }

    private void UpdateQuestionDisplay()
    {
        if (_viewModel?.CurrentQuestion == null)
        {
            QuestionPanel.Visibility = Visibility.Collapsed;
            return;
        }

        QuestionPanel.Visibility = Visibility.Visible;
        QuestionText.Text = _viewModel.CurrentQuestion.Question;

        if (_viewModel.CurrentQuestion.Type == QuestionType.Choice)
        {
            ChoicePanel.Visibility = Visibility.Visible;
            AnswerInput.Visibility = Visibility.Collapsed;
            var options = _viewModel.CurrentQuestion.Options;
            if (options.Count >= 4)
            {
                Option1.Content = options[0];
                Option2.Content = options[1];
                Option3.Content = options[2];
                Option4.Content = options[3];
            }
        }
        else
        {
            ChoicePanel.Visibility = Visibility.Collapsed;
            AnswerInput.Visibility = Visibility.Visible;
        }

        AnswerInput.Text = "";
        FeedbackBorder.Visibility = Visibility.Collapsed;
    }
}
