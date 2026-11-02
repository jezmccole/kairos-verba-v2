# Heidi comparator sync handover

Current navigation, 2 November 2026: PRs #1â€“#3 are merged into `main`. Use [PROJECT-STATUS.md](PROJECT-STATUS.md) and the main branch for ongoing work. Branch-specific instructions and initial intake statements below are dated history, not a competing current plan. The NHS Windows parent checkout was subsequently repaired on 2 November 2026; see WORKSPACE-VERIFICATION.md. Preserve future local edits and any unpushed Mac work.
2 November 2026. Documentation only.

Reviewed remote base: engineering/handy-baseline at fadcf22225062d8d0aeaf15fee74ac3b871dfc57 (tree 1839e8a26250ef3174640ec33025c1d94b2b45ba). Existing draft PRs #1/#2 remain unchanged. Comparator branch: docs/heidi-comparator-2026-11-02; PR targets engineering/handy-baseline to keep this diff focused.

Reconciled newer remote review-before-insert and manual-only-build decisions. Existing R18/AT22, H016/C016 and SR003/SR004 preserved; comparator additions renumbered R19â€“R23, AT23â€“AT27, SR005. ADR-009 preserved: current evaluation criteria may be revised through ordinary change assessment; on-device clinical processing remains non-negotiable (ADR-007).

Local parent folder remains an unborn main checkout with untracked files and sequencer-read error; publishing through the GitHub connector does not repair or establish tracking in that folder. Original local files retained in a separate sync backup. No reset/clean or unrelated source upload.

Validation: remote-version structural checker passed and all seven checker tests passed on the reconciled snapshot using installed Python 3.12 on Windows. No Windows/macOS application, audio, network, semantic or comparator tests run; no control effectiveness or clinical approval. Hosted check-runs cannot be read by this integration (403); do not claim hosted checks passed.

Next: retrieve the comparator branch on the approved development machine; review and integrate after its parent PRs, then freeze baseline/corpus/budgets and execute evaluation in an authorised environment.
