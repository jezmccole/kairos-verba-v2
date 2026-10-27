# Technical Design Document (TDD)
## Local Clinical Dictation Service – Windows 11

---

## 1. Overview

This document maps the PRD into concrete technical components.

Goals:
- Fully local speech-to-text
- Deterministic post-processing
- Simple Windows UX
- EMIS/SystmOne compatibility
- Zero cloud dependency

---

## 2. High-Level Architecture

### Components

1. Tray Client (Python + pystray)
2. Local API Service (FastAPI)
3. Audio Capture Module
4. Speech-to-Text Engine (faster-whisper)
5. Vocabulary Normaliser
6. Optional Cleanup LLM
7. Paste Injector

All components run on localhost.

---

## 3. Folder Layout

project_root/

backend/
  main.py               # FastAPI server
  stt.py                # Whisper wrapper
  vocab.py              # CSV normaliser
  cleanup.py            # LLM formatting
  config.yaml

client/
  tray.py               # Windows tray app
  hotkeys.py
  recorder.py
  paste.py

models/
  whisper/
  llm/

data/
  vocab.csv

temp/
  audio.wav

---

## 4. Technology Choices

- Python 3.11
- FastAPI (localhost only)
- faster-whisper
- sounddevice / pyaudio
- pystray
- pynput
- pywin32 (SendInput)
- yaml

Optional:
- llama.cpp / Ollama local LLM

---

## 5. Processing Pipeline

Hotkey → Record WAV → /transcribe endpoint  
→ Whisper transcript  
→ vocab normalisation  
→ optional LLM cleanup  
→ return text  
→ SendInput paste

---

## 6. Vocabulary Layer

CSV format:

wrong,correct

Applied deterministically before LLM.

Regex + token replacement only.

---

## 7. Security Controls

- FastAPI bound to 127.0.0.1
- Windows Firewall outbound block
- Temp audio deleted post-run
- No logging of content

---

## 8. Build Order

1. FastAPI + Whisper
2. Hotkey + recording
3. Paste injection
4. Vocabulary
5. LLM cleanup
6. Tray UI

---
