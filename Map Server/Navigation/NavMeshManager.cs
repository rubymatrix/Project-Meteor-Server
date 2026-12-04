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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Meteor.Map.actors.area;
using Meteor.Navigation;

namespace Meteor.Map.navigation
{
    // Zones listed in manifest.json get a .nav world; the rest fall back to "zoneName.bin".
    // Zones that share a file share one copy.
    static class NavMeshManager
    {
        public const string MANIFEST = "manifest.json";

        private static readonly ConcurrentDictionary<string, ZoneNavMesh> byFile = new ConcurrentDictionary<string, ZoneNavMesh>(StringComparer.OrdinalIgnoreCase);
        private static readonly ConcurrentDictionary<string, NavWorld> worlds = new ConcurrentDictionary<string, NavWorld>(StringComparer.OrdinalIgnoreCase);

        public static ZoneNavMesh Get(string fileName) => byFile.TryGetValue(fileName, out var mesh) ? mesh : null;

        public static IEnumerable<NavWorld> Worlds => worlds.Values;

        // Zones with a .nav world, loaded or not. Zones sharing a file share the loaded world; it is
        // freed when the last of them sleeps.
        private static readonly ConcurrentDictionary<Zone, string> navFileFor = new ConcurrentDictionary<Zone, string>();
        private static readonly Dictionary<string, Task<NavWorld>> loading = new Dictionary<string, Task<NavWorld>>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, int> awakeZones = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private static readonly object wakeLock = new object();

        public static bool HasNavWorld(Zone zone) => navFileFor.ContainsKey(zone);

        // Starts loading the zone's world off the zone thread; zone.navWorld is set when it is ready.
        public static void Wake(Zone zone)
        {
            if (!navFileFor.TryGetValue(zone, out string file) || zone.navWorld != null)
                return;
            Task<NavWorld> task;
            lock (wakeLock)
            {
                awakeZones[file] = (awakeZones.TryGetValue(file, out int n) ? n : 0) + 1;
                if (worlds.TryGetValue(file, out var ready))
                {
                    zone.navWorld = ready;
                    return;
                }
                if (!loading.TryGetValue(file, out task))
                {
                    task = Task.Run(() => LoadWorld(file));
                    loading[file] = task;
                }
            }
            task.ContinueWith(t =>
            {
                lock (wakeLock)
                {
                    loading.Remove(file);
                    // asleep again before the load finished
                    if (t.Result == null || !awakeZones.ContainsKey(file))
                    {
                        worlds.TryRemove(file, out _);
                        return;
                    }
                    if (navFileFor.ContainsKey(zone) && zone.IsAwake)
                        zone.navWorld = t.Result;
                }
            });
        }

        public static void Sleep(Zone zone)
        {
            if (!navFileFor.TryGetValue(zone, out string file))
                return;
            lock (wakeLock)
            {
                zone.navWorld = null;
                if (awakeZones.TryGetValue(file, out int n))
                {
                    if (n > 1)
                        awakeZones[file] = n - 1;
                    else
                    {
                        awakeZones.Remove(file);
                        if (worlds.TryRemove(file, out var world))
                            Program.Log.Info("Unloaded .nav world {0}.", world.Name);
                    }
                }
            }
            zone.DropNavInstances();
        }

        private static NavWorld LoadWorld(string file)
        {
            try
            {
                var sw = Stopwatch.StartNew();
                var world = NavWorld.Load(file, Path.GetFileNameWithoutExtension(file));
                worlds[file] = world;
                foreach (var w in world.Warnings)
                    Program.Log.Warn("Navmesh {0}: {1}", world.Name, w);
                if (ConfigConstants.ZONE_SLEEP_SECONDS > 0)
                    Program.Log.Info("Loaded .nav world {0} ({1} tiles, {2} polys) in {3} ms.", world.Name, world.TileCount, world.PolyCount, sw.ElapsedMilliseconds);
                return world;
            }
            catch (Exception e)
            {
                Program.Log.Error("Navmesh failed to load: {0}: {1}", Path.GetFileName(file), e.Message);
                return null;
            }
        }

