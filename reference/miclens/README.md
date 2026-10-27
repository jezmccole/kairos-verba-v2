# MicLens-3000

A small Windows utility that keeps a selected microphone connection open between uses. It captures audio in shared mode and immediately discards the samples: no saved audio, playback or network transmission.

Current packaged release: **1.1.0**. This is a working personal prototype, not yet a commercially cleared or broadly certified product.

## Everyday use

Open **outputs/MicLens.exe**. This is the main application. Keep its location stable so desktop shortcuts and optional Windows startup continue working. Do not launch copies inside releases, archive or the legacy update folder.

| Action | Result |
| --- | --- |
| Left-click | Toggle microphone keep-alive. Every launch starts OFF. |
| Drag | Move the control. Default is bottom-right of the primary screen, above the taskbar. |
| Middle-click | Cycle Beacon, Halo, Signal, Prism and HAL. |
| Right-click | Choose appearance, light colour, microphone, refresh, Open with Windows, or Exit. |
| Hover | See status and shortcuts above/below the control. |

Clicking ON immediately starts an **OPENING** glow/animation with three moving dots. Full ON appears only after microphone samples arrive. Prism is a top-down pyramid inside a circular capsule: it rotates while ON (and may animate provisionally while opening), then becomes dim and still when OFF.

Colours: Red, Blue, Green, Amber and Cycle colours. Appearance and colour are remembered. Windows startup is optional and still launches OFF.

A unique Zone 300 is selected automatically. If there is no unique match, explicitly choose the intended microphone in the menu. After a disconnect, reconnect, refresh and try again. Initial Bluetooth wake-up can still take time. The tool's purpose is to avoid repeated wake-ups while it remains ON.

## Update the main application

1. Right-click every running MicLens/preview copy and choose **Exit**.
2. Run **outputs/Update-MicLens.cmd**.
3. The updater verifies the package and reopens **outputs/MicLens.exe**.

The updater rejects a newer installed version, a modified package, and a different build with the same version. If Windows is holding the main executable open, it asks you to exit and retry; it does not force termination.

During development, a legacy outputs/update/MicLens.exe was left running. If that folder remains, exit the old copy and run the current updater. It will archive the legacy folder when Windows releases it. Successful cleanup is not required for normal operation of the main app.

The updater is a local package installer. The manifest's SHA-256 check is not publisher authentication; internet updating and code signing are not implemented.

## Repository map

| Location | Purpose |
| --- | --- |
| src/MicLens.cs | Only current application source. |
| assets/Lens.ico | Application icon. |
| scripts/Build.ps1 | Compile a new versioned release and generate its manifest. |
| scripts/Install-Release.ps1 | Verify and install a packaged release. |
| outputs/MicLens.exe | Main everyday application. |
| outputs/Update-MicLens.cmd | User-operated updater. |
| outputs/releases/1.1.0/ | Packaged executable and release.json; not an everyday launch location. |
| outputs/PRODUCT-REQUIREMENTS.md | Product purpose, requirements, evidence and release gates. |
| outputs/README.txt | Short user instructions. |
| outputs/PROJECT-README.md | Exported copy of this README for sharing from the outputs folder. |
| docs/ | Design images and documentation index. |
| archive/prototypes/ | Old prototype binaries, source and launchers; outside the current build. |
| archive/previous-main/ | Main executable preserved before consolidation. |
| archive/development/ | Earlier drawing helpers, experiments and test programs. |
| work/ | Temporary generated files and isolated checks. |

The archive, work folder and generated executables/releases are ignored by Git. Git has been initialised, but no initial commit or remote backup has been created. Retain separate backups of generated releases and history until a backup/release-hosting policy is chosen.

## Build a new release

The current build uses C#/.NET Framework Windows Forms and Windows WASAPI COM interfaces, with native per-pixel-alpha window rendering. It is built for x64 using the .NET Framework compiler supplied on this development computer. No third-party runtime packages are currently required by the build script. A supported-Windows/runtime matrix is still to be established.

From PowerShell at the project root:

```powershell
# First change AssemblyVersion and AssemblyFileVersion in src/MicLens.cs
# to the intended four-part version, e.g. 1.1.1.0.
.\scripts\Build.ps1 -Version 1.1.1

# After exiting the app, install that explicit release without launching it:
.\scripts\Install-Release.ps1 -Version 1.1.1 -NoLaunch
```

The example is for the next release; it has not been built. Source and packaged baseline are currently 1.1.0.0 / 1.1.0.

Build.ps1 creates outputs/releases/<version>/ and refuses to overwrite an existing manifested release. It does not replace the main app. Commit source-version changes before publishing a release once the repository's commit workflow is established.

For a new default release, update Install-Release.ps1's default version so Update-MicLens.cmd targets it. Do not rebuild different binaries under an already published version.

## Settings and privacy

Main preferences: **HKCU\Software\MicLens-3000** (Theme and LightColour). The old preview used a separate key. If no main theme is saved, the main app may use the preview's saved theme.

Optional startup: **HKCU\Software\Microsoft\Windows\CurrentVersion\Run**, value **MicLens**, containing the quoted main executable path. The app changes this only when the user selects its startup menu option.

Capture buffers are released without being written to disk. This is active microphone access, so Windows may show its microphone privacy indicator. No Windows Listen setting or headset setting is changed. Capture can affect Bluetooth playback quality and battery use; behaviour depends on the hardware and drivers.

## Verification and limitations

The initial Zone 300 implementation completed real capture/release/reopen checks, and the user reported successful use. Later designs were checked through offline rendering and compilation. The local updater passed an isolated downgrade-refusal test, and the installed v1.1.0 file matched the release fingerprint at cleanup.

This is not a completed final-release compatibility test. Sleep/resume, driver stalls, multiple instances, accessibility, high-DPI/multi-monitor behaviour and long-running CPU/memory/handle use need further validation. See PRODUCT-REQUIREMENTS.md for the acceptance checklist. Do not run live computer takeover or interact with the user's running app without fresh permission.

## Product and commercial decisions

The PRD distinguishes implemented behaviour from planned checks and commercial work. HAL is retained as a personal prototype theme; its appearance and branding have not been cleared for commercial distribution. No legal clearance is claimed for the other labels/designs, and no patent freedom-to-operate search has been performed.

Public licensing, signing, distribution, support, pricing and name clearance remain undecided. This repository does not yet grant a public software licence.
