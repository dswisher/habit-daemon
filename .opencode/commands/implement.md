---
description: Implement a project-board card (run after /plan)
agent: build
model: openai/gpt-6-luna
---

Implement the project-board card `$1`. Running this command is my permission to make code changes for this card only.

Card location (empty means not found):
!`find project-board -name '$1.md'`

Steps:

1. If no card was found, stop and tell me. If the card is not in `project-board/3-in-progress`, ask before proceeding.
2. Find the plan. `/plan $1` saves it to `.opencode/plan/$1.md` (in this repo). Read that file if it exists; if this session
   also discussed the plan, the latest version in this session wins. If there is no plan, write a brief one and
   confirm it with me before changing code.
3. Implement the plan, staying within the card's scope. Suggest follow-up cards rather than expanding scope, unless directed
   otherwise by me.
4. The build must compile without warnings. Run the relevant build and test commands,
   then verify formatting with `dotnet format HabitDaemon.slnx --verify-no-changes`.
   From the repository root, run `dotnet tool restore` and
   `dotnet jb inspectcode HabitDaemon.slnx --format=Text --output=-`. Check that the
   report has no findings, including suggestions; a successful exit is not enough.
5. Never run `git` commands that modify state.
6. Walk through each acceptance criterion and report whether it is met, with evidence.
7. If all criteria are met, ask before moving the card to `project-board/4-done` (with `mv`, never `git mv`)
   and adding `done: YYYY-MM-DD` (today's date) to its front matter.
