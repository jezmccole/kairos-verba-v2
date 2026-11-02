# Local hazard log — mirrored template
Supplier baseline: hazard-register.json revision 0.1-draft. Local organisation/release/CSO: pending.
All entries below are unassessed and unaccepted locally. Supplier controls are proposed, not proven. Add local causes, patient harm scenarios and evidence; do not inherit an acceptable rating.

## Top three for local review
H001 altered meaning; H002 wrong-patient/field/session insertion; H003 incomplete/lost dictation. Provisional supplier priorities only; local clinical workshop must confirm or revise.

| Supplier hazard/control | Local assessment and transferred action | Local owner | Initial S/L/risk | Evidence and residual S/L/risk | Acceptance / acknowledgement |
|---|---|---|---|---|---|
| H001/C001 — Altered clinical meaning | Verify meaning in intended workflow; review uncertain changes | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H002/C002 — Wrong patient, field or stale-session insertion | Confirm patient/encounter and insertion location before use | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H003/C003 — Incomplete or lost dictation accepted as complete | Provide manual documentation fallback and verify completion | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H004/C004 — Unconfirmed vocabulary substitution | Review staff names; approve explicit replacements | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H005/C005 — Over-trust in polished output or wrong profile | Train users on limitations and review expectations | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H006/C006 — Clinical content leaves device | Verify endpoint policies and no clinical content in lookup requests | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H007/C007 — Clinical content persists or reaches unintended recipients | Check clipboard history/sync, storage redirection and retention policy | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H008/C008 — Unexpected microphone capture or wrong device | Validate headset and shared-space workflow; recognise active capture | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H009/C009 — Untrusted practice-site content poisons dictionary or escapes lookup boundary | Validate practice URL and staff list before import | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H010/C010 — Unsupported model, hardware or language degrades fidelity | Approve hardware, model and language configuration | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H011/C011 — Dependency or model update invalidates controls | Review compatibility and retrain/revalidate after updates | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H012/C012 — Local integration or permissions fail insecurely | Test target applications and local permissions | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H013/C013 — Accessibility or mode feedback causes use error | Assess accessibility needs and usability in practice | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H014/C014 — Deployment, training or fallback is unsuitable | Own local workflow, training and downtime plan | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H015/C015 — Safety incident or retirement fails to trigger action | Report incidents locally; remove runtime data/access on retirement | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |
| H016/C016 — Baseline application auto-paste skips default clinician review | Confirm the shipped build defaults to insertion review; current default, revisable via change-assessment (ADR-009) | Unassigned | Not assessed | Pending / not assessed | Not accepted / not acknowledged |

For each completed row record local scenario and harm, baseline controls, exposure/rationale/confidence, scoring method/revision, control implementation/effectiveness evidence, additional Lxxx hazards, clinical reviewer/date, CSO review and organisational decision.
Local additions: no entries yet; not evidence of absence of local hazards.

## SR005 comparator transfer — 2 November 2026
Supplier register revision 0.2-draft; all risks remain unassessed/unaccepted. Retain H001/C001, H002/C002 and H003/C003 as provisional top three. Validate R19–R23/AT23–AT27 and [the evaluation protocol](../../EVALUATION-PLAN.md) against the local workflow, target applications, hardware, language and profiles. Carry H004/C004 vocabulary, H005/C005 over-trust, H006/C006 egress, H007/C007 retention and H010/C010 model/configuration limitations into local assessment.

Only approved non-identifiable synthetic recordings may be used in an authorised Heidi test account/environment; no patient/clinician recordings or clinical content may be uploaded. External comparison is not a production processing exception. Confirm local-only Kairos operation and transferred semantic/insertion safeguards with evidence; independent clinician review and local risk acceptance remain required. Named local owner, acknowledgement, clinical review and acceptance: pending.
