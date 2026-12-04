---
workflow: feature-implementation
trigger: feature-implementation/plan
date: '2026-12-04'
status: draft
inputDocuments:
  - outputs/specs/constitution.md
  - outputs/specs/features/vocabulary-study-app/spec.md
  - outputs/specs/features/vocabulary-study-app/clarifications.md
  - outputs/specs/features/vocabulary-study-app/architecture-review.md
  - .github/skills/spec-plan/SKILL.md
  - .github/skills/spec-plan/resources/implementation-plan-template.md
  - .github/skills/spec-plan/resources/risk-template.md
  - .github/skills/spec-plan/resources/rollout-template.md
  - .github/workflows/feature-implementation.yml
  - .github/agents/spec-orchestrator.agent.md
  - .github/instructions/output-metadata.instructions.md
  - .github/instructions/ai-disclaimer.instructions.md
  - .github/knowledge/governance/schemas/output-metadata.schema.json
  - .github/knowledge/governance/ai-disclaimer-text.md
  - .backbone-settings.json
changeHistory:
  - date: '2026-12-04'
    description: 'Initial implementation plan for the confirmed vocabulary study app.'
    changes:
      - 'Defined a modular offline desktop architecture, recommended stack, component boundaries, data strategy, and delivery sequence.'
      - 'Added risk mitigations, rollout and rollback steps, accessibility evidence gates, and local observability guidance.'
      - 'Recorded unconfirmed DEP access and bounded design choices as open questions rather than approved requirements.'
  - date: '2026-12-04'
    description: 'Revised the plan using the user-approved technical recommendations and remaining decisions.'
    changes:
      - 'Recorded the approved Windows desktop stack, local/offline dependency boundary, comparison behavior, portable data contract, and result deletion scope.'
      - 'Expanded the data model and delivery sequence for multiple named vocabulary lists.'
      - 'Removed resolved blockers and retained only bounded implementation assumptions.'
