---
workflow: feature-implementation
trigger: quality-validation/security-dast
trace_id: 9802583a-d115-4331-b0f9-41e7f9501b88
station: quality-validation/security-dast
agent: quality-validator
skill: security-scan
date: '2026-12-04'
status: draft
inputDocuments:
  - src/VocabularyApp/VocabularyApp.csproj
  - src/VocabularyApp/App.xaml
  - src/VocabularyApp/App.xaml.cs
  - src/VocabularyApp/MainWindow.xaml
  - src/VocabularyApp/MainWindow.xaml.cs
  - src/VocabularyApp/SQLiteRepository.cs
  - src/VocabularyApp/Domain.cs
  - src/VocabularyApp/bin/Debug/net10.0-windows/VocabularyApp.exe
  - src/VocabularyApp/bin/Debug/net10.0-windows/VocabularyApp.runtimeconfig.json
  - .github/agents/quality-validator.agent.md
  - .github/skills/security-scan/SKILL.md
  - .github/workflows/quality-validation.yml
  - .github/instructions/output-metadata.instructions.md
  - .github/knowledge/governance/schemas/output-metadata.schema.json
  - .github/knowledge/governance/ai-disclaimer-text.md
changeHistory:
  - date: '2026-12-04'
    description: 'Initial DAST applicability assessment'
    changes:
      - 'Confirmed the application is a WPF desktop executable with no identified web target'
      - 'Inspected local source and build evidence for network listeners, HTTP clients, and HTTP endpoints'
      - 'Recorded DAST tooling and target reachability limitations'
holisticQualityRating: not-rated
overallStatus: not-reviewed
sensitivity: internal
---
<!-- AI_DISCLAIMER v1.0 -->
# Security DAST Report

> This file has been created (totally or partially) with the assistance of artificial intelligence tools.
> All content has been generated under the direct supervision of a named individual,
> and under the AI.Backbone Orchestrator Compliance framework

- **Target**: `C:\Vocabulary\src\VocabularyApp`
- **Application type**: Offline WPF desktop application
- **Tool**: OWASP ZAP — unavailable
- **Status**: skipped
- **Summary**: DAST is not applicable to the identified implementation because no runtime HTTP target or network listener is present in local evidence.

## DAST applicability

DAST normally requires a running HTTP application and an approved scanner target. This application is a `WinExe` WPF application built for `net10.0-windows`, with `StartupUri="MainWindow.xaml"`. No web host or service endpoint is declared in the reviewed project.

Therefore, no live DAST scan was performed and this report makes no claim of a live ZAP result.

## Local exposure assessment

| Check | Local evidence | Result |
|---|---|---|
| Network listener | No `HttpListener`, `TcpListener`, `UdpClient`, Kestrel/WebHost, socket server, or pipe server implementation found in project source | No listener identified |
| HTTP endpoint | No ASP.NET controllers, routes, web-host startup, or URL bindings found | No HTTP endpoint identified |
| HTTP client | No `HttpClient`, web-socket client, or runtime HTTP URL usage found in project source | No outbound HTTP path identified |
| Runtime data | Persistence uses a local SQLite database under `AppContext.BaseDirectory\data\vocabulary.db` | Local-only storage identified |
| UI surface | WPF `MainWindow` provides vocabulary and quiz controls | Desktop UI only |
| Launchable artifact | `VocabularyApp.exe` and `VocabularyApp.runtimeconfig.json` exist; the executable is 162304 bytes and the DLL is 43520 bytes | Artifact present; successful GUI launch not demonstrated |

The `https://api.nuget.org/v3/index.json` entry appears only in NuGet restore metadata and is not evidence of application runtime network access.

## Tool availability

- No OWASP ZAP adapter (`adapters/owasp-zap.sh`) or ZAP executable was found.
- No `zap.bat`, `zap.sh`, or Java executable was available in the station shell.
- `dotnet` was not available in `PATH`, so a new build or process launch could not be independently verified.

## Runtime finding

No runtime exposure findings were identified from local source and build evidence. This is an exposure assessment, not a DAST finding result.

## Gate evaluation

- Criterion: No critical DAST findings.
- Result: **Skip / not applicable** — there is no executable web target and no approved/available ZAP scanner. The station gate remains an applicability skip, not a pass based on live scanning.
- Severity: Warning, as defined for the station.

## Open questions

- Is a web or API component outside `src/VocabularyApp` intended to be in scope for DAST?
- Is a WPF UI automation or desktop runtime-security assessment desired instead of web DAST?
- If an HTTP component is added or deployed, provide a reachable test URL, approved ZAP target configuration, and scanner availability before rerunning DAST.

## Execution notes

- No external MCP service or production data was used.
- No application process was launched; source and existing build artifacts were inspected locally.
- No source files or manifests were modified.
