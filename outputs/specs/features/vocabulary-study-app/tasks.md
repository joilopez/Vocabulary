---
workflow: feature-implementation
trigger: user
date: '2026-12-04'
status: draft
inputDocuments:
  - outputs/specs/constitution.md
  - outputs/specs/features/vocabulary-study-app/spec.md
  - outputs/specs/features/vocabulary-study-app/clarifications.md
  - outputs/specs/features/vocabulary-study-app/plan.md
  - .github/skills/spec-tasks/SKILL.md
  - .github/skills/spec-tasks/resources/task-breakdown-template.md
  - .github/skills/spec-tasks/resources/test-strategy-template.md
  - .github/workflows/feature-implementation.yml
  - .github/agents/spec-orchestrator.agent.md
  - .github/instructions/output-metadata.instructions.md
  - .github/knowledge/governance/schemas/output-metadata.schema.json
  - .github/knowledge/governance/ai-disclaimer-text.md
changeHistory:
  - date: '2026-12-04'
    description: 'Initial dependency-ordered task breakdown for the approved vocabulary study app.'
    changes:
      - 'Mapped implementation and qualification tasks to the approved plan phases, functional requirements, success criteria, and clarified decisions.'
      - 'Included separate storage, list, quiz, result, accessibility, packaging, documentation, and test work.'
holisticQualityRating: not-rated
overallStatus: not-reviewed
trace_id: 9802583a-d115-4331-b0f9-41e7f9501b88
station: tasks
agent: spec-orchestrator
skill: spec-tasks
context_manifest:
  - path: outputs/specs/constitution.md
    key_facts:
      - 'Keep vocabulary and quiz rules independent of WPF and persistence, preserve canonical Unicode text, and keep learner content out of routine diagnostics.'
      - 'Use deterministic quiz-order tests, end-to-end coverage for both target languages, keyboard-operable controls, and human accessibility checks.'
  - path: outputs/specs/features/vocabulary-study-app/spec.md
    key_facts:
      - 'FR-003–FR-009 require an explicit English/French choice, one translation per Spanish term, Terminar, all pairs in a randomized quiz, and both directions.'
      - 'FR-010–FR-016 and SC-003–SC-006 cover evaluation, complete mistake records, durable vocabulary/results, Unicode preservation, and accessibility.'
      - 'The UI accessibility baseline is WCAG 2.2 AA; automated evidence alone cannot certify conformance.'
  - path: outputs/specs/features/vocabulary-study-app/clarifications.md
    key_facts:
      - 'Windows 11 portable distribution, offline operation, and no special signing or managed-device requirement are confirmed.'
      - 'Persist vocabulary and completed results across unexpected closure; an active quiz need not be recovered.'
      - 'Retain results without a limit; allow single-result deletion and history reset while preserving vocabulary; accept case, accent, punctuation, and whitespace variations.'
  - path: outputs/specs/features/vocabulary-study-app/plan.md
    key_facts:
      - 'The approved stack is C#/.NET 10 LTS, WPF, Microsoft.Data.Sqlite with bundled SQLite, and xUnit; application operation remains local/offline.'
      - 'The portable unit is the executable plus a sibling data directory; use versioned SQLite migrations, in-memory active quizzes, and atomic completed-result writes.'
      - 'Each saved pair yields two shuffled directional questions; normalized collisions are blocked before quiz start; completed results snapshot list and vocabulary context.'
      - 'The plan sequences foundation, persistence, multi-list entry, quiz/results, result history, and qualification/portable release as Phases 0–5.'
  - path: .github/skills/spec-tasks/SKILL.md
    key_facts:
      - 'Each task must be small, dependency ordered, testable, and typed as implementation, testing, documentation, rollout, or evidence.'
      - 'Accessibility work includes design annotations, semantic implementation, keyboard/focus handling, QA scenarios, evidence capture, retest, and accepted-risk handling where applicable.'
  - path: .github/skills/spec-tasks/resources/task-breakdown-template.md
    key_facts:
      - 'The task format records type, one story or plan-phase trace, dependencies, expected files, description, acceptance criteria, and tests.'
      - 'The template requires a dependency graph and a phase summary with task and blocker counts.'
  - path: .github/skills/spec-tasks/resources/test-strategy-template.md
    key_facts:
      - 'The test reference separates unit, integration, end-to-end, and performance verification and calls for isolated synthetic test data.'
      - 'Its example coverage percentage is a template example; the approved plan explicitly avoids an unsubstantiated blanket coverage target.'
  - path: .github/workflows/feature-implementation.yml
    key_facts:
      - 'The active tasks station requires tasks.md, traceability to the plan, tests, and applicable accessibility acceptance/design/QA/evidence work.'
      - 'The station output is tasks.md under outputs/specs/features/<feature>/; implementation and later stations are outside this task.'
  - path: .github/agents/spec-orchestrator.agent.md
    key_facts:
      - 'The workflow order is constitution, specification, clarification, plan, tasks, then quality gate; tasks cannot precede an approved plan.'
      - 'Requirements not supported by source documents must remain open or be explicitly labelled bounded assumptions rather than silently decided.'
  - path: .github/instructions/output-metadata.instructions.md
    key_facts:
      - 'New output files require feature-implementation metadata, draft status, change history, not-rated quality, and not-reviewed overall status.'
      - 'Only a reviewer assigns holistic quality and overall status; a producer must not self-certify either.'
  - path: .github/knowledge/governance/schemas/output-metadata.schema.json
    key_facts:
      - 'Required metadata includes workflow, trigger, ISO date, lifecycle status, inputDocuments, and a non-empty changeHistory.'
      - 'The schema permits additional trace_id, station, agent, skill, and context_manifest fields.'
  - path: .github/knowledge/governance/ai-disclaimer-text.md
    key_facts:
      - 'The canonical English disclaimer identifies AI assistance and direct supervision under the AI.Backbone Orchestrator Compliance framework.'
      - 'Markdown uses the AI_DISCLAIMER v1.0 marker and visible disclaimer blockquote immediately after the first H1.'
