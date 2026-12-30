# `fitbit-api-test` status

Paused on 2026-12-30. The card remains in
[`3-in-progress`](../project-board/3-in-progress/fitbit-api-test.md); its
acceptance checkboxes are intentionally still open because live access and
comparison have not been verified.

## What is in place

- Official documentation review found that the legacy Fitbit Web API was
  switched off on 2026-11-02. The implementation targets Google Health API.
- `src/HabitDaemon.GoogleHealth/` contains the HTTP/OAuth client. The macOS
  menu has **Test Google Health access**, which opens the system browser,
  accepts the returned code and state, queries the current local civil day, and
  displays returned exercise sessions.
- OAuth client ID and secret are read from
  `HABIT_DAEMON_GOOGLE_HEALTH_CLIENT_ID` and
  `HABIT_DAEMON_GOOGLE_HEALTH_CLIENT_SECRET`. The access token is memory-only;
  no Keychain persistence or refresh flow is implemented.
- Setup, query behavior, sync-freshness limitations, and official sources are
  in [`fitbit-api-test.md`](fitbit-api-test.md).

## Verification completed

On 2026-12-29:

- `dotnet build` — passed, 0 warnings and 0 errors.
- `dotnet test` — completed; no test project/tests were present.
- `dotnet format HabitDaemon.slnx --verify-no-changes` — passed.
- `dotnet tool restore` — passed.
- `dotnet jb inspectcode HabitDaemon.slnx --format=Text --output=-` — no
  findings.

The app was not launched. No OAuth authorization, live session fetch, real
session display, or phone-app comparison was performed.

## Resume here

1. Re-check the current Google Health OAuth docs and validate the implemented
   flow against the user's Google Cloud client. In particular, the current
   implementation uses a Web Server client and the documented
   `https://www.google.com` redirect with manual code/state entry; PKCE is not
   implemented. Confirm this is an acceptable supported desktop flow rather
   than treating compilation as OAuth verification.
2. With the account owner, link the migrated Fitbit account in Google Health,
   add the personal Google Account as a test user, configure the two environment
   variables without placing credentials in source control, and run the menu
   diagnostic.
3. Compare a returned session day with the Google Health phone app after
   syncing the Versa. Record only whether the comparison matched and any
   high-level limitation—do not record account identifiers, tokens, or workout
   details.
4. Exercise empty, denied/revoked authorization, network/HTTP failure,
   pagination failure, and malformed-response cases. The API exposes no
   documented reliable sync-freshness signal; the app currently reports
   freshness unknown. Decide whether phone mismatch should become an explicit
   “possibly stale” result.
5. Launch and inspect the menu-bar app, then update the board card only when
   each criterion has evidence. Keep persistent token storage, if later needed,
   in the macOS host using Keychain.

The original implementation plan is
[`fitbit-api-test.md` in `.opencode/plan`](../.opencode/plan/fitbit-api-test.md).
