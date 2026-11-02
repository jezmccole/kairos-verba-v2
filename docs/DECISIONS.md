# Architecture decision log
## ADR-001 — Entirely local clinical processing
Accepted by Q21. No clinical data or clinical inference goes to remote services. Explicit non-clinical downloads/lookups are isolated.
## ADR-002 — Compare before integrating
Accepted by Q23, informed by Q1/Q3. Prefer Kairos-branded Handy integration if source evidence and licensing support it. No rewrite or baseline selected yet.
## ADR-003 — Evaluate ASR before separate local LLM
Accepted direction from Q19. Candidate recognition models and their editing capabilities need measured validation; another model is conditional.
## ADR-004 — Proposed bounded pipeline
Proposed. Separate capture, recognition, formatting, optional local transformation, safety review and insertion. Framework and storage are pending source comparison.
## ADR-005 — Documentation-only share workspace
Operational decision for this task. Use the authorised project share for non-clinical documents; clinical runtime storage must be device-local. Never infer that a Windows-visible UNC path is local disk.

## ADR-006 — Handy is the selected application foundation
Accepted by explicit user direction, 27 October 2026. Start Kairos Verba v2 from Handy's application code and architecture, reflecting the user's preference for its community-developed engineering base. Source comparison now determines what to bring forward and how to integrate it; it no longer decides between Handy and a wholesale alternative shell.
Retain useful existing Verba clinical vocabulary behaviour, safety contracts, synthetic test cases and reviewed staff-spelling discovery where verified. Learn from MicLens interface and microphone-readiness work once its source is located. Port or adapt these into Handy rather than carrying over a second desktop shell by default.
The pinned Handy submodule is an assessment reference, not yet an imported or runnable Verba implementation (superseded for source ownership by ADR-010). Selecting the exact release/commit for the application import and preserving upstream history/notices remain engineering tasks. The earlier candidate-only wording in intake documents describes the prior assessment state.

## ADR-007 — Clinical processing boundary and staff lookup exception
Clinical audio, transcripts, clinical prompts and processed clinical text must remain on the originating device. This is a non-negotiable product contract; no cloud transcription, remote cleanup or silent cloud fallback.
Website lookups are explicitly permitted for find-my-staff-spellings: a user-initiated public practice-site lookup, followed by review before adding names to a local dictionary. Requests must not include clinical content or patient-derived context, and the lookup component must not access dictation state. This permission is not a general authorisation for other application network features; previously proposed downloads and update checks require separate scope confirmation before implementation.

## ADR-008 — Reuse of existing application work authorised
Explicit user permission, 27 October 2026: reuse and adaptation of code, UX and UI built for the user's other applications is permitted, including Verba v1 and MicLens. These materials are not restricted to read-only inspiration; useful implementations and design elements may be brought into the Handy-based Verba v2 application.
Do not ask for repeated permission for reuse within this scope. Preserve applicable third-party licences and attribution. This authorisation does not assert clearance of third-party branding or assets, change the clinical on-device processing contract, or authorise installations/builds on the NHS workstation. Earlier reference-only descriptions concern the current integration state, not a prohibition on reuse.

## ADR-009 — Only ADR-007 is a hard gate; everything else here is a revisable default
Explicit user clarification, 27 October 2026: requirements and controls adopted before any implementation evidence exists — including R18/H016/C016 (review-before-insert) — are working defaults informed by clinical experience and prior dictation-product use, not permanent architectural locks. They may turn out to be unnecessary, too strict, or safely configurable once real output and usage evidence exists. Revisit them through the ordinary docs/safety/CHANGE-ASSESSMENT.md process as that evidence accumulates; that is a normal update, not a special exception or a bypass of a "hard gate."
The one genuinely non-negotiable constraint in this project is ADR-007's on-device clinical-processing contract, together with its explicit staff-lookup exception. Do not word future requirements, hazard controls or acceptance tests in ways (e.g. "non-configurable", "cannot be bypassed") that imply they carry that same weight unless the user says so explicitly. Avoid accumulating documentation that makes ordinary, evidence-led revision of early defaults look procedurally harder than it should be.

## ADR-010 — Handy source imported into this repository
User decision, 2 November 2026, choosing between a public GitHub fork, a separate private repository and an import. Handy `7bfb2e2c934b798bcf6e3627653aed2439996f89` (v0.9.8-31-g7bfb2e2c, MIT) is imported unmodified into `apps/verba` as project-owned Verba v2 source using `git subtree add --squash`, replacing the `apps/verba` submodule. `upstream/handy` stays a read-only reference submodule at the same commit, so `diff -r upstream/handy apps/verba` shows every Verba change.
Why: one repository and one PR can carry an application change together with its hazard, control and change-assessment references, and one commit identifies the whole assessed system; the code stays private (a GitHub fork of public Handy would be public); both machines need only plain git (the NHS workstation stays git-only, never build). A separate private repository was rejected because safety traceability would span two repositories.
Consequences: Handy licence and copyright notice are retained at `apps/verba/LICENSE`; provenance and the update procedure are in `apps/README.md`. Upstream fixes and security updates are not automatic: they are taken deliberately with `git subtree pull --prefix=apps/verba https://github.com/cjpais/Handy.git <tag-or-sha> --squash`, each in its own PR with a change assessment. Changes to `apps/verba` are in scope for a full CHANGE-ASSESSMENT.md entry. Change record: SR007.