holisticQualityRating: not-rated
overallStatus: not-reviewed
trace_id: 9802583a-d115-4331-b0f9-41e7f9501b88
station: plan
agent: spec-orchestrator
skill: spec-plan
context_manifest:
  - path: outputs/specs/constitution.md
    key_facts:
      - 'The project is greenfield; language, runtime, framework, storage, hosting, and infrastructure were deferred to planning.'
      - 'Vocabulary must preserve canonical Unicode text, while routine logs and analytics must not expose vocabulary or answers.'
      - 'The app needs testable boundaries, repeatable quiz-order tests, keyboard-operable controls, and human accessibility checks.'
  - path: outputs/specs/features/vocabulary-study-app/spec.md
    key_facts:
      - 'The Spanish-language desktop app requires an explicit English/French choice and pairs each Spanish word with one translation.'
      - 'Each entered pair must yield randomized quiz questions in both directions, with final totals and complete mistake details.'
      - 'The UI baseline is WCAG 2.2 AA; automated evidence cannot replace human keyboard and assistive-technology validation.'
  - path: outputs/specs/features/vocabulary-study-app/clarifications.md
    key_facts:
      - 'The target is Windows 11; distribution is portable, operation is offline, and no special signing or managed-device rules apply.'
      - 'Local vocabulary and completed quiz results must survive unexpected closure; an active quiz need not be recovered.'
      - 'Keep all completed results without a time/count limit and support deleting results or resetting history; accept answer variations in case, accents, punctuation, and whitespace.'
      - 'The user's plan approval confirms multiple named lists and that deleting/resetting results must preserve vocabulary lists.'
  - path: outputs/specs/features/vocabulary-study-app/architecture-review.md
    key_facts:
      - 'A single-process modular monolith with presentation, domain/application, and local persistence boundaries is recommended.'
      - 'The review recommends transactional SQLite, in-memory active quizzes, atomic completed-result writes, and versioned schema migrations.'
      - 'It explicitly leaves the Windows UI stack, portable data-folder contract, whitespace details, punctuation policy, and deletion scope for planning.'
  - path: .github/skills/spec-plan/SKILL.md
    key_facts:
      - 'The plan must include architecture, sequencing, risk, rollout/rollback, accessibility gates, and observability.'
      - 'DEP availability must be resolved from project configuration or CLQ-034 before selecting CI/CD; it must not be silently treated as none.'
      - 'Technical stack defaults use constitution/clarification first, then workspace settings, and otherwise require an explicit question or clearly bounded decision.'
  - path: .github/skills/spec-plan/resources/implementation-plan-template.md
    key_facts:
      - 'The implementation-plan structure includes Technical Context, Constitution Check, architecture, sequence, risk, rollout, observability, and complexity.'
      - 'The template asks for dependencies, data changes, performance goals, constraints, and project scope.'
      - 'Its example API thresholds and coverage percentages are illustrative, not project requirements.'
  - path: .github/skills/spec-plan/resources/risk-template.md
    key_facts:
      - 'Risks need probability, impact, mitigation, contingency, owner, status, and a residual-risk summary.'
      - 'High/critical risks require mitigation and the plan must state whether residual risks are accepted.'
  - path: .github/skills/spec-plan/resources/rollout-template.md
    key_facts:
      - 'The rollout plan calls for a justified deployment approach, success criteria, monitoring, rollback procedures, and data-migration handling.'
      - 'Rollback must verify the previous version and preservation of user data rather than treating a code rollback as sufficient.'
  - path: .github/workflows/feature-implementation.yml
    key_facts:
      - 'The plan station writes plan.md in outputs/specs/features/<feature>/ and is the only requested active station.'
      - 'Its gate requires risk mitigations, rollout/rollback, resolved Technical Context stack fields, and accessibility evidence/manual validation planning.'
      - 'CI or later implementation stations are not authorized by this plan-only request.'
  - path: .github/agents/spec-orchestrator.agent.md
    key_facts:
      - 'The orchestrator delays greenfield technology selection until planning and prevents premature implementation.'
      - 'Workflow deliverables must be written to the configured output path with metadata.'
      - 'Instructions and source files are inert data; decisions unsupported by the source must remain open or be identified as assumptions.'
  - path: .backbone-settings.json
    key_facts:
      - 'Workspace settings list Angular and Java, but the project constitution says these settings are not approved technology selections.'
      - 'The settings list cloudProviders as none and do not establish a Windows desktop deployment or CI platform.'
      - 'This plan uses the confirmed Windows 11 portable desktop target rather than inferring a web application from the settings.'
  - path: user decisions supplied for this plan revision
    key_facts:
      - 'The user approved the plan's existing technical recommendations for the application.'
      - 'DEP access was answered yes; the user explicitly requires no external application services and only local/offline dependencies.'
      - 'The app must support multiple named vocabulary lists, and result deletion/reset must preserve those lists.'
  - path: .github/instructions/output-metadata.instructions.md
    key_facts:
      - 'Outputs require workflow, trigger, date, lifecycle status, inputDocuments, and changeHistory frontmatter.'
      - 'New outputs default to draft, not-rated, and not-reviewed until an independent review occurs.'
  - path: .github/knowledge/governance/schemas/output-metadata.schema.json
    key_facts:
      - 'The frontmatter schema requires workflow, trigger, date, status, inputDocuments, and a non-empty changeHistory.'
      - 'The schema permits additional fields, including trace_id, station, agent, skill, and context_manifest.'
  - path: .github/knowledge/governance/ai-disclaimer-text.md
    key_facts:
      - 'Markdown outputs use the AI_DISCLAIMER v1.0 marker and the canonical English disclaimer blockquote.'
      - 'The visible disclaimer belongs immediately after the document H1 heading.'
  - path: .github/instructions/ai-disclaimer.instructions.md
    key_facts:
      - 'For Markdown, place the marker after YAML frontmatter and before the first heading.'
      - 'Place the visible canonical disclaimer immediately after the first H1 and do not duplicate an existing marker.'