---
<!-- AI_DISCLAIMER v1.0 -->
# Task Breakdown: Vocabulary Study App

> This file has been created (totally or partially) with the assistance of artificial intelligence tools.
> All content has been generated under the direct supervision of a named individual,
> and under the AI.Backbone Orchestrator Compliance framework

**Branch**: `vocabulary-study-app` | **Date**: 2026-12-04  
**Spec**: [spec.md](spec.md) | **Plan**: [plan.md](plan.md)

## Task conventions and approved boundaries

- Each task maps to one implementation-plan phase. Requirement references identify the acceptance scope; `FR`/`SC` identifiers refer to the specification.
- Task types use the station taxonomy: **implementation**, **testing**, **documentation**, **rollout**, or **evidence**.
- The approved .NET/WPF/SQLite stack, Windows 11 target, sibling `data` directory, local/offline boundary, normalization categories, and result-deletion scope are not reopened as product decisions. Verify them and implement them as recorded.
- Where the plan leaves bounded detail (for example, exact Unicode punctuation categories, normalized-collision presentation, DB schema details, or available DEP assets), select and document a consistent implementation policy without changing observable approved behavior. Do not invent list deletion, list renaming, cloud services, numeric performance targets, or accessibility certification.
- No named accessibility reviewer or numeric performance threshold is specified. Assign the reviewer before qualification; measure representative Windows 11 performance and agree thresholds before release.

## Phase 0 — Validate the desktop foundation

### TASK-001: Verify approved toolchain and local dependency boundary

- **Type**: implementation
- **Plan phase**: Phase 0 — Validate the desktop foundation
- **Requirements**: FR-001; plan Technical Context / DEP decision
- **Depends on**: none
- **Files**: Environment/build configuration and dependency inventory in the solution; exact paths established during scaffold.
- **Description**: Verify the approved C#/.NET 10 LTS, WPF, Microsoft.Data.Sqlite with bundled SQLite, and xUnit toolchain on the Windows 11 development environment. Inspect available DEP assets and select only suitable provider-neutral build/test/package checks; do not assume any specific service and do not add application runtime dependencies.
- **Acceptance Criteria**:
  - [ ] Toolchain versions and restore/build prerequisites are recorded and the approved stack is used.
  - [ ] Runtime dependency inventory contains no network-required or external application service.
  - [ ] DEP assets are either verified for the build pipeline or the provider-neutral fallback is documented; no credentials or learner content are included.
- **Tests**:
  - [ ] Restore and build the minimal approved desktop project.
  - [ ] Verify runtime dependencies are available from the local package/publish output and do not require network access during app use.

### TASK-002: Prove Windows UI and portable data-folder feasibility

