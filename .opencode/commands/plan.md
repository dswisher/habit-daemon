---
description: Read a project-board card and propose an implementation plan
agent: card-plan
model: openai/gpt-6.2-sol
---

Plan the work for the project-board card named `$1`.

Steps:

1. Expect one card slug (the filename without `.md`, using lowercase letters, digits, and hyphens).
   Look for the exact filename across the project-board columns. If the argument is missing or invalid,
   or no card was found, show `/plan <card-slug>` and list the cards in `project-board/2-todo` and
   `project-board/3-in-progress`, then stop. If more than one card matches, report the matches and stop.
2. Note the card's current column and continue planning without moving it. If it is in TODO, point out
   that `/start <card-slug>` is how to move it to In Progress when ready.
3. Check that the card's `depends_on` cards (if any) are in `project-board/4-done`. Report any that are not.
4. Read the card and any background reading it names, plus `docs/architecture.md` where relevant.
5. Produce an implementation plan:
   - files to create or change
   - steps, in order
   - how each acceptance criterion will be verified
   - risks and open questions
   - any conflicts between the card and the docs (the card wins, but point them out)
   - suggested follow-up cards, rather than expanding the card's scope
6. Save the plan to `.opencode/plan/$1.md` (in this repo) so `/implement $1` can pick it up in a new session.
   If I ask for changes to the plan, update that file too.
7. Show the saved plan in the final response.
8. Do not modify any project files other than the saved plan. Do not move or edit any cards.
