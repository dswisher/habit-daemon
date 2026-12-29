// Copyright (c) Doug Swisher. All Rights Reserved.
// Licensed under the MIT License. See LICENSE.md in the project root for license information.

using System;
using AppKit;

namespace HabitDaemon.Mac
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            var appDelegate = new AppDelegate();
            NSApplication.SharedApplication.Delegate = appDelegate;

            NSApplication.Main(args);
            GC.KeepAlive(appDelegate);
        }
    }
}
