---
workflow: feature-implementation
trigger: user
date: '2026-12-04'
status: draft
inputDocuments:
  - outputs/specs/constitution.md
  - outputs/specs/features/vocabulary-study-app/requirements-brief.md
changeHistory:
  - date: '2026-12-04'
    description: 'Initial feature specification by Spec Orchestrator'
    changes:
      - 'Defined desktop Spanish-language vocabulary entry and quiz behavior.'
      - 'Captured confirmed English/French target-language selection, bidirectional quiz flow, and persistence.'
      - 'Added testable acceptance criteria and accessibility requirements.'
holisticQualityRating: not-rated
overallStatus: not-reviewed
trace_id: 9802583a-d115-4331-b0f9-41e7f9501b88
station: specification
agent: spec-orchestrator
skill: spec-feature
context_manifest:
  - path: outputs/specs/constitution.md
    key_facts:
      - The application is greenfield and technology choices remain deferred.
      - Correct language pairing, exact vocabulary preservation, persistence, privacy, Unicode, and keyboard operability are governing principles.
      - Several implementation choices are explicitly left to downstream specification and planning.
  - path: outputs/specs/features/vocabulary-study-app/requirements-brief.md
    key_facts:
      - The requirements source is classified complete and authoritative for the stated product decisions.
      - The app is desktop, Spanish-language, and supports English or French target-language selection.
      - Entry ends with Terminar, each Spanish word has one target-language translation, quiz questions run in both directions, and vocabulary plus results persist between sessions.
  - path: .github/skills/spec-feature/SKILL.md
    key_facts:
      - A complete requirements brief must be used before specification writing.
      - Scope, stories, acceptance criteria, accessibility, and NFR expectations must be included.
      - The specification must remain implementation-neutral and distinguish confirmed requirements from assumptions.
  - path: .github/knowledge/playbooks/accessibility-governance-playbook.md
    key_facts:
      - New UI work uses WCAG 2.2 AA and, where relevant, EN 301 549 as governance baselines.
      - Component patterns require semantic, keyboard, focus, error, test, and evidence expectations.
      - Automated checks do not replace human accessibility review or manual testing.
  - path: .github/knowledge/accessibility/component-criteria/_index.yaml
    key_facts:
      - Radio selection, form input, and button catalogue entries are available for the expected UI patterns.
      - Relevant component patterns must be linked and inherited into acceptance criteria.
  - path: .github/knowledge/accessibility/component-criteria/radio-group.md
    key_facts:
      - Native fieldset and legend structure support an accessible required target-language choice.
      - Arrow navigation, Tab exit, visible focus, contrast, and accessible state announcements are required.
  - path: .github/knowledge/accessibility/component-criteria/form-input.md
    key_facts:
      - Vocabulary fields require visible labels, linked validation, visible focus, and accessible error guidance.
      - Correct name, role, value, required state, and format hints must be programmatically exposed.
  - path: .github/knowledge/accessibility/component-criteria/button.md
    key_facts:
      - Native buttons provide accessible names, keyboard activation, focus, state, and target-size behavior.
      - The Terminar action and quiz actions require visible labels and keyboard operability.
---
<!-- AI_DISCLAIMER v1.0 -->
# Feature Specification: Vocabulary Study App

> This file has been created (totally or partially) with the assistance of artificial intelligence tools.
> All content has been generated under the direct supervision of a named individual,
> and under the AI.Backbone Orchestrator Compliance framework

**Feature Branch**: `vocabulary-study-app`
**Created**: 2026-12-04
**Status**: Draft
**Input**: User-confirmed requirements recorded in the complete requirements brief

**has_screens**: true
**has_batches**: false
**has_notifications**: false

## Summary

The application helps a Spanish-speaking learner study English or French vocabulary on desktop. It starts by requiring the learner to select a target language, provides a Spanish-interface workflow for entering Spanish words and exactly one target-language translation each, ends entry through a `Terminar` button, and presents a randomized quiz in both learning directions. It scores the quiz, reports every mistake with the prompt and canonical correct paired text, and preserves vocabulary and results between sessions.

## Scope

### In Scope

