# Handy application baseline
## Scope
Handy is the selected code foundation. Since ADR-010 (2 November 2026), apps/verba is project-owned source imported unmodified from Handy 7bfb2e2c934b798bcf6e3627653aed2439996f89 with `git subtree --squash`; upstream/handy remains the read-only reference at the same commit. It is the build target, not a separate new application rewrite.
The full original source, assets, lockfiles and MIT notice are imported; provenance (upstream URL, commit, tree hash) is recorded in apps/README.md and the squash commit's `git-subtree-split` trailer, and full upstream history stays reachable via upstream/handy. No application source changes, clinical hardening, rebranding or model experiments are included in this baseline.
This source is NOT approved for clinical use. Remote post-processing and persistence paths identified in source assessment remain; do not launch with real clinical content.

## Local Windows evidence — 27 October 2026
Cloned public Handy source into apps/verba and checked out the exact pinned revision. No dependencies installed, application build or application launch on the NHS workstation.
Git and bundled Node are available on PATH; Bun, Rust/Cargo and CMake were not found on PATH. The direct parent project Git connection is still not authenticated/synchronised; no attempt to bypass policies.
Source acquisition used approved execution after restricted networking/configuration failed.

## Hosted baseline checks
Since SR004 (27 October 2026) the hosted workflow is manual-only (`workflow_dispatch`); native builds run locally on the Mac by default. The last hosted Windows x64 and macOS ARM64 compiles ran on 27 October 2026 against this pinned commit and are historical evidence only. Windows compilation has no current routine route: Parallels Windows 11 VM or Mac cross-compile, to be decided when needed. Pushing commits does not start a compile.
When dispatched, the baseline workflow performs safety structural checks, frontend build and locked native debug compilation on Windows x64 and macOS ARM64. It uses isolated GitHub-hosted runners; no signing, packaging, release publishing, clinical audio or interactive application launch.
It builds the in-repo apps/verba source, without fetching private Verba reference submodules. Windows Vulkan SDK and SPIRV headers are provisioned on the hosted runner only, following upstream build requirements. Tools/actions are recorded; Bun latest and Rust stable remain moving toolchains until successful environment versions can be selected and pinned.
The build is a baseline compatibility experiment, not reproducibility or clinical assurance. Hosted downloads contain no clinical content; runtime staff-lookup/privacy contracts remain unchanged.
Compilation does not verify microphone capture, Bluetooth, shortcuts, clipboard/paste or EHR interactions.

## Mac pickup
Clone normally (apps/verba is ordinary tracked source); initialise upstream/handy or reference submodules only when needed. Read SESSION-START.md, current safety records and PARITY.md first. Check source revision and recent CI failures before installing anything. Existing model settings/data from another Handy installation must not be assumed safe to reuse.
Any native setup/installations on the Mac need the user's authorised scope; this session makes no claim to have configured that machine.

## Next implementation
Source ownership is decided (ADR-010): Handy is imported into apps/verba; upstream updates follow apps/README.md. The first candidate modification is the review-before-insert spike (CA-001), applied on its own branch and PR once reviewed.
Prioritise H006/H007 local-only processing and transient content, then H001/H002/H003 confirmation, session and failure controls. Keep native Windows/macOS parity visible from the first change.
