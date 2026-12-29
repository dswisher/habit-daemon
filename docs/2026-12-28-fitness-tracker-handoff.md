# macOS Fitness Tracker — OpenCode handoff

Date: 2026-12-28

## Context

The user is a C# software engineer working primarily on an Apple Silicon Mac. They wear a Fitbit Versa paired with a Pixel phone and want a personal fitness tracking and reminder application that runs on their Mac. The motivation is to establish consistent exercise habits without manually checking off every workout in Habitica. Walking, yoga, and eventually other exercise are relevant. Walking should not be disregarded merely because it does not register as Active Zone Minutes.

The desired application is a small, unobtrusive macOS menu bar utility that can read recorded workouts and remind the user to exercise when necessary. It is initially for personal use, not a commercial service. No server is envisioned for the initial milestones.

## Design decisions and rationale

- **User decision:** Implement the UI proof of concept first, API data retrieval second, and a simple exercise reminder third. This supersedes the earlier assistant suggestion to start with API integration.
- **User preference:** C# and a native Mac menu bar application. The user previously tried Avalonia and did not like it; do not use Avalonia for this project.
- **Preferred technical direction:** .NET for macOS with native AppKit bindings, rather than MAUI, Mac Catalyst, or a Swift frontend. The user responded positively to this approach. Programmatic C# UI is preferred in the proposed approach; no storyboard or XAML is necessary.
- **Assistant recommendation, not a fixed user requirement:** Start with .NET 10 LTS targeting `net10.0-macos` and Apple Silicon (`osx-arm64`). The user asked about .NET 10 and 11 support. Verify the actual supported SDK, workload, Xcode and macOS combination before selecting or pinning versions.
- **User decision:** The initial reminder should appear if the user has not exercised by 2 PM.

Native AppKit provides direct access to menu bar items, native menus, notifications, and other OS services. Keeping the first milestone independent of health data isolates the unfamiliar macOS development environment from OAuth and API integration risks.

## Milestone 1 — Native menu bar UI proof of concept

### Scope

Build a minimal standalone macOS application using C# and .NET for macOS. Establish that it can be built and run using the .NET CLI on the user's Mac, without requiring the Xcode IDE for routine development (Xcode build tools may be required).

Suggested implementation:

- Inspect `dotnet --info`, installed workloads, macOS version, architecture, and `xcodebuild -version`. Consult the current dotnet/macios release notes for compatible versions.
- Install the `macos` workload if necessary (`dotnet workload install macos`). Discover the available project templates with `dotnet new list macos`; verify the actual template name rather than assuming it.
- Create a native app bundle and use `NSApplication`, `NSStatusBar`, `NSStatusItem`, and `NSMenu` to implement a menu bar item. Retain the status item for the application's lifetime.
- Configure the app as an accessory/menu bar application (for example, `LSUIElement` in Info.plist or appropriate activation policy); avoid a Dock icon and unnecessary main window.
- Display sample progress, e.g. `Walk 0/20`, with a menu command that changes the sample value to demonstrate dynamic updates. These are synthetic data, not real fitness goals.
- Include a Quit command and a test notification command. Demonstrate a timer-triggered notification as well, using native `UserNotifications` APIs where supported. Verify notification authorization and any signing/bundle requirements on the actual machine.
- Keep AppKit operations on the main thread and retain any required delegates/timers. Verify clean shutdown.

### Acceptance criteria

1. Builds and launches on Apple Silicon using a documented CLI workflow.
2. Appears in the macOS menu bar without a Dock icon or unwanted main window.
3. Displays dynamically updateable text or an icon and a clickable native menu.
4. Can deliver a native notification on demand and after a test timer, subject to OS permission.
5. Quits cleanly from its menu.
6. README records prerequisites, build/run steps, and any platform-specific limitations.

Do not integrate Fitbit, OAuth, a database, real exercise goals, or a full settings/dashboard UI in this milestone. A simple native menu is sufficient; a richer `NSPopover` is a possible later enhancement.

