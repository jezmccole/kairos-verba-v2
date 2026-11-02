# Full technical hazard and control log
Revision 0.1 — draft, not CSO approved. Canonical source: [hazard-register.json](hazard-register.json).
All identified hazards below are open. All control implementation, verification and effectiveness evidence is pending. Initial and residual S/L/score/band are not assessed; no risk accepted. No control below is claimed implemented.
Update JSON and this readable view together. Git history plus change-review records preserve the audit trail; never delete retired hazards or reuse IDs.

## H001 — Altered clinical meaning
- Lifecycle: Use; transformation. Cause/trigger: ASR error, LLM rewriting, filler removal or normalisation changes a medicine, dose, unit, negation or uncertainty.
- Patient harm: Incorrect treatment or missed care causes patient deterioration.
- Proposed control C001: Preserve raw text; compare critical tokens; block unconfirmed meaningful edits; do not generate missing facts.
- Owner role: Clinical reviewer + pipeline engineer; named owner unassigned.
- Requirements: R03, R04, R10. Planned verification: AT03, AT04, AT05, AT06, AT21 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Verify meaning in intended workflow; review uncertain changes.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H002 — Wrong patient, field or stale-session insertion
- Lifecycle: Insertion; deployment. Cause/trigger: Focus changes, cross-patient clipboard reuse, asynchronous completion or duplicated paste.
- Patient harm: Wrong record drives wrong treatment; intended patient misses care.
- Proposed control C002: Bind output to active session; reject stale results; explicit target confirmation and focus-change failure; never claim patient identity was technically verified.
- Owner role: Desktop engineer + clinical reviewer; named owner unassigned.
- Requirements: R03, R05. Planned verification: AT17, AT18 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Confirm patient/encounter and insertion location before use.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H003 — Incomplete or lost dictation accepted as complete
- Lifecycle: Capture; inference; operation. Cause/trigger: Device loss, truncated inference, resource exhaustion or silent failure omits the final plan or warning.
- Patient harm: Follow-up, escalation or medication instruction is lost and care is delayed.
- Proposed control C003: Detect device loss/truncation; visible failure/completion state; do not auto-paste partial output; bounded retry/discard and manual fallback.
- Owner role: Audio engineer + clinical reviewer; named owner unassigned.
- Requirements: R02, R11, R13. Planned verification: AT10, AT13, AT17, AT20 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Provide manual documentation fallback and verify completion.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H004 — Unconfirmed vocabulary substitution
- Lifecycle: Import; transformation. Cause/trigger: Fuzzy matching, replacement chaining or imported staff dictionary silently changes clinical terms.
- Patient harm: Misidentified clinician or medication results in wrong care.
- Proposed control C004: Separate approved spelling from explicit replacements; require confirmation for ambiguous terms; reviewed import and change history.
- Owner role: Vocabulary engineer; named owner unassigned.
- Requirements: R07, R08, R09, R10. Planned verification: AT08, AT09, AT03 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Review staff names; approve explicit replacements.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H005 — Over-trust in polished output or wrong profile
- Lifecycle: Design; training; use. Cause/trigger: A-D level unclear; automation bias; instructions are misunderstood.
- Patient harm: Clinician accepts invented or materially altered content.
- Proposed control C005: Visible active level; raw comparison; no invented facts; review clinical changes; accessible training and appropriate friction.
- Owner role: UX engineer + clinical reviewer; named owner unassigned.
- Requirements: R03, R05, R12. Planned verification: AT04, AT05, AT11, AT14 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Train users on limitations and review expectations.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H006 — Clinical content leaves device
- Lifecycle: Architecture; operation. Cause/trigger: Remote provider, diagnostic upload, model endpoint or staff lookup receives dictation state.
- Patient harm: Confidentiality breach causes distress or loss of trust affecting care; separate information-governance consequences also apply.
- Proposed control C006: Enforce local clinical inference at backend; isolate explicit staff lookup from clinical state; outbound canary testing; no cloud fallback or content telemetry.
- Owner role: Security engineer; named owner unassigned.
- Requirements: R15, R09. Planned verification: AT01, AT02, AT16 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Verify endpoint policies and no clinical content in lookup requests.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H007 — Clinical content persists or reaches unintended recipients
- Lifecycle: Storage; operation; disposal. Cause/trigger: History, logs, crash dumps, redirected storage or clipboard sync retains sensitive content.
- Patient harm: Disclosure or cross-patient reuse causes distress or unsafe care.
- Proposed control C007: Ephemeral buffers; no default history/content logs; validate device-local paths; assess OS clipboard/swap behaviour and clear owned data safely.
- Owner role: Security engineer + deployment lead; named owner unassigned.
- Requirements: R15. Planned verification: AT16, AT19, AT18 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Check clipboard history/sync, storage redirection and retention policy.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H008 — Unexpected microphone capture or wrong device
- Lifecycle: Capture; use. Cause/trigger: Readiness confused with dictation; silent device substitution; disconnect/reconnect error.
- Patient harm: Unrelated speech contaminates record or key speech is missed.
- Proposed control C008: Distinct readiness/capture/processing states; explicit selection; no silent switch; packet-confirmed readiness; cancel and release reliably.
- Owner role: Audio engineer + UX engineer; named owner unassigned.
- Requirements: R11, R12. Planned verification: AT10, AT14 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Validate headset and shared-space workflow; recognise active capture.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H009 — Untrusted practice-site content poisons dictionary or escapes lookup boundary
- Lifecycle: Staff lookup; import. Cause/trigger: Web instructions, redirect, private endpoint fetch or malicious name content affects extraction.
- Patient harm: Incorrect staff attribution or malicious application behaviour affects care.
- Proposed control C009: User-initiated public-site fetch only; bounded redirects/size; block private endpoints; treat content as data; review names; dictionary cannot authorise fuzzy replacement.
- Owner role: Security engineer + vocabulary engineer; named owner unassigned.
- Requirements: R09, R10, R15. Planned verification: AT09, AT02 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Validate practice URL and staff list before import.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H010 — Unsupported model, hardware or language degrades fidelity
- Lifecycle: Provisioning; inference; updates. Cause/trigger: Wrong model revision, accent/language mismatch or low memory reduces accuracy or latency.
- Patient harm: Clinical omissions or incorrect text delay or misdirect care.
- Proposed control C010: Pin model/configuration; evaluate representative synthetic cases and hardware; show capability limits; no unsupported silent downgrade.
- Owner role: Model engineer + clinical reviewer; named owner unassigned.
- Requirements: R01, R02, R13. Planned verification: AT13, AT15, AT20 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Approve hardware, model and language configuration.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H011 — Dependency or model update invalidates controls
- Lifecycle: Supply chain; change; release. Cause/trigger: Handy change, reused component or altered model bypasses safety logic.
- Patient harm: Previously controlled transcription or insertion error recurs.
- Proposed control C011: Version inventory; safety-impact review for every update; regression and rollback evidence; issue safety report for changed risk.
- Owner role: Release engineer; named owner unassigned.
- Requirements: R16, R15. Planned verification: AT03, AT15, AT20 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Review compatibility and retrain/revalidate after updates.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H012 — Local integration or permissions fail insecurely
- Lifecycle: Integration; deployment. Cause/trigger: Sidecar exposed, clipboard restoration fails, accessibility permission or EHR integration differs.
- Patient harm: Misrouting, loss or corruption of clinical documentation.
- Proposed control C012: Assess actual IPC topology; least privilege; test clipboard/focus and Windows/Mac/EHR combinations; fail visibly; loopback alone is insufficient.
- Owner role: Platform engineer + deployment lead; named owner unassigned.
- Requirements: R01, R05, R15. Planned verification: AT15, AT18, AT02 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Test target applications and local permissions.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H013 — Accessibility or mode feedback causes use error
- Lifecycle: UX; use. Cause/trigger: Colour-only state, keyboard trap, poor contrast or unclear labels misleads user.
- Patient harm: Recording/insertion error leads to missing or wrong clinical record.
- Proposed control C013: Non-colour state cues; keyboard/focus testing; screen-reader and reduced-motion assessment; user validation.
- Owner role: UX engineer + clinical reviewer; named owner unassigned.
- Requirements: R12, R11. Planned verification: AT14, AT10, AT11 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Assess accessibility needs and usability in practice.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H014 — Deployment, training or fallback is unsuitable
- Lifecycle: Commissioning; deployment; use. Cause/trigger: Unreviewed local workflow, immediate-paste configuration, no downtime procedure or unclear responsibilities.
- Patient harm: Unsafe reliance on unavailable or misconfigured dictation delays care.
- Proposed control C014: Deployment-specific DCB0160 review; target-system tests; training; manual fallback; local acceptance of transferred controls.
- Owner role: Deployment lead + local clinical reviewer; named owner unassigned.
- Requirements: R01, R05. Planned verification: AT11, AT15, AT18 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Own local workflow, training and downtime plan.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H015 — Safety incident or retirement fails to trigger action
- Lifecycle: Monitoring; maintenance; decommission. Cause/trigger: No incident route, ignored near miss, unresolved update defect or incomplete decommissioning.
- Patient harm: Known error repeats or residual data harms patients.
- Proposed control C015: Incident/near-miss process; stop-use/rollback criteria; reassess safety case; version audit; decommission plan and evidence.
- Owner role: Safety lead + deployment lead; named owner unassigned.
- Requirements: R15, R16. Planned verification: AT16, AT19 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: none. Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Report incidents locally; remove runtime data/access on retirement.
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## H016 — Baseline application auto-paste skips default clinician review
- Lifecycle: Insertion; integration. Cause/trigger: Pinned Handy baseline pastes transcribed/post-processed text automatically after a configurable delay, with no confirm step; this default is inherited unless explicitly overridden.
- Patient harm: Unreviewed ASR or local-model error reaches the patient record before a clinician can catch it.
- Proposed control C016: Override baseline immediate-paste default as the current working default, not a fixed architectural gate; require an explicit confirm action before every insertion regardless of whether the safety reviewer flagged suggestions, using the existing review capture state. Experience-based (clinical and prior dictation-product use), not yet evidenced against this implementation; revisit through ordinary change-assessment as evidence accumulates, unlike the on-device-processing contract (ADR-007 in DECISIONS.md), which stays non-negotiable.
- Owner role: Desktop engineer + clinical reviewer; named owner unassigned.
- Requirements: R18, R05, R10. Planned verification: AT22 in [acceptance plan](../ACCEPTANCE-TESTS.md).
- Implementation refs: local spike `verba/review-before-insert` @ `b9bf152d`, not adopted (SR006, [CA-001](changes/CA-001-review-before-insert.md)); archived patch applies to imported apps/verba (SR007, ADR-010). Verification/effectiveness evidence: none. New hazards from controls: review pending.
- Initial risk: S/L/score not assessed. Residual risk: S/L/score not assessed. Clinical scenario interview and rationale pending.
- Deployer control: Confirm the shipped build defaults to insertion review; any change to that default follows the documented change-assessment process; this is the current default, revisable via change-assessment (ADR-009).
- Status: open; controls proposed; residual-risk acceptance not granted. Identified 27 October 2026. Review at affected change and before release.

