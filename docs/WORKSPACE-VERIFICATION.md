# Workspace verification

## Current verification — 2 November 2026
Git fetch/authentication succeeded through the approved execution route. Local main was aligned with origin/main at 81ecc2295fdaa495766e77e762289ac6f445c519 after comparing all parent-project files. Sixty original parent files, original Git metadata and a local-to-main difference report were preserved in the sibling Local-Git-repair-2026-11-02 folder. Parent working tree verified clean; main tracks origin/main and pull.ff=only is configured locally. No global Git settings or security policies were changed.

The existing apps/verba repository is clean at 7bfb2e2c934b798bcf6e3627653aed2439996f89. Optional source references upstream/handy and reference/verba-v1 are registered but uninitialised, not deleted changes. No source dependencies/models installed or application builds/launches performed. Git operations in the restricted tool environment may still emit environment warnings; the approved execution route was used for verification.

GitHub is authoritative, Mac is primary and Windows secondary. Unpushed Mac work was inspected and preserved on 2 November 2026 (branch archive/verba-v2-review-before-insert-spike) and its review-before-insert assessment reconciled into main as SR006; see safety/CHANGE-ASSESSMENT.md. On 2 November 2026 the Mac checkout was moved to main and matches origin/main, with apps/verba back at pinned 7bfb2e2c; merged branches were deleted. The unadopted review-before-insert spike (b9bf152d) survives as a patch on branch archive/verba-v2-review-before-insert-spike (verified to restore an identical tree) and as local branch verba/review-before-insert inside the Mac apps/verba. Windows: fetch with --prune, then fast-forward main. Follow CONTRIBUTING.md to preserve it before updating/reconciling. Use PROJECT-STATUS.md for current navigation.

## Historical intake record — superseded local status
The statements below record 27 October intake limitations, not the repaired checkout's current state.
Verified 27 October 2026.

## GitHub
Private repository: https://github.com/jezmccole/kairos-verba-v2
Owner: jezmccole. Default branch: main.
Published 15 project files (13 Markdown documents plus .gitignore and .gitattributes). Full document tree verified through GitHub after publication at commit c12f01a1b7ec475a2a9370361265f3986fb00434.
GitHub connector read/write is working. No clinical material, credentials, model binaries or patient records were uploaded.

## Windows workspace
Path: `\\sh-gleadless\users\JezMcCole\Documents\ChatGPT\🙊 Kairos Verba _ Medical Scribe\kairos-verba-v2`
Local Git repository initialised; origin fetch/push URL verified as https://github.com/jezmccole/kairos-verba-v2.git.
The working files match the published documents, but this is NOT yet a synchronised Git checkout: local files remain uncommitted and main does not track origin/main.
Direct fetch first failed in restricted networking. An approved retry reached GitHub but could not authenticate because local Git credentials were unavailable. Browser sign-in and the GitHub connector do not supply command-line Git credentials.
Use the connected GitHub service for reviewed publication from this environment until approved local Git authentication is configured. Before updating any remote file, fetch its latest content and compare with local edits to preserve changes made on the Mac.
Do not run pull/checkout over these uncommitted files. Once authentication is available, preserve and compare local files before establishing a normal tracked checkout.
Restricted status checks also reported inaccessible H: global ignore configuration and unsupported .git/sequencer/todo access. No global configuration or workstation policy was changed.

## Mac
No Mac checkout or authentication was configured from this Windows session. Clone the verified repository into an approved Mac development folder and open it in your coding assistant. CONTRIBUTING.md describes the ongoing hand-off workflow.
The GitHub repository carries portable project context; local edits and this chat history are not automatically synchronised.

## Validation and limitations
Markdown files were checked for nonempty content and valid relative links before initial publication.
No tools installed, builds run or application acceptance tests executed.
The UNC share is for project documents only; clinical runtime data must stay on-device.
The six Local_Clinical_Dictation document types have now been recovered from existing Verba at f28e10922c221221fbc5af7ebd6a4e94adfc1281 and initially reconciled. Identity with original uploads remains unverified. See SOURCE-RECONCILIATION.md.

Engineering preparation adds a pinned Handy submodule reference on its review branch. This Windows folder has no populated submodule or tracked Git checkout; the GitHub branch is authoritative for that reference. Source-document copies are mirrored locally without running imported instructions.
