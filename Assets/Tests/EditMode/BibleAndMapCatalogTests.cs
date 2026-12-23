using ChronoCoalition.Core;
using NUnit.Framework;

namespace ChronoCoalition.Tests.EditMode
{
    public sealed class BibleAndMapCatalogTests
    {
        [Test]
        public void Races_HasSixEntriesInClockwiseOrder()
        {
            Assert.AreEqual(6, BiblePalette.Races.Length);

            string[] expectedIds = { "grey", "reptiliano", "arcturiano", "anunaki", "mantis", "nordico" };
            string[] expectedClocks = { "12h", "2h", "4h", "6h", "8h", "10h" };
            string[] expectedSpecials = { "Controle", "Controle", "Cura", "Reparo", "Enxame", "Precisão" };
            GemShape[] expectedShapes =
            {
                GemShape.Hexagon,
                GemShape.Triangle,
                GemShape.Teardrop,
                GemShape.Square,
                GemShape.Oval,
                GemShape.Diamond
            };

            for (int i = 0; i < 6; i++)
            {
                RaceDefinition race = BiblePalette.Races[i];
                Assert.AreEqual(expectedIds[i], race.Id);
                Assert.AreEqual(expectedClocks[i], race.ClockPosition);
                Assert.AreEqual(expectedShapes[i], race.GemShape);
                Assert.AreEqual(expectedSpecials[i], race.SpecialStatLabel);
                Assert.IsNotNull(race.Stats0To10);
                Assert.AreEqual(6, race.Stats0To10.Length);
            }

            Assert.AreEqual(6.0f, BiblePalette.Races[0].MoveSpeed, 0.001f);
            Assert.IsTrue(BiblePalette.Races[0].Floats);
            Assert.IsTrue(BiblePalette.Races[2].Floats);
            Assert.AreEqual(1200, BiblePalette.Races[2].UnlockCostFragments);
            Assert.AreEqual(1600, BiblePalette.Races[5].UnlockCostFragments);
            Assert.AreEqual("NÓRDICO", BiblePalette.Races[5].DisplayName);
        }

        [Test]
        public void FindRace_MatchesCaseInsensitivelyAndFallsBackToGrey()
        {
            RaceDefinition found;
            Assert.IsTrue(BiblePalette.TryFindRace("MANTIS", out found));
            Assert.AreEqual("mantis", found.Id);
            Assert.AreEqual(7.8f, found.MoveSpeed, 0.001f);

            RaceDefinition missing;
            Assert.IsFalse(BiblePalette.TryFindRace("desconhecido", out missing));
            Assert.AreEqual("grey", BiblePalette.FindRace(null).Id);
            Assert.AreEqual("grey", BiblePalette.FindRace("inexistente").Id);
        }

        [Test]
        public void HexToRgb_ParsesValidAndRejectsInvalidHex()
        {
            float r;
            float g;
            float b;

            Assert.IsTrue(BiblePalette.HexToRgb(BiblePalette.GreyHex, out r, out g, out b));
            Assert.AreEqual(0x38 / 255f, r, 0.001f);
            Assert.AreEqual(0xB6 / 255f, g, 0.001f);
            Assert.AreEqual(0xFF / 255f, b, 0.001f);

            Assert.IsTrue(BiblePalette.HexToRgb("A6E22E", out r, out g, out b));
            Assert.AreEqual(0xA6 / 255f, r, 0.001f);

            Assert.IsTrue(BiblePalette.HexToRgb("#0B1026FF", out r, out g, out b));
            Assert.AreEqual(0x0B / 255f, r, 0.001f);

            Assert.IsFalse(BiblePalette.HexToRgb(null, out r, out g, out b));
            Assert.IsFalse(BiblePalette.HexToRgb("#1234", out r, out g, out b));
            Assert.IsFalse(BiblePalette.HexToRgb("#ZZZZZZ", out r, out g, out b));
        }

        [Test]
        public void MapCatalog_CanonicalCameraAndBaseDimensionsMatch()
        {
            Assert.AreEqual(52f, MapCatalog.CameraPitchDeg, 0.001f);
            Assert.AreEqual(18f, MapCatalog.CameraDistance, 0.001f);
            Assert.AreEqual(40f, MapCatalog.CameraFovDeg, 0.001f);

            Assert.AreEqual(48f, MapCatalog.BaseWidth, 0.001f);
            Assert.AreEqual(36f, MapCatalog.BaseLength, 0.001f);
            Assert.AreEqual(MapCatalog.BaseWidth, MapCatalog.BaseMaxX - MapCatalog.BaseMinX, 0.001f);
            Assert.AreEqual(MapCatalog.BaseLength, MapCatalog.BaseMaxZ - MapCatalog.BaseMinZ, 0.001f);
            Assert.AreEqual(14f, MapCatalog.GateZeroWidth, 0.001f);
            Assert.AreEqual(5, MapCatalog.BaseStations.Length);
            Assert.AreEqual(-28f, MapCatalog.BaseSpawn.Z, 0.001f);
            Assert.AreEqual(-14f, MapCatalog.BaseAnchor.Z, 0.001f);
            Assert.AreEqual(0f, MapCatalog.BaseGateZero.Z, 0.001f);
        }

