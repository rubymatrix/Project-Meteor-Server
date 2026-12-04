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

using Meteor.Common;
using Meteor.Map.Actors;
using Meteor.Map.lua;
using Meteor.Map.packets.send.actor;
using System;
using System.Collections.Generic;
using Meteor.Map.actors.director;

namespace Meteor.Map.actors.area
{
    class Zone : Area
    {        
        Dictionary<string, Dictionary<int, PrivateArea>> privateAreas = new Dictionary<string, Dictionary<int, PrivateArea>>();
        Dictionary<string, List<PrivateAreaContent>> contentAreas = new Dictionary<string, List<PrivateAreaContent>>();
        Object contentAreasLock = new Object();

        // Set by NavMeshManager. A zone has at most one of them.
        public navigation.ZoneNavMesh navMesh;
        public volatile Meteor.Navigation.NavWorld navWorld;

        // Awake while a player is in the zone, one of its private areas, or merged in from a seam, and
        // for ZONE_SLEEP_SECONDS after the last leaves. Monsters move only while awake with the
        // .nav world loaded, so none walks without a mesh.
        private bool awake;
        private DateTime emptySince = DateTime.MinValue;
        public bool IsAwake => awake || ConfigConstants.ZONE_SLEEP_SECONDS == 0;
        public bool NavReady => IsAwake && (navWorld != null || !navigation.NavMeshManager.HasNavWorld(this));

        // loadNavMesh is unused: every zone with a file in the navmesh folder gets one.
        public Zone(uint id, string zoneName, ushort regionId, string classPath, ushort bgmDay, ushort bgmNight, ushort bgmBattle, bool isIsolated, bool isInn, bool canRideChocobo, bool canStealth, bool isInstanceRaid, bool loadNavMesh = false)
            : base(id, zoneName, regionId, classPath, bgmDay, bgmNight, bgmBattle, isIsolated, isInn, canRideChocobo, canStealth, isInstanceRaid)
        {
        }

        public void AddPrivateArea(PrivateArea pa)
        {
            if (privateAreas.ContainsKey(pa.GetPrivateAreaName()))
                privateAreas[pa.GetPrivateAreaName()][pa.GetPrivateAreaType()] = pa;
            else
            {
                privateAreas[pa.GetPrivateAreaName()] = new Dictionary<int, PrivateArea>
                {
                    [pa.GetPrivateAreaType()] = pa
                };
            }
        }

        public PrivateArea GetPrivateArea(string name, int type)
        {
            if (privateAreas.ContainsKey(name))
            {
                Dictionary<int, PrivateArea> instances = privateAreas[name];
                if (instances.ContainsKey(type))
                    return instances[type];
                else
                    return null;
            }
            else
                return null;
        }

        public override SubPacket CreateScriptBindPacket()
        {
            bool isEntranceDesion = false;

            List<LuaParam> lParams;
            lParams = LuaUtils.CreateLuaParamList(classPath, false, true, ZoneName, "", -1, canRideChocobo ? (byte)1 : (byte)0, canStealth, isInn, false, false, false, true, isInstanceRaid, isEntranceDesion);
            return ActorInstantiatePacket.BuildPacket(Id, Name, className, lParams);        
        }

        public void AddSpawnLocation(SpawnLocation spawn)
        {
            //Is it in a private area?
            if (!spawn.privAreaName.Equals(""))
            {
                if (privateAreas.ContainsKey(spawn.privAreaName))
                {
                    Dictionary<int, PrivateArea> levels = privateAreas[spawn.privAreaName];
                    if (levels.ContainsKey(spawn.privAreaLevel))
                        levels[spawn.privAreaLevel].AddSpawnLocation(spawn);
                    else
                        Program.Log.Error("Tried to add a spawn location to non-existing private area level \"{0}\" in area {1} in zone {2}", spawn.privAreaName, spawn.privAreaLevel, ZoneName);
                }
                else
                    Program.Log.Error("Tried to add a spawn location to non-existing private area \"{0}\" in zone {1}", spawn.privAreaName, ZoneName);
            }
            else            
                mSpawnLocations.Add(spawn);            
        }

