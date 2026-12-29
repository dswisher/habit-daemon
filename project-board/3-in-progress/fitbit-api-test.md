---
color: blue
depends_on:
  - ui-poc
---

# Test the Fitbit exercise API

Prove that Habit Daemon can read recorded exercise sessions for the current
local day from the user's own Fitbit account. A small CLI diagnostic or menu
command is enough for this test.

Start by checking current official documentation for the supported API, account
eligibility, app registration, and read scopes. If personal-use access is
blocked, document the blocker and available options.

## Acceptance Criteria

- [ ] Document how to authorize read-only access using a supported desktop OAuth
  flow. Keep credentials out of source control and store any persistent tokens
  securely.
- [ ] Fetch and display actual sessions for the current local day, including
  timestamps, activity types, and durations when available.
- [ ] Compare the results with the Fitbit phone app, allowing for sync lag.
- [ ] Distinguish a successful empty result from authentication errors, failed
  requests, and known stale data.

Reminder scheduling, exercise qualification rules, and historical dashboards
are out of scope for this test.
