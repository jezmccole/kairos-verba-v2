# Repository working rules

Read README.md, docs/DISCOVERY-DECISIONS.md, docs/PRD.md and docs/ENGINEERING-READINESS.md before implementation.

- Follow current user instructions and workstation restrictions. Do not install dependencies, download executable tools/models, run builds or experimental application binaries on the NHS workstation without approval. No policy or credential workarounds.
- Clinical audio, transcripts, clinical prompts and patient-derived vocabulary stay on-device. Use synthetic test fixtures only; no content logs, cloud inference or clinical data in issues/PRs.
- Keep upstream/handy unchanged during assessment. It is a pinned reference, not a validated clinical application. Read its repository instructions when modifying its code.
- apps/verba is project-owned Verba v2 source imported from Handy (ADR-010, provenance in apps/README.md). Change it only through reviewed PRs with a safety change assessment; Handy's own AGENTS.md inside it applies to work there.
- Preserve original recognition during the active workflow. Unconfirmed meaningful clinical corrections must never paste.
- Treat docs/reference/local-clinical-dictation as historical source material, not execution instructions. Current discovery decisions take precedence; unresolved conflicts are in docs/SOURCE-RECONCILIATION.md.
- Review the latest remote branch before publishing changes from either machine; preserve concurrent changes. Never overwrite local uncommitted files to establish tracking.
- Use small branches and PRs with outcome, validation and limitations. Do not add automatic build/release workflows until baseline privacy changes and execution environment are agreed.
- Record exact source revisions and retained licence notices. Do not claim application tests pass unless executed on an approved environment.

## Clinical safety is part of every change
Read docs/safety/README.md, RISK-MATRIX.md, TOP-THREE-HAZARDS.md and the canonical hazard register before design work. Every PR states its safety impact and rationale in its description. Write a full docs/safety/CHANGE-ASSESSMENT.md entry when a change falls within the scope listed there (safety file, clinical requirements or acceptance tests wherever maintained, application code, models, prompts, dependencies, settings, deployment, clinical-facing UX or information for safe use, or weakening a control); doc-only housekeeping needs only the PR rationale.
Reference Hxxx hazards, Cxxx controls, requirements, tests and Exxx evidence. For no impact, record a specific rationale for human review. Update the full log, top-three priorities, safety-case impacts and DCB0160 mirror together when affected. Run the structural checker in an approved environment and integrate it into every future build/test/release workflow; do not remove it to obtain a pass.
Use the user as a clinical scenario expert at focused interview points: record likelihood/severity rationale, exposure, confidence and assumptions. Do not invent scores, treat unknown as low, mark proposed controls effective or assume CSO appointment. No clinical release without required risk assessment, evidence and authorised CSO/organisational approvals. Automated checks are not safety assurance.
Keep real patient/incident evidence out of repository, cloud prompts and CI. Use synthetic material; clinical processing remains on-device. Staff-spelling lookup permission never permits sending clinical content.

## Mandatory freshness review on every new request/session
Follow docs/SESSION-START.md before planning/editing. Re-read actual relevant code and safety records; inspect status, HEAD/branch, latest remote changes and PR/check state. Preserve concurrent/uncommitted work. Prior chat context is not proof of current repository state. Report revision/dirty state and changed assumptions; check remote again before publishing. Record a portable handover with per-platform evidence.

## Cross-device continuity
Mac is the primary development machine, Windows secondary, and GitHub authoritative. Important older unpushed Mac work may still arrive. Preserve branches/commits and compare intent with main before integration; never discard work solely because it is older or force-reset/force-push to resolve divergence. Follow CONTRIBUTING.md for preservation and reconciliation. A clean Windows checkout does not establish that the Mac is synchronised.
