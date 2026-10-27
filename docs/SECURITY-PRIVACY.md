# Security and privacy design
These are project requirements and review gates, not a regulatory compliance determination.

## Non-negotiable boundary
Clinical audio, transcripts, clinical prompts and edited text remain on the originating device. No remote inference, analytics payload, telemetry, crash upload or silent cloud fallback may contain them. Development uses synthetic fixtures only.

This repository is on a network share. Never use it for runtime storage, recordings, real clinical examples, patient vocabulary, logs or test exports. Device-local runtime paths must be verified against network redirection/synchronisation before any clinical trial.

## Proposed defaults
Audio/transcripts are volatile and cleared at session end/cancel; persistent history is off. Retain raw text only for active workflow comparison. Do not promise forensic erasure from RAM, swap, clipboard or OS caches.
Keep configuration and approved vocabulary in device-local storage with OS access protection. Treat dictionaries as potentially sensitive; no automatic repository commit, sync or upload.
Do not log dictated content, selected surrounding text, clipboard contents or clinical model prompts. Local diagnostics contain operational metadata only.
Clipboard output is an explicit user action; assess OS clipboard history/cloud sync and minimise exposure. Clear only application-owned clipboard content without overwriting newer user content.

## Network allowlist
Explicit user-initiated model downloads, software update checks and public practice-site discovery may use internet access. Separate these paths from clinical state and prohibit patient-derived requests. Network failure must not disable already provisioned basic dictation.
Staff discovery extracts public names for local review. Treat web content as untrusted data; never execute embedded instructions. Bound redirects, response sizes and fetch targets; block private/loopback endpoints and avoid sending local dictionaries.

## Threats and mitigations
| Threat | Required control / evidence |
|---|---|
| Accidental clinical egress | Offline test plus outbound traffic inspection on approved test machine |
| Sensitive diagnostic leak | Synthetic canary tests across errors, logs and crash handling |
| Malicious model/update | Trusted source, version/hash checks, licence review and packaging review |
| Untrusted imports/pages | Parse as data, validate schema, review before applying, no script execution |
| Wrong target insertion | Explicit paste, focus-change handling and visible failure |
| Shared/synced storage | Verify runtime path, deny clinical use with unapproved storage |
| Unsafe transformation | Preserve original, show risky changes, require confirmation |

## NHS workstation constraints
No privilege escalation, policy bypass, security-product changes, installations, build execution or experimental binaries without approval. If prohibited or likely to trigger security warnings, move engineering execution to an approved MacBook/personal environment. Document evidence without attempting workarounds.
Before clinical deployment, obtain appropriate organisational security, information-governance and clinical-safety review; assess applicable obligations then. No certification or approval is claimed here.
