---
color: green
depends_on:
  - ui-poc
---

# Verify native notifications

Add menu actions that send a native macOS test notification immediately and
after a short delay. Verify both from the macOS app bundle.

## Acceptance Criteria

- [ ] With notifications allowed, both menu actions deliver a native
  notification at the expected time.
- [ ] If notification permission is denied, the app makes that status visible.
- [ ] The app remains responsive and can quit cleanly with a test timer pending.

The 2 PM exercise reminder is covered by a separate card.