        [Test]
        public void MapCatalog_Era1GeometryTowersSlotsAndSheltersMatch()
        {
            Assert.AreEqual(36f, MapCatalog.Era1MaxX - MapCatalog.Era1MinX, 0.001f);
            Assert.AreEqual(204f, MapCatalog.Era1NominalMaxZ - MapCatalog.Era1MinZ, 0.001f);
            Assert.AreEqual(183f, MapCatalog.Era1MaxZ, 0.001f);
            Assert.AreEqual(1.5f, MapCatalog.FlankElevationY, 0.001f);
            Assert.AreEqual(10f, MapCatalog.ChokepointHalfWidth * 2f, 0.001f);

            CollectionAssert.AreEqual(new[] { 30f, 85f, 135f }, MapCatalog.Era1RampZs);

            Assert.AreEqual(3, MapCatalog.Era1Towers.Length);
            Assert.AreEqual("T1", MapCatalog.Era1Towers[0].Id);
            Assert.AreEqual(55f, MapCatalog.Era1Towers[0].Z, 0.001f);
            Assert.AreEqual(6f, MapCatalog.Era1Towers[0].Diameter, 0.001f);
            Assert.AreEqual(8f, MapCatalog.Era1Towers[0].Height, 0.001f);
            Assert.AreEqual(450f, MapCatalog.Era1Towers[0].MaxHp, 0.001f);

            Assert.AreEqual("T2", MapCatalog.Era1Towers[1].Id);
            Assert.AreEqual(115f, MapCatalog.Era1Towers[1].Z, 0.001f);
            Assert.AreEqual(8.5f, MapCatalog.Era1Towers[1].Height, 0.001f);
            Assert.AreEqual(750f, MapCatalog.Era1Towers[1].MaxHp, 0.001f);

            Assert.AreEqual("T3", MapCatalog.Era1Towers[2].Id);
            Assert.AreEqual(160f, MapCatalog.Era1Towers[2].Z, 0.001f);
            Assert.AreEqual(9f, MapCatalog.Era1Towers[2].Height, 0.001f);
            Assert.AreEqual(1100f, MapCatalog.Era1Towers[2].MaxHp, 0.001f);

            Assert.AreEqual(8, MapCatalog.Era1BuildSlots.Length);
            Assert.AreEqual("C4", MapCatalog.Era1BuildSlots[3].Id);
            Assert.AreEqual(11f, MapCatalog.Era1BuildSlots[3].X, 0.001f);
            Assert.AreEqual(1.5f, MapCatalog.Era1BuildSlots[3].Y, 0.001f);
            Assert.AreEqual(92f, MapCatalog.Era1BuildSlots[3].Z, 0.001f);
            for (int i = 0; i < MapCatalog.Era1BuildSlots.Length; i++)
            {
                Assert.AreEqual(2.5f, MapCatalog.Era1BuildSlots[i].Radius, 0.001f);
            }

            Assert.AreEqual(2, MapCatalog.Era1ShelterPockets.Length);
            Assert.AreEqual("R1", MapCatalog.Era1ShelterPockets[0].Id);
            Assert.AreEqual("R2", MapCatalog.Era1ShelterPockets[1].Id);
            Assert.AreEqual(2.0f, MapCatalog.Era1ShelterPockets[0].Radius, 0.001f);
            Assert.AreEqual(2.0f, MapCatalog.Era1ShelterPockets[1].Radius, 0.001f);

            Assert.IsNotEmpty(MapCatalog.DescribeEra1Zone(-12f));
            Assert.IsNotEmpty(MapCatalog.DescribeEra1Zone(25f));
            Assert.IsNotEmpty(MapCatalog.DescribeEra1Zone(80f));
            Assert.IsNotEmpty(MapCatalog.DescribeEra1Zone(135f));
            Assert.IsNotEmpty(MapCatalog.DescribeEra1Zone(172f));
        }

        [Test]
        public void MapCatalog_MobaCameraCalibrationWithinPlayableRange()
        {
            Assert.AreEqual(52f, MapCatalog.CameraPitchDeg, 0.001f);
            Assert.AreEqual(18f, MapCatalog.CameraDistance, 0.001f);
            Assert.AreEqual(40f, MapCatalog.CameraFovDeg, 0.001f);

            Assert.GreaterOrEqual(MapCatalog.MobaGameplayDistance, 11f);
            Assert.LessOrEqual(MapCatalog.MobaGameplayDistance, 16f);
            Assert.GreaterOrEqual(MapCatalog.MobaGameplayPitchDeg, 44f);
            Assert.LessOrEqual(MapCatalog.MobaGameplayPitchDeg, 50f);
            Assert.GreaterOrEqual(MapCatalog.MobaGameplayFovDeg, 35f);
            Assert.LessOrEqual(MapCatalog.MobaGameplayFovDeg, 42f);
        }

        [Test]
        public void MapCatalog_Era1BuildSlotsDoNotClipFlankWall()
        {
            Assert.AreEqual(8, MapCatalog.Era1BuildSlots.Length);

            for (int i = 0; i < MapCatalog.Era1BuildSlots.Length; i++)
            {
                MapPoint3 slot = MapCatalog.Era1BuildSlots[i];
                if (System.Math.Abs(slot.Y) < 0.001f)
                {
                    bool inChokepoint = slot.Z >= MapCatalog.ChokepointStartZ && slot.Z <= MapCatalog.ChokepointEndZ;
                    float maxHalfWidth = inChokepoint ? 5.8f : 7.0f;
                    Assert.LessOrEqual(
                        System.Math.Abs(slot.X) + slot.Radius,
                        maxHalfWidth + 0.001f,
                        "Slot " + slot.Id + " invade a parede/mureta lateral.");
                }
                else if (System.Math.Abs(slot.Y - MapCatalog.FlankElevationY) < 0.001f)
                {
                    Assert.GreaterOrEqual(
                        slot.X - slot.Radius,
                        7.0f - 0.001f,
                        "Slot elevado " + slot.Id + " invade a costura X=+7.");
                }
                else
                {
                    Assert.Fail("Slot " + slot.Id + " com elevacao inesperada: " + slot.Y);
                }
            }
        }
    }
}
