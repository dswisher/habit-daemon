---
color: green
depends_on:
  - verify-native-notifications
  - show-todays-fitbit-activity
---

# Send the 2 PM exercise reminder

While Habit Daemon is running, check for qualifying exercise at 2 PM local time
and send a native notification if a successful, recent fetch shows none.

Before implementing, confirm what counts as exercise, including walking and
yoga, and whether to catch up after sleep or a late launch. Active Zone Minutes
should not be the sole criterion.

## Acceptance Criteria

- [ ] At 2 PM local time, the app sends a reminder if current data shows no
  qualifying exercise.
- [ ] The app skips the reminder if qualifying exercise is recorded or if the
  fetch fails or returns known stale data.
- [ ] The app follows the agreed behavior after waking or launching past 2 PM.
- [ ] Tests use a fake clock and activity data to verify the reminder decisions
  without waiting until 2 PM or calling the live API.