- **Type**: evidence
- **Plan phase**: Phase 0 — Validate the desktop foundation
- **Requirements**: FR-001, FR-002, FR-016; SC-006; clarifications §§5–7
- **Depends on**: TASK-001
- **Files**: Disposable WPF feasibility prototype and its test/evidence notes.
- **Description**: Prototype representative native controls, Spanish labels, Unicode input, accessibility-tree inspection, offline publishing, and a writable sibling `data` directory. Confirm the executable-plus-directory portable contract and report limitations before building full flows.
- **Acceptance Criteria**:
  - [ ] Prototype launches and accepts Spanish, English, and French Unicode samples without canonical-text alteration.
  - [ ] The data directory is located beside the executable and write access is checked; an unwritable location produces an actionable Spanish error rather than silently redirecting.
  - [ ] The published prototype starts and performs a local write with network disconnected.
  - [ ] Results identify any UI Automation/accessibility-tree or portable-publish limitations for the implementation tasks.
- **Tests**:
  - [ ] Verify Unicode round-trip and sibling-folder read/write on a clean Windows 11 profile.
  - [ ] Verify launch and a local write with network unavailable.

### TASK-003: Annotate accessible UI interaction and evidence design

- **Type**: documentation
- **Plan phase**: Phase 0 — Validate the desktop foundation
- **Requirements**: NFR-U1–U2; accessibility criteria 1.3.1, 1.3.5, 1.4.3, 1.4.11, 2.1.1, 2.4.3, 2.4.6, 2.4.7, 2.5.5/2.5.8, 3.3.1–3.3.3, 4.1.2–4.1.3
- **Depends on**: TASK-002
- **Files**: UI interaction/design annotations and accessibility evidence checklist.
- **Description**: Annotate target-language choice, list selection, vocabulary/answer fields, Terminar, quiz controls, results, and destructive history actions. Specify semantic names/states, keyboard order, visible focus, validation/error association, status announcements, contrast/target-size checks, and evidence to collect. Treat EN 301 549 applicability as an owner confirmation, not an implementation assumption.
- **Acceptance Criteria**:
  - [ ] Every applicable screen/action has Spanish visible-label, accessible-name/state, keyboard, focus, validation, and feedback annotations before final UI implementation.
  - [ ] The evidence checklist records criterion, scope, status, source, responsible reviewer, and date fields.
  - [ ] A human accessibility reviewer role is identified for assignment before Phase 5; automated checks are explicitly not a substitute.
- **Tests**:
  - [ ] Design review confirms coverage of the specification's listed keyboard, form, button, status, focus, and contrast scenarios.

## Phase 1 — Foundation and persistence

### TASK-004: Scaffold modular desktop application and build checks

- **Type**: implementation
- **Plan phase**: Phase 1 — Foundation and persistence
- **Requirements**: FR-001–002; NFR-Q1, NFR-U3
- **Depends on**: TASK-003
- **Files**: Solution/projects for WPF presentation, domain/application logic, local persistence, and xUnit tests; platform-neutral build/test configuration.
- **Description**: Create the launchable Spanish-language app shell and one-way module boundaries. Keep vocabulary/quiz rules independent of WPF and SQLite. Add provider-neutral restore/build/test checks; bind provider-specific DEP assets only after verifying availability.
- **Acceptance Criteria**:
  - [ ] App shell launches as a Windows desktop application with Spanish user-facing text.
  - [ ] Presentation, domain/application, and persistence dependencies are separated without circular references.
  - [ ] Build/test checks can run without adding a network-connected app service or external runtime dependency.
- **Tests**:
  - [ ] Build the solution and run an initial isolated xUnit smoke test.
  - [ ] Verify module dependency direction and that diagnostics contain no learner vocabulary or answer data.

### TASK-005: Implement versioned local SQLite schema and repository boundaries

- **Type**: implementation
- **Plan phase**: Phase 1 — Foundation and persistence
- **Requirements**: FR-014–016; clarifications §§2, 4; plan Data model / Transactions and resilience
- **Depends on**: TASK-004
- **Files**: SQLite schema/migrations, list/pair/result repository interfaces and adapter, persistence tests.
- **Description**: Define stable IDs and versioned SQLite tables for named lists, vocabulary pairs, completed result snapshots, and mistake attempts. Add indexes/constraints needed for ownership and paged history. Preserve original Unicode text exactly; keep result snapshots independent of future vocabulary changes.
- **Acceptance Criteria**:
  - [ ] Schema associates each pair with exactly one list and each list with one target language.
  - [ ] Result/mistake records preserve list/language and canonical vocabulary snapshots needed for historical interpretation.
  - [ ] Schema version and forward migrations are explicit; no migration silently discards user data.
- **Tests**:
  - [ ] Repository integration tests cover create/read/update of persisted records, ownership constraints, Unicode round-trip, and migrations from every supported schema version.
  - [ ] Tests use isolated disposable databases and synthetic vocabulary.