## Milestone 2 — Fetch real fitness data via API

### Scope

Prove that the application can authorize access to the user's own Fitbit data and retrieve recorded exercise for the current local day. A small CLI diagnostic or a menu action displaying fetched data is acceptable as a development aid; the precise presentation is not yet decided.

### API discovery and implementation

Earlier discussion identified the Google Health API as the successor to the Fitbit Web API and suggested OAuth 2.0 and REST. The earlier assistant also claimed a November 2026 Fitbit API shutdown date, but this handoff has not independently verified that claim, the exact replacement endpoints, or their current availability. **Verify the current official API documentation before implementation; do not assume that older Fitbit tutorials, endpoint names, scopes, or NuGet packages still apply.**

- Determine which officially supported API currently exposes Fitbit Versa exercise sessions for a personal Google/Fitbit account, including historical/current-day access and any migration requirements.
- Verify personal-use app registration, OAuth scopes, consent/testing restrictions, verification/security assessment requirements, token lifetimes, quotas, and whether the user's own account is eligible. Flag any blockers before investing in a full integration.
- Use the supported native/desktop OAuth flow, preferably system browser and PKCE where supported. Request only the read scopes needed. Do not embed confidential credentials or commit tokens; use secure local storage such as macOS Keychain for persistent credentials.
- Suggested C# implementation: `HttpClient` for REST; evaluate `Google.Apis.Auth` if compatible with the actual API and OAuth flow. Handle token refresh, revoked consent, HTTP errors, and rate limits.
- Retrieve exercise sessions with timestamps, activity type and duration when available. Steps and Active Zone Minutes are useful optional diagnostics but not required for the first reminder.
- Handle local-day boundaries, time zones, delayed watch-to-phone-to-cloud synchronization, and missing or unavailable data. Distinguish a successful empty result from a failed or stale fetch. Do not assume a fixed sync interval.
- Keep raw API models separate from any normalized exercise representation if that helps isolate provider-specific behavior. Avoid logging credentials or unnecessary personal health data.

### Acceptance criteria

1. User can authorize read access to their own account using a documented setup process.
2. Application can fetch and display actual recorded exercise sessions for the current day (including a meaningful empty result).
3. Results can be compared against the Fitbit phone app, accounting for synchronization lag.
4. Errors and authentication problems are distinguishable from no recorded exercise.
5. Credentials are not committed to source control; any required setup is documented.

A database, historical dashboards, background server, and comprehensive activity classification are not required. If the API is inaccessible for personal use, report the blocker and options rather than silently replacing the integration with another data source.

## Milestone 3 — Simple 2 PM exercise reminder

### Scope

Combine the native menu bar application and real activity retrieval to notify the user if they have not exercised by 2 PM local time. The initial feature should be deliberately simple, not a general-purpose rules engine.

### Proposed behavior (confirm unresolved semantics)

- While the app is running, evaluate the current day's exercise status at 14:00 local time. Fetch sufficiently recent data before deciding.
- If the day's data is successfully retrieved and no qualifying exercise is recorded, show a native macOS notification, e.g. “Time to exercise — no workout recorded today.”
- If qualifying exercise is recorded, do not send the reminder.
- If data cannot be fetched or is known to be stale, do not misrepresent this as confirmed inactivity. Decide whether to retry or display a separate sync warning.
- Suggested default: at most one exercise reminder per local calendar day. Consider startup/wake after 2 PM, sleep across the scheduled time, and restarts; confirm whether catch-up reminders are wanted. Do not implement repeated nagging, snoozing, or rest-day scheduling unless requested.
- A notification is the proposed meaning of “popup”; confirm if the user instead wants a modal or more intrusive alert.

### Acceptance criteria

