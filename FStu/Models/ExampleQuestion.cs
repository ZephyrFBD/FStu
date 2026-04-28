// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;

namespace FStu.Models;

public enum QuestionType { Choice, FillBlank, ShortAnswer }
public enum Difficulty { Easy, Medium, Hard }

public class ExampleQuestion
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public QuestionType Type { get; set; }
    public string Question { get; set; } = string.Empty;
    public List<string> Options { get; set; } = [];
    public string Answer { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
    public Difficulty Difficulty { get; set; }
    public string NodeId { get; set; } = string.Empty;
}
