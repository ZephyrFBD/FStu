// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FStu.Models;

public partial class KnowledgeTree : ObservableObject
{
    [ObservableProperty]
    private string _id = Guid.NewGuid().ToString();

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private DateTime _createdAt = DateTime.Now;

    [ObservableProperty]
    private ObservableCollection<KnowledgeNode> _rootNodes = [];

    [ObservableProperty]
    private string _sourceType = "Prompt";

    [ObservableProperty]
    private string _sourceContent = string.Empty;
}
