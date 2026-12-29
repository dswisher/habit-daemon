---
color: blue
depends_on:
  - fitbit-api-test
---

# Show today's Fitbit activity in the menu bar

Reuse the fetching code from the Fitbit API test and replace the demo counter
with a simple summary of recorded exercise for the current local day.

## Acceptance Criteria

- [ ] The menu bar app displays a summary of today's recorded sessions using
  real Fitbit data.
- [ ] The app distinguishes a successful fetch with no recorded sessions from
  unavailable or known stale data.
- [ ] Compare the summary with the Fitbit phone app, allowing for sync lag.
