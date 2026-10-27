# Safety and acceptance plan
Status: specification only; none of these application tests has been run. Use synthetic audio/text and approved test environments.

| Test | Requirement | Scenario and pass criterion |
|---|---|---|
| AT01 | R15 | With provisioned models and all network disabled, record, transcribe, review and paste successfully |
| AT02 | R15 | Inspect outbound traffic across success/error/cancel; zero clinical audio/text/prompt content leaves device |
| AT03 | R03,R10 | Transform synthetic medication, dose, unit and negation cases; meaningful proposed changes appear for review and cannot paste unconfirmed |
| AT04 | R03 | D receives only supplied history; output introduces no examination findings, diagnosis or treatment facts |
| AT05 | R03 | A preserves recognised words; raw view remains unchanged across B/C/D switches |
| AT06 | R04 | Explicit punctuation and contextual default work; number/date/unit options preserve clinical values and flag ambiguity |
| AT07 | R06 | British spelling defaults on and can be disabled independently of engine |
| AT08 | R07–R10 | Import/update/remove category; unapproved correction is never learned or applied; removing approval removes its effect |
| AT09 | R09 | Practice lookup only on explicit action; names shown before import; no fuzzy replacement authorised merely by adding spelling |
| AT10 | R11 | Bluetooth/device loss stops recording visibly; override persists; ready retains no audio; no silent device substitution |
| AT11 | R05,R03,R18 | Profile switching shows active A–D level and correct preview behaviour; every dictation requires confirmation before paste, not only those with pending suggestions |
| AT12 | R14 | Mid-sentence continuation option prevents unwanted initial capitalisation; distinguish ASR output from added processing capitals |
| AT13 | R13 | Disable optional LLM: basic dictation and deterministic British spelling remain available; unsupported C/D explained |
| AT14 | R12 | Light/dark, keyboard navigation, focus visibility and microphone state legibility verified |
| AT15 | R01 | Repeat capture/review/paste/safety suite on Windows and macOS; document each approved parity exception |
| AT16 | R15 | Synthetic canary text absent from logs, crash output, persistence and repository; buffers released on cancel/end |
| AT17 | R03 | Slow prior job completes after cancellation/new capture; stale text is never displayed or pasted |
| AT18 | R05 | Target application/focus changes during processing; no unexpected insertion, clear recovery path |
| AT19 | R15 | Runtime location resolves to network/synced path: clinical runtime use blocked pending approved device-local storage |
| AT20 | R13 | Model file corruption/download failure detected; no unsafe load or cloud fallback |
| AT21 | R04 | Filler removal across repeated words and negation does not silently remove clinically meaningful content |
| AT22 | R18 | Clean dictation with no flagged suggestions still halts at review; baseline application's default immediate-paste path is disabled; explicit user action is required before text reaches the target |

## Synthetic safety fixture families
Include medication-name confusions, decimal doses, units, frequency, negation, uncertain phrases, staff-name near matches, dictated corrections, missing sections, silence and interrupted capture. Record raw/processed/review outcomes and expected preservation properties. No real patient examples.

## Release gate
All critical privacy and clinical-meaning cases must pass, with no unresolved silent high-risk transformation or egress defect. Record engine/model revision, fixture version, platform, hardware, result and reviewer. Set measurable latency/memory/accuracy targets after baseline assessment and before implementation sign-off. Human clinical review remains necessary; a passing suite does not prove all outputs safe.
