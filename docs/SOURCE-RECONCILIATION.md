# Recovered source pack and reconciliation
Source: jezmccole/Kairos-Verba at `f28e10922c221221fbc5af7ebd6a4e94adfc1281`.
The six requested document types were recovered from this repository, not from the original chat attachment store. These may differ from the uploaded versions; identity with original attachments is not verified.
Unmodified copies are in reference/local-clinical-dictation/, with original Apache-2.0 licence and provenance. Historical safety/compliance claims are source claims, not validated conclusions.

| Source | Current v2 mapping / reconciliation |
|---|---|
| Local_Clinical_Dictation_PRD.md | Retain local dictation, explicit error handling and no invented facts. Q5/Q19 expand engines and A–D. Original auto-paste wording is superseded by configurable preview/paste Q18, with confirmation always required for uncertain clinical edits Q22. Historical timings become benchmark candidates, not established performance. |
| Local_Clinical_Dictation_TDD.md | Python tray/FastAPI is historical design, not imposed on v2. Compare Handy Tauri/Rust with current Verba Electron/Python before selecting stack. Loopback alone is not sufficient enforcement of privacy. |
| Local_Clinical_Dictation_Roadmap.md | Preserve deterministic-first sequence and no silent learning. Q5/Q9/Q18 make profiles, preview and structured output part of v2 direction. Q21 prohibits clinical egress; explicit non-clinical downloads/lookups remain allowed by discovery. |
| Local_Clinical_Dictation_Clinical_Safety.md | Map hazards to AT03–AT06, AT16–AT18, AT21. Add omitted negation/dose/unit risks. Do not inherit the unproven claim that residual risk equals manual typing or that governance compliance is established. |
| Local_Clinical_Dictation_v1_Scaffold.md | Historical example only. Do not execute its installation instructions on this workstation or substitute it for source comparison. |
| Q&A_Project_Clarification.md | Preserve clinician authorship, explicit errors, local vocabulary and no content logs. v2 has cross-platform support, configurable paste, A–D, reviewed learning and multiple engines. CPU/16 GB assumptions are benchmark candidates. |

## Remaining conflicts and implementation gates
- Current existing-Verba architecture mandates visible review and explicit insertion, whereas Q18 permits profile-controlled immediate paste. v2 follows the later user decision, but clinical suggestions always force review. Start validation with clinical review enabled; assess immediate-paste profile eligibility before implementation.
- Existing Verba specifies failed audio retry retention up to 24 hours; v2 baseline defaults to volatile sessions and clearing at end/cancel. Persisted retry retention is not silently carried forward; decide lifecycle explicitly and test AT16.
- Historical blanket no-network/firewall instructions versus allowed public lookups/downloads: isolate non-clinical network operations; never change NHS firewall controls from project instructions.
- Existing architecture lists hardware-tier latency targets; v2 budgets require measured baselines before commitments.
- Exact original uploaded versions, full requirement-to-test traceability, MicLens source and staff-discovery implementation remain open. Discovery completeness is distinct from completed source audit.
