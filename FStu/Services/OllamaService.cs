// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FStu.Models;

namespace FStu.Services;

public class OllamaService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _model;

    public string ServiceName => "Ollama (本地)";

    public OllamaService(HttpClient httpClient, AppSettings? settings = null)
    {
        _httpClient = httpClient;
        _baseUrl = (settings?.OllamaBaseUrl ?? "http://localhost:11434").TrimEnd('/');
        _model = settings?.OllamaModel ?? "llama3.2";
    }

    public async Task<KnowledgeTree> GenerateFromPromptAsync(string prompt)
    {
        var requestBody = new
        {
            model = _model,
            prompt = $"请根据以下内容生成知识点结构树，以严格JSON格式返回：\n{prompt}\n\n返回格式：{{\"title\":\"知识树标题\",\"rootNodes\":[{{\"title\":\"节点标题\",\"content\":\"节点内容\",\"mermaidDiagram\":\"\",\"children\":[]}}]}}\n\n只返回JSON。",
            stream = false
        };

        var json = await SendRequestAsync(requestBody);
        return ParseKnowledgeTree(json);
    }

    public async Task<KnowledgeTree> GenerateFromPdfChunksAsync(IEnumerable<string> chunks)
    {
        var tree = new KnowledgeTree { Title = "PDF知识点树", SourceType = "PDF" };
        foreach (var chunk in chunks)
        {
            var chunkTree = await GenerateFromPromptAsync(chunk);
            foreach (var node in chunkTree.RootNodes)
                tree.RootNodes.Add(node);
        }
        return tree;
    }

    public async Task<List<ExampleQuestion>> GenerateQuestionsAsync(KnowledgeNode node, QuestionType[] types)
    {
        var typeStr = string.Join("/", types);
        var requestBody = new
        {
            model = _model,
            prompt = $"基于以下知识点生成练习题：\n标题：{node.Title}\n内容：{node.Content}\n\n题型要求：{typeStr}\n\n返回JSON数组：[{{\"type\":\"Choice|FillBlank|ShortAnswer\",\"question\":\"题目\",\"options\":[\"选项1\",\"选项2\",\"选项3\",\"选项4\"],\"answer\":\"正确答案\",\"explanation\":\"解析\",\"difficulty\":\"Easy|Medium|Hard\"}}]\n\n只返回JSON数组。",
            stream = false
        };

        var json = await SendRequestAsync(requestBody);
        return ParseQuestions(json);
    }

    public async Task<string> JudgeAnswerAsync(ExampleQuestion question, string userAnswer)
    {
        var requestBody = new
        {
            model = _model,
            prompt = $"判断以下答案：\n题目：{question.Question}\n正确答案：{question.Answer}\n用户答案：{userAnswer}\n\n返回JSON：{{\"isCorrect\":true/false,\"feedback\":\"针对用户答案的具体反馈\"}}",
            stream = false
        };

        var json = await SendRequestAsync(requestBody);
        return ParseJudgeResult(json);
    }

    private async Task<string> SendRequestAsync(object requestBody)
    {
        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var url = $"{_baseUrl}/api/generate";
        var response = await _httpClient.PostAsync(url, content);
        response.EnsureSuccessStatusCode();
        var responseJson = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseJson);
        return doc.RootElement.GetProperty("response").GetString() ?? "";
    }

    private KnowledgeTree ParseKnowledgeTree(string json)
    {
        var tree = new KnowledgeTree();
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.TryGetProperty("title", out var title)) tree.Title = title.GetString() ?? "";
            if (root.TryGetProperty("rootNodes", out var nodes))
                foreach (var node in nodes.EnumerateArray())
                    tree.RootNodes.Add(ParseNode(node, 0));
        }
        catch { }
        return tree;
    }

    private KnowledgeNode ParseNode(JsonElement element, int level)
    {
        var node = new KnowledgeNode { Level = level };
        if (element.TryGetProperty("title", out var title)) node.Title = title.GetString() ?? "";
        if (element.TryGetProperty("content", out var content)) node.Content = content.GetString() ?? "";
        if (element.TryGetProperty("mermaidDiagram", out var diagram)) node.MermaidDiagram = diagram.GetString() ?? "";
        if (element.TryGetProperty("children", out var children))
            foreach (var child in children.EnumerateArray())
                node.Children.Add(ParseNode(child, level + 1));
        return node;
    }

    private List<ExampleQuestion> ParseQuestions(string json)
    {
        var questions = new List<ExampleQuestion>();
        try
        {
            using var doc = JsonDocument.Parse(json);
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                var q = new ExampleQuestion();
                if (item.TryGetProperty("type", out var type))
                {
                    var typeStr = type.GetString() ?? "";
                    q.Type = typeStr switch { "Choice" => QuestionType.Choice, "FillBlank" => QuestionType.FillBlank, _ => QuestionType.ShortAnswer };
                }
                if (item.TryGetProperty("question", out var question)) q.Question = question.GetString() ?? "";
                if (item.TryGetProperty("answer", out var answer)) q.Answer = answer.GetString() ?? "";
                if (item.TryGetProperty("explanation", out var explanation)) q.Explanation = explanation.GetString() ?? "";
                if (item.TryGetProperty("options", out var options))
                    foreach (var opt in options.EnumerateArray())
                        q.Options.Add(opt.GetString() ?? "");
                questions.Add(q);
            }
        }
        catch { }
        return questions;
    }

    private string ParseJudgeResult(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("feedback", out var feedback))
                return feedback.GetString() ?? "";
        }
        catch { }
        return "Failed to parse judge result";
    }
}
