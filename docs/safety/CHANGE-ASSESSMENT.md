# Safety change assessment
Every PR states `Safety impact: affected` or `Safety impact: none` with a specific rationale in its description (see `.github/PULL_REQUEST_TEMPLATE.md`; CI checks it).

A full entry below is required, before design/implementation and updated with results before merge, when a change touches:
- hazards, controls or evidence in the safety file, and clinical requirements or acceptance tests wherever maintained (including docs/PRD.md and docs/ACCEPTANCE-TESTS.md);
- application code, models or prompts;
- dependencies, configuration/settings or deployment;
- clinical-facing UI/UX or information for safe use;
- anything that bypasses, removes or weakens a control, including this process.

Navigation, typo, status, handover and Git-housekeeping changes with no clinical effect need only the PR description's rationale. If unsure, write the full entry. Proportionate to the current pre-implementation phase; revisit before Verba application code is adopted or any clinical use.

- Change ID/PR/commit and affected versions:
- Safety impact: affected / none, with specific rationale:
- Hazard IDs Hxxx (new hazards get stable IDs):
- Patient scenarios, causal paths and changed assumptions:
- Initial risk judgement, clinical reviewer/date, exposure and uncertainty:
- Control IDs Cxxx; design mechanism, alternatives and possible new hazards:
- Implementation files/commit:
- Verification/effectiveness evidence IDs Exxx and ATxxx; failures/untested cases:
- Residual judgement and acceptance status; CSO review required:
- Top-three ranking reviewed; rationale if unchanged:
- DCB0129 plan/log/report and DCB0160 mirror/transfer impacts:
- Incident/training/information-for-safe-use/update/rollback effects:
- Named owner and next review:

No-impact claims require human review, not a checkbox alone. Changes that bypass, remove or weaken controls require explicit clinical/safety assessment. Agents may propose scores, never invent clinical judgements or sign-offs.

## SR005 — Heidi comparator documentation amendment, 2 November 2026
Safety impact: affected. Documentation defines proposed safeguards and evaluation, not implementation or risk acceptance.

- Scope: R19–R23, current PRD/TDD architecture/roadmap, AT23–AT27 and evaluation protocol; historical reference pack unchanged. Local main has no commit; files reported untracked. Remote engineering/handy-baseline reviewed at fadcf22225062d8d0aeaf15fee74ac3b871dfc57; existing draft PRs #1/#2 preserved. Check-runs access returned 403; no hosted-check success inferred. Publication uses a separate comparator branch and PR based on that reviewed revision.
- Hazards/controls: H001/C001 meaning changes; H003/C003 omissions; H004/C004 vocabulary substitutions; H005/C005 polished-output over-trust; H006/C006 external disclosure; H007/C007 retention; H010/C010 model/environment mismatch. H002/C002 target/session checks remain mandatory.
- Scenarios: contextual vocabulary replaces a sound-alike medicine; structured prose invents a normal examination; a benchmark recording identifies a person; output looks fluent despite lost negation. Proposed controls are conservative suggestions, immutable raw output, critical relation review, non-identifiable synthetic recordings and independent reference scoring.
- New control risks: false negatives/alert fatigue, benchmark leakage, unrepresentative synthetic voices and automation bias. Mitigate through blinded scoring, held-out scripts, false-alert reporting, explicit limitations and clinician review; effectiveness pending.
- Verification: AT23–AT27 planned; existing AT01–AT21 retained. Structural checks recorded in COMPARATOR-HANDOVER.md; no application test or Exxx control-effectiveness evidence asserted.
- Initial/residual S/L, exposure, likelihood and severity rationale remain unassessed; clinical interview and CSO review pending. No hazard closed, control promoted or residual score reduced.
- Top three reviewed and unchanged provisionally: H001/H002/H003 remain broad serious-harm paths; no new empirical evidence justifies re-ranking. Formal clinical assessment still required.
- DCB0129 full log, canonical register, top three and safety case updated together; DCB0160 mirror transfers protocol/configuration limits and local validation. Training must distinguish readability from fidelity and confirm final meaning/patient/field; no new deployment route or change to incident/rollback procedures.
- Owner role: clinical reviewer with pipeline/security/model engineers; named assignment pending. Next review: before evaluation execution and after model/profile/dictionary changes. No approvals invented.

## Relationship to existing decisions
These are current evaluation and progression criteria, revisable through ordinary safety change assessment as evidence accumulates (ADR-009). ADR-007's on-device clinical-processing boundary remains non-negotiable. Existing R18/AT22 and H016/C016 retain explicit confirmation before every insertion, including clean output with no flagged suggestion; the comparator work does not re-enable immediate paste.

## Repository consolidation — 2 November 2026
Safety impact: none to clinical processing or control behaviour. Merges the already reviewed preparation/comparator records into main and corrects stale navigation/status statements. PROJECT-STATUS.md is a navigation index; maintained PRD, acceptance tests, canonical register, controls, scores and safety-case approvals remain unchanged. H001–H016/C001–C016 are not implemented, weakened or marked effective by this housekeeping. No new Exxx evidence or application execution. Top-three ranking, DCB0129 plan/log/report and DCB0160 mirror need no substantive change because no risk/control/transfer requirement changes. Human documentation review remains required; risk assessment and clinical approvals remain pending.

## Local Git repair and cross-device continuity — 2 November 2026
Safety impact: none to clinical processing or controls. Restores a backed-up parent checkout to the reviewed GitHub baseline, establishes main tracking/fast-forward-only pulls, and records preservation of late unpushed Mac work. Existing apps/verba source unchanged; optional reference submodules not downloaded. No runtime/model/prompt/retention/insertion behaviour changed. H001–H016/C001–C016, scores, Exxx evidence, top-three ordering, DCB0129 safety case and DCB0160 transferred controls unchanged. No clinical execution, build or installation; Mac state remains unverified. Documentation/process review does not imply control effectiveness or risk acceptance.

