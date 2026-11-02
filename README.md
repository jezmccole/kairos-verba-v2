# Kairos Verba v2

A new documentation-first workspace for a Kairos-branded, entirely local clinical dictation application for Windows and macOS. Intended primarily for clinicians, with potential wider NHS use.

Status: preparation work is consolidated on `main`. Handy source is imported into `apps/verba` as the project-owned foundation (ADR-010); product integration, privacy hardening and clinical evaluation remain pending. No clinical release is authorised.

Start with [project status and the single work pathway](docs/PROJECT-STATUS.md). Use `main` for the current agreed baseline; short-lived branches and PRs carry individual changes back into it.

## Location and repository status
Workspace: `\\sh-gleadless\users\jezmccole\Documents\ChatGPT\🙊 Kairos Verba _ Medical Scribe\kairos-verba-v2`.
This is a UNC network-share workspace on the user's Windows environment, not device-local clinical storage. No clinical data may be stored here.
Git status is recorded in [workspace verification](docs/WORKSPACE-VERIFICATION.md). Private GitHub repository: [jezmccole/kairos-verba-v2](https://github.com/jezmccole/kairos-verba-v2). Verified 27 October 2026. See [contribution guide](CONTRIBUTING.md) for Windows/Mac hand-offs.

## Engineering preparation
- [Initial source assessment](docs/INITIAL-SOURCE-ASSESSMENT.md)
- [Recovered source pack and conflicts](docs/SOURCE-RECONCILIATION.md)
- [Engineering work queue](docs/ENGINEERING-READINESS.md)
- [Pinned Handy reference and Mac clone instructions](upstream/README.md)

Handy `7bfb2e2c` is imported at `apps/verba` as project-owned application source ([provenance](apps/README.md)); `upstream/handy` preserves the assessment reference to the same source revision. These are not two application products. Historical hosted compilation is recorded in BASELINE.md; application builds now run only when manually requested. Clinical adaptations are not yet verified.

## Read these documents
- [Sources and limitations](docs/SOURCES.md)
- [All 23 discovery decisions](docs/DISCOVERY-DECISIONS.md)
- [Product requirements](docs/PRD.md)
- [Handy, Kairos Verba and MicLens comparison plan](docs/SOURCE-COMPARISON.md)
- [Proposed architecture](docs/ARCHITECTURE.md)
- [Security and privacy](docs/SECURITY-PRIVACY.md)
- [Safety and acceptance tests](docs/ACCEPTANCE-TESTS.md)
- [Roadmap](docs/ROADMAP.md)
- [Architecture decision log](docs/DECISIONS.md)
- [Change log](CHANGELOG.md)

## Working rules
Use synthetic examples only. Keep clinical audio, transcripts and clinical text on the device. Do not install tools, fetch executable dependencies, run builds, alter workstation policies or bypass NHS restrictions without approval. Documentation creation does not authorise execution or deployment.
Use the selected Handy foundation and compare source before porting individual features. Preserve licences and attribution; project licensing is pending that assessment.

## Confirmed foundation and privacy contract
Handy is the chosen application foundation. Existing Verba and MicLens supply verified features, tests and design lessons to integrate into that base. The imported source is still unmodified Handy, not yet a runnable Verba application.
Clinical transcription and processing must remain entirely on-device. User-initiated public practice-website lookups are permitted for find-my-staff-spellings, with review before dictionary import and no clinical content in requests. See [current decisions](docs/DECISIONS.md), ADR-006 and ADR-007.

## Reference code material
[Verba v1 and MicLens references](reference/README.md) are included on `main`: Verba is a private pinned submodule, and MicLens is a hash-identified local source snapshot. Handy remains the chosen application base. Reference code is not automatically incorporated into the running application.

## Clinical safety throughout development
[Clinical risk management file](docs/safety/README.md): DCB0129 plan, [top three hazards](docs/safety/TOP-THREE-HAZARDS.md), full hazard/control register, [risk matrix and clinical interviews](docs/safety/RISK-MATRIX.md), safety case and incident process, plus mirrored DCB0160 deployment templates. Current status: draft, unassessed risks and proposed controls; no clinical release approval.
AGENTS.md, CLAUDE.md, Cursor rules and the PR template make safety impact assessment part of every change. The safety-traceability check validates structure only and must remain in future build pipelines.

## Application baseline and session freshness
The application build target is [apps/verba](apps/verba), imported Handy source ([provenance](apps/README.md)). See [baseline scope/status](docs/BASELINE.md), [platform parity](docs/PARITY.md), and the mandatory [session-start review](docs/SESSION-START.md). No clinical use is authorised by successful compilation.

## Heidi Dictate comparator requirements
The [evaluation plan](docs/EVALUATION-PLAN.md) defines paired baseline/candidate/Heidi testing, evidence limits, synthetic recordings and semantic/privacy gates. Current PRD, architecture (TDD), roadmap, acceptance and safety records include R19–R23/AT23–AT27; benchmark execution and clinical validation remain pending.