### TASK-006: Implement portable storage, recovery, and content-free errors

- **Type**: implementation
- **Plan phase**: Phase 1 — Foundation and persistence
- **Requirements**: FR-014–015; NFR-U3; clarifications §§2, 4, 6–7
- **Depends on**: TASK-005
- **Files**: Portable path/write-access service, persistence transaction handling, Spanish error mapping, recovery tests.
- **Description**: Store the database in the sibling `data` directory. Validate write access at startup and surface actionable Spanish storage/migration/recovery errors. Persist saved vocabulary changes; keep active quizzes in memory only; make completed-result plus mistake writes atomic. Diagnostics must be local and content-free.
- **Acceptance Criteria**:
  - [ ] App never silently redirects data to machine-specific storage when the portable directory is not writable.
  - [ ] A committed vocabulary change and a completed result survive app closure/reopen; incomplete result transactions do not appear as completed results.
  - [ ] Active quiz state is not persisted or restored after unexpected closure.
  - [ ] Logs/diagnostics do not include vocabulary, prompts, submitted answers, or result snapshots.
- **Tests**:
  - [ ] Close/reopen tests recover committed list/pair data and finalized results.
  - [ ] Injected write/transaction failures leave no partial completed result and expose an actionable error.
  - [ ] Force-close during an active quiz, then reopen and verify saved data remains while the quiz does not resume.

## Phase 2 — Language selection and named vocabulary lists

### TASK-007: Implement named-list creation and selection

- **Type**: implementation
- **Plan phase**: Phase 2 — Language selection and named vocabulary lists
- **Requirements**: FR-003–004; US-1; clarifications §8; plan Decision 6
- **Depends on**: TASK-006
- **Files**: List domain/application services, list selection/creation UI, persistence integration tests.
- **Description**: Support multiple independently selectable named lists. Require English or French as the target language for each list and persist that choice with the list. Do not add list deletion or rename behavior; do not let result-history controls mutate lists.
- **Acceptance Criteria**:
  - [ ] The app requires an explicit English/French choice before starting a new list; no default target is silently selected.
  - [ ] A learner can create and select multiple named lists; each list retains its own target language and pairs.
  - [ ] Selecting a list never exposes or modifies another list's pairs.
- **Tests**:
  - [ ] Unit/integration tests cover both languages, multiple lists, list selection, persistence, and isolation between lists.

### TASK-008: Implement Spanish vocabulary entry and Terminar

- **Type**: implementation
- **Plan phase**: Phase 2 — Language selection and named vocabulary lists
- **Requirements**: FR-004–006, FR-016; US-2; SC-001
- **Depends on**: TASK-007
- **Files**: Vocabulary entry UI, validation/application service, pair persistence integration tests.
- **Description**: In Spanish UI, accept exactly one Spanish term and one translation in the selected list language per pair. Persist accepted pairs as they are committed; preserve exact canonical input. `Terminar` ends entry only when at least one valid pair exists.
- **Acceptance Criteria**:
  - [ ] Spanish and selected-language fields have visible Spanish labels and clearly identify the selected language.
  - [ ] Missing or whitespace-only fields are rejected with field-specific Spanish correction guidance; invalid pairs are not saved.
  - [ ] Valid pairs persist to only the active list with Unicode text unchanged.
  - [ ] `Terminar` is enabled/accepted only with at least one valid pair; an empty list cannot start a quiz.
- **Tests**:
  - [ ] Unit and persistence tests cover blank/missing fields, valid pairs, Unicode/diacritics, and correct list ownership.
  - [ ] UI test verifies empty-list Terminar feedback and successful completion after a valid pair.

## Phase 3 — Bidirectional quiz and result capture

### TASK-009: Implement answer normalization and collision validation

- **Type**: implementation
- **Plan phase**: Phase 3 — Bidirectional quiz and result capture
- **Requirements**: FR-010, FR-016; US-3; clarifications §1; plan Decision 3 / Remaining Assumption 3
- **Depends on**: TASK-008
- **Files**: Comparison-key/answer-validation logic and unit tests.
- **Description**: Preserve canonical text and compare a separate key using invariant case handling, accent/diacritic-insensitive comparison, Unicode punctuation removal, and trimming/collapsing Unicode whitespace runs; internal spaces remain significant. Choose and document exact Unicode punctuation and language-specific letter handling (including `ñ`) consistent with the approved acceptance. Detect normalized collisions within the active list/direction and block an ambiguous quiz with a correction path.
- **Acceptance Criteria**:
  - [ ] Comparison accepts case, accents/diacritics, punctuation, and whitespace variations without altering stored/displayed canonical vocabulary.
  - [ ] Internal word boundaries remain significant (`New York` is not equivalent to `NewYork`).
  - [ ] Blank answers are rejected; ambiguous normalized answers cannot enter a quiz and produce an actionable Spanish message.
  - [ ] The exact Unicode comparison policy is recorded alongside tests without changing the user-approved behavior.