## SR006 — Mac review-before-insert spike reconciled, 2 November 2026
Safety impact: none to clinical processing or control behaviour from this reconciliation. Brings the Mac's unpushed 27 October 2026 assessment of the review-before-insert spike into main. Full assessment: [CA-001](changes/CA-001-review-before-insert.md). The Mac recorded it as SR005; it is renumbered SR006 because main had already assigned SR005 to the Heidi comparator review, which keeps its ID. C016 gains an implementation reference to the unadopted spike (`apps/verba` commit `b9bf152d`, preserved as a patch on branch `archive/verba-v2-review-before-insert-spike`) and stays proposed. The `apps/verba` submodule pointer stays pinned at `7bfb2e2c`; the spike source is not merged. R18/AT22, H016/C016, ADR-009 and the comparator additions R19–R23/AT23–AT27 are unchanged. No Exxx evidence, scores, top-three ordering, DCB0129 safety case or DCB0160 mirror change. AT22 not run, Windows not compiled, EHR targets untested. Source-ownership decision and CSO review still required before adoption. No risk accepted. Review record SR006 and C016 refer to that archive branch (renamed from backup/mac-2026-11-02-handy-baseline on 2 November 2026; same commit, reference update only).

## Proportionate change assessment — 2 November 2026
Safety impact: affected (process). Narrows when a full entry in this file is required; it does not change clinical processing, controls or scores. Every PR still states safety impact and rationale, via the existing PR template and CI check, with a template note marking the lighter path for housekeeping. Full entries remain required for the safety file, application code, models/prompts, dependencies, settings, deployment, clinical-facing UX and anything weakening a control. Doc-only housekeeping (navigation, typos, status, handover, Git repair) is recorded in the PR description only. Reason: at this pre-implementation, no-exposure phase, housekeeping entries were crowding this log and causing ID collisions without adding risk information. Residual risk: a safety-relevant change misclassified as housekeeping; mitigated by the concrete scope list, "if unsure, write the full entry", and human PR review. Structural checker and its CI gate unchanged. Approved in principle by the project owner (clinician) on 2 November 2026; not a CSO sign-off. Revisit before Verba application code is adopted or any clinical use.

## SR007 — Verba v2 source ownership: Handy imported into apps/verba (ADR-010), 2 November 2026
Safety impact: affected (application source ownership, build workflow and deployment route are in scope). No change to application behaviour: the imported tree is byte-identical to Handy 7bfb2e2c, the code the earlier assessments described.

- Change ID/PR/commit and affected versions: branch `engineering/verba-v2-source-import`, PR to follow. Commits: submodule removal, the subtree squash of Handy `7bfb2e2c934b798bcf6e3627653aed2439996f89`, and docs/CI. Imported tree hash `87650d2525732f1703516d7cf10157f0cc42a40a` equals Handy's.
- Safety impact: affected, as above. Code identical; what changes is who owns and can modify it, and how upstream updates arrive.
- Hazard IDs: H010 (configuration/version identity, C010 pinning) and H016 (spike apply route). No new hazard ID proposed.
- Patient scenarios, causal paths and changed assumptions:
  - Unreviewed edits could now be made directly to application code that was previously unpushable. Mitigation: every apps/verba change needs a reviewed PR and a full entry here (CLAUDE.md, AGENTS.md, apps/README.md).
  - An upstream Handy security or correctness fix might go untaken, because updates are manual. Mitigation: apps/README.md update procedure and a check at each review. Effectiveness: unverified.
  - Repo-wide ignore rules could hide tracked Handy files (the VAD model, UI sounds, model-settings code). Mitigation: four narrow `.gitignore` negations; a gate confirms no tracked file is ignored.
- Initial risk judgement, clinical reviewer/date, exposure and uncertainty: not assessed. No likelihood or severity proposed; clinical interview pending.
- Control IDs: C010 (identity is recorded as the tree hash in apps/README.md and the PARITY.md row); C016 unchanged and proposed (apply route updated in the register implementation refs and CA-001). No control status changed.
- Implementation files/commit: `.gitmodules`, `.gitignore`, `apps/verba/**` (import), `apps/README.md`, `.github/workflows/handy-baseline.yml` (builds the in-repo tree; still manual-only), status docs, CLAUDE.md, AGENTS.md, hazard-register.json (C016 refs, SR007), HAZARD-LOG.md, CA-001.
- Verification/effectiveness evidence: structural gates only, on the Mac: imported tree hash, 471 files, no ignored tracked files, line-ending renormalisation clean, spike patch `git apply --check` clean, both safety scripts pass. No Exxx evidence; no ATxx run. No build run, because the source is byte-identical. The hosted workflow was not dispatched.
- Residual judgement and acceptance status: not assessed; CSO review required. No acceptance asserted.
- Top-three ranking reviewed; rationale if unchanged: unchanged. No behaviour change, so no basis to re-rank H001/H002/H003.
- DCB0129 plan/log/report and DCB0160 mirror/transfer impacts: register and full log updated (C016 refs, SR007). DCB0160 mirror unchanged: no deployment-facing behaviour changed. Software identity for any future deployment is now this repository's commit plus apps/README.md provenance.
- Incident/training/information-for-safe-use/update/rollback effects: rollback means reverting the three commits, which restores the submodule pointer to the same Handy commit. On the NHS workstation (git only, never build): move any populated `apps/verba` folder aside before `git pull` if git reports it would be overwritten.
- Named owner and next review: owner role, desktop engineer plus clinical reviewer; named assignment pending. Next review: before the first apps/verba modification (CA-001 adoption) and at each upstream update.
