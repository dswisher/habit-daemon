// Copyright (c) Doug Swisher. All Rights Reserved.
// Licensed under the MIT License. See LICENSE.md in the project root for license information.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AppKit;
using Foundation;
using HabitDaemon.GoogleHealth;

namespace HabitDaemon.Mac
{
    [SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix",
        Justification = "AppDelegate is the conventional AppKit name for an NSApplicationDelegate subclass.")]
    [Register("AppDelegate")]
    public class AppDelegate : NSApplicationDelegate
    {
        private const int DemoGoalMinutes = 20;

        private NSStatusItem? statusItem;
        private int demoMinutes;
        private bool isTestingGoogleHealth;


        public override void DidFinishLaunching(NSNotification notification)
        {
            statusItem = NSStatusBar.SystemStatusBar.CreateStatusItem(
                NSStatusItemLength.Variable);

            var button = statusItem.Button
                         ?? throw new InvalidOperationException("The status item has no button.");

            button.Title = $"Walk {demoMinutes}/{DemoGoalMinutes}";

            var menu = new NSMenu();
            menu.AddItem(new NSMenuItem("Add 5 demo minutes", (_, _) =>
            {
                demoMinutes = Math.Min(demoMinutes + 5, DemoGoalMinutes);
                button.Title = $"Walk {demoMinutes}/{DemoGoalMinutes}";
            }));
            menu.AddItem(new NSMenuItem("Test Google Health access", (_, _) =>
            {
                _ = TestGoogleHealthAsync();
            }));
            menu.AddItem(NSMenuItem.SeparatorItem);
            menu.AddItem(new NSMenuItem("Quit", (_, _) =>
            {
                NSApplication.SharedApplication.Terminate(null);
            }));

            statusItem.Menu = menu;
        }


        private async Task TestGoogleHealthAsync()
        {
            if (isTestingGoogleHealth)
            {
                return;
            }

            isTestingGoogleHealth = true;
            try
            {
                var clientId = Environment.GetEnvironmentVariable("HABIT_DAEMON_GOOGLE_HEALTH_CLIENT_ID");
                var clientSecret = Environment.GetEnvironmentVariable("HABIT_DAEMON_GOOGLE_HEALTH_CLIENT_SECRET");
                if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
                {
                    ShowMessage("Google Health is not configured",
                        "Set HABIT_DAEMON_GOOGLE_HEALTH_CLIENT_ID and " +
                        "HABIT_DAEMON_GOOGLE_HEALTH_CLIENT_SECRET in the app's launch environment.");
                    return;
                }

                using var httpClient = new HttpClient();
                var client = new GoogleHealthClient(httpClient, clientId, clientSecret);
                var state = Guid.NewGuid().ToString("N");
                var authorizationUrl = NSUrl.FromString(client.CreateAuthorizationUri(state).AbsoluteUri)
                                        ?? throw new InvalidOperationException("Could not create the authorization URL.");
                NSWorkspace.SharedWorkspace.OpenUrl(authorizationUrl);

                var codePrompt = new NSAlert
                {
                    MessageText = "Authorize Google Health",
                    InformativeText = "Complete consent in your browser, then paste the authorization code from the Google redirect URL."
                };
                var codeField = new NSTextField
                {
                    StringValue = string.Empty,
                    Frame = new CoreGraphics.CGRect(0, 0, 360, 24)
                };
                codePrompt.AccessoryView = codeField;
                codePrompt.AddButton("Continue");
                codePrompt.AddButton("Cancel");
                if (codePrompt.RunModal() != 1000 || string.IsNullOrWhiteSpace(codeField.StringValue))
                {
                    return;
                }

                var statePrompt = new NSAlert
                {
                    MessageText = "Verify authorization response",
                    InformativeText = "Paste the state value from the same Google redirect URL."
                };
                var stateField = new NSTextField
                {
                    StringValue = string.Empty,
                    Frame = new CoreGraphics.CGRect(0, 0, 360, 24)
                };
                statePrompt.AccessoryView = stateField;
                statePrompt.AddButton("Continue");
                statePrompt.AddButton("Cancel");
                if (statePrompt.RunModal() != 1000 ||
                    !string.Equals(stateField.StringValue.Trim(), state, StringComparison.Ordinal))
                {
                    ShowMessage("Authorization cancelled", "The OAuth state did not match.");
                    return;
                }

                var accessToken = await client.ExchangeCodeAsync(codeField.StringValue.Trim(), CancellationToken.None);
                var localDate = DateOnly.FromDateTime(DateTime.Now);
                var sessions = await client.GetSessionsAsync(
                    accessToken, localDate, TimeZoneInfo.Local, CancellationToken.None);
                var details = sessions.Count == 0
                    ? $"No exercise sessions were returned for {localDate:yyyy-MM-dd} local time.\n" +
                      "This is a successful empty result, but the API does not report wearable sync freshness."
                    : string.Join("\n", sessions.Select(session =>
                        $"{TimeZoneInfo.ConvertTime(session.Start, TimeZoneInfo.Local):g} — " +
                        $"{session.ActivityType} — {session.Duration ?? "duration unavailable"}")) +
                      "\n\nSync freshness is not reported by the API; compare with the Google Health phone app.";
                ShowMessage("Google Health exercise sessions", details);
            }
            catch (GoogleHealthAuthenticationException exception)
            {
                ShowMessage("Google Health authentication failed", exception.Message);
            }
            catch (GoogleHealthRequestException exception)
            {
                ShowMessage("Google Health request failed", exception.Message);
            }
            catch (HttpRequestException)
            {
                ShowMessage("Google Health request failed", "A network request could not be completed.");
            }
            catch (Exception)
            {
                ShowMessage("Google Health diagnostic failed",
                    "The diagnostic could not complete. Check authorization and network access.");
            }
            finally
            {
                isTestingGoogleHealth = false;
            }
        }


        private static void ShowMessage(string title, string message)
        {
            var alert = new NSAlert
            {
                MessageText = title,
                InformativeText = message
            };
            alert.AddButton("OK");
            alert.RunModal();
        }


        public override void WillTerminate(NSNotification notification)
        {
            if (statusItem is not null)
            {
                NSStatusBar.SystemStatusBar.RemoveStatusItem(statusItem);
            }
        }
    }
}
