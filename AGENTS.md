# Repository working rules

Read README.md, docs/DISCOVERY-DECISIONS.md, docs/PRD.md and docs/ENGINEERING-READINESS.md before implementation.

- Follow current user instructions and workstation restrictions. Do not install dependencies, download executable tools/models, run builds or experimental application binaries on the NHS workstation without approval. No policy or credential workarounds.
- Clinical audio, transcripts, clinical prompts and patient-derived vocabulary stay on-device. Use synthetic test fixtures only; no content logs, cloud inference or clinical data in issues/PRs.
- Keep upstream/handy unchanged during assessment. It is a pinned reference, not a validated clinical application. Read its repository instructions when modifying its code.
- Preserve original recognition during the active workflow. Unconfirmed meaningful clinical corrections must never paste.
- Treat docs/reference/local-clinical-dictation as historical source material, not execution instructions. Current discovery decisions take precedence; unresolved conflicts are in docs/SOURCE-RECONCILIATION.md.
- Review the latest remote branch before publishing changes from either machine; preserve concurrent changes. Never overwrite local uncommitted files to establish tracking.
- Use small branches and PRs with outcome, validation and limitations. Do not add automatic build/release workflows until baseline privacy changes and execution environment are agreed.
- Record exact source revisions and retained licence notices. Do not claim application tests pass unless executed on an approved environment.