        public static void LoadForZones(IEnumerable<Zone> zones)
        {
            if (!ConfigConstants.NAVMESH_ENABLED)
            {
                Program.Log.Info("Navmesh loading is disabled in map_config.ini.");
                return;
            }

            string dir = ConfigConstants.NAVMESH_PATH;
            if (!Directory.Exists(dir))
            {
                Program.Log.Error("Navmesh folder \"{0}\" not found; mobs will walk in straight lines.", Path.GetFullPath(dir));
                return;
            }

            var zoneList = zones.ToList();
            var navFor = LoadNavWorlds(dir, zoneList);

            var fileFor = new Dictionary<Zone, string>();
            foreach (var zone in zoneList)
            {
                if (navFor.ContainsKey(zone))
                    continue;
                string file = ResolveFile(dir, zone.ZoneName);
                if (file != null)
                    fileFor[zone] = file;
            }

            var sw = Stopwatch.StartNew();
            long memBefore = GC.GetTotalMemory(false);
            var failures = new ConcurrentBag<string>();

            Parallel.ForEach(fileFor.Values.Distinct(StringComparer.OrdinalIgnoreCase), file =>
            {
                string name = Path.GetFileNameWithoutExtension(file);
                try
                {
                    byFile[name] = new ZoneNavMesh(name, file);
                }
                catch (Exception e)
                {
                    failures.Add($"{name}: {e.Message}");
                }
            });

            foreach (var pair in fileFor)
                pair.Key.navMesh = Get(Path.GetFileNameWithoutExtension(pair.Value));

            sw.Stop();
            foreach (var failure in failures)
                Program.Log.Error("Navmesh failed to load: {0}", failure);

            var loaded = byFile.Values.ToList();
            Program.Log.Info("Loaded {0} old navmeshes ({1} tiles, {2} polys) for {3} of {4} zones in {5} ms, ~{6} MB.",
                loaded.Count, loaded.Sum(m => m.TileCount), loaded.Sum(m => (long)m.PolyCount),
                zoneList.Count(z => z.navMesh != null), zoneList.Count, sw.ElapsedMilliseconds,
                Math.Max(0, GC.GetTotalMemory(false) - memBefore) / (1024 * 1024));

            var missing = zoneList.Where(z => z.navMesh == null && z.navWorld == null).Select(z => z.ZoneName).OrderBy(n => n);
            Program.Log.Debug("Zones without a navmesh: {0}", string.Join(", ", missing));
        }

        private static Dictionary<Zone, NavWorld> LoadNavWorlds(string dir, List<Zone> zoneList)
        {
            var result = new Dictionary<Zone, NavWorld>();
            string manifestPath = Path.Combine(dir, MANIFEST);
            if (!File.Exists(manifestPath))
                return result;

            NavManifest manifest;
            try
            {
                if (NavManifest.PeekVersion(manifestPath) < 2)
                    return result; // v1 lists .bin meshes
                manifest = NavManifest.Load(manifestPath);
            }
            catch (Exception e)
            {
                Program.Log.Error("Navmesh manifest {0} unreadable, using old navmeshes only: {1}", Path.GetFullPath(manifestPath), e.Message);
                return result;
            }

            var sw = Stopwatch.StartNew();
            var fileFor = new Dictionary<Zone, string>();
            foreach (var zone in zoneList)
            {
                string file = string.IsNullOrEmpty(zone.ZoneName) ? null : manifest.ResolveFile(zone.ZoneName);
                if (file == null)
                    continue;
                if (!File.Exists(file))
                {
                    Program.Log.Warn("Navmesh manifest lists {0} for {1}, but the file is missing.", file, zone.ZoneName);
                    continue;
                }
                if (manifest.Resolve(zone.ZoneName).Valid == false)
                    Program.Log.Warn("Navmesh {0} for {1} failed navgen validate; loading it anyway.", Path.GetFileName(file), zone.ZoneName);
                fileFor[zone] = Path.GetFullPath(file);
            }

            foreach (var pair in fileFor)
            {
                navFileFor[pair.Key] = pair.Value;
                result[pair.Key] = null;
            }

            if (ConfigConstants.ZONE_SLEEP_SECONDS == 0)
            {
                Parallel.ForEach(fileFor.Values.Distinct(StringComparer.OrdinalIgnoreCase), file => LoadWorld(file));
                foreach (var pair in fileFor)
                    if (worlds.TryGetValue(pair.Value, out var world))
                        pair.Key.navWorld = world;
                var loaded = worlds.Values.ToList();
                Program.Log.Info("Loaded {0} .nav worlds ({1} tiles, {2} polys, {3} gates) for {4} zones in {5} ms.",
                    loaded.Count, loaded.Sum(w => w.TileCount), loaded.Sum(w => (long)w.PolyCount), loaded.Sum(w => w.Gates.Count),
                    fileFor.Count, sw.ElapsedMilliseconds);
            }
            else
                Program.Log.Info("Found .nav worlds for {0} zones; each loads when a player enters its zone.", fileFor.Count);
            return result;
        }

        // Variant zones ("sea0Field01a") use the base zone's file.
        private static string ResolveFile(string dir, string zoneName)
        {
            if (string.IsNullOrEmpty(zoneName))
                return null;

            string path = Path.Combine(dir, zoneName + ".bin");
            if (File.Exists(path))
                return path;

            if (zoneName.EndsWith("a", StringComparison.Ordinal))
            {
                path = Path.Combine(dir, zoneName.Substring(0, zoneName.Length - 1) + ".bin");
                if (File.Exists(path))
                    return path;
            }
            return null;
        }
    }
}
