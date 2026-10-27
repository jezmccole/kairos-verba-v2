# Working from Windows and macOS

## Shared source of truth
Use the same private GitHub repository from both machines once its URL is verified in README.md. Each machine has its own checkout. GitHub synchronises committed project files; it does not automatically synchronise local edits or this chat's history.
Never commit patient data, real audio/transcripts, secrets, runtime dictionaries or downloaded models. Use synthetic test material.

## First Mac setup
Use an approved development folder on the Mac and existing Git/GitHub authentication. Clone the verified repository URL from README.md, then open that checkout in your coding assistant. Do not copy the Windows .git folder or attempt to use the NHS network share as the Mac checkout.
No Mac checkout or authentication has been configured by this Windows session. Installations, if needed, require separate approval.

## Each work session
1. Check for unfinished local edits before changing machines.
2. Fetch changes and update main with a fast-forward-only pull.
3. Create a descriptive feature branch for the next change.
4. Make a small coherent change; update relevant requirements, decisions and tests.
5. Review the files for sensitive data, commit only intended paths, and push the branch.
6. Open a pull request describing the outcome and validation.
7. After review/merge, update the other machine before starting its next branch.

On approved environments with Git already configured:
```text
git status
git switch main
git pull --ff-only
git switch -c docs/example-change
```
After reviewing and committing the intended files:
```text
git push -u origin docs/example-change
```
Choose an unused branch name appropriate to the actual work. Do not reset or discard local edits to force a pull. If two machines changed the same file, resolve the conflict while preserving both intended changes. Avoid simultaneous work on the same branch.

## Hand-off record
Before switching machines, record completed work, validation, open questions and next steps in a concise commit/PR description. Repository documents are the portable project context; include the missing Local_Clinical_Dictation source pack only after reviewing it for sensitive content and permitted redistribution.

## NHS Windows environment
Documentation and permitted source edits may happen here. Builds, new tools, dependencies and experimental executables still require approval. Existing Git checks on the UNC share reported environment warnings; do not change global configuration, policies or security controls to work around them. If Git operations are blocked, use approved GitHub connector capabilities or continue on the Mac.

## Text files
.gitattributes normalises text to LF in the repository. Keep UTF-8. No build or CI workflow is introduced by this documentation setup.