- **Tests**:
  - [ ] Deterministic unit cases cover composed/decomposed Unicode, Spanish `ñ`, French diacritics, punctuation categories, leading/trailing/repeated whitespace, internal spaces, blank input, and collisions.

### TASK-010: Generate a complete seeded randomized bidirectional quiz

- **Type**: implementation
- **Plan phase**: Phase 3 — Bidirectional quiz and result capture
- **Requirements**: FR-007–009; US-3; SC-002; NFR-T2
- **Depends on**: TASK-009
- **Files**: Quiz/question generation service and deterministic unit tests.
- **Description**: For every pair in the active list, generate one Spanish-to-target-language question and one target-language-to-Spanish question. Shuffle the complete question set through an injectable random source; ensure each quiz has exactly two questions per pair.
- **Acceptance Criteria**:
  - [ ] Every active-list pair appears exactly once in each direction and no other list's term appears.
  - [ ] Question ordering is randomized in normal use and controllable by a seed in tests.
  - [ ] Normalized answer collisions block quiz creation before the learner begins.
- **Tests**:
  - [ ] Seeded tests verify repeatable output for a fixed seed, both directions, completeness, and no pair omission/duplication.
  - [ ] Multiple-list tests verify quiz scope is limited to the selected list.

### TASK-011: Implement quiz interaction, evaluation, and live feedback

- **Type**: implementation
- **Plan phase**: Phase 3 — Bidirectional quiz and result capture
- **Requirements**: FR-009–010, FR-016; US-3; NFR-U2
- **Depends on**: TASK-010
- **Files**: Quiz screen/view-model, answer submission flow, scoring unit/UI tests.
- **Description**: Present questions one at a time in the generated order, accept answers according to TASK-009, and retain every submitted attempt for final scoring. Keep the active quiz in memory only and keep all user-facing text in Spanish.
- **Acceptance Criteria**:
  - [ ] Each question clearly indicates the prompt and answer field without exposing the answer.
  - [ ] Correct/incorrect classification matches the selected question's canonical expected term and approved comparison rules.
  - [ ] Progression reaches a single finalization point after all questions; interruption does not create a completed result.
  - [ ] Feedback and validation states are perceivable and do not rely on color alone.
- **Tests**:
  - [ ] Unit tests cover correct/incorrect answers in both directions and each comparison variation.
  - [ ] UI tests cover submission, question progression, last-question completion, and interruption without result creation.

### TASK-012: Persist complete result snapshots atomically

- **Type**: implementation
- **Plan phase**: Phase 3 — Bidirectional quiz and result capture
- **Requirements**: FR-011–015; US-4; SC-003–005; clarifications §§2, 4
- **Depends on**: TASK-011
- **Files**: Result finalization service, result/mistake persistence adapter, transaction tests.
- **Description**: On quiz finalization, compute correct and incorrect totals and persist one completed result with a snapshot of list/language and paired canonical terms. Persist one mistake record per incorrect attempt, including direction, prompt, learner response, canonical correct response, and paired terms, in the same transaction.
- **Acceptance Criteria**:
  - [ ] Correct plus incorrect totals equal the number of submitted quiz responses.
  - [ ] Every incorrect attempt appears exactly once with the complete required context; correct attempts do not appear as mistakes.
  - [ ] Result and all mistake snapshots commit together or not at all.
  - [ ] A result remains interpretable after current list/vocabulary changes or after the app restarts.
- **Tests**:
  - [ ] Unit tests verify totals and exact mistake membership for mixed correct/incorrect attempts.
  - [ ] Integration/failure-injection tests verify atomic save and historical snapshot independence.

## Phase 4 — Result history and result deletion

### TASK-013: Implement persistent, paged result history

- **Type**: implementation
- **Plan phase**: Phase 4 — Result history and result deletion
- **Requirements**: FR-015; US-4; clarifications §3; plan Data model / R4
- **Depends on**: TASK-012
- **Files**: Result-history query/service and Spanish history/results UI.
- **Description**: Display completed results and complete mistake details from snapshots. Retain all results without age/count expiry and query history through indexed, paged access instead of loading the entire history.
- **Acceptance Criteria**:
  - [ ] Reopening the app exposes all completed results and their stored list/language/mistake snapshots.
  - [ ] History is paged and ordered consistently; users can open a result and inspect every mistake.
  - [ ] No implicit expiry or count-based trimming removes a result.
