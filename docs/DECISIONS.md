# Architecture decision log
## ADR-001 — Entirely local clinical processing
Accepted by Q21. No clinical data or clinical inference goes to remote services. Explicit non-clinical downloads/lookups are isolated.
## ADR-002 — Compare before integrating
Accepted by Q23, informed by Q1/Q3. Prefer Kairos-branded Handy integration if source evidence and licensing support it. No rewrite or baseline selected yet.
## ADR-003 — Evaluate ASR before separate local LLM
Accepted direction from Q19. Candidate recognition models and their editing capabilities need measured validation; another model is conditional.
## ADR-004 — Proposed bounded pipeline
Proposed. Separate capture, recognition, formatting, optional local transformation, safety review and insertion. Framework and storage are pending source comparison.
## ADR-005 — Documentation-only share workspace
Operational decision for this task. Use the authorised project share for non-clinical documents; clinical runtime storage must be device-local. Never infer that a Windows-visible UNC path is local disk.
