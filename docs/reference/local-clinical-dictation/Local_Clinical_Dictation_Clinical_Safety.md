# Clinical Safety Outline (DCB0129-Aligned)

## System Name
Local Clinical Dictation Service

---

## Intended Use

Assist clinicians by transcribing dictated speech into text for manual review and entry into EMRs.

---

## Not Intended For

- Diagnosis
- Coding
- Clinical decision-making
- Automation of records

---

## Clinical Responsibility

Clinician remains author of all text.

---

## Identified Hazards

1. Mis-transcription
2. Omitted words
3. Incorrect drug spelling
4. Silent failures
5. Over-trust in formatted output

---

## Mitigations

- Raw transcript fallback
- Vocabulary correction
- Visible failure alerts
- No automatic saving
- Explicit first-run disclaimer

---

## Data Handling

- Audio transient only
- No persistence
- No cloud
- No telemetry

---

## Safety Features

- Deterministic transformations
- User-controlled vocabulary
- No adaptive learning
- Manual review required

---

## Deployment Controls

- Local install only
- Firewall enforced
- Admin-approved configuration

---

## Residual Risk

Comparable to manual typing errors.

---
