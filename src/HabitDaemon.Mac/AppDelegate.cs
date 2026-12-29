// Copyright (c) Doug Swisher. All Rights Reserved.
// Licensed under the MIT License. See LICENSE.md in the project root for license information.

using System;
using System.Diagnostics.CodeAnalysis;
using AppKit;
using Foundation;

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
            menu.AddItem(NSMenuItem.SeparatorItem);
            menu.AddItem(new NSMenuItem("Quit", (_, _) =>
            {
                NSApplication.SharedApplication.Terminate(null);
            }));

            statusItem.Menu = menu;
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
