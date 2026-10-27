# Product Requirements Document  
## Local Clinical Dictation Service (Windows 11, Offline-First)

---

## 1. Purpose

Provide a **fully local, privacy-preserving dictation tool for clinicians** that:

- Records short audio snippets on demand  
- Converts speech to text locally  
- Optionally “cleans” the text into clinical style  
- Pastes directly into the active EMR field  
- Never transmits audio or text off the machine  

**Primary objective:** replace cloud dictation tools (e.g. Wispr Flow) with a deterministic, auditable local workflow suitable for NHS environments.

---

## 2. Core User Story

> As a clinician, I press a hotkey, dictate, release, and within ~2–5 seconds cleaned clinical text appears in my current EMIS/SystmOne cursor location — without any cloud processing.

---

## 3. Functional Requirements

### 3.1 Input

- Global hotkey (e.g. `Ctrl+Alt+D`)  
- Uses default Windows microphone  
- Visual indicator (tray icon changes colour while recording)  

Recording modes:

- Push-to-talk (hold key)  
- OR tap to start / tap to stop  

Audio stored temporarily as WAV in local temp folder, auto-deleted after transcription.

---

### 3.2 Speech-to-Text (Local)

- Engine: Whisper / faster-whisper  
- Runs entirely on device (CPU acceptable, GPU optional)  
- English (UK) model  
- Typical clip: 5–60 seconds  

Output:

- Raw transcript  

No streaming required.

---

### 3.3 Clinical Text Normalisation (Optional but Recommended)

Second local step using a small LLM.

Transforms:

- Adds punctuation  
- Removes filler (“um”, “you know”)  
- Converts to clinical phrasing  

Example:

**Dictation:**  
patient seen today blood pressure still raised started amlodipine review four weeks  

**Becomes:**  
Seen today. Blood pressure remains elevated. Started amlodipine. Plan: review in four weeks.

Strict rules:

- No hallucination  
- No added diagnoses  
- No invented negatives  

Formatting only — not interpretation.

---

### 3.4 Paste Injection

- Automatically pastes output to current cursor using Windows SendInput  

Works inside:

- EMIS Web  
- SystmOne  
- Word  
- Browser text areas  

Clipboard fallback if direct paste fails.

---

## 4. Non-Functional Requirements

### 4.1 Privacy & Security

Hard requirements:

- No outbound network calls  
- Windows Firewall rule blocks app egress  
- All processing on localhost  
- Audio deleted immediately after transcription  
- No logs containing patient data  

Optional:

- Encrypted temp directory  
- RAM-only audio buffer mode  

---

### 4.2 Performance Targets

- ≤ 1 s start recording  
- ≤ 3 s transcription for 20 s audio (modern CPU)  
- ≤ 1 s LLM cleanup  

**Total cycle target:** < 5 seconds

---

### 4.3 Reliability

- If LLM fails → paste raw transcript  
- If transcription fails → alert + retain audio locally for retry  
- No silent failures  

---

## 5. Architecture (Simple, Robust)

### Backend (Python)

- FastAPI (localhost only)  
- faster-whisper  
- Small local LLM (e.g. LFM2-1.2B)  

Pipeline:

Hotkey → Record WAV → Whisper → Text  
                         ↓  
                    Optional LLM  
                         ↓  
                       Output  

---

### Frontend

Minimal Windows tray app:

- Start on login  
- Mic level indicator  
- Hotkey configuration  
- Mode toggle:
  - Raw transcript  
  - Cleaned clinical  

No browser UI required.

---

## 6. Configuration

INI or YAML:

- Microphone device  
- Model size  
- Hotkey  
- Output mode  
- Max clip length  

---

## 7. Clinical Safety Considerations (DCB0129-aligned)

Explicit:

- Tool does NOT make clinical decisions  
- Transcription only  
- Clinician remains author  

Displayed on first run.

---

## 8. MVP Scope (2–3 Evenings Build)

### Phase 1
- Hotkey  
- Record  
- Whisper  
- Paste  

### Phase 2
- Clinical cleanup model  
- Tray UI  

### Phase 3
- Profiles (SOAP / free text)  
- Audit timestamps (no content)

---
