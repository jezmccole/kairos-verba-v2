# Upstream source references
Handy: https://github.com/cjpais/Handy
Pinned assessment commit: `7bfb2e2c934b798bcf6e3627653aed2439996f89` (main as inspected 27 October 2026).
Its package manifest identifies version 0.9.8. This does not mean main is identical to release v0.9.8, nor that this matches the user's installed application.
The latest release endpoint reported v0.9.8 during intake; release commit comparison remains a separate baseline decision.

The git submodule at handy/ preserves an exact source reference without copying files or rewriting Handy history. It is for read-only assessment. Since ADR-010 the application source is a project-owned import of this same commit at apps/verba (see [apps/README.md](../apps/README.md)); diff the two to see every Verba change. No dependencies or models are installed by adding this reference.

On an approved Mac environment with Git already installed and authenticated:
```text
git clone --recurse-submodules https://github.com/jezmccole/kairos-verba-v2.git
```
For an existing clean, synchronised checkout:
```text
git submodule update --init upstream/handy
```
The Windows parent checkout was repaired on 2 November 2026; check status before source initialisation and preserve unfinished work. See docs/WORKSPACE-VERIFICATION.md. Optional references remain uninitialised until needed.
A standard clone without recursion leaves the reference directory unpopulated until initialisation. Never use a submodule update that follows moving upstream branches for a reproducible assessment.

Decided in ADR-010: an explicit application directory (apps/verba) with a documented upstream update strategy. Do not maintain two desktop shells or add a Python service merely to reuse a small correction function.
The full upstream MIT licence remains inside the referenced repository; preserve notices in any future source import. Model, dependency and asset terms require separate review.

## Other source references
Existing Verba v1 is pinned at reference/verba-v1; a selected MicLens source snapshot is in reference/miclens. See [reference guide](../reference/README.md). These are for selective reuse within the Handy-based application, not alternative foundations.
