/*
===========================================================================
Copyright (C) 2015-2019 Project Meteor Dev Team

This file is part of Project Meteor Server.

Project Meteor Server is free software: you can redistribute it and/or modify
it under the terms of the GNU Affero General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

Project Meteor Server is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
GNU Affero General Public License for more details.

You should have received a copy of the GNU Affero General Public License
along with Project Meteor Server. If not, see <https:www.gnu.org/licenses/>.
===========================================================================
*/

using System;

namespace Meteor.Common
{
    // The time game logic runs on. Live it is the wall clock; tests set a manual clock and step it.
    public static class GameClock
    {
        private static readonly DateTime Epoch = new DateTime(2000, 1, 1);
        private static Func<DateTime> source = () => DateTime.Now;
        private static ManualClock manual;

        public static DateTime Now => source();
        // Milliseconds since 2000-01-01, for timers that only compare values.
        public static long NowMs => (long)(Now - Epoch).TotalMilliseconds;
        public static double NowSeconds => NowMs / 1000.0;
        public static bool Manual => manual != null;

        public static void Use(Func<DateTime> clock)
        {
            manual = null;
            source = clock ?? (() => DateTime.Now);
        }

        public static void SetManual(long startMs = 0)
        {
            var clock = new ManualClock(Epoch.AddMilliseconds(startMs));
            source = () => clock.Now;
            manual = clock;
        }

        public static void SetAutomatic()
        {
            Use(null);
        }

        public static void Step(long ms)
        {
            manual?.Advance(TimeSpan.FromMilliseconds(Math.Max(0, ms)));
        }

        // The zone loop calls this each tick; the live clock needs no stepping.
        public static void Advance()
        {
        }
    }

    public class ManualClock
    {
        public DateTime Now { get; private set; }

        public ManualClock(DateTime start)
        {
            Now = start;
        }

        public void Advance(TimeSpan by)
        {
            Now += by;
        }

        public void Advance(double seconds)
        {
            Now = Now.AddSeconds(seconds);
        }
    }
}