        public void SpawnAllActors(bool doPrivAreas)
        {
            foreach (SpawnLocation spawn in mSpawnLocations)            
                SpawnActor(spawn);

            if (doPrivAreas)
            {
                foreach (var areas in privateAreas.Values)
                {
                    foreach (PrivateArea pa in areas.Values)
                        pa.SpawnAllActors();
                }
            }
        }

        public Actor FindActorInZone(uint id)
        {
            lock (mActorList)
            {
                if (!mActorList.ContainsKey(id))
                {
                    foreach (var paList in privateAreas.Values)
                    {
                        foreach (PrivateArea pa in paList.Values)
                        {
                            Actor actor = pa.FindActorInArea(id);
                            if (actor != null)
                                return actor;
                        }
                    }

                    foreach (List<PrivateAreaContent> paList in contentAreas.Values)
                    {
                        foreach (PrivateArea pa in paList)
                        {
                            Actor actor = pa.FindActorInArea(id);
                            if (actor != null)
                                return actor;
                        }
                    }


                    return null;
                }
                else
                    return mActorList[id];
            }
        }

        public PrivateAreaContent CreateContentArea(Player starterPlayer, string areaClassPath, string contentScript, string areaName, string directorName, params object[] args)
        {
            lock (contentAreasLock)
            {
                Director director = CreateDirector(directorName, true, args);

                if (director == null)
                    return null;

                if (!contentAreas.ContainsKey(areaName))
                    contentAreas.Add(areaName, new List<PrivateAreaContent>());
                PrivateAreaContent contentArea = new PrivateAreaContent(this, classPath, areaName, 1, director, starterPlayer);                
                contentAreas[areaName].Add(contentArea);
                
                return contentArea;
            }
        }

        public void DeleteContentArea(PrivateAreaContent area)
        {
            if (contentAreas.ContainsKey(area.GetPrivateAreaName()))
            {
                contentAreas[area.GetPrivateAreaName()].Remove(area);
            }
        }

        protected override bool ShouldUpdate(Actor actor) => actor is Player || NavReady;

        private void UpdateSleep(DateTime tick)
        {
            if (ConfigConstants.ZONE_SLEEP_SECONDS == 0)
                return;
            if (IsOccupied())
            {
                emptySince = DateTime.MinValue;
                if (!awake)
                {
                    awake = true;
                    Program.Log.Debug("Zone {0} woke.", ZoneName);
                    navigation.NavMeshManager.Wake(this);
                }
                return;
            }
            if (!awake)
                return;
            if (emptySince == DateTime.MinValue)
                emptySince = tick;
            else if ((tick - emptySince).TotalSeconds >= ConfigConstants.ZONE_SLEEP_SECONDS)
            {
                awake = false;
                emptySince = DateTime.MinValue;
                Program.Log.Debug("Zone {0} fell asleep.", ZoneName);
                navigation.NavMeshManager.Sleep(this);
            }
        }

        // A monster still fighting or walking home keeps the zone awake until it is done.
        private bool IsOccupied()
        {
            lock (mActorList)
                foreach (Actor a in mActorList.Values)
                    if (a is Player || (a is BattleNpc mob && mob.CurrentArea == this && (mob.isMovingToSpawn || mob.aiContainer.IsEngaged())))
                        return true;
            foreach (var a in privateAreas.Values)
                foreach (var b in a.Values)
                    if (b.GetPlayers().Count > 0)
                        return true;
            lock (contentAreasLock)
                foreach (var a in contentAreas.Values)
                    foreach (var b in a)
                        if (b.GetPlayers().Count > 0)
                            return true;
            return false;
        }

        public void DropNavInstances()
        {
            DropNavInstance();
            foreach (var a in privateAreas.Values)
                foreach (var b in a.Values)
                    b.DropNavInstance();
            lock (contentAreasLock)
                foreach (var a in contentAreas.Values)
                    foreach (var b in a)
                        b.DropNavInstance();
        }

        public override void Update(DateTime tick)
        {
            UpdateSleep(tick);
            base.Update(tick);

            foreach (var a in privateAreas.Values)
                foreach(var b in a.Values)
                    b.Update(tick);

            foreach (var a in contentAreas.Values)
                foreach (var b in a)
                    b.Update(tick);
        }
    }
}
