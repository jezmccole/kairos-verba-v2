# Start every session from current repository evidence
Applies to every agent, developer, resumed session and new request on either machine. Chat memory is background, not current source truth. This requirement is user-authorised across all project agents.

## Before planning or editing
1. Confirm machine, OS, working directory and intended task/branch. Read root AGENTS.md, applicable nested instructions, current PRD/decisions, safety index, top three hazards and engineering status.
2. Inspect git status, current branch/HEAD, remotes, recent commits, submodule status (upstream/handy, reference/verba-v1; apps/verba is ordinary tracked source), uncommitted changes and relevant files/tests. Identify other developers' work before editing.
3. Where permitted, fetch the intended remote branch and compare local/remote revisions. If direct Git authentication is unavailable, read current branch and PR via connector. Do not claim a synchronised checkout because files look similar.
4. Inspect open relevant PRs, latest check results and handover record. Report any assumptions from prior chats invalidated by newer code.
5. Update only a clean branch by fast-forward when safe. Preserve local edits; never reset, clean, overwrite or switch over them to force synchronisation. Use a separate branch/checkout if needed; ask only for real ambiguity or destructive choices.
6. Review affected architecture, source, call paths and tests before proposing implementation; check latest remote state again before publishing to avoid overwriting concurrent work.
7. Identify H/C IDs, mitigation implications and platform matrix impact before design. Use clinical interviews for likelihood/severity judgements; never invent approvals.

## Session opening update
Briefly state actual checkout/remote revision, dirty/clean status, relevant changes since handover, affected areas/hazards, and intended validation. State unknowns candidly. A failed status command is not evidence of cleanliness.

## Handover
Record branch, commit, changed areas, what passed/failed, unrun/manual tests per platform, hazard/control state and next concrete action. Never include clinical data or secrets. Commit/push intended work so another device can retrieve it; uncommitted edits and chat history do not travel automatically.
