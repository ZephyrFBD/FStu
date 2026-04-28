// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using FStu.Models;
using Microsoft.Data.Sqlite;

namespace FStu.Services;

public class StorageService : IStorageService
{
    private readonly string _connectionString;
    private readonly string _dbPath;

    public StorageService()
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FStu");
        Directory.CreateDirectory(folder);
        _dbPath = Path.Combine(folder, "fstu.db");
        _connectionString = $"Data Source={_dbPath}";
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS KnowledgeTrees (Id TEXT PRIMARY KEY, Title TEXT NOT NULL, CreatedAt TEXT NOT NULL, SourceType TEXT, SourceContent TEXT, TreeJson TEXT NOT NULL);
            CREATE TABLE IF NOT EXISTS WrongQuestions (Id TEXT PRIMARY KEY, TreeId TEXT NOT NULL, QuestionJson TEXT NOT NULL, UserAnswer TEXT, Timestamp TEXT NOT NULL);";
        command.ExecuteNonQuery();
    }

    public async Task SaveKnowledgeTreeAsync(KnowledgeTree tree)
    {
        var json = JsonSerializer.Serialize(tree);
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "INSERT OR REPLACE INTO KnowledgeTrees (Id, Title, CreatedAt, SourceType, SourceContent, TreeJson) VALUES ($id, $title, $createdAt, $sourceType, $sourceContent, $treeJson)";
        command.Parameters.AddWithValue("$id", tree.Id);
        command.Parameters.AddWithValue("$title", tree.Title);
        command.Parameters.AddWithValue("$createdAt", tree.CreatedAt.ToString("O"));
        command.Parameters.AddWithValue("$sourceType", tree.SourceType);
        command.Parameters.AddWithValue("$sourceContent", tree.SourceContent);
        command.Parameters.AddWithValue("$treeJson", json);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<KnowledgeTree?> LoadKnowledgeTreeAsync(string id)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT TreeJson FROM KnowledgeTrees WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        var result = await command.ExecuteScalarAsync();
        if (result is string json)
            return JsonSerializer.Deserialize<KnowledgeTree>(json);
        return null;
    }

    public async Task<IEnumerable<KnowledgeTree>> GetAllKnowledgeTreesAsync()
    {
        var trees = new List<KnowledgeTree>();
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT TreeJson FROM KnowledgeTrees ORDER BY CreatedAt DESC";
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var json = reader.GetString(0);
            var tree = JsonSerializer.Deserialize<KnowledgeTree>(json);
            if (tree != null) trees.Add(tree);
        }
        return trees;
    }

    public async Task SaveWrongQuestionAsync(WrongQuestion wrong)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "INSERT OR REPLACE INTO WrongQuestions (Id, TreeId, QuestionJson, UserAnswer, Timestamp) VALUES ($id, $treeId, $questionJson, $userAnswer, $timestamp)";
        command.Parameters.AddWithValue("$id", wrong.Id);
        command.Parameters.AddWithValue("$treeId", wrong.TreeId);
        command.Parameters.AddWithValue("$questionJson", wrong.QuestionJson);
        command.Parameters.AddWithValue("$userAnswer", wrong.UserAnswer);
        command.Parameters.AddWithValue("$timestamp", wrong.Timestamp.ToString("O"));
        await command.ExecuteNonQueryAsync();
    }

    public async Task<IEnumerable<WrongQuestion>> GetWrongQuestionsAsync(string treeId)
    {
        var questions = new List<WrongQuestion>();
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT QuestionJson, UserAnswer, Timestamp FROM WrongQuestions WHERE TreeId = $treeId ORDER BY Timestamp DESC";
        command.Parameters.AddWithValue("$treeId", treeId);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var questionJson = reader.GetString(0);
            var userAnswer = reader.GetString(1);
            var timestamp = reader.GetDateTime(2);
            questions.Add(new WrongQuestion { TreeId = treeId, QuestionJson = questionJson, UserAnswer = userAnswer, Timestamp = timestamp });
        }
        return questions;
    }

    public async Task DeleteWrongQuestionAsync(string id)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM WrongQuestions WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        await command.ExecuteNonQueryAsync();
    }
}
