// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Threading.Tasks;
using FStu.Models;

namespace FStu.Services;

public interface IStorageService
{
    Task SaveKnowledgeTreeAsync(KnowledgeTree tree);
    Task<KnowledgeTree?> LoadKnowledgeTreeAsync(string id);
    Task<IEnumerable<KnowledgeTree>> GetAllKnowledgeTreesAsync();
    Task SaveWrongQuestionAsync(WrongQuestion wrong);
    Task<IEnumerable<WrongQuestion>> GetWrongQuestionsAsync(string treeId);
    Task DeleteWrongQuestionAsync(string id);
}
