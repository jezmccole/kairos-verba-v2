# Risk matrix and clinical review
Proposed project method for discussion and CSO approval. This is not represented as an NHS-mandated numeric matrix. Do not use it for release acceptance until criteria and authorities are approved.

## Axes and scoring
Severity is the consequence of patient harm. Likelihood estimates occurrence of that harm in a defined scenario, accounting for the causal chain and retained controls, not merely the probability of an ASR typo.
Use S × L as an ordinal prioritisation aid; equal scores can describe very different risks. Always retain the scenario narrative.

| Severity | Proposed description |
|---|---|
| S1 Negligible | No injury or discernible health impact |
| S2 Minor | Temporary minor harm requiring minimal intervention |
| S3 Moderate | Harm requiring additional treatment or prolonged recovery |
| S4 Major | Serious harm, significant lasting impairment or major intervention |
| S5 Catastrophic | Death or very severe permanent harm |

| Likelihood | Proposed qualitative anchor |
|---|---|
| L1 Rare | Credible harm scenario, exceptional circumstances |
| L2 Unlikely | Plausible but not expected in usual operation |
| L3 Possible | Could occur in the intended workflow |
| L4 Likely | Expected repeatedly without further controls |
| L5 Almost certain | Expected frequently under the stated conditions |

No numerical frequency thresholds are invented. At interview agree exposure denominator (per dictation, session, clinician-year, deployment etc.), duration, number of users and supporting experience. Record uncertainty and evidence gaps. Qualitative and quantitative evidence must not be mixed without explanation.

## Proposed 5 × 5 matrix
Rows = likelihood; columns = severity. P = provisional priority, not acceptance.

| L \ S | S1 | S2 | S3 | S4 | S5 |
|---|---|---|---|---|---|
| L5 | 5 P2 | 10 P3 | 15 P4 | 20 P4 | 25 P4 |
| L4 | 4 P1 | 8 P2 | 12 P3 | 16 P4 | 20 P4 |
| L3 | 3 P1 | 6 P2 | 9 P2 | 12 P3 | 15 P4 |
| L2 | 2 P1 | 4 P1 | 6 P2 | 8 P2 | 10 P3 |
| L1 | 1 P1 | 2 P1 | 3 P1 | 4 P1 | 5 P2 |

Draft bands: P1=1–4, P2=5–9, P3=10–14, P4=15–25. S4/S5 hazards receive explicit clinical review regardless of product score. Unknown S/L = not_assessed, never zero or green.
Priorities guide design attention only. The project currently treats unassessed risks, unverified required controls and unaccepted residual risks as clinical-release blockers. No band is automatically acceptable. CSO-approved acceptability/benefit-risk policy and named organisational authorities are outstanding.

## Interview and risk-reduction loop
1. Agent identifies hazard ID, technical trigger, patient harm, normal/fault paths and affected workflow; offers concrete synthetic scenarios.
2. User/clinical reviewer assesses severity and likelihood with exposure, assumptions, confidence, experience and worst credible outcome. Record who/when, alternatives and uncertainty.
3. Agree baseline retained controls and initial risk. Do not silently score pre-existing Handy controls as effective without evidence.
4. Jointly prefer elimination or safer design, then technical prevention/detection/recovery, then workflow/training controls. Explain how each interrupts the harm chain; review controls for new hazards and usability tradeoffs.
5. Engineer implements with file/commit links and tests. A proposed control does not reduce an assessed score; implemented and effective are separate findings.
6. Review verification and realistic usability evidence; jointly reassess residual severity/likelihood. Do not reduce severity merely because likelihood fell.
7. CSO reviews the assessment; authorised accountable owner records residual-risk decision. Deployment organisation independently assesses local conditions.
8. Revisit after incidents, model/dependency/profile/UX changes, new settings or altered use. Update top three from current evidence and record why ordering changes.

## Clinical interview record
For each scenario capture: hazard ID; affected patient/group and workflow; cause → hazardous situation → harm; normal/fault conditions; baseline controls; exposure/time horizon; initial S/L/score and rationale; uncertainty/confidence; proposed controls/alternatives; potential new hazards; testable success criteria; residual S/L/score after evidence; clinical reviewer/date; CSO review and acceptance authority/date.
The user's offered expertise starts this process at design time. Do not require a new discovery interview for every harmless edit; group related hazards into focused review points and keep independent engineering progressing.
