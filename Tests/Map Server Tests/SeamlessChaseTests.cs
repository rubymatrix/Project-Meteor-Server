using Meteor.Map.DataObjects;
using Xunit;

namespace Meteor.Map.Tests
{
    // SeamlessChasePolicy on the Cassiopeia Hollow mouth (server_seamless_zonechange_bounds row 1101):
    // Eastern La Noscea (130) field box z -747..-739, merge box -739..-731, cave (132) box -731..-723,
    // x 1127..1143, height band 0..34.
    public class SeamlessChaseTests
    {
        private const uint Region = 101, Field = 130, Cave = 132, OtherField = 128;
        private const float MouthX = 1135.0f, GroundY = 20.0f;

        private static SeamlessMap Map()
        {
            var map = new SeamlessMap();
            map.AddRow(new SeamlessBoundry(Region, Field, Cave, 1127, -747, 1143, -739, 1127, -731, 1143, -723, 1127, -739, 1143, -731, 0, 34));
            return map;
        }

        private static SeamlessMobState Mob(uint zone, uint home, float z, float y = GroundY, uint target = 0)
        {
            return new SeamlessMobState
            {
                regionId = Region, zoneId = zone, homeZoneId = home,
                fromX = MouthX, fromZ = z, x = MouthX, y = y, z = z, targetZoneId = target,
            };
        }

        [Fact]
        public void RowsLinkTheirTwoZonesOnly()
        {
            var map = Map();
            Assert.True(map.Linked(Region, Field, Cave));
            Assert.True(map.Linked(Region, Cave, Field));
            Assert.False(map.Linked(Region, Field, OtherField));
            Assert.False(map.Linked(Region, Field, Field));
            Assert.False(map.Linked(102, Field, Cave));
        }

        [Fact]
        public void CorridorRespectsHeightBand()
        {
            var map = Map();
            Assert.True(map.NearCorridor(Region, Field, Cave, MouthX, GroundY, -735));
            Assert.False(map.NearCorridor(Region, Field, Cave, MouthX, 50, -735));     // cliff top over the mouth
            Assert.False(map.NearCorridor(Region, Field, Cave, MouthX, GroundY, -900)); // far out in the field
        }

        [Fact]
        public void CorridorPointIsTheMergeBoxMiddle()
        {
            Assert.True(Map().CorridorPoint(Region, Cave, Field, 1100, -600, out float x, out float z, out float lo, out float hi));
            Assert.Equal(1135, x, 3);
            Assert.Equal(-735, z, 3);
            Assert.Equal(0, lo, 3);
            Assert.Equal(34, hi, 3);
            Assert.False(Map().CorridorPoint(Region, Field, OtherField, 0, 0, out _, out _, out _, out _));
        }

        [Fact]
        public void ChasingIntoTheCaveMergesBeforeTheLine()
        {
            var plan = SeamlessChasePolicy.Plan(Map(), Mob(Field, Field, -760, target: Cave));
            Assert.Equal(0u, plan.transferTo);
            Assert.Equal(Cave, plan.mergeWith);   // the player inside keeps seeing it
        }

        [Fact]
        public void CrossingTheLineMovesTheMobAndKeepsItSeenFromTheField()
        {
            var plan = SeamlessChasePolicy.Plan(Map(), Mob(Field, Field, -725, target: Cave));
            Assert.Equal(Cave, plan.transferTo);
            Assert.Equal(Field, plan.mergeWith);
        }

        [Fact]
        public void NoCrossingOutsideTheHeightBand()
        {
            var plan = SeamlessChasePolicy.Plan(Map(), Mob(Field, Field, -725, y: 60, target: Cave));
            Assert.Equal(0u, plan.transferTo);
        }

        [Fact]
        public void HandoffAtTheMouthCrossesShortOfTheLine()
        {
            var s = Mob(Field, Field, -741, target: Cave);
            Assert.Equal(0u, SeamlessChasePolicy.Plan(Map(), s).transferTo);
            s.handoffZoneId = Cave;
            Assert.Equal(Cave, SeamlessChasePolicy.Plan(Map(), s).transferTo);
        }

        [Fact]
        public void HandoffAwayFromAnyCorridorIsIgnored()
        {
            var s = Mob(Field, Field, -900, target: Cave);
            s.handoffZoneId = Cave;
            var plan = SeamlessChasePolicy.Plan(Map(), s);
            Assert.Equal(0u, plan.transferTo);
            Assert.Equal(Cave, plan.mergeWith);
        }

        [Fact]
        public void NeverCrossesAwayFromItsTarget()
        {
            // in the cave zone, target in the cave, but standing on the field side of the line
            var plan = SeamlessChasePolicy.Plan(Map(), Mob(Cave, Field, -745, target: Cave));
            Assert.Equal(0u, plan.transferTo);
            Assert.Equal(Field, plan.mergeWith);
        }

        [Fact]
        public void CaveMobFollowsOutIntoTheField()
        {
            var plan = SeamlessChasePolicy.Plan(Map(), Mob(Cave, Cave, -745, target: Field));
            Assert.Equal(Field, plan.transferTo);
            Assert.Equal(Cave, plan.mergeWith);
        }

        [Fact]
        public void ReturningHomeCrossesBack()
        {
            var s = Mob(Cave, Field, -745);
            s.returning = true;
            Assert.Equal(Field, SeamlessChasePolicy.Plan(Map(), s).transferTo);

            // deep in the cave on the way back: seen from home, no move yet
            s = Mob(Cave, Field, -700);
            s.returning = true;
            var plan = SeamlessChasePolicy.Plan(Map(), s);
            Assert.Equal(0u, plan.transferTo);
            Assert.Equal(Field, plan.mergeWith);
        }

        [Fact]
        public void IdleAtHomeIsLeftAlone()
        {
            var plan = SeamlessChasePolicy.Plan(Map(), Mob(Field, Field, -736));
            Assert.Equal(0u, plan.transferTo);
            Assert.Equal(0u, plan.mergeWith);
        }

        [Fact]
        public void DespawnedAwayFromHomeGoesHomeForTheRespawn()
        {
            var s = Mob(Cave, Field, -700);
            s.despawned = true;
            s.mergedId = Field;
            var plan = SeamlessChasePolicy.Plan(Map(), s);
            Assert.Equal(Field, plan.transferTo);
            Assert.Equal(0u, plan.mergeWith);

            s.zoneId = Field;
            Assert.Equal(0u, SeamlessChasePolicy.Plan(Map(), s).transferTo);
        }

        [Fact]
        public void KeepsAHatedPlayerOverTheSeamInView()
        {
            var s = Mob(Cave, Field, -700, target: Cave);
            s.watchZoneId = Field;
            Assert.Equal(Field, SeamlessChasePolicy.Plan(Map(), s).mergeWith);
        }

        [Fact]
        public void LeavingTheCorridorDropsTheMerge()
        {
            // crossed into the cave after its target and walked on in: nothing left to show the field
            var s = Mob(Cave, Field, -700, target: Cave);
            s.mergedId = Field;
            Assert.Equal(0u, SeamlessChasePolicy.Plan(Map(), s).mergeWith);
        }
    }
}
