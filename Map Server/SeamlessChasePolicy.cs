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

namespace Meteor.Map
{
    // A monster's seamless situation for one tick (WorldManager.UpdateSeamlessMob).
    struct SeamlessMobState
    {
        public uint regionId;
        public uint zoneId;
        // Zone the mob is merged into (actor.zone2), 0 if none.
        public uint mergedId;
        // Zone of the mob's spawn. Leash, return and respawn always end there.
        public uint homeZoneId;
        public float fromX, fromZ, x, y, z;
        // Engaged: zone of its current target (0 = not engaged / no target).
        public uint targetZoneId;
        // Zone of another character on the hate list, kept in view when the target is not
        // across the seam (0 = none).
        public uint watchZoneId;
        // Walking home after a disengage (or left idle outside its home zone).
        public bool returning;
        // Corpse gone (DespawnState): back to the home zone for the respawn.
        public bool despawned;
        // The mob has come as far as its own zone's mesh goes toward this zone (the meshes only
        // meet at the seam), so it should cross now even short of the territory line. 0 = none.
        public uint handoffZoneId;
    }

    struct SeamlessMobPlan
    {
        // Move the mob to this zone (0 = stay).
        public uint transferTo;
        // Zone the mob should be merged into afterwards (0 = none).
        public uint mergeWith;
    }

    // Where a monster belongs across a seamless boundary. Pure (SeamlessMap only) so it is unit tested.
    //
    // A mob crosses only toward where it is going: an engaged mob toward its target's zone, anything else
    // toward its home zone. It crosses when SeamlessMap.Decide (the rule players move by, with the mob's
    // own height) puts it in that zone, or when its own mesh ends at the seam (handoff) next to a corridor
    // joining the two zones. Never crossing away from the goal keeps a mob that stands on the seam from
    // flipping back and forth.
    //
    // While its target or home is in the neighbour zone the mob is merged into that zone (Area.AddMergedActor,
    // the same as a player's zone2), so players there keep it spawned, see its moves and can hit it.
    static class SeamlessChasePolicy
    {
        public static SeamlessMobPlan Plan(SeamlessMap map, SeamlessMobState s)
        {
            var plan = new SeamlessMobPlan();
            if (map == null)
                return plan;

            if (s.despawned)
            {
                if (s.zoneId != s.homeZoneId && s.homeZoneId != 0)
                    plan.transferTo = s.homeZoneId;
                return plan;
            }

            bool engaged = s.targetZoneId != 0;
            uint goal = engaged ? s.targetZoneId : s.homeZoneId;
            bool goalNext = goal != 0 && goal != s.zoneId && map.Linked(s.regionId, s.zoneId, goal);

            SeamlessDecision d = map.Decide(s.regionId, s.zoneId, s.mergedId, s.fromX, s.fromZ, s.x, s.y, s.z);
            if (goalNext)
            {
                bool territory = d.action == SeamlessAction.ChangeZone && d.zoneId == goal;
                bool handoff = s.handoffZoneId == goal && map.NearCorridor(s.regionId, s.zoneId, goal, s.x, s.y, s.z);
                if (territory || handoff)
                {
                    plan.transferTo = goal;
                    // just over the seam: stay visible to the zone it left
                    plan.mergeWith = s.zoneId;
                    return plan;
                }
                plan.mergeWith = goal;
                return plan;
            }

            if (s.watchZoneId != 0 && s.watchZoneId != s.zoneId && map.Linked(s.regionId, s.zoneId, s.watchZoneId))
            {
                plan.mergeWith = s.watchZoneId;
                return plan;
            }

            // Idle at home: nothing to do; the players' own merge shows it to the neighbour zone.
            if (!engaged && !s.returning && s.zoneId == s.homeZoneId)
                return plan;

            switch (d.action)
            {
                case SeamlessAction.Merge:
                case SeamlessAction.ChangeZone:
                    plan.mergeWith = d.zoneId;
                    break;
                case SeamlessAction.None:
                    plan.mergeWith = s.mergedId != 0 && map.Linked(s.regionId, s.zoneId, s.mergedId) ? s.mergedId : 0;
                    break;
            }
            return plan;
        }
    }
}
