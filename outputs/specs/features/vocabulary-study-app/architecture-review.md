---
workflow: feature-implementation
trigger: feature-implementation/architecture-review
date: '2026-12-04'
status: review
inputDocuments:
  - outputs/specs/features/vocabulary-study-app/spec.md
  - outputs/specs/features/vocabulary-study-app/clarifications.md
  - .github/workflows/feature-implementation.yml
  - .github/skills/architecture-guardrails/SKILL.md
  - .github/skills/architecture-guardrails/resources/monolith-guardrails.md
  - .github/agents/architecture-governance.agent.md
  - outputs/runs/feature-implementation/20261204-090244-vocabulary-study-app-9802583a/workflow-state.md
  - .github/instructions/output-metadata.instructions.md
  - .github/knowledge/governance/ai-disclaimer-text.md
  - .github/knowledge/governance/schemas/output-metadata.schema.json
changeHistory:
  - date: '2026-12-04'
    description: 'Initial architecture governance review'
    changes:
      - 'Assessed the confirmed Windows 11 portable, offline desktop requirements against monolith guardrails.'
      - 'Recorded a modular local architecture recommendation, risks, assumptions, and remaining design decisions.'
holisticQualityRating: good
overallStatus: good
trace_id: 9802583a-d115-4331-b0f9-41e7f9501b88
station: architecture-review
agent: architecture-governance
skill: architecture-guardrails
context_manifest:
  - path: outputs/specs/features/vocabulary-study-app/spec.md
    key_facts:
      - 'The app is desktop, Spanish-language, supports English/French, and quizzes every entered pair in both directions.'
      - 'The canonical vocabulary must preserve Unicode and diacritics; results include totals and a complete record for each incorrect attempt.'
      - 'The specification calls for separable, testable language-selection, vocabulary, quiz, scoring, reporting, and persistence responsibilities.'
  - path: outputs/specs/features/vocabulary-study-app/clarifications.md
    key_facts:
      - 'The minimum OS is Windows 11; distribution is portable and no special signing or managed-device policy is required.'
      - 'The app must work offline and store vocabulary plus completed results locally; an in-progress quiz need not be recovered.'
      - 'All results are retained without a time/count limit, with result deletion and history reset; answer variations in case, accents, punctuation, and whitespace are accepted.'
  - path: .github/workflows/feature-implementation.yml
    key_facts:
      - 'The architecture-review station uses only architecture-guardrails and produces architecture-review.md in the feature output directory.'
      - 'Its blocker gate requires architecture principles to be satisfied and high-risk concerns to be mitigated.'
      - 'The workflow defines the output directory and requires this station before planning; this review does not authorize later stations.'
  - path: .github/skills/architecture-guardrails/SKILL.md
    key_facts:
      - 'The review identifies architecture style and stack before selecting applicable guardrails.'
      - 'It evaluates the spec against matching resource criteria and reports violations, warnings, and recommendations.'
      - 'Monolith and stack-specific resources are distinct; a stack-specific resource is not selected when the stack is unresolved.'
  - path: .github/skills/architecture-guardrails/resources/monolith-guardrails.md
    key_facts:
      - 'The guardrails favor a modular monolith with clear module boundaries, encapsulated module interfaces, and no circular dependencies.'
      - 'They discourage premature microservices and recommend a single deployable artifact where independent deployment is unnecessary.'
      - 'They call for module-level tests and architecture tests that enforce boundaries.'
  - path: .github/agents/architecture-governance.agent.md
    key_facts:
      - 'Workflow-station reviews write architecture-review.md under the configured output directory.'
      - 'The review lens includes simplicity, maintainability, security, observability, performance, operability, compatibility, and delivery risk.'
      - 'Review work is read-only except for its own output deliverable.'
  - path: outputs/runs/feature-implementation/20261204-090244-vocabulary-study-app-9802583a/workflow-state.md
    key_facts:
      - 'The feature-implementation run is in progress with the supplied trace ID.'
      - 'Architecture-review is the only station marked running; plan and later stations are pending.'
      - 'The greenfield brownfield-context station was skipped because no existing system context applies.'
  - path: .github/instructions/output-metadata.instructions.md
    key_facts:
      - 'Every outputs/ deliverable requires workflow, trigger, date, status, inputDocuments, and changeHistory metadata.'
      - 'New output files use review lifecycle status when submitted for review.'
      - 'A reviewing agent owns the quality rating and overall-status assessment.'
  - path: .github/knowledge/governance/ai-disclaimer-text.md
    key_facts:
      - 'The canonical disclaimer is version 1.0 and requires a Markdown marker plus the supplied visible blockquote.'
      - 'The English disclaimer states the file was created with AI assistance under a named individual and AI.Backbone governance.'
  - path: .github/knowledge/governance/schemas/output-metadata.schema.json
    key_facts:
      - 'The output schema requires the six core metadata fields and permits additional properties such as trace_id and context_manifest.'
      - 'status, holisticQualityRating, and overallStatus use closed enumerations.'
      - 'Each changeHistory entry requires a date, description, and at least one change item.'
