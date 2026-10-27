# Top three hazards — provisional priorities
Revision 0.1, 27 October 2026. Clinical baseline interview pending. Priority reflects credible serious harm and broad exposure, not scored evidence; confirm or revise with the user and CSO.

| Priority | Hazard and why prioritised | How proposed controls interrupt the harm chain | Evidence needed | Status |
|---|---|---|---|---|
| 1 | H001: medication/dose/unit/negation/uncertainty meaning changes can directly alter care across every editing level | C001: retain raw recognition, compare critical changes, require confirmation and prevent invented facts | AT03–AT06/AT21 plus model-specific failure cases and clinical review | Proposed; risk not assessed |
| 2 | H002: correct text in wrong patient/field or from stale session can harm two patients | C002: invalidate stale jobs, detect target changes, explicit insertion and user patient/encounter check; application cannot claim patient identity validation | AT17/AT18, multi-patient/task-switch simulation on approved Windows/Mac target systems | Proposed; risk not assessed |
| 3 | H003: missing plan/negation/last phrase can be mistaken for a complete record | C003: capture/truncation/completion detection, visible fail states and manual fallback; block silent partial paste | AT10/AT13/AT17/AT20, device loss, model timeout, truncation and resource-failure injection | Proposed; risk not assessed |

See [full log](HAZARD-LOG.md) for cause, harm, owners, all hazards and controls. Maintain these IDs in the DCB0160 mirror. Re-rank at each safety review from initial/residual risk, evidence, exposure and incidents; do not freeze these three permanently.
