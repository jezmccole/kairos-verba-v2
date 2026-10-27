# v1 Implementation Scaffold

## Goal

Deliver press-record-paste local dictation.

---

## Step 1 – Environment

python -m venv venv
venv\Scripts\activate
pip install fastapi uvicorn faster-whisper sounddevice pystray pynput pywin32 pyyaml

---

## Step 2 – FastAPI (backend/main.py)

- POST /transcribe
- accepts WAV
- returns text

---

## Step 3 – Whisper Wrapper (backend/stt.py)

Load model once at startup.

---

## Step 4 – Client

tray.py:
- pystray icon
- hotkey listener

recorder.py:
- sounddevice capture

paste.py:
- SendInput

---

## Step 5 – Vocabulary

Load CSV into dict.
Apply replacements.

---

## Step 6 – Wire Together

tray → recorder → API → paste

---

## Success Criteria

- Dictate 10–30s
- Text pasted <5s
- No network activity
- Works in EMIS/SystmOne

---

## Optional Enhancements

- Cleanup LLM
- Profiles
- Tray settings

---
