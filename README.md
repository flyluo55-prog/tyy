# TYY Editor

TYY Editor is a native C# document editing engine initially designed for electronic medical records (EMR).

## Goals

- Own the document model; HTML is a rendering format, not the source of truth.
- Keep the document engine independent from Blazor and browser APIs.
- Apply all document changes through validated operations and, in later phases, transactions and commands.
- Support deterministic JSON persistence and schema validation.
- Build pagination and print layout as independent subsystems.

## Technology

- .NET 8 / C# 12
- System.Text.Json
- xUnit for automated tests

## Repository layout

```text
src/
  TYY.Editor.Core/       Shared node abstractions
  TYY.Editor.Document/   EMR document model, schema and JSON serialization
tests/
  TYY.Editor.Document.Tests/
docs/
  architecture/
```

## Getting started

Install the .NET 8 SDK, then run:

```bash
dotnet restore TYYEditor.sln
dotnet build TYYEditor.sln
dotnet test TYYEditor.sln
```

Open `TYYEditor.sln` in Visual Studio.

## Current milestone

**0.1.0 — Document DOM foundation**

- Core node abstractions
- Document, section, heading, paragraph and text nodes
- Table, row and cell nodes
- Document schema validation
- JSON serialization and deserialization
- Unit tests for valid documents, invalid structures and round-tripping

## Design boundary

The document model is the canonical representation. UI components, HTML rendering, browser selection, pagination and printing must not become the persistence model.

See [Architecture](docs/architecture/overview.md) for the initial design.
