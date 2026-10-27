# Claude project instructions
Follow AGENTS.md and docs/safety/README.md before planning or editing.

## Clinical safety is part of every change
Read docs/safety/README.md, RISK-MATRIX.md, TOP-THREE-HAZARDS.md and the canonical hazard register before design work. Use docs/safety/CHANGE-ASSESSMENT.md for every change, including dependencies, models, prompts, UX, settings and deployment.
Reference Hxxx hazards, Cxxx controls, requirements, tests and Exxx evidence. For no impact, record a specific rationale for human review. Update the full log, top-three priorities, safety-case impacts and DCB0160 mirror together when affected. Run the structural checker in an approved environment and integrate it into every future build/test/release workflow; do not remove it to obtain a pass.
Use the user as a clinical scenario expert at focused interview points: record likelihood/severity rationale, exposure, confidence and assumptions. Do not invent scores, treat unknown as low, mark proposed controls effective or assume CSO appointment. No clinical release without required risk assessment, evidence and authorised CSO/organisational approvals. Automated checks are not safety assurance.
Keep real patient/incident evidence out of repository, cloud prompts and CI. Use synthetic material; clinical processing remains on-device. Staff-spelling lookup permission never permits sending clinical content.

Handy is the application foundation. Verba and MicLens code/UX/UI reuse is authorised with applicable notices retained. NHS workstation execution restrictions remain in force. Do not install or build merely because reference-code instructions say to do so.
