# Architecture

Habit Daemon is a personal macOS menu bar app that reads recorded Fitbit
exercise and reminds the user to exercise when needed. This document records
the agreed direction. The [project board](../project-board/) tracks work and
acceptance criteria; the [handoff](2026-12-28-fitness-tracker-handoff.md)
provides background.

## Platform and boundaries

- `HabitDaemon.slnx` currently contains one project, `src/HabitDaemon.Mac`,
  targeting `net10.0-macos`. Build a native app bundle on Apple Silicon using
  the .NET CLI. See the [README](../README.md) for the tested toolchain and
  build and run commands.
- Build the menu bar UI programmatically in C# with AppKit. The app runs
  without a Dock icon or main window. Keep AppKit work on the main thread and
  keep the status item and delegates alive as long as they are needed. Use
  native macOS notifications and verify delivery and permission handling from
  the built app bundle.
- The app runs on the user's Mac and talks directly to the fitness API. Keep
  provider-specific requests, OAuth, and response models separate from the
  menu and reminder decisions. Keep reminder logic testable with a fake clock
  and activity data, without AppKit or a live API. These are code boundaries;
  add projects only when there is a concrete need.

## Implementation order

1. **Establish the native menu bar UI.** The proof of concept uses a synthetic
   walk counter and a native menu. Verify on-demand and timer-triggered
   notifications independently of Fitbit.
2. **Prove Fitbit data access, then show today's activity.** Verify the
   currently supported API, personal account eligibility, and desktop OAuth
   flow against official documentation before choosing endpoints or a library.
   A small diagnostic is sufficient to prove access. Reuse the fetch logic for
   the menu bar summary. Request only necessary read scopes, store persistent
   tokens in secure local storage such as Keychain, and keep credentials and
   unnecessary health data out of logs and source control. If personal access
   is blocked, report the blocker before changing data sources.
3. **Add the 2 PM reminder.** Once data access and native notifications work,
   check at 2 PM local time while the app is running. Notify only when a
   successful, recent fetch shows no qualifying exercise for the current
   local day. Both the summary and the reminder must distinguish a successful
   empty result from failed, unavailable, or known stale data. Account for
   watch-to-cloud sync lag when comparing results with the Fitbit phone app.

## Open decisions

- Confirm what counts as qualifying exercise: activity types, minimum
  duration, and manually logged sessions. Consider walking and yoga; Active
  Zone Minutes alone are insufficient.
- Confirm whether to catch up after sleep or a late launch. Document the
  actual behavior on sleep, shutdown, notification denial, and delayed sync.

## Out of scope for the initial release

Keep the app a small native utility. A project-hosted server, cross-platform
UI, local activity database, historical dashboard, configurable rules engine,
and repeated reminders are outside the current plan.
