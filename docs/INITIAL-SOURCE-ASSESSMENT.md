# Initial source assessment
Read-only intake, 27 October 2026. Not a full audit or runtime validation.

## Revisions
- Handy: `7bfb2e2c934b798bcf6e3627653aed2439996f89`, [source](https://github.com/cjpais/Handy/tree/7bfb2e2c934b798bcf6e3627653aed2439996f89).
- Existing Verba: `f28e10922c221221fbc5af7ebd6a4e94adfc1281`, [source](https://github.com/jezmccole/Kairos-Verba/tree/f28e10922c221221fbc5af7ebd6a4e94adfc1281).
- MicLens: no matching repository found in the returned account repository search. Local application/source availability has not been inspected.

| Area | Evidence | Recommendation |
|---|---|---|
| Handy shell | [package.json](https://github.com/cjpais/Handy/blob/7bfb2e2c934b798bcf6e3627653aed2439996f89/package.json), [Cargo.toml](https://github.com/cjpais/Handy/blob/7bfb2e2c934b798bcf6e3627653aed2439996f89/src-tauri/Cargo.toml) show React/TypeScript, Tauri 2, Rust and local recognition dependencies | Strong candidate foundation; measure before committing to migration |
| Verba shell | [architecture](https://github.com/jezmccole/Kairos-Verba/blob/f28e10922c221221fbc5af7ebd6a4e94adfc1281/docs/ARCHITECTURE.md) and [desktop manifest](https://github.com/jezmccole/Kairos-Verba/blob/f28e10922c221221fbc5af7ebd6a4e94adfc1281/apps/desktop/package.json) describe Electron/React and Python FastAPI sidecar | Port useful behaviours/tests; avoid embedding an entire second shell |
| Cloud processing | Handy [settings](https://github.com/cjpais/Handy/blob/7bfb2e2c934b798bcf6e3627653aed2439996f89/src-tauri/src/settings.rs) includes remote provider URLs; [LLM client](https://github.com/cjpais/Handy/blob/7bfb2e2c934b798bcf6e3627653aed2439996f89/src-tauri/src/llm_client.rs) sends prompt requests to provider endpoints | Disable/remove clinical remote paths at enforcement boundary before clinical use; UI hiding is insufficient |
| History | [history manager](https://github.com/cjpais/Handy/blob/7bfb2e2c934b798bcf6e3627653aed2439996f89/src-tauri/src/managers/history.rs) creates SQLite transcript/postprocessed/prompt fields and recording directory | Implement ephemeral workflow without history writes, not just hiding history UI or deleting later |
| Corrections | [text processing](https://github.com/cjpais/Handy/blob/7bfb2e2c934b798bcf6e3627653aed2439996f89/src-tauri/src/audio_toolkit/text.rs) applies Soundex/edit-distance/n-gram substitutions | Separate approved spelling from replacement authority; route ambiguous clinical edits to confirmation |
| Capitalisation | Same text module contains leading-filler case transfer and replacement case preservation | There is post-processing capitalisation as well as possible ASR behaviour; trace installed model output and full call path before claiming root cause |
| Existing vocabulary | [vocab.py](https://github.com/jezmccole/Kairos-Verba/blob/f28e10922c221221fbc5af7ebd6a4e94adfc1281/services/api/vocab.py) loads CSV and performs ordered whole-word substitutions | Reuse intent/fixtures, but add category/approval semantics and test replacement chaining |
| Existing cleanup | [cleanup.py](https://github.com/jezmccole/Kairos-Verba/blob/f28e10922c221221fbc5af7ebd6a4e94adfc1281/services/api/cleanup.py) contains local model handling, cleanup constraints and fallback checks | Assess contracts/tests for portability; no assumption that word checks prove semantic fidelity |
| Existing review | Verba architecture and [safety acceptance](https://github.com/jezmccole/Kairos-Verba/blob/f28e10922c221221fbc5af7ebd6a4e94adfc1281/docs/SAFETY_ACCEPTANCE.md) already specify preview and explicit insertion | Earlier interview report that Verba lacks preview is not true of this repository's documented baseline; actual deployed version remains unverified |
| Staff discovery | Not verified by these inspected files | Locate implementation in other revisions/branches or local source before rebuilding |
| Licences | Handy root MIT; existing Verba root Apache-2.0 | Preserve originals and source provenance; dependency/model/asset audit still open |

## Preliminary architecture recommendation
Use Handy as the candidate capture, model-management and platform-insertion foundation. Port Verba's useful clinical contracts and safety tests into a clearly bounded local pipeline. Keep MicLens as a design/device-readiness reference until its source is located.
Do not introduce another runtime for clinical formatting before evaluating the ASR and selected local model options.

## Limits
Inspected manifests, repository trees, licences, selected pipeline modules and planning documents. No full dependency audit, platform execution, EHR testing, model evaluation or benchmark. Current main is pinned for assessment; stable release versus main selection is not yet settled. No clinical readiness claim.
