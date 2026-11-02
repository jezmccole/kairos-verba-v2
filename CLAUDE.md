# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

Follow AGENTS.md and docs/safety/README.md before planning or editing. Follow docs/SESSION-START.md at the start of every session (status/HEAD/branch/remote check, not reliance on prior chat memory). This repo-level file overrides the workspace- and user-level CLAUDE.md where they conflict.

## What this repository is

A documentation-first workspace for Kairos Verba, a local-only clinical dictation app for Windows/macOS, built on top of **Handy** (<https://github.com/cjpais/Handy>), an open-source Tauri speech-to-text app. Status: discovery and safety groundwork captured; **no Verba application code has been written yet**. Nothing here is a runnable or clinically validated application — read docs/BASELINE.md and docs/PARITY.md before assuming otherwise.

## Development environments

Four contexts are in active use (declared 2026-10-27); the two Windows 11 environments look identical from inside a shell but carry very different authorisation, so state which one applies at session start per `docs/SESSION-START.md`:

- **Mac** — primary dev machine, used with Claude Code, Cursor and Codex. Not NHS-managed; the HARD STOP below does not apply here.
- **Local Parallels VM (Windows 11) on the Mac** — personal/home, not NHS-managed. Use this for native Windows build/test instead of the NHS machine; it is not subject to the compile/build hard stop.
- **NHS practice Windows 11 machine (work, secure clinical environment)** — HARD STOP in full force: never compile, build, package, or run unsigned executables, or install anything outside approved IT channels. Source edits only where explicitly safe; build on the Mac or the Parallels VM instead (the hosted `handy-baseline.yml` workflow is manual-only and needs agreement before use).
- **Windows 11 dev at work on that same NHS clinical machine** — identical hard-stop boundary to the line above; "where safe to do so" covers reading/editing source or docs, never building, compiling, or installing.

## Repository shape

- `docs/` — the actual deliverable so far: `PRD.md`, `ARCHITECTURE.md` (proposed, conceptual, not implemented), `DECISIONS.md` (ADR log, ADR-001..008), `DISCOVERY-DECISIONS.md`, `SOURCE-COMPARISON.md`/`SOURCE-RECONCILIATION.md`, `ROADMAP.md`, `BASELINE.md`, `PARITY.md` (Windows/macOS parity gate).
- `docs/safety/` — the maintained DCB0129/DCB0160 clinical risk management file. `hazard-register.json` is the canonical structured register (Hxxx hazards, Cxxx controls, Exxx evidence, ATxx tests); `HAZARD-LOG.md` is its prose mirror; `TOP-THREE-HAZARDS.md`, `RISK-MATRIX.md`, `CHANGE-ASSESSMENT.md` (template to fill per change), `dcb0160/` (commissioner/deployer mirror).
- `apps/verba` — **project-owned Verba v2 application source** (ADR-010), imported unmodified from Handy `7bfb2e2c` with `git subtree --squash`; provenance and update procedure in `apps/README.md`. Still byte-identical to that Handy commit until the first reviewed Verba change lands; not yet a Verba implementation. Its own `AGENTS.md`/`CLAUDE.md`/`BUILD.md` are upstream Handy's instructions (Tauri 2 + Rust backend in `src-tauri/`, React/TS frontend in `src/`) — read those, don't duplicate them here, when working inside that tree.
- `upstream/handy` — a second pinned Handy submodule kept purely as a read-only assessment reference (predates `apps/verba`).
- `reference/verba-v1` (submodule) and `reference/miclens` (local hashed snapshot) — prior Kairos projects (vocabulary handling, safety contracts, mic-lifecycle UI) retained for selective porting into the Handy-based app, not alternative runtimes. See `reference/README.md` before reusing anything from them.
- `scripts/check_clinical_safety.py` + `scripts/test_clinical_safety_checker.py` — structural traceability linter over `hazard-register.json` (ID formats, risk-score/band math, top-three validity, acceptance completeness). Gates both GitHub workflows. It validates structure only — **it is not a safety approval**.
- `.github/workflows/clinical-safety.yml` — runs the two scripts above on every PR/push to `main`/`engineering/source-readiness`.
- `.github/workflows/handy-baseline.yml` — **manual-only** (`workflow_dispatch`, SR004) hosted-runner job that compiles the in-repo `apps/verba` frontend + native (`bun run build`, `cargo build --locked`) on Windows x64 and macOS ARM64. It never runs, packages, or signs the app. It does not run on push or PR: local builds are the default, and a hosted run costs GitHub minutes (macOS runners especially), so start it only when hosted Windows/Mac evidence is actually needed and agreed.

## Token-efficient retrieval in this repo

- Index `apps/verba/`, `upstream/handy/`, `reference/verba-v1/`, `reference/miclens/` with jCodeMunch (`index_folder`) rather than Read/Grep — these are large application/upstream/reference trees (Rust+TS Tauri app, C# WinForms snapshot) that are never meant to be read in full. Use `search_symbols`/`search_text`/`get_symbol_source` inside them; a direct read is only for one already-known file.
- Index `docs/` and `docs/safety/` with jDocMunch (`index_local`) and use `search_sections`/`get_section` instead of opening files whole. `docs/safety/HAZARD-LOG.md` (~17K) and `hazard-register.json` (~32K) are the largest files in the repo and are almost never needed in full — look up the specific Hxxx/Cxxx/Exxx/ATxx ID instead.
- Reach for Serena for the cross-tree reasoning the source-comparison work actually needs: comparing `reference/verba-v1`, `reference/miclens`, and `apps/verba` before porting anything (ADR-002), and for refactors inside `apps/verba` (project-owned since ADR-010).
- RTK condenses Bash output automatically (user-level config) — run `cargo build`, `bun install`, `playwright test`, etc. normally and read the condensed result; only re-run via `rtk bypass` if a result looks truncated, empty when output was clearly expected, or contradicts its exit code.

## Commands

Safety checker (no dependencies beyond Python 3, runs anywhere including the NHS workstation):

```bash
python3 scripts/check_clinical_safety.py
python3 scripts/test_clinical_safety_checker.py
```

Submodule init (any approved environment with a clean, synchronised checkout):

```bash
git submodule update --init upstream/handy reference/verba-v1   # apps/verba is ordinary tracked source
```

Handy app build/lint/test — **locally on the Mac by default (or the Parallels VM for Windows), never on the NHS workstation** (see Hard constraints below). Canonical commands live in `apps/verba/AGENTS.md`; summary:

```bash
cd apps/verba
bun install --frozen-lockfile
bun run tauri dev      # dev run
bun run build           # frontend only (tsc + vite)
cargo build --locked --manifest-path src-tauri/Cargo.toml   # native, no run/package
bun run lint             # eslint; lint:fix to autofix
bun run format           # prettier + cargo fmt
bun run test:playwright  # e2e
```

There is no test suite for the parent repo itself beyond the two safety scripts above.

## Hard constraints specific to this repo

- **`upstream/handy` stays pinned and unmodified.** It is the read-only Handy reference at the commit `apps/verba` was imported from; do not edit inside it.
- **`apps/verba` changes only through reviewed PRs.** It is project-owned imported source (ADR-010). Any change to it is in scope for a full `docs/safety/CHANGE-ASSESSMENT.md` entry. Take upstream Handy updates only with `git subtree pull --prefix=apps/verba … --squash` (see `apps/README.md`), each in its own PR with its own assessment.
- **Every PR states its safety impact.** The PR description needs `Safety impact: affected|none` and a specific `Rationale:` (template in `.github/PULL_REQUEST_TEMPLATE.md`; CI enforces it, and `gh pr create --body` bypasses the template, so include the section yourself). A full `docs/safety/CHANGE-ASSESSMENT.md` entry, referencing hazard/control/evidence/test IDs from `hazard-register.json`, is required only for changes in the scope listed at the top of that file (safety file, clinical requirements or acceptance tests wherever maintained, app code, models/prompts, dependencies, settings, deployment, clinical-facing UX or information for safe use, weakening a control). Doc-only housekeeping needs just the PR rationale.
- **On-device-only clinical data**, synthetic fixtures only in repo/CI/chat. The one carved-out exception is a user-initiated public staff-spelling lookup (ADR-007 in `docs/DECISIONS.md`); it must never carry clinical content and must not touch dictation state.
- **No builds, installs, or executable launches on the NHS Windows workstation** without approval (per the global HARD STOP policy and `AGENTS.md`); use the Mac or the Parallels VM instead, or a deliberately dispatched `handy-baseline.yml` run.
