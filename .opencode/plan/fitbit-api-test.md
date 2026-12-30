# Plan: `fitbit-api-test`

**Board:** [In Progress](../../project-board/3-in-progress/fitbit-api-test.md). The sole declared dependency, [`ui-poc`](../../project-board/4-done/ui-poc.md), is Done. No unmet declared dependencies.

**Goal:** Prove that the user can authorize read-only access to their own Fitbit data and inspect recorded exercise sessions for the Mac’s current local day. Put the provider integration in a separate library from the start. Use an on-demand **Test Fitbit access** menu command in the existing app so the next card can reuse the same fetch code.

## Files to create or change

| Path | Planned change |
| --- | --- |
| `docs/fitbit-api-test.md` | Record dated official sources, registration and authorization steps, credential handling, how to run and verify the diagnostic, and any access or freshness limitations. If personal access is blocked, record the blocker and available options here. |
| `src/HabitDaemon.GoogleHealth/` | Add a `net10.0` class library for provider OAuth, HTTP requests, response parsing, and session normalization if discovery confirms Google Health. If another officially supported Fitbit API is the right choice, name the library for that API instead. |
| `src/HabitDaemon.Mac/AppDelegate.cs` | Wire up the provider client and on-demand command, and show the result in a native dialog. Add a macOS Keychain adapter in this project only if token persistence is needed. |
| `src/HabitDaemon.Mac/HabitDaemon.Mac.csproj`, `HabitDaemon.slnx` | Reference the provider library from the app and add it to the solution. Keep any provider-specific package dependencies in the library and check compatibility with the app’s Release trimming settings. |
| `README.md` | Link to the diagnostic instructions and update milestone status to reflect what was actually verified. |

## Implementation order

1. **Verify personal access before writing integration code.** Start with the official [Google Health](https://developers.google.com/health/) and [Fitbit Web API](https://dev.fitbit.com/build/reference/web-api/) docs and the current provider notices. Confirm which API exposes sessions synced from the user’s Fitbit Versa; verify account migration and eligibility, personal registration, consent/testing and verification requirements, desktop redirects, minimum read scope, and token lifetime. Confirm endpoint date and time-zone semantics, pagination, and any supported data-freshness signals. If personal access is blocked, document the specific blocker and supported options, then stop integration work and report which acceptance criteria remain unverified.
2. **Implement the verified desktop OAuth flow in the provider library.** Use the system browser and the provider’s supported redirect and PKCE flow where supported. Load registration configuration locally. Keep tokens in memory for the diagnostic unless persistence is necessary; if persisted, have the Mac host supply a Keychain-backed adapter so the provider library stays independent of macOS bindings. Handle expired or revoked access with supported refresh or explicit reauthorization. Keep credentials, tokens, and raw health payloads out of logs and source control.
3. **Fetch and normalize today’s sessions.** Have the Mac host capture its local date and time zone once per fetch and pass those to the client. Query local midnight to next local midnight so DST days work. Reconcile provider date filters or timestamps with that interval and consume all pages before reporting success. Return session and fetch-result types that expose only the data the app needs, keeping provider response models internal. Preserve timestamps, activity types, and durations when supplied. Treat authentication errors, request failures (including incomplete or invalid responses), and known stale data as distinct outcomes from a successful empty result. A fresh HTTP response alone does not prove the watch has synced; when freshness cannot be determined, say so. Defer a shared provider interface or core project until a second integration gives those abstractions a concrete use.
4. **Expose the diagnostic.** Fetch asynchronously from the menu command, avoid overlapping runs, and present the result on the AppKit main thread. Verify that the app stays responsive and can quit during a fetch. Keep `Walk 0/20` as demo data until the summary card.
5. **Verify and document.** Run the checks below and record evidence without account identifiers, tokens, or detailed workout records. From the repo root, run `dotnet build`, relevant tests if present, `dotnet format HabitDaemon.slnx --verify-no-changes`, `dotnet tool restore`, and `dotnet jb inspectcode HabitDaemon.slnx --format=Text --output=-`. Read the inspection report and resolve all findings, including suggestions. Launch with `dotnet run --project src/HabitDaemon.Mac` on Apple Silicon; verify the menu, demo counter, diagnostic, and Quit, with no Dock icon or main window at launch.

## Acceptance checks

| Criterion | Verification |
| --- | --- |
| Document supported read-only desktop authorization and secure token handling. | Follow the setup with the user’s account from a clean authorization state. Check the consent scope, confirm tokens are memory-only or stored in Keychain as documented, and review files and diagnostic logs for secrets. |
| Display real sessions for the current local day. | Run the diagnostic on a day with a synced session. Verify local timestamps, activity types, and durations where available. Use controlled responses to exercise pagination, missing optional fields, and local date boundaries, including a DST transition. |
| Compare with the Fitbit phone app and allow for sync lag. | With the account owner, compare session count and available fields for the same local date; note any phone/Mac time-zone difference. If data is delayed, sync the Versa with the phone, allow time for cloud propagation, and retry. Record the outcome without copying workout details into the repo. |
| Distinguish empty success, authentication errors, failed requests, and known stale data. | Use controlled cases for a complete empty response, denied or revoked access, a network or HTTP failure, a later-page failure, and a documented stale signal if available. If the API provides no reliable freshness signal, verify that an empty response says sync freshness is unknown and document how the phone comparison can establish a known mismatch. |

## Risks and open questions

- The supported API and whether this account can register and consent are unverified. The handoff’s legacy shutdown date is an unverified claim. The owner must complete consent and the phone comparison for live verification.
- The provider may use a different day boundary or omit timestamps or sync metadata. Confirm API semantics and surface limits in the diagnostic wherever the available data cannot establish the session date or freshness.
- **Sequencing conflict:** `docs/architecture.md` puts native notification verification in the preceding milestone, and the handoff included it in the UI proof of concept. The board tracks notifications separately in `verify-native-notifications`; this card depends only on the completed `ui-poc`, so notification verification does not block this diagnostic.
- **Follow-up:** Reuse the fetch code in `show-todays-fitbit-activity`. Keep notification verification in `verify-native-notifications` and scheduling and exercise qualification in `send-2pm-exercise-reminder`. If personal access is blocked, propose a separate card to evaluate supported alternatives once the blocker is documented. Historical dashboards are outside this card.
