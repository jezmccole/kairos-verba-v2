# apps/ — Verba v2 application source

`apps/verba` is the Kairos Verba v2 application. It is project-owned source imported from Handy (ADR-010 in [docs/DECISIONS.md](../docs/DECISIONS.md)). It is not yet a Verba implementation: at import it is byte-identical to upstream Handy.

## Provenance
| Item | Value |
|---|---|
| Upstream | https://github.com/cjpais/Handy |
| Imported commit | `7bfb2e2c934b798bcf6e3627653aed2439996f89` (`v0.9.8-31-g7bfb2e2c`, main as inspected 27 October 2026) |
| Imported tree hash | `87650d2525732f1703516d7cf10157f0cc42a40a` (471 files) |
| Method | `git subtree add --prefix=apps/verba … --squash`, 2 November 2026; the squash commit carries `git-subtree-split: 7bfb2e2c…` |
| Licence | MIT, Copyright (c) 2025 CJ Pais: [apps/verba/LICENSE](verba/LICENSE), kept unchanged. Model, dependency and asset terms need separate review. |
| Read-only reference | `upstream/handy` submodule at the same commit |

Check the import is untouched: `git rev-parse HEAD:apps/verba` equals the tree hash above until the first reviewed Verba change. After that, `diff -r upstream/handy apps/verba` (excluding build output) lists every Verba change.

## Changing apps/verba
Every change goes through a reviewed PR with a full [change assessment](../docs/safety/CHANGE-ASSESSMENT.md). Builds run on the Mac or the Parallels Windows VM only, never on the NHS workstation. Handy's own `AGENTS.md`/`BUILD.md` inside `apps/verba` describe its build.

## Taking upstream Handy updates
On a new branch, on the Mac:
```text
git subtree pull --prefix=apps/verba https://github.com/cjpais/Handy.git <tag-or-sha> --squash
```
Resolve conflicts with Verba changes, move `upstream/handy` to the same commit, update this table, and raise one PR with its own change assessment. Check Handy releases for security fixes at each review; nothing notifies us automatically.

## Pending spike
The review-before-insert spike (CA-001, H016/C016) is not applied. To adopt it later, on its own branch:
```text
git show origin/archive/verba-v2-review-before-insert-spike:backup/mac-2026-11-02/apps-verba-b9bf152-review-before-insert.patch > spike.patch
git am --directory=apps/verba spike.patch
```
