# Google Health API exercise diagnostic

Updated 2026-12-29. Google shut down the legacy Fitbit Web API and Fitbit OAuth
endpoints on November 2, 2026. Habit Daemon uses the successor Google Health API.
See the [implementation handoff](fitbit-api-test-status.md) for current
verification status and remaining work.

## Account and OAuth setup

1. Migrate the Fitbit account to a personal Google Account, then link that
   account in the Google Health mobile app. Workspace accounts cannot authorize
   health data access.
2. In Google Cloud, create a project, enable the Google Health API, and create
   an **External** OAuth client with **Web Server** application type. Set the
   authorized redirect URI to `https://www.google.com`, as required by Google's
   setup instructions. Add the account as an OAuth test user while the consent
   screen is in Testing.
3. Add only
   `https://www.googleapis.com/auth/googlehealth.activity_and_fitness.readonly`
   to the configured scopes. Google Health scopes are restricted; unverified
   apps are limited to 100 users and public availability requires Google's
   verification and security assessment.
4. Set `HABIT_DAEMON_GOOGLE_HEALTH_CLIENT_ID` and
   `HABIT_DAEMON_GOOGLE_HEALTH_CLIENT_SECRET` in the launching process
   environment. Do not put credentials in the repository. The diagnostic uses
   the system browser, redirects to Google's configured URI, and asks you to
   paste the returned authorization code. Tokens are held in memory only and
   discarded when the app exits; authorization must be repeated on a later run.
   The app does not persist tokens or log credentials, authorization codes, or
   response payloads.

## Run and interpret the diagnostic

Launch with `dotnet run --project src/HabitDaemon.Mac`, then choose **Test
Google Health access** from the menu. The command reports a configuration or
authorization failure separately from a request failure and a completed query
with no sessions. A completed empty query explicitly warns that the API does
not establish whether a wearable has synced recently.

The query covers the Mac's current local calendar date, using local civil
midnight and the next local midnight (including DST-length days), and follows
every `nextPageToken`. Each session displays its timestamp, activity type, and
duration when those fields are returned. Google Health's `exercise` sessions
are queried using the civil start-time filter; the service response does not
provide a documented freshness guarantee for this diagnostic.

Compare the displayed sessions for the same local date with the Google Health
mobile app after syncing the Versa. Allow time for cloud propagation and check
that both devices use the same local date/time zone. If the phone has a session
the API does not yet show, treat the response as potentially stale and retry
after sync; the API response alone cannot prove freshness.

## Official references

- [Google Health API overview and legacy Fitbit shutdown](https://developers.google.com/health/about)
- [Google Cloud setup, OAuth client, test users, scopes, and linked account](https://developers.google.com/health/setup)
- [Google Health scopes](https://developers.google.com/health/scopes)
- [Exercise data type and civil-time query](https://developers.google.com/health/data-types/workouts)
- [Google Health app verification](https://developers.google.com/health/app-verification)