---
<!-- AI_DISCLAIMER v1.0 -->
# Architecture Review: Vocabulary Study App

> This file has been created (totally or partially) with the assistance of artificial intelligence tools.
> All content has been generated under the direct supervision of a named individual,
> and under the AI.Backbone Orchestrator Compliance framework

## Review outcome

**Gate self-check: PASS.** The confirmed requirements fit a small, single-user, offline desktop application. No high-risk architectural concern remains unmitigated. The stack and a few implementation policies remain for planning; they do not justify adding a server, accounts, or distributed services.

## Architecture assessment

| Area | Assessment |
|---|---|
| Style and deployment | Recommend a **single-process modular monolith** distributed as one portable Windows application. The stack is not specified; no stack-specific guardrail resource can yet be selected. |
| Boundaries | Separate desktop presentation, application use cases, domain rules, and local persistence behind a repository/storage interface. Keep vocabulary, quiz/scoring, result reporting, and persistence responsibilities independently testable. |
| Connectivity | Offline-first with no required network calls, account, API, or background service. Do not make quiz, storage, licensing, or startup depend on a connection. |
| Data | Recommend embedded SQLite in the portable data directory. Version the schema and use transactions for vocabulary changes and completed-result writes. Keep the active quiz in memory; persist its result atomically only on completion. |
| Platform and accessibility | Select a maintained Windows 11 desktop stack with Unicode support, keyboard operation, and an inspectable accessibility tree. Preserve the Spanish UI and verify applicable WCAG 2.2 AA criteria with automated and human checks. |

### Recommended logical design

1. **Presentation** — Spanish language selection, vocabulary entry, quiz, validation, and results; UI state must not own business rules.
2. **Application/domain** — vocabulary-set and pair invariants; quiz construction and direction; answer comparison; scoring and complete mistake records. Use an injectable seeded random source for repeatable tests.
3. **Persistence adapter** — local database/repository interface, schema migrations, and transaction boundaries. Keep file paths and SQLite details out of quiz/domain logic.

Use explicit module interfaces and prohibit circular dependencies. Do not introduce microservices, an API gateway, cloud synchronization, or a general-purpose plugin framework: none has a requirement or independent deployment need.

## Concrete recommendations

- Store canonical entered text exactly, including Unicode and diacritics. Derive a separate answer-comparison key; never normalize the saved vocabulary itself.
- Implement answer comparison with Unicode-aware, locale-independent case folding, accent-insensitive comparison, and punctuation normalization. Whitespace behavior needs the final policy recorded below. Add tests for English, French, and Spanish diacritics, composed/decomposed Unicode, punctuation, and whitespace.
- Prevent accidental ambiguity: identify entries whose normalized answers collide and provide a clear Spanish warning or correction path. Do not silently score a response against a different pair.
- Model a quiz as two direction-specific questions per vocabulary pair, then shuffle the full question list. Verify seeded order and exactly two directions per pair in tests.
- Snapshot the language and paired canonical terms needed by each completed result so later vocabulary edits do not rewrite historical reports. Store vocabulary and results as separate, independently deletable data.
- Keep the active quiz session transient. Commit completed result totals and mistake details together in one transaction; a crash before completion must not create a partial completed result. Vocabulary writes must commit independently so an app closure cannot discard already-saved pairs.
- Retain results as requested, but query history incrementally and index result dates/IDs; do not load unbounded history into memory. Deleting a result and resetting all result history should be distinct, explicit actions with confirmation and no implicit vocabulary deletion.
- Put portable data in a clearly named writable directory associated with the app bundle (recommended default: `data` beside the executable). Detect write failures and explain them in Spanish; never silently redirect to a machine-specific location that would break portability. Treat the executable and data directory as a movable unit.
- Avoid recording entered vocabulary, prompts, or answers in routine logs. Rely on normal Windows file permissions; encryption is not a stated requirement and would complicate moving the portable data.

