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

Current: Stage 1 intake begun. Six historical source documents recovered from existing Verba and initially reconciled; exact original upload versions remain unverified. Handy and Verba revisions pinned and selected source files assessed. Full source comparison, MicLens discovery and application baseline selection remain open. No model experiments, installs or builds performed.
Stage 1 is read-only until integration is justified. Execution on this NHS machine is a separate approval boundary. Use approved MacBook environment if required; cross-platform support remains a product goal.

## Ongoing documentation
Update requirement/test traceability with every feature. Record architectural choices in DECISIONS.md, changes in CHANGELOG.md, source revisions/licences in SOURCES.md and new hazards with controls in the safety plan.
