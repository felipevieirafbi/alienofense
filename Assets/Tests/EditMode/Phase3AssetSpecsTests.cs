using ChronoCoalition.Core;
using NUnit.Framework;

namespace ChronoCoalition.Tests.EditMode
{
    public sealed class Phase3AssetSpecsTests
    {
        [Test]
        public void Lote1Specs_MatchBiblePaletteGreyAndMobileBudgets()
        {
            Assert.AreEqual(5, Phase3AssetSpecs.Lote1Specs.Length);

            Phase3ModelSpec grey = Phase3AssetSpecs.P1Grey;
            Assert.AreEqual(BiblePalette.Races[0].HeightMeters, grey.TargetHeightMeters, 0.0001f);
            Assert.AreEqual(BiblePalette.Races[0].ColliderRadius, grey.ColliderRadius, 0.0001f);

            for (int i = 0; i < Phase3AssetSpecs.Lote1Specs.Length; i++)
            {
                Phase3ModelSpec spec = Phase3AssetSpecs.Lote1Specs[i];
                Assert.Greater(spec.TargetHeightMeters, 0f);
                Assert.Greater(spec.ColliderRadius, 0f);
                Assert.Greater(spec.Lod0MaxTris, spec.Lod1MaxTris);
                Assert.Greater(spec.Lod1MaxTris, 0);
                Assert.LessOrEqual(spec.MaxTextureSizeAndroid, 1024);
                Assert.Greater(spec.Lod0ScreenHeight, spec.Lod1ScreenHeight);
                StringAssert.StartsWith("Assets/Art/Models/", spec.TargetAssetFolder);
            }
        }

        [Test]
        public void NormalizationHelpers_ScaleHeightAndAnchorPivotAtFeet()
        {
            float scale = Phase3AssetSpecs.ComputeUniformScaleFactor(2.90f, 1.45f);
            Assert.AreEqual(0.50f, scale, 0.0001f);

            float scaledMinY = 0.50f * scale; // +0.25 m
            float pivotOffsetY = Phase3AssetSpecs.ComputePivotYOffset(scaledMinY);
            Assert.AreEqual(-0.25f, pivotOffsetY, 0.0001f);
            Assert.AreEqual(0.00f, scaledMinY + pivotOffsetY, 0.0001f);
            Assert.AreEqual(1.0f, Phase3AssetSpecs.ComputeUniformScaleFactor(0f, 1.45f), 0.0001f);
        }

        [Test]
        public void Lote1BudgetTotals_StayWithinDocumentedCreditEnvelope()
        {
            Assert.AreEqual(227, Phase3AssetSpecs.SumLote1BaseCredits());
            Assert.AreEqual(377, Phase3AssetSpecs.SumLote1RerollCredits());
        }
    }
}
