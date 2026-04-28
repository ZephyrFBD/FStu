// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;

namespace FStu.Models;

public class WrongQuestion
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string TreeId { get; set; } = string.Empty;
    public string QuestionJson { get; set; } = string.Empty;
    public string UserAnswer { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
}