- **Tests**:
  - [ ] Integration tests cover paging boundaries, stable ordering, recovery, snapshot display, and history beyond one page.

### TASK-014: Add single-result deletion and confirmed history reset

- **Type**: implementation
- **Plan phase**: Phase 4 — Result history and result deletion
- **Requirements**: clarifications §3; plan Decision 4 and Decisions 6 / R8
- **Depends on**: TASK-013
- **Files**: Result-history actions, confirmation UX, deletion/reset integration tests.
- **Description**: Provide separately labelled deletion of one selected result and reset of all result history. Require confirmation for destructive actions. Scope both operations strictly to results and mistake records; preserve every list and pair.
- **Acceptance Criteria**:
  - [ ] A confirmed single-result delete removes only that result and its associated mistake details.
  - [ ] A confirmed reset removes all results and associated mistakes without deleting, changing, or resetting any list or vocabulary.
  - [ ] Canceling either confirmation leaves all persisted data unchanged.
  - [ ] Spanish labels/messages distinguish deleting one result from resetting all history.
- **Tests**:
  - [ ] Multi-list integration tests assert byte/logical-equivalent list and pair records before and after each result operation.
  - [ ] Tests cover confirmation, cancellation, deletion boundaries, and restart after deletion/reset.

## Phase 5 — Qualification and portable release

### TASK-015: Implement annotated accessible semantics and keyboard/focus behavior

- **Type**: implementation
- **Plan phase**: Phase 5 — Qualification and portable release
- **Requirements**: NFR-U1–U2; SC-006; accessibility criteria and TASK-003 annotations
- **Depends on**: TASK-003, TASK-008, TASK-011, TASK-013, TASK-014
- **Files**: WPF views/control templates, accessibility metadata, focused UI tests.
- **Description**: Complete semantic implementation across language selection, lists, forms, quiz, results, and destructive actions, using native accessible controls or equivalent patterns. Implement visible labels, accessible names/roles/states, predictable Tab/Shift+Tab order, radio navigation, visible focus, field/error association, focus recovery, announcements, contrast, and target-size behavior.
- **Acceptance Criteria**:
  - [ ] Controls expose correct names, roles, values, required/selected states, and associated errors in the accessibility tree.
  - [ ] Keyboard-only users can complete language selection, list entry, Terminar, quiz, result review, and history actions with visible, predictable focus.
  - [ ] Validation moves focus to the first invalid field or associated error summary; status/result changes are perceivable.
  - [ ] Spanish error guidance identifies the field, issue, and correction; color is not the sole signal.
- **Tests**:
  - [ ] Automated UI Automation/accessibility checks cover labels, roles, states, error association, and focus visibility where toolable.
  - [ ] Keyboard scenarios cover Tab/Shift+Tab, arrow navigation, Space/Enter, validation recovery, and confirmation dialogs.

### TASK-016: Run automated unit, persistence, and integration qualification

- **Type**: testing
- **Plan phase**: Phase 5 — Qualification and portable release
- **Requirements**: NFR-T1–T2, NFR-U3; FR-003–016; SC-001–005
- **Depends on**: TASK-005, TASK-006, TASK-007, TASK-008, TASK-009, TASK-010, TASK-011, TASK-012, TASK-013, TASK-014
- **Files**: xUnit suites and qualification results.
- **Description**: Run all isolated automated tests for language/list invariants, validation, Unicode and normalization, seeded quiz coverage, scoring/mistakes, transactions, migrations, recovery, result history, deletion boundaries, and content-free diagnostics. Keep test data synthetic; do not adopt an arbitrary blanket coverage percentage.
- **Acceptance Criteria**:
  - [ ] Applicable unit and database integration tests pass repeatably with isolated databases.
  - [ ] Tests cover both target languages, multiple lists, both quiz directions, all result mistakes, committed-data recovery, active-quiz non-recovery, and result deletion/reset preservation.
  - [ ] No test requires a remote application service or leaks vocabulary into diagnostics.
- **Tests**:
  - [ ] Execute restore/build, static checks, unit tests, then persistence/integration tests in the documented order.
  - [ ] Rerun any failed/flaky test after root-cause correction; record remaining failures as release blockers.

### TASK-017: Verify full Windows 11 user journeys and resilience

