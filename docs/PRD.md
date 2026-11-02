# Product requirements
## Purpose and scope
Provide dependable on-device dictation for clinical work while preserving Handy's simplicity. Integrate proven existing functionality after source assessment. No diagnosis, prescribing or generation of missing clinical facts is in scope.

| ID | Requirement | Discovery |
|---|---|---|
| R01 | Windows and macOS shared experience; exception register for platform differences | 4,20 |
| R02 | Multiple local recognition engines, model management and offline dictation after model provisioning | 5,19,21 |
| R03 | A–D output levels with visible active level and raw/processed comparison during the workflow | 5,18 |
| R04 | Contextual punctuation default plus explicit commands; configurable dates, measurements and fillers | 6–8 |
| R05 | Manually selected profiles containing editing level, preview/paste and formatting settings | 9,18 |
| R06 | Switchable British English enabled by default, independent of ASR engine | 10 |
| R07 | Managed import/update/removal of vocabulary and individually enabled categories | 11–13 |
| R08 | Personal, staff, medication, clinical, specialty and abbreviation categories | 13 |
| R09 | Reviewed public practice-website staff discovery; approved spelling does not authorise fuzzy substitution | 13 |
| R10 | Remember corrections only on approval; uncertain clinical changes require confirmation | 14,22 |
| R11 | Persistent microphone readiness options, Bluetooth detection, manual override and distinct states | 17 |
| R12 | Handy simplicity, Kairos branding and MicLens inspiration; light/dark and accessible keyboard operation | 15,16 |
| R13 | Recommended local model, advanced selection, ASR capability evaluation before separate LLM choice | 19 |
| R14 | Configurable initial capitalisation, including mid-sentence continuation | Additional observation |
| R15 | No clinical data leaves the device; no silent cloud fallback | 21 |
| R16 | Source comparison precedes stack selection and implementation | 1,3,23 |
| R18 | Default behaviour, not a hard gate: explicit confirmation before every insertion, independent of flagged suggestions, overriding baseline auto-paste. Experience-based, not yet evidenced against this implementation; revisit via ordinary change-assessment as evidence accumulates | Additional observation — Verba v1 practice |

## Output contracts
A preserves recognised words with optional explicit user-selected deterministic formatting. B improves punctuation, grammar and hesitations without adding facts. C produces readable clinical prose without altering meaning. D places supplied content into clinical headings and omits unprovided facts. These are proposed testable contracts for the agreed levels.
Keep raw recognition immutable during the active workflow; display transformations as a separate version. This does not imply permanent transcript history.

## Interaction and failure behaviour
Ready means microphone available, not audio retained. Recording and processing must be unmistakable. Device loss stops capture and produces a visible error; never silently switch devices during capture.
Profiles must show the active output level. Every dictation enters review before paste by default; this holds whether or not the safety reviewer flagged suggestions, overriding any baseline application default that pastes automatically (R18). This is an experience-based default, not a hard gate like the on-device-processing contract (ADR-007): revisit it through ordinary change-assessment as implementation evidence accumulates, not as a special exception. Unsupported model capability must be explained with a safe basic-dictation path.
No accuracy, latency, memory or hardware promises yet: measure synthetic benchmarks on approved hardware, set budgets before release and publish results per platform.

## Confirmed implementation direction — 27 October 2026
Handy is the selected application foundation. Integrate verified useful features, safety contracts and test cases from existing Verba, and interface/microphone lessons from MicLens. Comparison work determines integration choices, not whether to start from a different desktop application.
All clinical transcription and processing remains on-device without exception. Public website lookups are permitted specifically for find-my-staff-spellings, initiated by the user and followed by review. No clinical audio, text, prompts or patient context may enter those requests. Other network features are not authorised by this staff-lookup exception. See ADR-006 and ADR-007 in DECISIONS.md.

## Lifecycle clinical safety requirement R17
DCB0129 clinical risk management is part of design, implementation, verification, release, monitoring, maintenance and retirement. Maintain top-three priorities, full technical hazard/control log, proposed severity × likelihood matrix, clinical scenario interviews, control evidence and safety-case/report records in [the safety file](safety/README.md).
Every change references hazards, controls and mitigations or a reasoned no-impact assessment. Maintain mirrored DCB0160 commissioner/deployer templates and transferred-control traceability. No application approval or residual-risk acceptance is implied by documents or passing automated checks.

## Heidi Dictate comparator amendment — 2 November 2026
Comparator behaviour and evidence limits are recorded in [the evaluation plan](EVALUATION-PLAN.md). Heidi is an external benchmark, not a dependency or an alternative clinical processing route.

| ID | Priority | Requirement and acceptance |
|---|---|---|
| R19 | P1 | Compare frozen local baseline, local candidate and Heidi Dictate on identical non-identifiable synthetic recordings; use paired objective metrics, failure reporting and the predeclared gates in EVALUATION-PLAN.md (AT23). |
| R20 | P1 | Select vocabulary contextually using manually selected profiles and enabled, versioned BNF/SNOMED/user categories. Recognition hints are distinct from replacement authority. Ambiguous or conflicting matches remain suggestions; no indiscriminate fuzzy substitution, replacement chaining or automatic learning (AT24). |
| R21 | P1 | Preserve medication identity, dose, unit, route, frequency, negation, temporality, laterality, subject, allergy and clinical certainty at every output level. No missing facts may be generated. Preserve raw recognition, show meaningful edits and block unconfirmed changes or unsafe partial output from insertion (AT25). |
| R22 | P2 | Make A verbatim, B lightly cleaned, C clinical prose and D explicitly requested structured output visible and configurable. C/D require explicit selection; unsupported modes fail visibly to offered basic dictation, never silently change mode (AT26). |
| R23 | P2 | Verify end-of-speech latency, correction effort, memory, offline operation and absence of clinical egress per platform/configuration. Freeze performance budgets before candidate testing; privacy and semantic gates cannot be traded for speed or readability (AT27). |

These extend R03/R07–R10/R13/R15/R17 without introducing an ambient scribe, autonomous diagnosis, cloud fallback or surrounding-EHR-text access. BNF/SNOMED use requires provenance, applicable licence and version checks; availability is not assumed. Context means approved local profile/vocabulary and the active utterance, not inspection of another application. No claim of superiority is made before testing.

## Relationship to existing decisions
These are current evaluation and progression criteria, revisable through ordinary safety change assessment as evidence accumulates (ADR-009). ADR-007's on-device clinical-processing boundary remains non-negotiable. Existing R18/AT22 and H016/C016 retain explicit confirmation before every insertion, including clean output with no flagged suggestion; the comparator work does not re-enable immediate paste.
