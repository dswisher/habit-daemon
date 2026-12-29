---
description: Check a project-board card's acceptance criteria against the current code, without changing anything
agent: plan
---

Verify the project-board card `$1` against the current state of the project.

Card location (empty means not found):
!`find project-board -name '$1.md'`

Steps:

1. If no card was found, stop and tell me.
2. Read the card. For each acceptance criterion, check the code and run the relevant build, test, or inspection
   commands (read-only; do not modify project files, and never run `git` commands that modify state).
3. Criteria that need a person to check (for example, "a window opens"), list as "needs manual check", with
   the exact command or steps for me to try.
4. Report a table: criterion, status (met / not met / needs manual check), and evidence.
5. Note any warnings in the build output, since the build must compile without warnings.
6. End with a short summary and, if anything is not met, what remains to do.
