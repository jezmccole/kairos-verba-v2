# Evidence index and control status
Canonical evidence records live in hazard-register.json. Currently empty: no application control implementation or effectiveness is verified.
An Exxx entry records type, control IDs, test IDs, exact commit/build/model/configuration, platform/hardware/target, synthetic fixture version, date, executor, expected/observed result, limitations, reviewer and safe artefact/reference location.
Use status progression proposed → implemented → verified → effectiveness reviewed. Preserve failed/invalidated evidence and explain supersession. Reopen affected controls after relevant changes.

Documentation structural checks verify traceability syntax only. They cannot validate clinical judgements, completeness of hazard discovery, efficacy or DCB conformance. Real incident content belongs in approved secure systems, not GitHub.

## Structural-check execution — 27 October 2026
Using the already-bundled Python runtime, the traceability checker passed and all seven checker tests passed (draft acceptance, duplicate IDs, unknown-as-zero, unsupported verification, unassessed acceptance, broken references and incorrect matrix result). No dependencies installed or application build run. These results verify the checker/document structure only; they are not control-effectiveness or clinical-risk evidence. No hazard was closed or residual score reduced.

## Comparator protocol status — 2 November 2026
SR005 adds a test specification only. AT23–AT27 are not run; no new Exxx evidence, verified controls or reduced risk scores. Benchmark records must distinguish vendor statements, architecture inference and actual observations. Structural validation is recorded separately in ../COMPARATOR-HANDOVER.md.
