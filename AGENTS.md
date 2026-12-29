# AGENTS.md

## Project Context

Habit Daemon is a personal fitness and exercise-reminder app for macOS. It
runs in the menu bar without a Dock icon or main window. The solution is
`HabitDaemon.slnx`; `src/HabitDaemon.Mac` targets `net10.0-macos` and builds
its native AppKit UI programmatically in C#. Use the native macOS bindings and
keep the app local, with no server or cross-platform UI framework.

Before starting work, read:

- `README.md` for current status, prerequisites, and build/run instructions.
- `docs/architecture.md` for the agreed architecture, scope, and open decisions.

## Ground Rules

- Ask for permission before making code changes.
- Keep implicit usings disabled. Add explicit `using` directives to each C#
  file that needs them; do not add `global using` directives or
  `GlobalUsings.cs`. Keep each file's `using` directives together, with one
  blank line before the namespace declaration. Follow the surrounding code
  for other formatting.
- Keep AppKit calls on the main thread and retain native objects and delegates
  for as long as the app needs them. Keep reminder decisions testable without
  launching AppKit or calling the fitness data provider.
- Keep changes small and build without warnings. For code changes, run
  `dotnet build` from the repository root and run relevant tests if present.
  For UI changes, launch with `dotnet run --project src/HabitDaemon.Mac` on
  Apple Silicon and check that the menu bar item works, no Dock icon or main
  window appears, and Quit works. For notification changes, also verify
  delivery with the relevant permissions. Report any checks you could not run.
- Update `README.md` when prerequisites, build/run instructions, or milestone
  status change.

Before finishing a code change or closing its card, run the pinned JetBrains
InspectCode check from the repository root:

```shell
dotnet tool restore
dotnet jb inspectcode HabitDaemon.slnx --format=Text --output=-
```

Read the report and resolve all findings, including suggestions. A successful
exit alone is not enough. Keep shared inspection settings in `.editorconfig`
so Rider and InspectCode use the same rules.

## Source Control

Use read-only Git commands. Do not stage, commit, push, or otherwise modify Git
state.

## Terminology

Use "step" when it works in place of "slice."

## Milestones

Use the handoff to keep the milestones ordered and independently verifiable:

1. **Native menu bar proof of concept.** The demo counter and Quit are in
   place; on-demand and timer-triggered native notifications are still pending.
   Treat `Walk 0/20` as demo data.
2. **Read recorded Fitbit exercise.** Verify the current official API and
   personal-use access before implementing OAuth. Request only the needed read
   scopes, store persistent tokens securely, and avoid logging credentials or
   unnecessary health data. Account for local-day boundaries and sync lag.
3. **Remind at 2 PM local time.** Keep the first rule simple. Distinguish a
   successful empty result from a failed or stale fetch. Confirm what counts
   as exercise and whether to catch up after sleep or late launch. Consider
   walking and yoga; Active Zone Minutes alone should not determine whether the
   user exercised.

