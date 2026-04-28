// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Threading.Tasks;
using FStu.Models;

namespace FStu.Services;

public interface IAIService
{
    string ServiceName { get; }
    Task<KnowledgeTree> GenerateFromPromptAsync(string prompt);
    Task<KnowledgeTree> GenerateFromPdfChunksAsync(IEnumerable<string> chunks);
    Task<List<ExampleQuestion>> GenerateQuestionsAsync(KnowledgeNode node, QuestionType[] types);
    Task<string> JudgeAnswerAsync(ExampleQuestion question, string userAnswer);
}