- **Type**: testing
- **Plan phase**: Phase 5 — Qualification and portable release
- **Requirements**: SC-001–006; NFR-T3; FR-001–016; clarifications §§2–8
- **Depends on**: TASK-016
- **Files**: Windows 11 UI Automation/acceptance scenarios and execution evidence.
- **Description**: Exercise the complete app on Windows 11 for English and French, multiple named lists, pair entry, Terminar, randomized bidirectional quiz, mixed answers, result details, history, deletion/reset, close/reopen, offline operation, and interruption. Include migration and portable-folder movement/update checks.
- **Acceptance Criteria**:
  - [ ] Each target-language journey completes with exact pair ownership, both directions, correct totals, and complete mistake details.
  - [ ] Saved lists and completed results recover after closure; an active quiz does not resume.
  - [ ] Single-result deletion and history reset preserve all lists/pairs after restart.
  - [ ] Clean Windows 11 and disconnected-network runs succeed with the portable package.
- **Tests**:
  - [ ] UI Automation/acceptance evidence records OS/build, scenario, expected/actual result, and defects without copying real learner data.
  - [ ] Test migration and move/update behavior with disposable database copies and verify no data loss.

### TASK-018: Capture human accessibility and performance qualification evidence

- **Type**: evidence
- **Plan phase**: Phase 5 — Qualification and portable release
- **Requirements**: NFR-U1–U2, NFR-P1; SC-006; plan Accessibility Gates and Evidence
- **Depends on**: TASK-015, TASK-017
- **Files**: Accessibility evidence register, contrast/focus evidence, performance baseline and thresholds record.
- **Description**: Have the assigned human reviewer complete keyboard, focus, contrast, target-size, accessible-name/state, and applicable Windows screen-reader smoke tests. Collect accessibility-tree/UI Automation snippets and focus evidence. Measure startup, pair-save, quiz transitions, and paged history on representative Windows 11 hardware; agree numeric release thresholds rather than inventing them.
- **Acceptance Criteria**:
  - [ ] Every scoped accessibility criterion has status, source, scope, responsible reviewer, and date; screen-reader tool/version and test scope are recorded where applicable.
  - [ ] Automated results are reviewed by a human and are not represented as certification.
  - [ ] Performance measurements and release thresholds are agreed and recorded before release qualification.
  - [ ] EN 301 549 applicability is confirmed by the distribution/procurement owner or remains explicitly open.
- **Tests**:
  - [ ] Human keyboard run covers the complete journey, focus order/recovery, radio behavior, and Space/Enter activation.
  - [ ] Human contrast and assistive-technology checks cover the agreed supported Windows configuration.
  - [ ] Representative performance measurements include list entry, quiz progression, and paged history.

### TASK-019: Retest accessibility defects and gate accepted risks

- **Type**: evidence
- **Plan phase**: Phase 5 — Qualification and portable release
- **Requirements**: NFR-U1–U2; SC-006; plan Accessibility Gates / R5
- **Depends on**: TASK-018
- **Files**: Updated evidence register and defect/retest records.
- **Description**: Retest every failed or needs-human-review accessibility item after its implementation fix. If an issue remains, document a named accountable owner, criterion, impact, mitigation, residual risk, and explicit acceptance; without that record, the release gate remains blocked.
- **Acceptance Criteria**:
  - [ ] Every failed item has a linked fix and passing retest evidence, or an explicitly approved, owner-assigned accepted-risk record.
  - [ ] No unresolved high/critical accessibility risk is treated as accepted by automation or by the task author alone.
  - [ ] The evidence register reports Pass, Fail, Needs human review, Not applicable, or Accepted risk for each item.
- **Tests**:
  - [ ] Independent review confirms evidence links to the actual release-candidate build and retest results.

### TASK-020: Write user and maintenance documentation

- **Type**: documentation
- **Plan phase**: Phase 5 — Qualification and portable release
- **Requirements**: FR-001–016; plan Documentation discipline / rollout
- **Depends on**: TASK-014
- **Files**: User/setup guide, offline-use instructions, portable-update/data-preservation note, developer test/build notes.
- **Description**: Document Spanish-language use, target-language/list behavior, entering pairs and Terminar, quiz directions and comparison behavior, results retention/deletion/reset, recovery after closure, offline operation, sibling `data` directory handling, update/backup cautions, and build/test execution.
- **Acceptance Criteria**:
  - [ ] Instructions explain that the executable and sibling `data` directory form the portable unit and that updates must preserve the data directory.
  - [ ] Retention, deletion/reset scope, active-quiz recovery behavior, and supported Windows 11/offline target match the implementation.
  - [ ] Build/test instructions use only the selected local dependencies and verified pipeline assets.