- Desktop application interface in Spanish.
- Startup selection of English or French as the only target-language options.
- Entry of one Spanish word and one translation in the selected target language per vocabulary pair.
- Explicit completion of vocabulary entry with a button labelled `Terminar`.
- Randomized quiz question order containing all entered pairs.
- Quiz questions in both Spanish-to-target-language and target-language-to-Spanish directions.
- Correct/incorrect answer evaluation and final correct/incorrect totals.
- Complete mistake reporting with prompt, learner response, correct response, and paired Spanish/target-language text.
- Persistence of entered vocabulary and quiz results across application sessions.
- Accessibility behavior for language selection, text entry, quiz actions, feedback, and results.

### Out of Scope

- Target languages other than English and French.
- Automatic translation, dictionary lookup, or automatic vocabulary generation.
- Audio, pronunciation, images, gamification, or spaced-repetition scheduling.
- Accounts, authentication, synchronization, import/export, or cross-user sharing.
- Server-backed storage or external data services unless approved in a later decision.

## User Scenarios & Testing *(mandatory)*

### User Story 1 — Select the Study Language (Priority: P1)

The learner opens the app and selects English or French before vocabulary entry begins. The interface remains in Spanish and the selected language determines the translation side of every entry and quiz prompt.

**Why this priority**: Language selection establishes all vocabulary and quiz behavior.

**Independent Test**: Verify that both choices are shown, neither proceeds as the default, the choice is reflected in Spanish-labelled entry fields, and each selection can be completed end to end.

**Acceptance Scenarios**:

1. **Given** the app has launched, **When** no target language is selected, **Then** the app does not start vocabulary entry.
2. **Given** the startup screen is displayed in Spanish, **When** the learner selects English or French, **Then** the app proceeds to entry with that target language clearly indicated.
3. **Given** a target language is selected, **When** the learner enters or quizzes a pair, **Then** the selected language remains the target language for the entire session.

### User Story 2 — Enter and Complete a Vocabulary Set (Priority: P1)

The learner adds Spanish words and exactly one translation in the selected target language. The learner uses `Terminar` only when ready to stop entry.

**Why this priority**: Complete vocabulary entry is required before a quiz can begin.

**Independent Test**: Enter a set containing multiple pairs, remove or correct invalid entries if validation applies, select `Terminar`, and verify the quiz uses exactly those pairs.

**Acceptance Scenarios**:

1. **Given** vocabulary entry is active, **When** the learner supplies a Spanish word and one selected-language translation, **Then** the pair is retained as a study item.
2. **Given** entry contains at least one valid pair, **When** the learner selects `Terminar`, **Then** entry is completed and the quiz can start.
3. **Given** entry has no valid pair, **When** the learner attempts to select `Terminar`, **Then** the app explains that at least one pair is required and does not start a quiz.
4. **Given** an entry is incomplete or invalid, **When** it is submitted, **Then** the app identifies the affected field and provides a correction-oriented Spanish message.

### User Story 3 — Take a Randomized Bidirectional Quiz (Priority: P1)

The learner answers all entered pairs in a randomized question order. A quiz includes Spanish-to-target-language questions and target-language-to-Spanish questions.

**Why this priority**: Bidirectional practice is the core learning outcome.

**Independent Test**: Create a known set and verify that every pair appears in both directions, questions are randomized, answers are accepted and scored, and no pair or direction is omitted.

**Acceptance Scenarios**:

1. **Given** entry is complete, **When** the quiz starts, **Then** the app presents a randomized order and both supported question directions.
2. **Given** a Spanish prompt is shown, **When** the learner answers in the selected target language, **Then** the response is compared with that pair's single entered translation.
3. **Given** a target-language prompt is shown, **When** the learner answers in Spanish, **Then** the response is compared with that pair's entered Spanish word.
4. **Given** a quiz response is submitted, **When** it matches the corresponding entered text, **Then** the response is scored correct.
5. **Given** a quiz response differs from the corresponding entered text under the selected comparison rules, **Then** the response is scored incorrect and retained for mistake reporting.

### User Story 4 — Review Results and Retain Progress (Priority: P2)

At the end of the quiz, the learner sees correct and incorrect totals and every mistaken question with enough context to identify and correct the error.

**Why this priority**: Accurate feedback and persistence make repeated study useful.

**Independent Test**: Deliberately answer known questions correctly and incorrectly, finish the quiz, verify totals and a complete mistake report, then close and reopen the app.

