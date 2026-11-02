# Local Clinical Dictation Service  
## Product Roadmap & Design Philosophy

---

## Purpose of This Document

This roadmap captures the **intentional staged development approach** for the Local Clinical Dictation Service.

It exists alongside the PRD to clarify:

- What is in scope now vs later
- Why certain Wispr-like features are deferred
- How clinical safety, determinism, and privacy drive architectural decisions
- How UX sophistication will be layered gradually without compromising governance

This is designed to be suitable for internal technical planning *and* NHS-style governance conversations.

---

## Core Design Principles

### 1. Local-First, Always

All audio and text processing occurs on the clinician’s machine.

Hard rules:

- No outbound network calls
- No cloud fallback
- No passive learning from patient data
- No telemetry containing content

This is foundational and non-negotiable.

---

### 2. Deterministic Before “Smart”

The system prioritises:

- predictable behaviour  
- auditable transformations  
- explicit configuration  

over opaque ML-driven “helpfulness”.

Anything that alters clinical text must be:

- rule-based, or
- explicitly prompted, or
- user-configured

Never silent.

---

### 3. Clinician Remains Author

The tool:

- transcribes
- formats
- assists

It does not:

- interpret
- diagnose
- infer negatives
- invent structure

Authorship always remains with the clinician.

---

## Development Phases

---

## Phase 1 — Core Dictation MVP

Objective: achieve reliable, local dictation with paste injection.

Features:

- Global hotkey
- Audio recording
- Local Whisper transcription
- Automatic paste into active field
- Failure alerts
- Raw transcript fallback

No UI beyond minimal tray icon.

Success criteria:

- <5 second end-to-end cycle
- Works in EMIS / SystmOne / Word / browser fields
- Zero cloud dependency

This phase proves feasibility and performance.

---

## Phase 2 — Clinical Normalisation + Vocabulary Support

Objective: improve output quality while remaining deterministic.

Adds:

### Clinical text cleanup (local LLM)

- punctuation
- removal of filler
- light clinical phrasing

Strict rules:

- no hallucination
- no added diagnoses
- formatting only

---

### Approved Vocabulary Library (CSV-driven)

Introduces post-transcription correction layer.

Pipeline:

Whisper → Vocabulary Normaliser → Optional LLM → Paste

Vocabulary supplied via CSV or TXT:

Example:

amlodipin,amlodipine  
bp,blood pressure  
metfornin,metformin  

Characteristics:

- deterministic
- transparent
- auditable
- clinician-controlled

Initial implementation:

- simple token / regex replacement
- no ML learning
- no patient-derived adaptation

This mirrors Wispr-style domain tuning without opacity.

---

## Phase 3 — Basic UX & Profiles

Objective: improve usability without increasing system intelligence.

Adds:

- Windows tray UI
- Hotkey configuration
- Mode toggle (raw vs cleaned)
- Profile selection:
  - free text
  - SOAP-style
- Session timestamps (no content logging)

Still no dictation history.

Still no learning.

---

## Phase 4 — UX Parity (Optional / Future)

Objective: approach Wispr-level usability if desired.

Possible additions:

- floating dictation widget
- visual processing feedback
- preview-before-paste
- undo / retry
- local dictation history (opt-in)

Explicitly deferred:

- live streaming transcription
- AI suggestions
- automatic structure inference

These are convenience features only and must not compromise safety.

---

## Explicitly Out of Scope

The following are intentionally excluded:

- cloud processing
- adaptive learning from patient data
- silent vocabulary evolution
- automatic coding
- clinical inference
- background screen scraping
- passive monitoring

Any future consideration of these would require a new safety case.

---

## Governance Alignment

This roadmap supports:

- DCB0129 clinical safety framing
- DSPT principles
- Caldicott expectations
- GDPR data minimisation

By design:

- data is ephemeral
- transformations are explainable
- behaviour is deterministic

---

## Summary

This project prioritises:

privacy → determinism → clinical safety → usability

not the reverse.

UX sophistication is treated as a later enhancement layer, never as a prerequisite.

---