1. With no qualifying exercise and valid data, a reminder appears at the configured test time or 2 PM in normal use.
2. With qualifying exercise already recorded, no reminder appears.
3. A failed fetch is not treated as a successful empty result.
4. The app remains usable in the menu bar and can quit cleanly.
5. The time/decision logic can be tested without waiting until 2 PM, using an injected clock or equivalent test seam and fake activity data.
6. Document actual behavior during sleep, app shutdown, notification permission denial, and delayed synchronization. Do not promise delivery while the app is not running.

## Open questions

- What counts as having exercised? Any recorded exercise session, only selected types, or a minimum duration? Walking and yoga should be considered, and Active Zone Minutes should not be the sole criterion. The user has not set a threshold for this app.
- Should manually logged Fitbit activities count? How should exercise not detected by the watch be handled?
- Is a standard macOS notification sufficiently noticeable, or is a modal popup desired?
- Should reminders catch up after waking or launching after 2 PM? Should the app launch automatically at login? Should reminder time be configurable in the first release or hard-coded initially?
- What is the current official health API, and can a personal-use desktop application obtain the necessary access without impractical verification requirements?
- Which .NET SDK/workload/Xcode versions are supported on the user's actual Mac? .NET 11 compatibility has not been verified.

## Implementation implications and proposals

The earlier assistant proposed a structure such as:

```text
FitnessTracker/
  src/
    FitnessTracker.Core/
    FitnessTracker.Mac/
    FitnessTracker.GoogleHealth/
  tests/
    FitnessTracker.Core.Tests/
```

These are illustrative names and boundaries, not an agreed repository layout. Start small and add projects only when useful. Keeping reminder logic independent of AppKit and provider-specific API calls will facilitate unit tests. A separate API adapter can be introduced in milestone 2. SQLite, YAML-configurable rules, Keychain-backed credentials, launch-at-login, richer dashboards, manual activity entry, snoozing, rest days, streaks, and gamification were discussed as potential extensions; only secure credential handling is relevant to the initial API integration. Do not expand the three milestones into these future features without approval.

## Rejected or deferred alternatives

- Avalonia: user disliked prior experience; do not select it.
- API-first development: superseded by user's explicit UI-first milestone order.
- MAUI, Mac Catalyst, and a Swift frontend: not selected; native AppKit C# is the preferred approach. No need to introduce a cross-platform abstraction for its own sake.
- Full dashboard, database, elaborate rules engine, and gamification: deferred, not rejected permanently.

## Documentation changes

Create or update the repository README with the project purpose, native macOS prerequisites, build/run workflow, and milestone status. Document API registration and OAuth setup separately when milestone 2 is reached, without secrets. Record the exercise definition and reminder semantics once agreed. Keep documentation consistent with the actual repository and verified SDK/API behavior.

## Reference starting points

- .NET Apple platform bindings: https://github.com/dotnet/macios
- Workload releases and Xcode compatibility: https://github.com/dotnet/macios/releases
- Apple AppKit: https://developer.apple.com/documentation/appkit
- Apple UserNotifications: https://developer.apple.com/documentation/usernotifications
- Google Health developer documentation (verify current applicability): https://developers.google.com/health/
- Legacy Fitbit developer documentation (verify current status): https://dev.fitbit.com/build/reference/web-api/

## Instructions for OpenCode

1. Inspect the current repository, existing documentation, project conventions, and local toolchain before making changes. No repository snapshot was inspected for this handoff.
2. Reconcile this handoff with existing decisions and preserve unrelated work. Flag conflicts or unsupported assumptions instead of silently resolving them.
3. Treat the three milestones as ordered, independently verifiable increments. Begin with milestone 1; do not implement later milestones prematurely.
4. Distinguish explicit user decisions from the assistant's suggested defaults and architecture. Ask for clarification on behavior that materially changes the product, especially the definition of exercise and reminder semantics.
5. Verify current official documentation and actual build/API behavior rather than relying on untested example snippets or historical claims.
6. Keep changes small and testable, document results and blockers, and avoid adding dependencies or infrastructure without a concrete need.
