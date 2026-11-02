# Reference code
Handy remains the selected application foundation. These materials support learning and selective porting; neither becomes a second active application stack.

## Verba v1
Private upstream: https://github.com/jezmccole/Kairos-Verba
Pinned submodule at verba-v1/: `f28e10922c221221fbc5af7ebd6a4e94adfc1281`.
This preserves the entire source tree and original Apache-2.0 licence/history by reference. It is not a source-only scrubbed export: do not bulk-copy its data, trial directories or generated assets into the active application. Review selected files before reuse; use synthetic clinical fixtures only.
Focus on vocabulary, local cleanup, reviewed insertion, clinical safety contracts and tests. Staff-discovery implementation has not yet been verified.
Access to this private submodule requires GitHub authentication on each machine.

## MicLens
miclens/ contains a selected unmodified snapshot from the user's local project; see its PROVENANCE.md for file hashes and exclusions. The C# Windows Forms/WASAPI implementation is a reference for microphone lifecycle, readiness/error state and visual behaviour. It is not a cross-platform runtime dependency.
Original source licensing/commercial visual clearance remains undecided; inclusion is authorised for this private project's reference use.

## Getting the references
On an approved environment with a clean synchronised checkout:
```text
git submodule update --init upstream/handy reference/verba-v1
```
A fresh clone may use --recurse-submodules. No package installation or build happens merely by fetching source. Follow repository and workstation instructions before execution; the NHS parent checkout was repaired on 2 November 2026, but optional reference submodules remain uninitialised until needed. Check status first and preserve local work.
