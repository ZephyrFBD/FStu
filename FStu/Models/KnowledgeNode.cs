// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FStu.Models;

public partial class KnowledgeNode : ObservableObject
{
    [ObservableProperty]
    private string _id = Guid.NewGuid().ToString();

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _content = string.Empty;

    [ObservableProperty]
    private string _mermaidDiagram = string.Empty;

    [ObservableProperty]
    private int _level;

    [ObservableProperty]
    private KnowledgeNode? _parent;

    [ObservableProperty]
    private ObservableCollection<KnowledgeNode> _children = [];

    [ObservableProperty]
    private bool _isExpanded;

    [ObservableProperty]
    private string _displayText = string.Empty;
}
