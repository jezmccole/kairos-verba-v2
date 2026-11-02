# Proposed technical architecture
Status: target clinical design on the selected Handy foundation, imported into apps/verba (ADR-010). Proposed clinical components/controls are not yet verified implementations.

## Local data flow
Microphone -> bounded volatile audio buffer -> local ASR adapter -> immutable raw transcript -> deterministic formatting -> optional local model transformation -> safety comparison -> preview/confirmation -> explicit paste.
Every arrow carrying clinical material remains on-device. Cancel/error releases buffers; exact retention and secure deletion limitations require implementation review.

## Components
- Capture controller: device enumeration, explicit readiness/capture state, reconnect and hotkeys.
- Engine adapter: local model identity, version, capability flags and reproducible configuration.
- Transformation pipeline: level/profile options, deterministic rules and optional local inference.
- Safety reviewer: compares source/output for medication tokens, numeric values, units, negation and uncertainty; surfaces risky edits. Heuristics cannot establish clinical equivalence.
- Vocabulary manager: versioned categories, approved terms versus explicit replacements, local import and reviewed learning.
- Review UI: raw/processed views, suggestions, explicit acceptance and final editable text.
- Output adapter: platform-specific insertion and clipboard behaviour; verify focus before paste and fail visibly on target changes. Current default: an explicit per-dictation confirm action before paste, whether or not the safety reviewer flagged suggestions, overriding the baseline application's default immediate-paste behaviour (R18). Experience-based, not architecturally fixed; revisit via ordinary change-assessment as evidence accumulates — unlike the on-device-processing boundary (ADR-007), which is non-negotiable.
- Settings/model manager: device-local paths and user preferences, model integrity/licensing metadata.
- Separate non-clinical network worker: explicit model/update downloads and public staff discovery only; no access to capture/transcript state.

## State and contracts
Capture states: unavailable, ready, recording, processing, review, error. Only recording retains capture buffers. Persistent device readiness must not imply background recording.
Each processing job carries a session ID, raw text, selected profile snapshot, model version and proposed output in memory. Reject stale job results after cancellation/new capture.
Suggestion records distinguish original span, proposed replacement, reason and user decision. Unconfirmed meaningful edits cannot reach paste.
Store settings and approved dictionaries locally; no raw text in diagnostics, crash reports or model prompts sent to any service. Clinical prompts run only through local inference.

## Decisions deferred to comparison
Handy is the selected application foundation at apps/verba; imported as project-owned source (ADR-010); preserve its provenance and licences. Exact local model runtimes, packaging, storage format, supported OS/hardware floors and approved dependency versions still require implementation assessment.
Native platform permissions and clipboard differences must be tested individually. No direct EHR integration or surrounding-text read is authorised by this design.

## Technical design (TDD): comparator-driven pipeline requirements
This maintained architecture is the current TDD; historical Local_Clinical_Dictation_TDD.md remains unchanged source material. See R19–R23 and [evaluation protocol](EVALUATION-PLAN.md).

1. Snapshot the manually chosen profile, output level, enabled dictionary versions, local model hashes and rule/prompt versions for each job. All clinical context remains in volatile device-local workflow state.
2. Apply bounded recognition hints only through a local ASR adapter whose capabilities are known. Keep ASR raw recognition immutable; a hint can still introduce an error and must be evaluated against the recording/reference, not just against downstream text.
3. Rank vocabulary suggestions using local utterance context, selected specialty and enabled categories. Keep approved spellings separate from explicit replacement rules. Conflicting candidates, unfamiliar abbreviations and sound-alike medicines require review; absence of confidence is not permission to replace. Retain original span, candidate, source/version and reason during review. No automatic dictionary learning.
4. Run deterministic formatting, then optional local transformations for the explicitly selected mode. B changes presentation only; C/D cannot infer missing facts, diagnoses or normal findings. D omits unsupplied sections. No mode may silently resolve an ambiguous dose or expand an ambiguous abbreviation.
5. Compare raw and proposed output for critical concepts and relations: medicine/dose/unit/route/frequency, allergy, negation scope, certainty, temporality, laterality and subject. Flag additions, deletions and changes. A rule/model score cannot prove semantic equivalence; original ASR errors require clinician review against intended speech.
6. Keep unresolved changes in review. Bind acceptance to the exact output/profile/job revision; editing, switching mode or regenerating invalidates earlier acceptance. Cancel, timeout, stale results or missing completeness checks cannot paste partial/stale text. Preserve existing focus/target checks and clinician review of intended patient/encounter.
7. Fail visibly and offer basic local dictation if optional inference is unavailable. Never invoke remote inference, send clinical context to public lookup, or persist clinical diagnostics. The evaluation harness is separate from production: synthetic fixtures only, no Heidi API/runtime dependency and no production comparator-upload feature.

AT23–AT27 specify verification; H001/C001, H003/C003, H004/C004, H005/C005, H006/C006, H007/C007 and H010/C010 remain open/proposed. This is a design amendment, not an assertion of implemented controls.

## Relationship to existing decisions
These are current evaluation and progression criteria, revisable through ordinary safety change assessment as evidence accumulates (ADR-009). ADR-007's on-device clinical-processing boundary remains non-negotiable. Existing R18/AT22 and H016/C016 retain explicit confirmation before every insertion, including clean output with no flagged suggestion; the comparator work does not re-enable immediate paste.