## Hazard record contract
Each entry must distinguish cause, hazardous situation and patient harm; record retained controls and clinical scenario assumptions when assessed. Maintain owner, initial/residual S/L with rationale and confidence, control mechanism/type, implementation revision, verification and effectiveness evidence, new-hazard review, status, decision authority, review date, transfer recipient/acknowledgement and linked changes/incidents.
At this intake stage the causal narrative is seeded; detailed scenario decomposition and estimates are intentionally unfinished.

## SR005 comparator safety traceability — 2 November 2026
R19–R23 and AT23–AT27 are defined in [the evaluation plan](../EVALUATION-PLAN.md). H001/C001 and H004/C004 require critical meaning and vocabulary checks (AT24/AT25); H003/C003 completeness and H005/C005 mode/over-trust checks (AT25/AT26); H006/C006 and H007/C007 synthetic-only comparator isolation and no-egress/no-retention checks (AT23/AT27 plus AT01/AT02/AT16/AT19); H010/C010 frozen model/configuration and per-platform measurement (AT23/AT27). H002/C002 insertion safeguards remain required.

Zero unresolved critical semantic failures, invented facts or unconfirmed meaningful insertion is the finite-suite progression gate. Readability, WER and comparator performance cannot outweigh this gate. Critical raw ASR errors must be scored against independent reference audio, even if transformations preserve raw words. Detectors do not prove equivalence; clinician review remains necessary.

All controls remain proposed, risks unassessed and evidence pending. No Exxx implementation/effectiveness evidence or release approval follows from this amendment. Top-three priorities H001/H002/H003 are unchanged provisionally, without new clinical risk scores. See CHANGE-ASSESSMENT.md, SR005, for scenarios and limitations.