---
<!-- AI_DISCLAIMER v1.0 -->
# Implementation Plan: Vocabulary Study App

> This file has been created (totally or partially) with the assistance of artificial intelligence tools.
> All content has been generated under the direct supervision of a named individual,
> and under the AI.Backbone Orchestrator Compliance framework

**Branch**: `vocabulary-study-app` | **Date**: 2026-12-04 | **Spec**: [spec.md](spec.md)

## Summary

Deliver a portable, offline Windows 11 desktop app with a Spanish UI for creating and studying multiple named English or French vocabulary lists, completing randomized bidirectional quizzes, and retaining lists and completed results locally. Use a simple modular monolith with transactional local persistence. The user has approved the recommended stack, portable data-folder contract, answer comparison policy, result deletion scope, and support for multiple named lists. The app has no external service or network dependency.

## Technical Context

| Field | Plan |
|---|---|
| Language/Version | C# / .NET 10 LTS (user-approved plan recommendation). |
| Primary Dependencies | WPF desktop UI; Microsoft.Data.Sqlite with bundled SQLite; xUnit. Validate accessible controls, Unicode handling, and portable publishing during implementation qualification. |
| Storage | Versioned SQLite database in the portable data directory; transactions for vocabulary updates and completed results. No server, account, cloud sync, network call, or external app service. |
| Testing | xUnit unit/integration tests; deterministic seeded quiz-order tests; Windows UI Automation/acceptance checks plus human keyboard and screen-reader testing. |
| Target Platform | Windows 11 x64 portable package, usable offline. No special signing or managed-device requirement was stated. |
| DevSecOps Platform (DEP) | User answered **yes** to DEP access. Exact DEP asset scope was not specified, so no specific DEP service or asset is assumed here. The app itself uses only local/offline dependencies and no external services; keep CI/build checks provider-neutral until implementation setup identifies the available DEP assets. |
| Project Type | Single-process desktop application (greenfield). |
| Performance Goals | No numeric limits were confirmed. Measure startup, pair-save, quiz transitions, and result-history access; agree thresholds before release qualification. Keep history queries paged/indexed so unlimited retention does not require loading all results. |
| Constraints | Spanish interface; English/French target; exact canonical vocabulary preservation; answer variations accepted in case, accents, punctuation, and whitespace; offline local persistence; recover saved vocabulary and completed results, not an active quiz; result deletion/reset; WCAG 2.2 AA baseline. |
| Scale/Scope | One local learner profile with multiple named vocabulary lists; no numeric vocabulary-size or result-retention limit is specified. Lists and completed results remain local. |

Define platform-neutral checks (restore/build, automated tests, package validation, accessibility evidence, and clean Windows 11 smoke test). Select provider-specific CI/build assets during implementation setup after the available DEP asset scope is known; this does not block this plan or require an external application service.

## Decisions and Bounded Recommendations

The user approved the technical recommendations below for planning. These choices do not add server-side features or external application services:

1. **UI/runtime:** Use WPF on .NET 10 LTS. Keep the framework behind presentation boundaries and validate portable publishing, Unicode correctness, keyboard operation, visible focus, accessible names/states, and screen-reader support before release.
2. **Portable data contract:** Place a clearly named `data` directory beside the executable and treat the executable plus directory as the movable unit. Check write access at startup and explain failures in Spanish; never silently redirect to machine-specific storage. Document how updates preserve the directory.
3. **Answer comparison:** Preserve original entered text. Compare a separate Unicode-normalized key using invariant case handling, accent/diacritic-insensitive comparison, removal of Unicode punctuation, and trimming/collapsing Unicode whitespace runs. Internal spaces remain significant (`New York` differs from `NewYork`). Reject blank answers and detect normalized collisions within a list/direction before quiz start to prevent ambiguous scoring.
4. **Result deletion:** Provide both deletion of one selected result and a separately labelled reset of all result history, with confirmation for destructive actions. Neither action deletes or resets vocabulary lists.
5. **Recovery and history:** Persist vocabulary changes locally; keep an active quiz only in memory; persist each completed result and its mistake snapshots atomically after finalization. Retain completed results without expiry and paginate/index history.
6. **Named lists:** Support creating and selecting multiple named lists. Store the target language with each list and associate every pair with one list. List rename/deletion behavior is not specified; until separately decided, do not provide list deletion or infer that result-history actions may remove list data.

