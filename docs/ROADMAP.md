# Delivery roadmap
No dates or completed implementation milestones are implied.

| Stage | Deliverables | Exit gate |
|---|---|---|
| 0 Documentation foundation | This workspace, all 23 decisions, source register, proposed requirements/design/tests | Documents verified; missing uploads visibly tracked |
| 1 Source reconciliation and comparison | Ingest Local_Clinical_Dictation pack; inspect Handy/Verba/MicLens revisions, licences, data flows and tests | Traceability complete, source matrix and baseline choice reviewed |
| 2 Approved feasibility assessment | On authorised hardware, evaluate recognition engines, ASR editing capability, capitalisation origin and local model needs | Offline/privacy evidence, performance baselines and model decision |
| 3 Product foundation | Licensed baseline integration, Kairos branding, platform adapters, model provisioning | Basic dictation and failure regressions pass on both platforms |
| 4 Clinical pipeline | A–D, deterministic controls, reviewed vocabulary, local suggestions, raw comparison | Safety and no-egress gates pass; no generated missing facts |
| 5 UX and readiness | Profiles, preview/paste, Bluetooth modes, MicLens-inspired themes and accessibility | Capture/target/focus/parity suite passes |
| 6 Deployment readiness | Approved packaging, installer/update review, documentation, organisational reviews | Signed-off release evidence and approved deployment route |

Current, 2 November 2026: preparation PRs #1–#3 are merged into main. Handy is selected; its source is imported into apps/verba (ADR-010, 2 November 2026); Verba v1 and a selected MicLens snapshot are retained as references. The recovered historical documents are initially reconciled; identity with original uploads remains unverified. Historical hosted Windows/Mac compilation is recorded in BASELINE.md; no clinical runtime/evaluation evidence is implied. Detailed feature comparison, privacy hardening and approved feasibility evaluation remain open. See PROJECT-STATUS.md and ENGINEERING-READINESS.md for the single current pathway.
The foundation decision is settled; source/feature assessment and safe integration continue. Execution on this NHS machine is a separate approval boundary. Use approved MacBook environment if required; cross-platform support remains a product goal.

## Ongoing documentation
Update requirement/test traceability with every feature. Record architectural choices in DECISIONS.md, changes in CHANGELOG.md, source revisions/licences in SOURCES.md and new hazards with controls in the safety plan.

## Comparator amendment and staged gates — 2 November 2026
The Handy foundation decision remains authoritative; comparator evaluation is part of the same delivery pathway.

| Stage | Additional deliverable | Exit evidence |
|---|---|---|
| 2: P1 measurement | Freeze baseline/configuration, synthetic corpus, reference annotations, metric definitions, numerical performance budgets and comparison margins before tuning; document Heidi version/settings and evidence limits | Reviewed protocol and corpus manifest; no superiority claim; approved test environment |
| 4: P1 clinical pipeline | Context-sensitive vocabulary and critical-meaning review gate (R20/R21) | AT24/AT25 and existing privacy/safety regressions; zero unresolved critical benchmark failures |
| 4–5: P2 modes | Visible A–D contracts with explicit C/D selection and capability handling (R22) | AT26; clinician checks of additions/omissions and mode-switch acceptance invalidation |
| 5: P2 measurement | Paired baseline/candidate/Heidi trial, per-platform performance/privacy evidence (R19/R23) | AT23/AT27; report errors, timeouts, tails, correction effort and unavailable comparator cells |
| 6: release | Review semantic gates before speed/readability results; carry limitations to deployment pack | Required controls evidenced and clinical/organisational approvals; comparative win never substitutes for safety acceptance |

No cloud functionality, automatic EHR-context collection, installation, model experiment or clinical deployment is authorised by these documentation changes. Evaluation remains pending; numerical speed/accuracy budgets require baseline measurement and prospective review.
