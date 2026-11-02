# Workspace verification

Current navigation, 2 November 2026: PRs #1–#3 are merged into `main`. Use [PROJECT-STATUS.md](PROJECT-STATUS.md) and the main branch for ongoing work. Branch-specific instructions and initial intake statements below are dated history, not a competing current plan. The NHS Windows parent folder remains an unsynchronised working folder; preserve its local files.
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