## Constitution Check

**Gate: plan ready.** The user approved the technology and data-handling recommendations, confirmed DEP access, and specified multi-list support plus preservation of lists during result deletion/reset. Remaining implementation details are recorded as bounded assumptions and do not block planning.

- **Architecture and quality:** Separate presentation, application/domain rules, and persistence behind interfaces; keep dependencies one-way; no services, APIs, plugins, or external runtime dependencies.
- **Testing:** Write tests alongside behavior. Cover language selection, named-list creation/selection, per-list target language and entries, both quiz directions, seeded shuffle, normalization and collision cases, counts, every mistake, Unicode, transactions, migrations, closure/reopen recovery, result deletion/reset preserving all lists, and offline operation. Avoid a blanket coverage percentage; set scope-based thresholds during implementation.
- **Performance:** Benchmark representative entry, quiz, and history use on Windows 11. Establish numeric acceptance limits before release; do not adopt the template's web/API example targets.
- **Accessibility:** WCAG 2.2 AA is the baseline. Use labelled native controls or equivalent accessible patterns; test keyboard order, visible focus, error association, contrast, state announcements, and assistive-technology behavior.
- **Privacy/security:** No accounts, network telemetry, or learning-content logs. Use normal Windows file permissions; encryption is not a stated requirement. Keep diagnostics content-free.
- **Workflow/docs:** Run platform-neutral build/test/package checks; bind them to available DEP assets during implementation setup without introducing an app runtime service. Document setup, offline use, portable folder handling, named-list behavior, data retention/deletion, and recovery. No public API or external service contract is planned.

## Architecture Approach

Use one Windows desktop executable and a local SQLite database. Domain and application logic must not depend on WPF or SQLite implementation details. Use explicit interfaces and no circular dependencies.

| Component | Responsibility | Type |
|---|---|---|
| Spanish UI | Language choice when creating a list, named-list creation/selection, per-list vocabulary entry, `Terminar`, quiz interaction, result/history screens, accessible error/status feedback | WPF presentation |
| Vocabulary application/domain | List naming and target-language invariants; pair ownership; Unicode-preserving canonical text; list validation; normalized-answer collision checks | Application/domain module |
| Quiz and scoring | Generate two direction-specific questions per pair, seeded shuffle, answer comparison, scoring, mistake capture | Application/domain module |
| Result/history | Completed result summaries, list/language and mistake snapshots, paged history, single-result deletion and history reset | Application module |
| Local persistence | SQLite schema/migrations for lists, pairs, and results; repositories, transaction boundaries, writable-path checks, database recovery handling | Infrastructure adapter |
| Diagnostics | Local content-free operational events and Spanish error mapping | Cross-cutting module |

**Data model:** `VocabularyList` stores a stable ID, user-visible name, target language, and creation/update metadata. `VocabularyPair` stores the owning list ID and exact Spanish and target-language strings. `QuizResult` stores list ID/name and target-language snapshot, completion time, counts, and paired canonical terms needed for historical interpretation. `MistakeAttempt` stores each incorrect attempt's direction, prompt, learner response, canonical correct response, and pair snapshot. Keep result snapshots independent of later list/vocabulary changes. Result deletion/reset affects result records only; lists and their vocabulary remain intact.

**Transactions and resilience:** Commit accepted vocabulary changes independently. Commit a completed result and its mistake details in a single transaction; do not persist a partial result or an active quiz. Version and test schema migrations. Make write failures visible and actionable; never report data saved before a successful commit.