- **Tests**:
  - [ ] Review documentation against the release-candidate behavior and verify all referenced paths/actions exist.

### TASK-021: Publish and smoke-test the portable Windows release candidate

- **Type**: rollout
- **Plan phase**: Phase 5 — Qualification and portable release
- **Requirements**: FR-001, FR-014–015; NFR-T3, NFR-P1, NFR-U1; plan Rollout and Rollback
- **Depends on**: TASK-017, TASK-019, TASK-020
- **Files**: Portable Windows 11 x64 package and release/rollback checklist.
- **Description**: Publish the application as the executable plus sibling `data` folder, run a disposable-data pilot, and verify offline use and data-preserving update/rollback instructions. Preserve a complete copy of user data before any repair or migration recovery; never perform a destructive downgrade against the only copy.
- **Acceptance Criteria**:
  - [ ] Release candidate launches on clean Windows 11 without network access or machine-specific setup and writes only to the portable data directory.
  - [ ] Pilot verifies both target languages, multiple lists, quiz/results, restart recovery, result-only delete/reset, and preservation of every list.
  - [ ] Automated gates pass and human accessibility evidence has been reviewed; unresolved issues have accountable accepted-risk records or block release.
  - [ ] Rollback checklist preserves the data directory, verifies schema compatibility, and describes recovery without destructive downgrade.
- **Tests**:
  - [ ] Repeat clean Windows 11 offline smoke journey with disposable data and verify the folder can be moved as a unit.
  - [ ] Validate the release package contains its local runtime dependencies and no required network service.

## Dependency graph

```text
TASK-001 → TASK-002 → TASK-003 → TASK-004 → TASK-005 → TASK-006
                                                    └→ TASK-007 → TASK-008 → TASK-009 → TASK-010
                                                                                └→ TASK-011 → TASK-012
                                                                                                  └→ TASK-013 → TASK-014
TASK-003 + TASK-008 + TASK-011 + TASK-013 + TASK-014 → TASK-015
TASK-005–TASK-014 → TASK-016 → TASK-017
TASK-015 + TASK-017 → TASK-018 → TASK-019
TASK-014 → TASK-020
TASK-017 + TASK-019 + TASK-020 → TASK-021
```

## Acceptance traceability

| Requirement/acceptance scope | Covered by |
|---|---|
| FR-001–003; US-1 / SC-001: desktop, Spanish UI, explicit English/French choice | TASK-001–004, TASK-007, TASK-015–017, TASK-021 |
| FR-004–006; US-2: one translation per Spanish entry, Terminar, validation, minimum one pair | TASK-007–008, TASK-015–017 |
| FR-007–010; US-3 / SC-002: all pairs, seeded randomized order, both directions, evaluation | TASK-009–011, TASK-016–017 |
| FR-011–013; US-4 / SC-003–004: totals and every complete mistake detail | TASK-011–013, TASK-016–017 |
| FR-014–016; SC-005: local recovery, canonical Unicode, persistence | TASK-002, TASK-005–006, TASK-008, TASK-012–014, TASK-016–017, TASK-021 |
| Clarifications §§1–8 / approved plan decisions: answer variations, Windows 11 portable/offline, multi-list, unbounded result history, deletion/reset preserves vocabulary, active quiz not recovered | TASK-001–002, TASK-006–014, TASK-016–017, TASK-020–021 |
| NFR-T1–T3, NFR-P1, NFR-Q1, NFR-U1–U3 / SC-006: testability, recovery, accessibility, privacy, and performance | TASK-003–006, TASK-015–021 |

## Summary

| Plan phase | Tasks | Blocked at planning | Notes |
|---|---|---:|---|
| Phase 0 — Desktop foundation | TASK-001–003 | 0 | Approved stack is verified, not reconsidered; includes accessible design annotations. |
| Phase 1 — Foundation and persistence | TASK-004–006 | 0 | Modular app, versioned SQLite, portable path, and recovery. |
| Phase 2 — Lists and entry | TASK-007–008 | 0 | Multiple named lists with fixed English/French target per list. |
| Phase 3 — Quiz and result capture | TASK-009–012 | 0 | Approved normalization, deterministic shuffle, complete scoring, atomic snapshots. |
| Phase 4 — History and result controls | TASK-013–014 | 0 | Unlimited paged history; deletion/reset cannot affect vocabulary. |
| Phase 5 — Qualification and release | TASK-015–021 | 0 | Automated and human accessibility, performance evidence, docs, offline portable package and rollback. |
| **Total** | **21** | **0** | **No product questions are reopened; bounded implementation details and release evidence are called out above.** |
