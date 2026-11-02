# DCB0129 clinical safety case report — working template
Status: unapproved; no release recommendation. Product/build/configuration: to complete. Lifecycle phase/date: to complete.

## Intended use and boundaries
Describe supplied clinical workflow, users, environments, exclusions, dependencies and foreseeable misuse. Link PRD, architecture and exact release inventory.

## Top three hazards
Incorporate TOP-THREE-HAZARDS.md at this report's controlled revision. Explain ranking and initial/residual matrix results; do not copy a prior release's ranking without review.

## Safety argument and evidence
| Claim to substantiate | Controls/hazards | Evidence and limitation |
|---|---|---|
| Clinical meaning is preserved or uncertain changes visibly reviewed | H001/H004/H005; C001/C004/C005 | Pending model/platform/clinical scenario evidence |
| Output reaches intended workflow safely or fails visibly | H002/H003/H008/H012/H013/H016; corresponding C IDs | Pending focus/cancel/device/usability evidence |
| Clinical content remains on-device and appropriately transient | H006/H007/H009; corresponding C IDs | Pending network/storage/lookup isolation evidence |
| Changes, operation and deployment remain controlled | H010/H011/H014/H015; corresponding C IDs | Pending release inventory, incident/rollback and local handover evidence |

## Assessment and residual risk
Attach issued full hazard log and approved matrix/plan versions. Summarise verification, effectiveness, failed/untested cases, benefit-risk arguments, outstanding defects, assumptions and restrictions. Record each authorised risk decision; no automatic acceptance of low scores.

## Handover and ongoing validity
List transferred controls, deploying organisation/recipient, acknowledgement, information for safe use, support/incident routes, monitoring, patch/withdrawal and retirement arrangements. Provide DCB0160 pack.

## Formal review
CSO approval/name/date/version: pending. Accountable release authority/name/date: pending. Decision: not authorised. Evidence index and review record: pending.

## SR005 comparator safety traceability — 2 November 2026
R19–R23 and AT23–AT27 are defined in [the evaluation plan](../EVALUATION-PLAN.md). H001/C001 and H004/C004 require critical meaning and vocabulary checks (AT24/AT25); H003/C003 completeness and H005/C005 mode/over-trust checks (AT25/AT26); H006/C006 and H007/C007 synthetic-only comparator isolation and no-egress/no-retention checks (AT23/AT27 plus AT01/AT02/AT16/AT19); H010/C010 frozen model/configuration and per-platform measurement (AT23/AT27). H002/C002 insertion safeguards remain required.

Zero unresolved critical semantic failures, invented facts or unconfirmed meaningful insertion is the finite-suite progression gate. Readability, WER and comparator performance cannot outweigh this gate. Critical raw ASR errors must be scored against independent reference audio, even if transformations preserve raw words. Detectors do not prove equivalence; clinician review remains necessary.

All controls remain proposed, risks unassessed and evidence pending. No Exxx implementation/effectiveness evidence or release approval follows from this amendment. Top-three priorities H001/H002/H003 are unchanged provisionally, without new clinical risk scores. See CHANGE-ASSESSMENT.md, SR005, for scenarios and limitations.