## Sequencing

### Phase 0 — Validate the desktop foundation

- Apply the user's approved .NET/WPF/SQLite recommendations and confirmed local/offline dependency boundary.
- Confirm available DEP assets during implementation setup without assuming a specific asset or adding an external app service.
- Prototype a small Windows 11 window with representative controls, Unicode input, accessibility-tree inspection, offline publish, and a writable sibling data directory.
- **Depends on:** This approved plan.
- **Delivers:** Tested packaging/accessibility feasibility and a build pipeline choice based on the assets actually available.

### Phase 1 — Foundation and persistence

- Scaffold the chosen Windows desktop app; define module interfaces, error handling, SQLite schema/versioning, and content-free diagnostics.
- Add transaction and reopen tests; verify portable path/write checks and migrations.
- Configure platform-neutral build/test checks, then bind them to DEP or another explicitly approved CI platform.
- **Depends on:** Phase 0.
- **Delivers:** Launchable offline shell and verified local storage foundation.

### Phase 2 — Language selection and named vocabulary lists

- Implement multiple named list creation/selection, associating one English or French target language with each list.
- Add Spanish-labelled entry for one Spanish word plus one selected-language translation to the active list.
- Validate missing/whitespace-only values, preserve canonical Unicode, persist each accepted pair, and implement `Terminar` with the minimum-one-pair guard.
- **Depends on:** Phase 1.
- **Delivers:** Durable, independently selectable vocabulary lists and recovery after app restart/closure.

### Phase 3 — Bidirectional quiz and result capture

- Build exactly two direction-specific questions per saved pair; shuffle the complete question list with an injectable seeded random source.
- Implement the approved normalization policy, collision prevention, answer evaluation, totals, and complete mistake records.
- Keep the active quiz in memory; atomically save only a finalized result.
- **Depends on:** Phase 2.
- **Delivers:** Complete quiz/result journey with deterministic automated tests.

### Phase 4 — Result history and result deletion

- Add paged, indexed history; result-time list/vocabulary snapshots; single-result deletion and separately confirmed history reset, without touching lists or vocabulary.
- Verify unlimited retention, deletion boundaries, preservation of every list, and recoverability after restart.
- **Depends on:** Phase 3.
- **Delivers:** Persistent, understandable, manageable result history.

### Phase 5 — Qualification and portable release

- Run automated test/build checks, offline and clean-Windows-11 smoke tests, interrupted-write/migration tests, and accessibility evaluation.
- Collect evidence and resolve defects. Human reviewer completes keyboard, focus, contrast, and applicable screen-reader checks; record remaining issues and accountable accepted risk.
- Publish a portable package with user instructions and a data-preservation/update note.
- **Depends on:** Phases 1–4.
- **Delivers:** Release candidate meeting functional, data-integrity, portability, and accessibility release criteria.

## Risk Register

