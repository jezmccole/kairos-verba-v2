# Source comparison plan
Status: no source repository inspected; no stack, licence or feature claim independently verified.

## Intake
For Handy, existing Kairos Verba and MicLens, record permitted path or verified URL, revision, licence, notices, ownership, dependency manifests, supported platforms and available tests. Do not guess repository URLs. Read repository instructions before work. Inspect files only on this workstation; builds and executable downloads require approval.

| Area | Handy inspection | Kairos Verba inspection | MicLens inspection |
|---|---|---|---|
| Capture | Device lifecycle, hotkeys, Bluetooth, readiness | Existing capture integration | Device selection, readiness and reconnect |
| Recognition | Engine adapters, models, instruction support | Current ASR integration | Applicable audio helpers |
| Processing | Capitalisation, punctuation, preview/paste | Clinical corrections and vocabulary-review pipeline | Relevant shared utilities |
| Clinical safety | Existing invariants and error handling | Medication, dose, negation and staff-name tests | Applicable UI review patterns |
| Vocabulary | Import and engine biasing hooks | Practice-site extraction, dictionaries and review | Applicable settings |
| UI | Tray/overlay simplicity and accessibility | Kairos branding assets | Light/dark styling and microphone indicators |
| Packaging/privacy | Platform permissions, storage, telemetry, updater | Data flows and retention | Device permissions and dependencies |

## Evidence and decision method
Produce a feature matrix with file/line evidence, revision, tests, licence constraints, reuse/adapt/replace recommendation and confidence. Trace audio to text to paste, including network and logging calls. Compare upstream integration cost, extension boundaries, clinical safety, offline behaviour, platform parity and maintenance effort. Score only after agreeing weights; privacy and licence compatibility are hard gates.
Assess ASR instruction/formatting capability experimentally on approved hardware before deciding on another local model. Do not assume a model mentioned in discovery is installed, supported or capable.
Deliver an architecture decision, migration plan, attribution inventory and upstream update strategy. Preserve working behaviour through regression fixtures before rebranding.
