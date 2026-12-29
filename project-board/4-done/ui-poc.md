---
color: green
done: 2026-12-28
---

# Native menu bar UI proof of concept

Demonstrate that a C# app can build and run on Apple Silicon as a native
AppKit menu bar utility.

## Acceptance Criteria

- [x] The app builds and launches on Apple Silicon using the documented .NET
  CLI workflow.
- [x] It appears in the menu bar without a Dock icon or main window.
- [x] Its menu shows `Walk 0/20` and lets the user add five demo minutes at a time.
- [x] The menu's Quit command exits the app.
- [x] The README documents prerequisites and build and run instructions.

On-demand and timer-triggered native notifications remain planned. The demo
counter does not use real fitness data.
