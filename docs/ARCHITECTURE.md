# Proposed technical architecture
Status: conceptual boundaries, not a selected framework or verified existing implementation.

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
Framework/language, repository baseline, exact model runtimes, packaging, storage format, supported OS/hardware floors and dependency versions remain undecided.
Native platform permissions and clipboard differences must be tested individually. No direct EHR integration or surrounding-text read is authorised by this design.