**Acceptance Scenarios**:

1. **Given** the quiz is complete, **When** results are shown, **Then** the app displays the number of correct answers and the number of incorrect answers.
2. **Given** one or more answers were incorrect, **When** results are shown, **Then** every incorrect question is listed once per attempted answer with the prompt, learner response, correct answer, and corresponding paired word.
3. **Given** vocabulary or quiz results exist, **When** the app is closed and reopened, **Then** the vocabulary and available quiz results remain available.
4. **Given** no prior persisted data exists, **When** the app opens, **Then** it presents the normal startup language-selection flow without an error.

## Edge Cases

- An entry contains only whitespace or an omitted Spanish word or target-language translation.
- The learner attempts to finish entry with no valid vocabulary pairs.
- Unicode letters or diacritics are entered, including Spanish `ñ`, accent marks, French cedillas and accents, or English punctuation.
- The learner repeatedly answers the same or differently worded prompts.
- The app closes during entry, during a quiz, or after results are shown.
- A quiz has more than one pair, and each pair must appear in both directions without silently omitting a direction.
- A learner response differs in capitalization, accents, punctuation, or surrounding whitespace; exact comparison rules are a bounded technical decision for implementation.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The system MUST run as a desktop application.
- **FR-002**: The system MUST present all user-facing interface text in Spanish.
- **FR-003**: At startup, the system MUST require selection of English or French as the target language.
- **FR-004**: The system MUST associate each Spanish word with exactly one translation in the selected target language.
- **FR-005**: The system MUST allow the learner to enter vocabulary pairs and explicitly finish entry with a button labelled `Terminar`.
- **FR-006**: The system MUST prevent quiz start when no valid vocabulary pair exists.
- **FR-007**: The system MUST construct the quiz from all entered vocabulary pairs.
- **FR-008**: The system MUST randomize quiz question order.
- **FR-009**: The system MUST present questions in both Spanish-to-target-language and target-language-to-Spanish directions.
- **FR-010**: The system MUST classify each submitted answer as correct or incorrect against the corresponding entered text.
- **FR-011**: The system MUST display the number of correct answers and the number of incorrect answers after the quiz.
- **FR-012**: The system MUST include every incorrect attempted answer in the result detail.
- **FR-013**: Each mistake record MUST identify the prompt, learner response, correct response, and corresponding paired Spanish and target-language text.
- **FR-014**: The system MUST preserve entered vocabulary between application sessions.
- **FR-015**: The system MUST preserve quiz results between application sessions.
- **FR-016**: The system MUST preserve entered Unicode characters and diacritics without silently altering canonical vocabulary text.

### Key Entities

- **Vocabulary Pair**: One Spanish word, one translation in the selected target language, and the session language selection that establishes the pair's direction.
- **Quiz Question**: A prompt, expected answer, direction, and association to exactly one vocabulary pair.
- **Quiz Attempt**: A learner response associated with a quiz question and classified as correct or incorrect.
- **Quiz Result**: Correct-answer total, incorrect-answer total, and the complete set of incorrect attempt records.
- **Persistence Record**: Locally available vocabulary and quiz-result data retained across sessions.

### Non-Functional Requirements *(Constitution-Mandated)*

- **NFR-T1**: Automated tests MUST cover language selection, pair entry, both quiz directions, answer evaluation, totals, mistake completeness, Unicode preservation, and persistence.
- **NFR-T2**: Automated tests MUST include repeatable quiz-order verification without depending on uncontrolled randomness.
- **NFR-T3**: An end-to-end acceptance journey MUST cover both target-language choices, entry, `Terminar`, the bidirectional quiz, results, and reopening the application.
- **NFR-P1**: Vocabulary entry, quiz progression, and result display MUST remain responsive on the agreed desktop target. Specific thresholds will be established during planning.
- **NFR-Q1**: The implementation MUST keep language-selection, vocabulary, quiz, scoring, reporting, and persistence responsibilities separable and testable.
- **NFR-U1**: The application MUST meet the WCAG 2.2 AA baseline for applicable desktop UI content and interactions.
- **NFR-U2**: The interface MUST retain readable Spanish labels, visible focus, keyboard operability, meaningful error feedback, and sufficient contrast in supported desktop states.
- **NFR-U3**: Persistence and operational diagnostics MUST NOT expose learner-entered vocabulary or quiz answers in routine logs or analytics.

