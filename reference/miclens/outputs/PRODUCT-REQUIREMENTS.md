# MicLens-3000 — product requirements

Version: 1.0 · 27 October 2026  
Baseline application: v1.1.0  
Status: working personal prototype; commercial release not yet approved.

## Purpose and problem

MicLens keeps a selected Windows microphone open between uses so other applications can begin capturing without repeatedly waking a Bluetooth headset connection. It provides a small, visible, reversible control and discards incoming audio samples in memory.

The originating case is a Logitech Zone 300 connected directly through Windows Bluetooth. The user experienced a roughly two-to-three-second pause and a knock sound whenever another app opened the microphone. Leaving Sound Recorder actively recording prevented subsequent delays. MicLens replaces that workaround without saving audio or playing it back.

Success means removing repeated microphone-opening interruptions on supported hardware while making connection state and user control clear. It does not promise to eliminate the first Bluetooth wake-up delay or improve microphone audio quality.

## Users and scope

Initial audience: people who repeatedly use dictation, voice control and multiple microphone applications on Windows. The first validated setup is this user's Zone 300 and workflow. Broader headset, driver and Windows compatibility remains to be established.

The product is a microphone connection utility, not a recorder, transcription service, virtual audio driver, audio router or headset firmware replacement. Accounts, subscriptions, cloud services and telemetry are outside the current scope.

## Product principles

- One small floating control with clear, immediate response.
- Honest state: click acknowledgement is distinct from a ready microphone.
- User-controlled capture, startup, appearance and colour.
- Local operation, without saved audio, playback or network transmission.
- Stable application location and an understandable update process.
- Visual personality without obscuring usability or implying unverified IP clearance.

## Functional requirements

| ID | Requirement | Current implementation / qualification |
| --- | --- | --- |
| F01 | Start with capture OFF on every launch, including Windows startup. | Implemented. |
| F02 | Auto-select only a uniquely matching Zone 300; otherwise require explicit device selection. Never fall back silently to a different microphone. | Implemented. Device selection is not persisted across launches. |
| F03 | Open the selected endpoint in Windows shared mode and continuously release captured buffers without saving their contents. | Implemented with WASAPI. |
| F04 | Clicking OFF or Exit must stop capture and release audio resources. | Implemented; shutdown behaviour under a blocked driver needs further testing. |
| F05 | A click to turn ON must immediately show OPENING feedback. Show full ON only after captured samples arrive. | Implemented in v1.1.0: reduced-strength glow/animation and three moving dots precede ON. |
| F06 | A failed open, loss of the device or prolonged absence of data must leave the app OFF with a useful status message. | Error handling and a ten-second no-packet watchdog implemented. Broad hardware testing pending. |
| F07 | Permit cancellation while opening. | Stop signal implemented; a driver call already in progress may still take time to return. |
| F08 | Provide a compact, draggable, always-on-top window with smooth transparent edges. | Implemented at a 90 × 90 logical-pixel canvas. Visible footprint varies by theme. |
| F09 | Default to the bottom-right of the primary display's working area, above the taskbar. | Implemented, with a 24-pixel inset. Drag position is not persisted. |
| F10 | Keep hover information clear of the control, above when space permits and below otherwise. | Implemented. Multi-monitor, scaling and unusually small working areas need testing. |
| F11 | Provide Beacon, Halo, Signal, Prism and HAL appearances without changing capture when the appearance changes. | Implemented. HAL remains a personal prototype option pending commercial review. |
| F12 | Permit direct appearance selection and cycling through all five options. | Right-click menu and middle-click implemented. |
| F13 | Provide Red, Blue, Green, Amber and smooth colour cycling. | Implemented; colour and appearance are saved independently. |
| F14 | Animate the confirmed ON state with a visible, smooth approximately 1.6-second light pulse. | Implemented. OPENING has its own immediate feedback. |
| F15 | Prism is a pyramid viewed from above, tilted away, raised within a circular capsule, with illuminated facets and glow. | Implemented. It rotates approximately once every nine seconds while ON; OFF is stationary and dim. OPENING may animate provisionally. |
| F16 | Provide device refresh and Exit in the right-click menu. | Implemented. Selection/refresh unavailable during active capture. |
| F17 | Make launch with Windows an explicit, reversible option; preserve OFF on launch. | Per-user startup registration implemented. No administrative installation required by design. |
| F18 | Remember appearance and colour across launches without storing audio or device samples. | Implemented in per-user registry settings. |
| F19 | Maintain one obvious everyday executable and versioned, verified release packages. | Main path is outputs/MicLens.exe. v1.1.0 package and SHA-256 manifest exist. |
| F20 | Refuse downgrades, invalid packages and conflicting builds of the same version; leave a locked running app alone. | Implemented in the local installer. Downgrade rejection and unchanged-target behaviour tested in an isolated fixture. |

## State contract

