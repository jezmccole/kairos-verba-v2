# DCB0129 clinical risk management plan
Draft 0.1; approval pending. Project plan, not a claim of conformance.

## Scope, responsibility and organisation
Kairos Verba v2 is a Handy-based on-device dictation and formatting application for clinician-authored records on Windows/macOS. Covers capture, ASR, A–D transformations, vocabulary/staff discovery, review, insertion, packaging and maintenance. No diagnosis/prescribing/coding or inferred missing facts.
Clinical content never leaves device. Explicit public practice-site lookup is permitted for find-my-staff-spellings, isolated from clinical state.
Accountable manufacturer organisation/name: unassigned. CSO: unassigned; competence/registration and appointment evidence pending. Engineering, clinical reviewers, release authority and deployment liaison: roles defined in register, named appointments pending. User is a contributing clinical domain expert, not automatically the CSO.
Record resources, competence, review independence and authorisation levels before approval.

## Safety work at each lifecycle gate
| Gate | Required project evidence and decision |
|---|---|
| Concept/design | Intended use, boundaries, foreseeable misuse, initial workshops with clinical user, matrix proposal, source/component hazards |
| Implementation | Per-change safety assessment; H/C/R/AT traceability; prevention-first design; testable controls and new-hazard review |
| Verification | Synthetic regression, fault injection, usability, model/platform/EHR evidence; implementation and effectiveness separately assessed |
| Release | Versioned safety case/report, issued hazard log, configuration inventory, accepted residual risks, CSO approval, authorised release |
| Deployment handover | Supplier safety artefacts and transferred-control manifest; DCB0160 local assessment and acknowledgement, not assumed acceptance |
| Operation | Incident/near-miss route, feedback review, support ownership, manual fallback and stop-use/rollback triggers |
| Maintenance | Reassess every patch/model/dependency/profile/UI/configuration change; repeat impacted evidence and update report where risk changes |
| Retirement | Withdraw access, preserve permitted safety records, dispose of runtime content/configuration appropriately and verify continuity |

## Analysis and control method
Use RISK-MATRIX.md; initial criteria/matrix require CSO approval. Hold multidisciplinary scenario reviews with clinical user, engineering and deployment input. Analyse normal operation, faults, misuse, interface combinations, automation bias, subgroups/language and resource limitations.
Assess Handy, Verba, MicLens, models, libraries, OS APIs and target systems as components of the product. Reuse does not transfer clinical assurance.
Prefer removing unsafe paths, then prevention/detection/recovery, then user procedures. Evaluate control side-effects and combinations; clinician review alone is not assumed sufficient. Record benefit-risk arguments and alternatives where further reduction is impracticable for formal review, never agent acceptance.

## Review cadence and escalation
Project cadence: every safety-relevant change, each milestone/release, following incident/new intended use, and monthly during active development. Record held dates and actions; this plan does not schedule an automation.
Potential serious harm, clinical egress, wrong-patient insertion or silent corruption: stop affected clinical use, preserve non-identifying technical evidence, notify responsible safety/release owners and local incident process. Determine wider notification duties through accountable governance; no patient details in GitHub.
Unknown risk or missing control evidence blocks clinical release, not documentation and safe prototype development.

## Configuration and release pack
Record application commit/build hash, Handy baseline, Verba/MicLens reuse, model/config/prompt/dictionary versions, OS/hardware/EHR matrix, defaults, exclusions, control evidence, open limitations, CSO approvals and receiver acknowledgement.
Technical tests and automated checks do not constitute clinical risk acceptance. Signed records may be stored in an approved controlled system with a non-sensitive reference here. The network-share repository is not a patient-data or incident-evidence store.

## Approvals
Author: engineering draft. Clinical input: pending scenario interviews. CSO plan approval/name/date/version: pending. Accountable authority: pending.
