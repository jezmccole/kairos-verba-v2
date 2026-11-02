# Engineering work queue
Status, 2 November 2026: consolidated on main; Handy source imported into apps/verba (ADR-010), clinical adaptations remain pending. This is the single detailed engineering queue, linked from PROJECT-STATUS.md.

| Order | Work item | Completion evidence |
|---|---|---|
| 1 | Complete feature-level source comparison including selected MicLens snapshot, release/main differences and staff discovery; retain the selected Handy foundation | Versioned integration evidence matrix against the already selected Handy baseline |
| 2 | Establish project-owned writable source and upstream update strategy for apps/verba, preserving notices/history | Done for source/update strategy: ADR-010, apps/README.md, intact lockfiles. Explicit packaging identity still open |
| 3 | Enforce local-only clinical processing at backend boundary | Synthetic outbound-traffic test; remote/custom endpoints cannot receive clinical content |
| 4 | Remove clinical history/prompt/audio persistence from default workflow | Synthetic canary absent from storage/logs across success, cancel and error |
| 5 | Add raw/processed separation and confirmation gate | AT03/AT05/AT11/AT17 pass; no stale or unconfirmed output pasted |
| 6 | Introduce explicit correction policies and continuation capitalisation | AT08/AT12/AT21 and synthetic fixtures pass |
| 7 | Evaluate ASR transformations and local model need | Per-model fidelity/latency/memory evidence on approved hardware |
| 8 | Integrate dictionary UI and practice discovery after locating existing implementation | Reviewed import, category controls and no automatic fuzzy authorisation |
| 9 | Cross-platform capture/paste and themes | Windows/Mac matrix, accessible states and documented parity exceptions |
| 10 | Build/release automation on approved development infrastructure | Minimal CI permissions, no clinical fixtures, licence/dependency audit and packaging/signing plan |

## Repository preparation in this change
Pinned Handy reference submodule (upstream/handy) and imported apps/verba source, recovered six-source pack, licence provenance, initial comparison, conflict register, PR template, contributor rules and synthetic acceptance fixture seeds.
Clinical-safety structural checks are installed. The optional Handy Windows/Mac build workflow is manual-only; no build, release or deployment is triggered by this documentation consolidation. Keep copied upstream publishing workflows disabled.

## First approved Mac session
Clone the repository (apps/verba is ordinary tracked source; initialise reference submodules per upstream/README.md only if needed). Confirm checkout/revisions and read the comparison and source instructions. Inspect dependency/build prerequisites without installing. After approved setup, run baseline synthetic tests and measure offline capture/transcription; record exact commands and results.
Comparator measurement and semantic regression belong to steps 5â€“7: follow EVALUATION-PLAN.md (R19â€“R23, AT23â€“AT27) rather than a parallel feature backlog.

The Windows parent checkout is now repaired and tracks origin/main (2 November 2026); see WORKSPACE-VERIFICATION.md. Mac remains the primary development machine. Preserve any older unpushed Mac work before reconciling with main; CONTRIBUTING.md defines the handoff.
