# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

FStu is an AI-powered knowledge organization WinUI 3 desktop application. Users input Prompts or PDFs (500+ pages), and AI generates a hierarchical knowledge tree with explanations, Mermaid diagrams, and practice questions with AI feedback.

**Repository**: https://github.com/ZephyrFBD/FStu.git

## Build Commands

```bash
# Debug build
dotnet build FStu/FStu.csproj

# Run the application
dotnet run --project FStu/FStu.csproj

# Publish release
dotnet publish -c Release -r win-x64
```

## Architecture

**Pattern**: MVVM with CommunityToolkit.Mvvm, dependency injection via Microsoft.Extensions.DependencyInjection.

**Service Layer**:
- `IAIService` — Abstraction for AI backends (Ollama, OpenAI, Claude)
- `IStorageService` — SQLite persistence for knowledge trees and wrong questions
- `OllamaService` — Default local implementation using HTTP to localhost:11434

**Data Models**:
- `KnowledgeTree` — RootNodes collection with metadata (title, source, created date)
- `KnowledgeNode` — Hierarchical nodes with Title, Content, Children, MermaidDiagram, DisplayText
- `ExampleQuestion` — QuestionType (Choice/FillBlank/ShortAnswer), Options, Answer, Explanation
- `WrongQuestion` —错题本 storage

**UI Layout** (MainWindow.xaml):
- Left panel (280px): Prompt input, PDF upload, saved trees list
- Right panel: Knowledge tree (ListView), content display, question panel with choice/fill-blank/short-answer support

**Known Issues**:
- TreeView with HierarchicalDataTemplate causes XamlCompiler MSB3073 error — use ListView with flattened tree instead
- WebView2 package version must match WindowsAppSDK dependency (1.0.3179.45) — do not add as separate package

## Key Files

| File | Purpose |
|------|---------|
| `FStu/MainWindow.xaml` | Main UI layout (three-column) |
| `FStu/MainWindow.xaml.cs` | UI event wiring, ViewModel binding |
| `FStu/ViewModels/MainViewModel.cs` | Main state management with RelayCommands |
| `FStu/Services/OllamaService.cs` | Ollama API integration |
| `FStu/Services/StorageService.cs` | SQLite persistence |
| `FStu/Models/KnowledgeNode.cs` | Tree node model |
| `FStu/Models/KnowledgeTree.cs` | Tree root model |

## Target Framework

`net8.0-windows10.0.19041.0` (Windows 10 19041+)