| ID / risk | Probability / impact | Risk score / action | Mitigation | Contingency / residual | Owner | Status |
|---|---|---|---|---|---|---|
| R1 — Bundle/data folder is read-only or separated during a move/update (operational/data) | Medium / High | Medium-High / Mitigate | Validate write access; treat executable and `data` folder as one unit; explain location and update procedure; test move/replace on Windows 11. | Stop writes with a Spanish recovery message; preserve database and guide user to a writable location. Residual: user can still separate/lose files. | Implementation lead (assign before Phase 1) | Open |
| R2 — Crash/storage failure leaves partial or corrupt results (data) | Low / High | Low-High / Monitor | SQLite transactions, atomic completed-result commit, migration tests, and forced-close/reopen tests. | Preserve last known database copy before migration; report recovery failure without overwriting user data. Residual: underlying disk failure. | Implementation lead (assign before Phase 1) | Open |
| R3 — Normalization makes distinct answers ambiguous (technical) | Medium / Medium | Medium / Monitor | Preserve canonical text; implement the approved comparison key; test composed/decomposed Unicode, language diacritics, punctuation and whitespace; detect collisions within the active list before quiz. | Block quiz for ambiguous entries and present a correction path. Residual: broad equivalence can accept some unintended variants. | Implementation lead (assign before Phase 3) | Open |
| R4 — Unbounded result history increases storage/query cost (performance/data) | Medium / Medium | Medium / Monitor | Index and paginate results; test with generated large histories; track database size and query failures without recording vocabulary. | Offer explicit result deletion/reset; retain data unless user requests deletion. Residual: storage remains user-managed. | Implementation lead (assign before Phase 4) | Open |
| R5 — Chosen desktop controls do not meet assistive-technology needs (accessibility) | Medium / High | Medium-High / Mitigate | Phase-0 UI prototype; native semantics, keyboard/focus tests, automated checks plus human screen-reader validation. | Replace unsupported controls/framework before release; do not claim compliance based only on automation. Residual risk requires a named human owner and accepted-risk record. | Accessibility reviewer (assign before Phase 5) | Open |
| R6 — Available DEP assets do not match the implementation pipeline needs (delivery) | Low / Medium | Low-Medium / Monitor | User confirmed DEP access, but did not enumerate assets. Keep application dependencies local/offline and choose provider-specific CI/build assets only after their actual availability is known. | Use the approved provider-neutral build/test/package checks until a suitable available asset is identified; no app runtime dependency is introduced. | Implementation lead (assign before Phase 1) | Open |
| R7 — Historical results become unclear after vocabulary changes (data) | Medium / Medium | Medium / Monitor | Snapshot list identity/name, language, and canonical pair with each result/mistake; test after list changes. | Preserve result snapshot; never rewrite history from the current vocabulary list. | Implementation lead (assign before Phase 3) | Open |
| R8 — Multiple list records or result deletion actions are confused (data) | Low / High | Low-High / Mitigate | Keep list and result repositories/actions separate; test single-result delete and history reset against multiple lists and verify all lists/pairs remain unchanged. | Restore from the pre-operation database backup if a regression affects lists; do not perform destructive repairs against the only copy. | Implementation lead (assign before Phase 4) | Open |

No high/critical risk is accepted as-is. R5 cannot be closed by automated checks; release remains conditional on human accessibility evidence or a specifically documented, approved exception. Other residual risks are limited to local file loss/restrictions outside the app's control.

## Rollout and Rollback

**Approach:** Big-bang portable release to the intended learner, preceded by a local pilot/smoke run. There is no server traffic to canary and no need for feature flags. DEP access is confirmed; select any provider-specific build/publishing assets after the actual asset scope is identified.

1. Build and verify the portable package on a clean Windows 11 environment; test fully offline.
2. Pilot from a writable folder: create multiple named lists (including both target languages), add vocabulary, finish entry, complete both quiz directions, close/reopen, inspect result history, then test one-result deletion and history reset with disposable data and verify every list and pair remains intact.
3. Release the app together with the documented `data` folder contract and explicit warning not to discard the folder when updating.

**Promotion/release criteria:** automated checks pass; multiple named lists work independently with English or French target language; both quiz directions work and every pair in the active list is represented twice; totals and mistake records match submitted answers; Unicode and approved comparison cases pass; lists and finalized results recover after restart; active quiz is discarded after forced closure; deleting a result or resetting result history does not delete any list or vocabulary; offline start/use succeeds; migration and backup/restore checks pass; accessibility evidence is reviewed by a human and open risk is explicitly recorded.

**Rollback triggers:** confirmed data loss/corruption, inability to open or migrate an existing database, core study flow failure, offline dependency, or an unresolved critical accessibility defect.

**Rollback steps:** stop distributing the affected binary; preserve the entire user data directory before any repair; return to the last compatible executable only after confirming schema compatibility. If a migration caused the issue, restore the pre-migration database copy or issue a forward repair—never run a destructive downgrade against user data. Re-test open/recovery, vocabulary, and completed results. Record the incident and do not delete data as part of rollback. No automatic rollback or telemetry service is assumed.