## Risks and mitigations

| Risk | Level | Mitigation |
|---|---|---|
| Portable directory is read-only or on a restricted location; save may fail. | Medium | Check write access before use, surface an actionable Spanish error, and never claim data was saved when a transaction failed. Document supported placement. |
| Unbounded history grows over time or result queries slow down. | Medium | Index and paginate history; keep deletion/reset discoverable; add a large-history test and monitor database size without logging learning content. |
| Crash, forced shutdown, or storage error corrupts or partially saves data. | Medium | Use a transactional embedded database, commit completed results atomically, validate migrations, and test interrupted writes/reopen recovery. |
| Broad normalization makes different answers compare equal. | Medium | Keep canonical text, make comparison explicit and testable, detect normalized collisions, and confirm the whitespace policy before implementation. |
| Portable data may be lost, copied, or shared with the app folder. | Medium | State that the user is responsible for protecting/backing up the folder; use standard Windows ACLs and avoid sensitive content in logs. No sync or backup service is implied. |
| Desktop framework accessibility varies by control and platform. | Medium | Choose the stack only after confirming keyboard, focus, accessible names/states, and screen-reader support; include manual human validation in acceptance evidence. |
| Retained results refer to vocabulary later edited or deleted. | Low | Store a result-time snapshot of the pair and target language; test that history remains understandable after edits. |
| Unsigned portable binaries can trigger Windows reputation warnings. | Low | Do not bypass SmartScreen or OS protections. Signing is not a requirement, but distribution documentation may need to explain expected platform prompts. |

## Assumptions

- **A1 — User boundary:** One learner uses a local portable data set; accounts, multi-user isolation, and sharing are out of scope, consistent with the spec.
- **A2 — Writable location:** The learner can place the app bundle in a writable location. If not, the app reports the problem rather than silently changing the portability model.
- **A3 — Local privacy:** No regulated-data or encryption requirement has been identified. Protect files with Windows permissions and keep learning data out of routine diagnostics; revisit if the deployment context changes.
- **A4 — Completed-result meaning:** A result becomes durable only after all questions are answered and results are finalized. An unfinished quiz is intentionally discarded after closure.

## Remaining design decisions for planning

1. **Technology and UI framework:** Choose a supported Windows 11 stack and packaging approach based on maintenance, accessibility-tree/screen-reader quality, portable deployment, and Unicode behavior. Do not treat any stack as user-approved yet.
2. **Whitespace normalization:** Clarification requires whitespace variations to be accepted, but does not state whether internal whitespace is collapsed or removed entirely. Recommend trimming and collapsing Unicode whitespace runs; explicitly decide whether `New York` and `NewYork` should compare equal, since removing all whitespace increases false matches.
3. **Punctuation normalization:** Define whether all Unicode punctuation is ignored or only common punctuation variants; include apostrophe/hyphen cases and normalized-collision behavior in acceptance tests.
4. **Portable folder contract:** Confirm that the data directory travels with the executable when the bundle is moved and specify how users move/replace it during app updates.
5. **Deletion scope:** Define whether “delete results” means deleting one result, all results, or both. Keep vocabulary deletion/reset separate and require confirmation for destructive actions.

These are bounded implementation choices, not blockers to the recommended architecture. Planning should record the selected values and add tests before implementation.
