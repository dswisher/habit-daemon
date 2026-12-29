---
description: Confirm a project-board card is complete and move it to done
agent: card-edit
model: openai/gpt-6-luna
---

Close out the project-board card `$1`.

Card location (empty means not found):
!`find project-board -name '$1.md'`

Today's date:
!`date +%Y-%m-%d`

Steps:

1. If no card was found, stop and tell me. If it is already in `project-board/4-done`, say so and stop.
2. Check each acceptance criterion (build, tests, code inspection). Do not change code. List criteria that
   need a person to check, and ask me to confirm them.
3. If any criterion is not met, report what remains and stop without moving the card.
4. If all are met, ask before closing. When I confirm:
   - move the card to `project-board/4-done` with `mv` (never `git mv`)
   - add `done: <today's date>` to its front matter
5. Never run `git` commands that modify state.
