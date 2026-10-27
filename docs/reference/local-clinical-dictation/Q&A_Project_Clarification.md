# Q&A_Project_Clarification.md
## Local Clinical Dictation Service – MVP One‑Shot Build Brief

This document captures all design decisions agreed during clarification. It is intended for direct handover to an AI‑assisted IDE for a one‑shot MVP implementation.

---

## Development Environment

- Development & testing: macOS
- Deployment target: Windows 11
- Target hardware (minimum):
  - Intel i5 class CPU
  - 16 GB RAM
  - Integrated graphics (CPU-only inference)

All runtime assumptions must be Windows-first.

---

## Architecture

- Desktop application using Electron + React + shadcn
- Python sidecar service (FastAPI) for:
  - Audio processing
  - Whisper transcription
  - Vocabulary normalisation
  - Optional LLM cleanup

Electron communicates with Python via localhost HTTP.

---

## Core Workflow

1. Global hotkey pressed
2. Recording starts
3. User releases / stops recording
4. Audio sent to Python sidecar
5. Whisper transcription
6. Vocabulary normalisation (CSV-driven, deterministic)
7. Optional LLM cleanup
8. Transcript shown in preview editor
9. User Alt-Tabs back to EMR
10. User presses Paste button
11. Text injected into focused field

---

## Recording

- Supports:
  - Hold-to-record
  - Toggle-to-record
- Default hotkeys:
  - Raw transcript
  - Cleaned clinical transcript

---

## UI (Electron + React + shadcn)

MVP includes:

- Dictation button with recording/processing states
- Preview-before-paste editor
- Vocabulary manager UI (CSV upload/edit)
- Settings UI:
  - Hotkeys
  - Raw vs cleaned default
  - Whisper model size

No dictation history required in MVP.

---

## Paste Behaviour

- Global hotkeys supported
- User explicitly returns focus to target app (EMIS/SystmOne/etc.)
- Paste uses hybrid strategy:
  - Try SendInput
  - Fallback to clipboard
- Clipboard restored after paste

Primary target: any Windows text field (generic), EMIS/SystmOne best-effort.

---

## Speech-to-Text

- Engine: faster-whisper
- Default model: small.en
- Configurable to medium.en
- CPU-only

Models manually downloaded and placed in models/ folder.

---

## Vocabulary

- CSV-based
- Per-user
- Stored in:

%LOCALAPPDATA%\LocalClinicalDictation\

Supports:

- Approved spellings
- Abbreviation expansion (e.g. bp → blood pressure)

Applied deterministically before LLM cleanup.

---

## Cleanup LLM

Default mode:

- Light clinical rephrasing (Option B)
- Punctuation
- Remove filler
- Clinical tone

Optional strict mode:

- Formatting only (Option A)

Explicitly forbidden:

- Added diagnoses
- Invented negatives
- Clinical inference

Templates enabled in MVP:

- Free text
- SOAP (user selectable)

Cleanup operates within chosen template.

---

## Failure Handling

- If cleanup fails:
  - Raw transcript pasted
  - Tray notification shown

- If transcription fails:
  - User alerted
  - Audio retained for retry

No silent failures.

Toast shown during processing.

---

## Logging & Audit

Default:

- Technical logging only:
  - timestamps
  - duration
  - success/failure
  - model used

No audio or transcript content logged.

Session metadata recorded:

- timestamp
- duration
- success/failure

No clinical content.

Debug logging with transcript content is OUT OF SCOPE for MVP.

---

## Clinical Safety

- First-run disclaimer:

“This tool assists with transcription only. You remain responsible for clinical content.”

- Clinician remains author.
- No automatic saving.
- No coding.
- No inference.

Residual risk equivalent to manual typing.

---

## Security

- Python API bound to 127.0.0.1 only
- Windows firewall outbound block
- Audio deleted after transcription
- No telemetry
- No cloud calls

---

## Installation (MVP)

- Git repo
- Python venv
- Manual model placement
- Electron dev build

No EXE packaging yet.

Updates are manual.

---

## Explicitly Out of Scope

- Cloud processing
- Streaming transcription
- Silent learning
- Background screen scraping
- Auto updates
- Clinical decision support

---

## Development Order

1. Python FastAPI + Whisper
2. Electron shell
3. Global hotkeys
4. Recording
5. Preview editor
6. Paste injection
7. Vocabulary UI
8. Cleanup LLM
9. Settings UI

---

## Guiding Principles

privacy → determinism → safety → usability

UX polish comes after correctness.

---