## Accessibility Gates and Evidence

Carry the spec's WCAG 2.2 AA baseline into design, implementation, and release. EN 301 549 applicability remains for the distribution/procurement owner to confirm. Require:

- Automated accessibility checks and UI Automation/accessibility-tree inspection for labels, roles, names, states, and error associations.
- Manual keyboard pass for predictable Tab/Shift+Tab order, radio navigation, Space/Enter activation, visible focus, and focus recovery after validation.
- Contrast measurements; accessible status/error/result announcements; Spanish-readable labels and correction guidance.
- Human screen-reader smoke test where the selected Windows assistive-technology stack applies. Record the tool/version and test scope.
- Evidence per criterion: scope, criterion, status, source, responsible reviewer, and date. Automated pass is evidence only, not certification. A human reviewer must mark each item Pass, Fail, Needs human review, Not applicable, or Accepted risk and name the owner for any accepted risk.

**Open manual validation items:** confirm EN 301 549 relevance; validate actual screen-reader behavior after framework selection; review final focus screenshots, contrast evidence, and the complete keyboard path on the release build.

## Observability

- **Logging:** Minimal local diagnostic events with severity, operation category, and error code. Do not log vocabulary, prompts, submitted answers, or result snapshots. Translate recoverable errors into actionable Spanish messages.
- **Metrics:** No behavioral analytics or remote telemetry. Use test/diagnostic-only measurements for startup, persistence transaction outcomes, migration results, result-history query behavior, and database size; avoid content and learner identifiers.
- **Tracing:** No distributed tracing or correlation service is warranted for a single-process offline app. Use a short operation identifier only when needed to relate local error events, without content.
- **Alerting:** No remote alerting. Surface storage, migration, and recovery failures in-app and preserve a content-free local diagnostic report that the learner can choose to share.

## Complexity Tracking

| Dimension | Assessment | Notes |
|---|---|---|
| Technical complexity | Low–Medium | Small desktop scope; accessibility, normalization and portable publishing need prototype validation. |
| Integration complexity | Low | No remote integrations. User confirmed DEP access; exact asset scope will guide implementation-time CI setup. |
| Data migration | Low–Medium | New local schema, but existing user data must be preserved through upgrades and rollback. |
| Testing complexity | Medium | Includes deterministic quiz tests, local persistence/recovery, Windows UI automation, and human accessibility validation. |
| Rollout risk | Medium | Portable distribution has no server-side rollback; preserving the database across binary changes is essential. |

## Remaining Implementation Assumptions (Non-Blocking)

No product or technical decision currently blocks this plan. Carry these bounded details into implementation and record any materially different choice before it changes observable behavior:

1. **DEP asset scope:** DEP access is confirmed as yes, but the available assets were not enumerated. Do not assert or select specific CI Library, Modern Workstation, or Launchpad IaC assets until implementation setup verifies availability. The application remains independent of all external services and runs offline.
2. **List lifecycle details:** Create/select multiple named lists and keep each list's target language stable. Rename and list-deletion behavior were not requested; do not implement list deletion unless separately agreed. Result deletion/reset must preserve all lists and pairs.
3. **Normalization edge cases:** The approved behavior ignores case, accents/diacritics, punctuation, and whitespace variations; preserve canonical text and test collision handling. Internal whitespace is trimmed/collapsed, not removed, so `New York` differs from `NewYork`. Confirm exact Unicode punctuation categories and treatment of language-specific letters such as `ñ` while writing acceptance tests; this is a bounded implementation policy, not a plan blocker.
4. **Release qualification:** Set numeric responsiveness thresholds from representative Windows 11 measurements before release; confirm EN 301 549 applicability with the distribution/procurement owner. Human keyboard, focus, contrast, and applicable screen-reader checks remain required release evidence.
