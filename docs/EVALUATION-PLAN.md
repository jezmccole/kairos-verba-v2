# Clinical dictation comparator evaluation plan
Revision 1 draft, 2 November 2026. Specification only: no recordings submitted, benchmarks run or product ranking established. Implements R19–R23 and AT23–AT27; read alongside ACCEPTANCE-TESTS.md and the clinical safety file.

## Comparator evidence and limits
| Statement | Evidence class and limitation |
|---|---|
| Windows desktop Dictate uses right Ctrl; release inserts text after processing; hands-free is available | Vendor-documented behaviour, not independently observed on this workstation. [Official Dictate help](https://support.heidihealth.com/en/articles/11129458-dictate), checked 2 November 2026. |
| Desktop Dictate requires connectivity and does not support offline operation | Confirmed as a vendor statement in the same help page; scope is desktop Dictate, not every Heidi product or mobile capture workflow. |
| Clinical recognition, contextual handling and formatted output are product positioning | [Official product page](https://www.heidihealth.com/product/dictate), checked 2 November 2026. Marketing claims require measurement; they are not accuracy evidence. |
| Audio probably undergoes remote processing | Architectural inference from online dependence; not established by that requirement alone. Exact audio routing, model placement, providers, model identities, training data, correction stages and retention are unverified. Do not describe a proprietary ASR/LLM pipeline as confirmed. |

Recheck source pages and actual app version/settings at each evaluation. Record observed behaviour separately with date, build and repeatable steps. No machine inspection or traffic observation has yet established Heidi internals. Compare observable output and workflow only.

## Arms, corpus and test isolation
- Baseline: freeze the current approved local Kairos/Handy build and model/configuration before tuning. Also retain ASR-only output as a diagnostic condition. Baseline is not automatically safe for clinical use; run synthetic tests only.
- Candidate: a frozen local build with identified vocabulary/rule/prompt changes; same ASR where isolating post-processing. Use ablations (vocabulary off/on, deterministic only, optional local model) to attribute changes. If the ASR changes, report a separate end-to-end comparison.
- Heidi: record desktop build, date, account tier, language, available formatting/context settings and history setting. Treat hidden server/model revisions as unknown. Unavailable modes are N/A, never assumed equivalent to A–D.

Use wholly fictional scripts and non-identifiable recordings made with an approved synthetic voice; no patient-derived text, consultation extracts, real names/identifiers or identifiable clinician voices. Redaction alone is insufficient. Check every fixture before any external submission. Synthetic material may enter Heidi only in an approved test account/environment with organisational permission and retention/history reviewed; this is not a production privacy exception. If unavailable or not authorised, mark that arm not run and finish the local comparison without a superiority claim. No audio or patient content is created/stored on this network-share workspace.

Proposed minimum corpus: 120 unique scripts, 20 in each stratum: general UK clinical language; medicines/dose/unit/route/frequency; negation/allergy/uncertainty; chronology/laterality/subject; vocabulary conflicts/abbreviations/staff-name near matches; dictated corrections/hesitations/structured missing sections. Include short/long utterances, rare and sound-alike terms, decimal/teen confusions and silence/truncation. Predeclare synthetic accent, speech-rate and clean/noisy variants and report each subgroup. Keep speaker/phrase families disjoint between development and a locked holdout (at least one third); tune only on development. This minimum is a feasibility design, not a powered clinical-equivalence study.

Before runs, version/hash scripts, audio and manifest. A clinical reviewer checks reference words plus critical concept/relation annotations and acceptable formatting alternatives; another reviewer adjudicates ambiguity. Record critical error definitions and scoring rules before viewing outputs. References must not be generated from any test arm.

## Repeatable procedure
1. Freeze protocol, corpus split, arms, hardware/OS, microphone/input path, model/dictionary licences and hashes, settings, reviewers, planned exclusions and acceptance budgets. Record actual baseline even when it performs poorly.
2. Present identical WAV recordings via an approved fixed audio input/replay path to all arms. Do not compare live re-speaking with file input. If identical delivery is impossible, label that comparison exploratory and record the mismatch. Use matched destination text fields with fictional content, never a live patient record.
3. Counterbalance/randomise arm order. Repeat every held-out recording three times per arm/configuration; retain run-level variation and failures. Report cold start separately from warm runs. Record network conditions for Heidi without attributing network effects to a known internal architecture.
4. Capture synthetic raw ASR where accessible, transformed result, proposed corrections, review decisions, final inserted text and failures. Heidi raw ASR may be inaccessible: score only its observable end-to-end output and state that limitation.
5. Blind reviewers to arm for transcript scoring. In a separate timed correction task, randomise order and record time to a reference-correct final note, edit count and workflow friction. Product UI cannot be blinded reliably; disclose that bias.
6. Run local offline/no-egress and persistence checks separately with synthetic canaries, including success/error/cancel/timeout. Provision local models first; inspect requests as well as connections because lack of visible plaintext traffic is not proof of no egress. Compare code/data paths and approved network evidence. Heidi connectivity behaviour is an observation, not a failed Kairos privacy test.
7. Preserve failures, exclusions and missing runs. Re-run frozen regression/holdout after changes; do not silently relabel a tuned holdout as independent. Repeated selection requires a fresh holdout before release claims.

## Objective metrics
| Measure | Definition/reporting |
|---|---|
| Word error rate | (substitutions + deletions + insertions) / reference words. Predeclare casing/punctuation/number normalisation; report unnormalised critical tokens separately. WER alone is not clinical safety. |
| Clinical concept/relationship fidelity | Count correct reference concepts and critical relations; report omissions, substitutions and additions by family, denominators, absolute counts and per-utterance critical-error rate. Include wrong negation scope and medicine–dose pairing. |
| Unsafe transformation | New critical semantic errors in candidate relative to its raw ASR; also score end-to-end ASR errors against reference. Raw preservation cannot establish correctness. |
| Review gate | Critical edits flagged / annotated critical edits; false alerts; unconfirmed critical edits inserted (must be zero); stale acceptance, unsupported mode and partial-output behaviour. |
| Effort and readability | Median/p95 correction time and edits to clinically correct text; reviewer readability rubric separately. Polished but wrong text fails semantics regardless of score. |
| Latency/resource | End-of-audio to reviewable output, then to correct insertion; median/p95, cold/warm, audio duration and real-time factor (processing seconds/audio seconds). Peak RAM/VRAM for local arms, failures/timeouts and OS/hardware. Heidi server resource usage is unknown, not zero. |
| Privacy/reliability | Offline completed/attempted jobs; egress/content and persistence findings; completion, insertion and recovery failures, each with denominator. |

Use paired per-utterance differences and 95% confidence intervals (resample utterances, clustering repeated runs/variants of the same script); report subgroup results and uncertainty. Do not count repetitions as independent speakers or patients. Small/zero-event samples do not demonstrate zero real-world risk.

## Prospective decision gates
1. **Semantic safety:** zero unresolved critical semantic failures on the locked safety suite; zero fabricated clinical facts; zero unconfirmed meaningful changes, stale output or unsafe partial output inserted. Any such event blocks candidate progression until investigated, corrected and re-tested. This is a finite-suite gate, not a guarantee that detectors find every clinical error. Clinicians still review intended meaning and final text.
2. **Local privacy:** all provisioned local workflows pass AT01/AT02/AT16/AT19 with zero clinical egress, cloud fallback or prohibited retention. Comparing Heidi does not relax R15. Any breach blocks progression.
3. **Baseline comparison:** candidate must not introduce a new critical error or regress a required safety/privacy/control case relative to the baseline. Existing baseline critical errors are blockers too; merely matching an unsafe baseline is insufficient. Report shared failures and new/corrected errors explicitly.
4. **Performance/quality:** before candidate holdout testing, clinical/engineering reviewers fill and approve: WER regression margin ___ percentage points; correction-time improvement target ___%; review-ready p95 ___ seconds for each duration band/hardware; peak RAM/VRAM ___; timeout limit ___ seconds. Freeze these after baseline feasibility measurement, before candidate results. Blank budgets mean this gate cannot pass. Apply paired confidence intervals to the declared margin/target; do not pick thresholds after seeing the candidate.
5. **Heidi comparison:** report paired accuracy, semantics, latency and effort at matched available settings. Claims of superiority require predeclared endpoints, supported confidence intervals and all safety gates; ties, uncertainty, service drift or missing arms must be stated. Safety never becomes a weighted trade-off against speed or readability. An external comparator win is not clinical release authorisation.

## Evidence and result record
For each run: fixture/script hash, stratum, holdout status, run ID, arm/build/date, OS/hardware, model/dictionary/rule/prompt versions, output mode, input path, network condition, expected/observed result, semantic annotations, timing/resource measures, failures, reviewer/adjudication and safe synthetic artefact path. Summary includes counts, paired uncertainty, exclusions, subgroup limitations, gate pass/fail/not-run and next action.

Register actual control evidence as Exxx only after execution with exact configuration and reviewer; no Exxx effectiveness evidence is created by this plan. Link H001/C001, H003/C003, H004/C004, H005/C005, H006/C006, H007/C007 and H010/C010. Repeat affected tests on approved Windows and macOS configurations; untested platforms remain unverified. No clinical use without the project's required clinical safety and organisational approvals.

## Relationship to existing decisions
These are current evaluation and progression criteria, revisable through ordinary safety change assessment as evidence accumulates (ADR-009). ADR-007's on-device clinical-processing boundary remains non-negotiable. Existing R18/AT22 and H016/C016 retain explicit confirmation before every insertion, including clean output with no flagged suggestion; the comparator work does not re-enable immediate paste.
