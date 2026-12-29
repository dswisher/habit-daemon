---
description: Check dependencies and move a TODO card to in progress
agent: card-edit
model: openai/gpt-6-luna
---

Start the project-board card `$1`.

Steps:

1. Expect one card slug (the filename without `.md`, using lowercase letters, digits, and hyphens).
   If the argument is missing or invalid, show `/start <card-slug>` and list the TODO card slugs, then stop.
2. Look for the exact filename across the project-board columns. If there is no match or more than
   one, report that and stop. If the card is already in `project-board/3-in-progress`, say so and stop.
   If it is in any other column except `project-board/2-todo`, report its column and stop.
3. Read the card's `depends_on` front matter. Each listed slug must have a matching card in
   `project-board/4-done`. If any dependency is missing or not done, report all blockers and stop.
4. Ask me to confirm the move. Only after I confirm, move the card to `project-board/3-in-progress`
   with `mv -n` (never `git mv`), keeping the filename and contents unchanged. Verify that the
   source is gone and the destination exists before reporting success.
5. Do not move other cards, begin implementation, or run `git` commands that modify state.
