# Engineering work queue
Status: assessment/reference preparation, not runnable application.

| Order | Work item | Completion evidence |
|---|---|---|
| 1 | Complete source comparison including MicLens, release/main and staff discovery | Versioned evidence matrix and accepted application baseline decision |
| 2 | Bring candidate Handy base into an application branch preserving notices/history | Documented upstream integration strategy, intact lockfiles and explicit packaging identity |
| 3 | Enforce local-only clinical processing at backend boundary | Synthetic outbound-traffic test; remote/custom endpoints cannot receive clinical content |
| 4 | Remove clinical history/prompt/audio persistence from default workflow | Synthetic canary absent from storage/logs across success, cancel and error |
| 5 | Add raw/processed separation and confirmation gate | AT03/AT05/AT11/AT17 pass; no stale or unconfirmed output pasted |
| 6 | Introduce explicit correction policies and continuation capitalisation | AT08/AT12/AT21 and synthetic fixtures pass |
| 7 | Evaluate ASR transformations and local model need | Per-model fidelity/latency/memory evidence on approved hardware |
| 8 | Integrate dictionary UI and practice discovery after locating existing implementation | Reviewed import, category controls and no automatic fuzzy authorisation |
| 9 | Cross-platform capture/paste and themes | Windows/Mac matrix, accessible states and documented parity exceptions |
| 10 | Build/release automation on approved development infrastructure | Minimal CI permissions, no clinical fixtures, licence/dependency audit and packaging/signing plan |

## Repository preparation in this change
Pinned Handy submodule reference, recovered six-source pack, licence provenance, initial comparison, conflict register, PR template, contributor rules and synthetic acceptance fixture seeds.
No CI workflow is installed: copied upstream workflows could publish releases, download binaries or require secrets. Add a minimal controlled test workflow after choosing the application baseline.

## First approved Mac session
Clone repository with submodules using upstream/README.md. Confirm checkout/revisions and read the comparison and source instructions. Inspect dependency/build prerequisites without installing. After approved setup, run baseline synthetic tests and measure offline capture/transcription; record exact commands and results.
This Windows source-share folder remains unsynchronised with GitHub history. Use connector-reviewed changes until local Git authentication and clean checkout are established.
