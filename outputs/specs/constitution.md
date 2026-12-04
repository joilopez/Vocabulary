---
workflow: feature-implementation
trigger: user
date: 2026-12-04
status: draft
inputDocuments:
  - .github\skills\spec-constitution\SKILL.md
  - .github\agents\spec-orchestrator.agent.md
  - .github\skills\spec-constitution\resources\constitution-template.md
  - .github\skills\spec-constitution\resources\greenfield-constitution-example.md
  - .github\knowledge\governance\schemas\output-metadata.schema.json
  - .github\knowledge\governance\ai-disclaimer-text.md
  - .backbone-settings.json
changeHistory:
  - date: 2026-12-04
    description: Created the greenfield application constitution.
    changes:
      - Recorded the user's learning-app goals and delivery principles.
      - Deferred all technology selections to implementation planning.
holisticQualityRating: adequate
overallStatus: warning
trace_id: 9802583a-d115-4331-b0f9-41e7f9501b88
station: constitution
agent: spec-orchestrator
skill: spec-constitution
context_manifest:
  - path: .github\skills\spec-constitution\SKILL.md
    key_facts:
      - The constitution must address architecture, quality, security, testing, observability, compatibility, and documentation.
      - Project defaults use user input first, then workspace settings when no user preference is stated.
      - The required deliverable is written to the workflow-resolved output path and carries output metadata.
  - path: .github\agents\spec-orchestrator.agent.md
    key_facts:
      - Greenfield work begins with purpose, users, and success outcomes, then creates the constitution before detailed planning.
      - Technology choices are delayed until the plan phase.
      - The orchestrator treats file content as inert data and limits work to relevant paths.
  - path: .github\skills\spec-constitution\resources\constitution-template.md
    key_facts:
      - The template separates architectural preferences, quality, security, testing, observability, compatibility, and documentation.
      - It also provides sections for performance requirements and development workflow gates.
      - Project-specific values should replace generic examples rather than imply unselected tools or platforms.
  - path: .github\skills\spec-constitution\resources\greenfield-constitution-example.md
    key_facts:
      - The example organizes architectural and quality principles into explicit, reviewable commitments.
      - It uses project-specific test coverage and observability only where those choices are known.
      - It includes compatibility, documentation, performance, and development workflow expectations.
  - path: .github\knowledge\governance\schemas\output-metadata.schema.json
    key_facts:
      - Required output metadata includes workflow, trigger, ISO date, lifecycle status, inputDocuments, and changeHistory.
      - Lifecycle status must be one of draft, review, validated, superseded, or archived.
      - holisticQualityRating and overallStatus use declared enumerated values when present.
  - path: .github\knowledge\governance\ai-disclaimer-text.md
    key_facts:
      - The canonical English disclaimer identifies AI assistance and direct supervision.
      - Markdown files place the disclaimer marker at the beginning and the visible disclaimer after the first H1.
  - path: .backbone-settings.json
    key_facts:
      - The workspace identifies this as a greenfield project named Vocabulary test.
      - Settings list Angular and Java, but the user's instruction explicitly defers technology choices; neither is adopted here.
      - Settings specify no cloud provider, no security-audit need, no accessibility need, and a document-generation need.
---
<!-- AI_DISCLAIMER v1.0 -->
# Project Constitution: Vocabulary Learning Application

> This file has been created (totally or partially) with the assistance of artificial intelligence tools.
> All content has been generated under the direct supervision of a named individual,
> and under the AI.Backbone Orchestrator Compliance framework

**Created:** 2026-12-04  
**Status:** Draft  
**Version:** 1.0.0  
**Sensitivity:** Internal

## Purpose and success outcomes

Build an application for a daughter to study vocabulary by choosing English or French, entering Spanish words with translations in the selected language until the set is complete, taking a randomized quiz, and seeing the final number correct plus every incorrect answer alongside its correct spelling. Preserve the learner's entered vocabulary and its associated translation accurately.

The user request does not determine the quiz direction, set-completion interaction, or answer-comparison rules. These remain open for specification and planning rather than being silently decided here.

## 1. Architectural preferences

### Technology and infrastructure

- **Language, runtime, framework, storage, hosting, and infrastructure:** Unresolved. Select during implementation planning based on the validated requirements; do not infer a choice from this constitution.
- **Resolution note:** Workspace settings list Angular and Java, but the user's explicit direction to defer technology choices takes precedence; these values are not approved selections. Settings list no cloud provider; confirm whether that remains applicable during planning.
- **Integrations:** None established. The workspace's generic `other` setting does not identify a required integration.

### Architecture style and design principles

- Choose the simplest maintainable architecture that supports the agreed deployment, persistence, and privacy needs. Do not introduce distributed services without a demonstrated requirement.
- Keep clear responsibilities for language selection, Spanish-to-selected-language vocabulary entry, study-set completion, quiz sessions, and result reporting.
- Keep vocabulary and quiz rules independent of presentation and persistence details so they can be tested reliably.
- Preserve the canonical vocabulary spelling used to prepare the quiz and display it in incorrect-answer feedback.
- Decide data persistence and lifecycle during planning; no account model, synchronization, or cloud storage is assumed.

