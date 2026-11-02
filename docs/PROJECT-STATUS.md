# Current project status and one work pathway
Updated 2 November 2026. The GitHub repository's main branch is the shared source of truth for agreed work. Preparation PRs [#1](https://github.com/jezmccole/kairos-verba-v2/pull/1), [#2](https://github.com/jezmccole/kairos-verba-v2/pull/2) and [#3](https://github.com/jezmccole/kairos-verba-v2/pull/3) are merged. Their branches and dated handovers are historical context, not separate product directions.

## Current decisions
One application: Kairos Verba v2, using Handy source imported as project-owned code at apps/verba (ADR-010). Verba v1 and MicLens are sources for selective reuse; Heidi Dictate is an external evaluator, not a dependency. The upstream/handy submodule is a source reference, not a second desktop shell. Preserve provenance and licences; do not flatten third-party references into application code merely to tidy navigation.

Clinical audio, text and prompts remain on-device (ADR-007). Current review/mode/evaluation defaults remain subject to ordinary evidence-led change assessment (ADR-009). Source preparation or a successful compile does not establish clinical safety.

## Maintained documents
| Question | Authoritative project document |
|---|---|
| What have we agreed? | [Discovery decisions](DISCOVERY-DECISIONS.md), [decision log](DECISIONS.md) and [PRD](PRD.md) |
| How will it work? | [Architecture / current TDD](ARCHITECTURE.md) and [privacy](SECURITY-PRIVACY.md) |
| What comes next? | [Roadmap](ROADMAP.md) for stages; [engineering queue](ENGINEERING-READINESS.md) for the single ordered task list |
| How do we assess it? | [Acceptance tests](ACCEPTANCE-TESTS.md) and [baseline/candidate/Heidi evaluation](EVALUATION-PLAN.md) |
| What are the risks? | [Safety file](safety/README.md); canonical hazard-register.json, readable log and DCB0160 transfer records have distinct purposes |
| What is implemented or evidenced? | [Baseline](BASELINE.md), [platform parity](PARITY.md), [evidence index](safety/EVIDENCE.md) |
| Where did material come from? | [Sources](SOURCES.md), [reconciliation](SOURCE-RECONCILIATION.md), [reference code](../reference/README.md) |

Historical docs/reference/local-clinical-dictation files preserve original source material; they are not another current PRD/TDD/roadmap. Keep all new decisions in the maintained documents above. Dated handovers record past sessions; this page and live repository evidence determine the current starting point.

## One sequence of work
1. Finish feature-level source assessment and the writable Handy source/update strategy; the foundation choice is already made.
2. Implement and verify local-processing, no-retention and review/insertion boundaries with synthetic fixtures.
3. Evaluate local ASR, conservative vocabulary and optional local transformations against independent references; use the same engineering queue and the comparator protocol, not a separate Heidi feature track.
4. Verify output modes, capture/target behaviour, accessibility and Windows/macOS differences on approved environments.
5. Prepare deployment only after evidence and required clinical/organisational review. All current controls remain proposed and risk/approval gaps remain open.

## Working practice and machine status
Begin new work from current main on an approved, tracked checkout. Use small temporary branches and PRs, then merge completed agreed work back to main; do not retain long-lived preparation branches as competing baselines. Read SESSION-START.md before changes and preserve concurrent work.

The NHS Windows parent checkout was repaired on 2 November 2026: main tracks origin/main, the parent working tree is clean at the verified shared baseline, and pulls are configured fast-forward-only. Original parent files and Git metadata are preserved in a sibling Local-Git-repair-2026-11-02 backup outside the checkout. At that date its apps/verba submodule checkout was clean at the pinned revision. Since ADR-010, apps/verba is ordinary tracked source: before the next pull there, move that folder aside (for example to ..\apps-verba-pre-import) so git can write the imported files. That's a file move only; no build, install or run; optional upstream/handy and reference/verba-v1 references are registered but not downloaded. No clinical runtime data belongs on the share.

The Mac is the primary development machine; Windows is secondary and GitHub is authoritative. Unpushed older Mac work may still arrive and remains important: preserve original branches/commits and reconcile intent against main, rather than discarding it based on age. See CONTRIBUTING.md for the handoff procedure.

Automatic clinical-safety structural checks remain enabled. Application compilation is manual-only; no application build, installation, model download, release or deployment is requested by this consolidation. Historical hosted compilation is evidence of compilation only. Comparator and clinical runtime tests remain unrun.
