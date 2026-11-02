# Clinical risk management file
Status: draft foundation, 27 October 2026. No Clinical Safety Officer (CSO) appointed/verified in this record; no safety plan/log/report approved; no clinical release authorised.

This directory is the project's maintained clinical risk management file. It covers conception, design, implementation, verification, release, deployment handover, operation, change and retirement. It is part of normal engineering, not paperwork deferred to release.

- [DCB0129 risk management plan](DCB0129-PLAN.md)
- [Top three hazards](TOP-THREE-HAZARDS.md)
- [Full technical hazard/control log](HAZARD-LOG.md) and [canonical structured register](hazard-register.json)
- [Risk matrix and clinical interview process](RISK-MATRIX.md)
- [Safety case report working template](DCB0129-SAFETY-CASE.md)
- [Mirrored DCB0160 commissioner/deployer pack](dcb0160/README.md)
- [Safety change assessment](CHANGE-ASSESSMENT.md)
- [Incident management](INCIDENTS.md)
- [Evidence index](EVIDENCE.md)
- [Standards and coverage register](STANDARDS.md)

## Clinical and engineering collaboration
The user supplies clinical scenario expertise: foreseeable use, potential patient harm, likelihood assumptions and baseline judgements. Engineering supplies failure paths, design controls, traceability and verification evidence. Record both contributions and disagreements.
Clinical contribution is not automatically formal CSO appointment or organisational risk acceptance. The responsible organisation must identify competent personnel and approval authority; agents must not assume those roles or fabricate signatures.

## Current priority
H001 altered clinical meaning; H002 wrong-patient/field/session insertion; H003 incomplete/lost dictation. Their order is provisional triage, not a calculated risk ranking. All 16 hazards remain open, controls proposed and initial/residual scores not assessed.
The register is a living log of all hazards identified so far, not a claim that every possible hazard is known.

## Engineering check
Run `python3 scripts/check_clinical_safety.py` and `python3 scripts/test_clinical_safety_checker.py` from an approved environment with Python already available. The GitHub workflow runs these without application builds, model downloads or third-party Python packages. Add the same check before future build/release jobs. Branch-protection enforcement is not configured by these files; CI failure alone does not prevent a privileged/manual merge. Human safety review remains required.