## Accessibility

**Intake classification**: New project / new desktop user interface.

**Baseline**: WCAG 2.2 AA. EN 301 549 is relevant to procurement or public-sector distribution only; applicability must be confirmed when distribution or contracting obligations are known.

**Component patterns**:

- Target-language selection: `.github/knowledge/accessibility/component-criteria/radio-group.md`
- Vocabulary and answer fields: `.github/knowledge/accessibility/component-criteria/form-input.md`
- `Terminar` and quiz/result actions: `.github/knowledge/accessibility/component-criteria/button.md`

**Relevant criteria**:

- 1.3.1, 1.3.5, 1.4.3, 1.4.11, 2.1.1, 2.4.3, 2.4.6, 2.4.7, 2.5.5/2.5.8, 3.3.1, 3.3.2, 3.3.3, 4.1.2, and 4.1.3.

**Keyboard and focus**:

- The target-language choice MUST use a native, labelled single-selection pattern requiring an explicit choice.
- Tab and Shift+Tab MUST move between fields and actions in a predictable order.
- Native radio, text-input, and button semantics MUST be used or an equivalent accessible desktop pattern MUST provide the same behavior.
- Focus MUST be visible and remain predictable after actions; validation focus MUST move to the first invalid field or an associated error summary.
- `Terminar` MUST activate with Space or Enter and MUST provide the appropriate completion feedback.

**Semantics and content**:

- All fields require Spanish visible labels, not placeholder-only labels.
- Required language selection and missing/invalid vocabulary fields require programmatic and visible states.
- Errors identify the field, the problem, and a correction, and are not communicated by colour alone.
- Results and mistake details require clear headings and accessible text; state changes must be announced or otherwise perceivable.

**Test scenarios**:

- `TS-A11Y-RADIO-GROUP-001` and `TS-A11Y-RADIO-GROUP-002`: language-selection structure and keyboard navigation.
- `TS-A11Y-FORM-INPUT-001` and `TS-A11Y-FORM-INPUT-003`: field labels, validation, error association, and recovery.
- `TS-A11Y-BUTTON-001`, `TS-A11Y-BUTTON-002`, and `TS-A11Y-BUTTON-006`: Space/Enter activation, visible focus, and target size.

**Evidence expectations**:

- Automated accessibility results, keyboard pass notes, focus screenshots, contrast measurements, DOM or accessibility-tree snippets, and manual screen-reader smoke-test evidence where an assistive-technology stack applies.
- Evidence MUST record scope, criterion, status, source, responsible reviewer, and date.

**Human review**:

- Human keyboard and assistive-technology validation remains mandatory.
- Human review is required for WCAG/EN applicability, final accessibility evidence, and any accepted risk.
- AI or automated results alone MUST NOT certify compliance.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% of test sessions can select English or French, enter at least one valid pair, and complete the quiz.
- **SC-002**: 100% of entered pairs produce both a Spanish-to-target-language question and a target-language-to-Spanish question.
- **SC-003**: Final totals equal the submitted correct and incorrect response counts for every completed quiz.
- **SC-004**: A test that records every incorrect response shows one complete mistake record for each mistaken attempt, with no omitted mistake.
- **SC-005**: 100% of entered vocabulary and quiz results in a persistence test are available after app restart.
- **SC-006**: The complete scoped accessibility keyboard, text-input, error, focus, contrast, and screen-reader smoke tests pass or are documented with accountable accepted-risk decisions.

## Resolved Requirements and Assumptions

The following product decisions are confirmed by the complete requirements brief and are not assumptions:

- The app is desktop.
- The interface is in Spanish.
- Entry ends with `Terminar`.
- The quiz is randomized and bidirectional.
- Each Spanish word has one target-language translation.
- Vocabulary and quiz results persist between sessions.
- English and French are the only target-language choices.

The following bounded technical choices require downstream specification or implementation decisions and remain open rather than being silently resolved:

- Exact answer-comparison normalization for capitalization, accents, punctuation, and surrounding whitespace.
- Persistence mechanism, retained result scope, and retention/deletion behavior.
- Desktop operating-system, windowing, deployment, and offline behavior.
