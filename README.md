<!-- AI_DISCLAIMER v1.0 -->
# Vocabulary Study App

> This file has been created (totally or partially) with the assistance of artificial intelligence tools.
> All content has been generated under the direct supervision of a named individual,
> and under the AI.Backbone Orchestrator Compliance framework

## Requirements

- Windows 11 x64
- .NET 10.0.404 SDK for development
- WindowsDesktop runtime 10
- Microsoft.Data.Sqlite with its bundled SQLite runtime

## Build

Build the solution with the approved local .NET toolchain:

```text
dotnet restore src/VocabularyApp.sln
dotnet build src/VocabularyApp.sln --no-restore
dotnet test src/VocabularyApp.sln --no-build
```

## Portable use

The executable and its sibling `data` directory form the portable unit. The database is
`data/vocabulary.db`. Preserve `data` during application updates and moves. The app
does not require network access and does not send learner data anywhere.