| State | Visual behaviour | Capture and interaction |
| --- | --- | --- |
| OFF | Dim, stationary control. | Microphone released. Click requests opening. |
| OPENING | Immediate softer animated light with three moving dots; status explicitly says opening. Signal must not claim READY yet. | Worker opens the selected microphone. A second click requests cancellation. |
| ON | Full selected-colour glow/pulse; Prism rotates; Signal shows READY. | Enter only after the first captured packet. Changing theme/colour does not restart capture. |
| RELEASING | Opening/closing status text; full ON appearance removed. | Stop signalled. Toggle temporarily disabled until worker completes. |
| ERROR → OFF | Dim control; menu/hover carries the failure message. | Audio resources released; user can reconnect, refresh and retry. |

Error messaging is currently primarily in the menu and hover text. A clearer visible error indicator is a candidate improvement, not an implemented feature.

## Privacy and reliability requirements

The application necessarily captures microphone samples to maintain the connection. Public wording must say that samples are discarded, rather than imply that the microphone is never accessed. The current implementation does not save captured audio, monitor it through speakers, send it over a network, or include telemetry.

The application must not enable Windows "Listen to this device", change headset settings, silently select an alternate input, or enable startup without user action. Configuration storage is limited to user preferences and the optional startup entry.

A local release hash checks consistency with its manifest; it does not establish publisher authenticity if both executable and manifest have been replaced. Code signing and an authenticated public distribution process are commercial-release work.

## Design directions

- **Beacon:** a diffuse breathing light in a matte circular housing.
- **Halo:** a luminous ring with a central power symbol.
- **Signal:** a compact capsule with an illuminated endpoint, READY/OFF text and signal marks.
- **Prism:** the top-down rotating pyramid described in F15.
- **HAL:** the existing optical lens and retro instrument menu with blue nameplate and decorative speaker grille.

The original themes have simpler menus; HAL retains its distinctive instrument-panel treatment. Colour selection and capture behaviour are shared. Reduce-motion controls, complete keyboard operation, screen-reader semantics and contrast/scaling checks remain future work.

## Evidence and verification status

Completed during development:

- Real Zone 300 device enumeration and two capture/release/reopen cycles on the initial implementation.
- User-reported successful operation in the intended workflow and approval of successive designs.
- Compilation of v1.1.0; installed main executable matched its packaged release fingerprint at repository cleanup.
- Offline rendering of all themes in ON/OFF states and multiple Prism rotation frames.
- Isolated local updater test: a newer target was not overwritten by an older release; repeated installation of the identical current release succeeded.

These checks are not equivalent to end-to-end certification of the final v1.1.0 binary. Later visual and opening-feedback changes were compiled without live takeover or microphone testing at the user's request. No compatibility population, CPU/battery benchmark or security audit has been completed.

## Acceptance checklist for the next release

All items below are planned checks unless separately recorded as completed in a release test report.

1. Launch manually and through optional startup; verify OFF and correct initial position.
2. Confirm unique headset selection; test zero/multiple matches and ensure no wrong input is opened.
3. Click ON: observe immediate OPENING; verify ON only after packets; inject/open failure and verify OFF/error.
4. Cancel opening and repeatedly toggle; verify resources are released and the next open succeeds.
5. With ON confirmed, repeatedly activate the user's dictation and other microphone apps; compare delay and knock sound against OFF.
6. Change each appearance and colour during capture; ensure capture continues uninterrupted.
7. Check Prism rotation only for ON/provisional opening, and no continuous animation or capture in OFF.
8. Verify tooltip clearance at all screen edges and across monitor/scaling configurations.
9. Disconnect/reconnect, mute/unmute, suspend/resume and change the Windows default audio device; verify safe failure/recovery.
10. Check extended ON CPU/memory/GDI-handle use and battery impact; verify no resource growth from animation or repeated menu opening.
11. Verify startup toggle round-trip and preference persistence; confirm no duplicate startup entries.
12. Validate package hash/version failures, newer-version rejection, equal-version conflict rejection, locked-file handling and normal installation.
13. Verify behaviour with a second instance. A single-instance guard is not yet implemented.
14. Confirm no audio files/network traffic and review dependencies and distribution contents.

Do not promise universal Bluetooth performance based on one working headset. Keeping a microphone open may affect playback quality, power consumption and privacy indicators; test and communicate behaviour on supported configurations.

## Commercial-release gates and open decisions

- Select and clear a product name and original visual identity in intended markets.
- Obtain an appropriate IP review of the HAL-derived appearance before distributing it commercially; optional/free inclusion does not resolve this question. No freedom-to-operate or patent clearance is claimed.
- Decide whether HAL is licensed, excluded from public releases, or retained only in private prototypes.
- Establish supported Windows/headset combinations through independent testers.
- Add signing, a trustworthy installer/update channel, release notes and recovery/uninstall instructions.
- Resolve single-instance handling, accessibility and reduced-motion requirements.
- Review shutdown/reconnect behaviour and updater resilience, including interrupted writes and backup restoration.
- Choose licensing, ownership documentation, support expectations and a pricing experiment. No price or subscription model is committed.

## Change and release discipline

Source of truth: src/MicLens.cs. Product changes update this PRD; operational instructions update README.md. Binaries are generated releases, not alternate source branches.

Use a new source/release version for changed binaries. Keep the main executable's path stable. Retain older prototypes under archive, outside the active build. Do not perform live computer takeover or interact with the user's running application without fresh permission; build and package changes for the user to apply if the executable is locked.