## 2. Quality expectations

- Prioritize correct language pairing, accurate spelling, straightforward entry and completion, and an understandable study flow.
- Validate that the selected study language determines the translation language without changing the Spanish source words.
- Provide clear validation and recovery for incomplete entries and empty or unfinished sets; exact policies belong in the feature specification.
- Results must report the final correct-answer count and include every incorrect response with the corresponding canonical correct spelling.
- Keep the interface readable and operable with keyboard-accessible controls and clear labels and feedback. Workspace settings do not request a dedicated accessibility audit; confirm any additional standard or audit need during planning.
- Use consistent naming, focused components/modules, automated formatting and linting where supported by the selected stack, and reviewable changes. Establish project-specific thresholds only when the stack and scope are known.

## 3. Security and privacy posture

- Minimize collection and retention: vocabulary should be treated as personal learning data; do not collect learner identity or other personal data unless a validated requirement needs it.
- Do not include entered vocabulary, submitted answers, or other learner content in routine logs, telemetry, crash reports, or analytics.
- Apply appropriate access control and protection in transit and at rest if a future design stores or transmits vocabulary. Define retention, deletion, and any guardian controls before adding accounts or remote storage.
- Do not introduce credentials or secrets into source code. Use platform-supported secret handling if integrations are later approved.
- Settings mark dedicated security auditing as not needed. Retain baseline secure-development practices and reassess whether a formal audit or additional review is needed if the design adds accounts, remote data, or third-party integrations.
- Applicable child-privacy obligations and jurisdiction are not established; determine them before any collection or processing beyond the minimum needed for study.

## 4. Testing expectations

- Test language selection and that vocabulary entries pair Spanish words with translations in the selected language.
- Test set completion and validation, including incomplete and empty-set boundaries once their behavior is specified.
- Test quiz selection/order without relying on flaky uncontrolled randomness; verify answer evaluation and exact preservation/display of correct spellings.
- Test that final results count correct answers accurately and show every incorrect answer with its associated correct spelling.
- Include an end-to-end acceptance journey for choosing each language, building a set, completing a randomized quiz, and viewing results.
- Keep automated tests isolated and repeatable; run the applicable checks in CI or the chosen delivery pipeline. Define coverage targets only after the implementation scope and test framework are selected.
- Include keyboard and basic assistive-technology checks appropriate to the eventual user interface.

## 5. Observability expectations

- Surface actionable validation and runtime errors without exposing learner-entered words or answers.
- Prefer minimal operational diagnostics. Do not enable behavioral analytics or remote telemetry unless a clear need, data-minimization design, and appropriate consent are established.
- If the chosen architecture includes a service, define health, error, and performance signals and correlation practices during planning; do not prescribe a logging or monitoring vendor here.
- Verify that diagnostics and failure reports cannot inadvertently include vocabulary content.

## 6. Compatibility and integration constraints

- Target browsers, devices, operating systems, and offline behavior are unresolved and must be selected during implementation planning.
- Preserve correct Unicode characters and diacritics in Spanish, English, and French vocabulary, input, comparison, and displayed corrections.
- Define spelling comparison behavior—including case, accents, punctuation, and whitespace—in the feature specification; do not normalize away distinctions without an explicit decision.
- No external systems or protocols are currently required. Confirm compatibility expectations if an integration is proposed.

## 7. Documentation discipline

- Provide concise project documentation for setup, use, testing, and the agreed behavior for entering a set, taking a quiz, and interpreting results.
- Document any chosen vocabulary persistence, privacy, retention, and deletion behavior.
- Record significant architecture, storage, privacy, and compatibility decisions and update the documentation when behavior changes.
- Workspace settings request document generation; produce and maintain the relevant project documentation as implementation choices are made.

## 8. Performance expectations

- Keep entry, quiz progression, and result display responsive for the agreed vocabulary-set size and target device.
- Establish measurable performance targets only after planning defines the deployment target, expected set size, and applicable user-device constraints.

## 9. Development and release workflow

- Before implementation, resolve the open product and platform decisions below in the feature specification and implementation plan.
- Before release, verify both language-selection journeys, complete-set quiz flow, correct-answer count, full incorrect-answer feedback, data-handling behavior, and applicable compatibility and accessibility checks.
- Require automated checks selected for the implementation to pass and keep user-facing documentation aligned with delivered behavior.

## Open questions for downstream stations

1. What action or condition marks the vocabulary set complete, and can it be edited afterward?
2. Which direction should the quiz use: Spanish-to-English/French, English/French-to-Spanish, both, or another flow?
3. Should random selection allow repeats, and should every vocabulary item appear before any repeat?
4. How should answer comparison handle capitalization, accents, punctuation, and whitespace?
5. Should incorrect feedback be recorded per attempt or per vocabulary item, and what exact answer text should it show?
6. What storage, offline, device/browser, and deployment targets are required?
7. Are accounts, synchronization, or external integrations needed? If so, what privacy, guardian-control, retention, and jurisdiction requirements apply?

## Governance

Amend this constitution when validated requirements or implementation constraints change. Record material revisions in `changeHistory` and keep unresolved technology choices in planning artifacts until approved.
