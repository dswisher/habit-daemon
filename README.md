# Habit Daemon

Habit Daemon is a personal fitness and exercise-reminder app for macOS, built in C# with native AppKit.

The menu bar proof of concept shows `Walk 0/20` without opening a window or adding a Dock icon. Click the label to add five demo minutes or quit. An on-demand Google Health exercise diagnostic is available; native notifications and the 2 PM reminder are still planned.

## Prerequisites

The current setup was tested on Apple Silicon with macOS 27.2.1, Xcode 27.3, and .NET SDK 10.0.405. Install the matching `macos` workload:

```sh
dotnet workload install macos --version 10.0.405.2
```

If Xcode is newly installed, complete its first-launch setup with `sudo xcodebuild -runFirstLaunch`.

## Build and run

From the repository root:

```sh
dotnet build
dotnet run --project src/HabitDaemon.Mac
```

`dotnet run` builds and launches the `.app` bundle. In Rider, open `HabitDaemon.slnx`, select **Debug**, and run **HabitDaemon.Mac**.

See [Google Health API diagnostic setup](docs/fitbit-api-test.md) for OAuth configuration and use of the **Test Google Health access** menu command.

Debug builds use ad-hoc signing for local use, so no Apple developer certificate is needed. The project keeps signing enabled even when Rider passes `EnableCodeSigning=False`.

## Project Board

Work is tracked as Markdown cards on the [project board](project-board/) using
[markban](https://github.com/dswisher/markban). Run `markban view project-board`
from the repository root to view the board.

Card colors indicate the area of work:

- `green` — UI: the menu bar, native menus, and notifications.
- `blue` — API: fitness data access and integration.
