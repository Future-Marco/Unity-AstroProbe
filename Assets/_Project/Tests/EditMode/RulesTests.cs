using System.Linq;
using AstroProbe.Core;
using NUnit.Framework;
using UnityEngine;

namespace AstroProbe.Tests
{
    /// <summary>Prüft Regelwerte gegen die Vorlage index.html.</summary>
    public class RulesTests
    {
        [TestCase(1, 5)]
        [TestCase(2, 7)]
        [TestCase(5, 13)]
        public void Quota_IsThreePlusTwoPerSector(int sector, int quota) =>
            Assert.AreEqual(quota, GameRules.Quota(sector));

        [TestCase(1, 6)]
        [TestCase(3, 10)]
        [TestCase(7, 18)]
        [TestCase(9, 18)]
        public void AsteroidCount_IsCappedAt18(int sector, int count) =>
            Assert.AreEqual(count, GameRules.AsteroidCount(sector));

        [Test]
        public void SectorBonus_Is500PerSectorPlus100PerHull() =>
            Assert.AreEqual(500 * 3 + 2 * 100, GameRules.SectorBonus(3, 2));

        [TestCase(1, 1f)]
        [TestCase(2, 1.25f)]
        [TestCase(4, 1.75f)]
        public void DeliveryMultiplier(int count, float mult) =>
            Assert.AreEqual(mult, GameRules.DeliveryMultiplier(count), 1e-6f);

        [TestCase(true, 1, 6)]
        [TestCase(false, 1, 5)]
        [TestCase(false, 4, 7)]
        [TestCase(false, 5, 7)]
        public void MaxArtifactField(bool menu, int sector, int max) =>
            Assert.AreEqual(max, GameRules.MaxArtifactField(menu, sector));

        [Test]
        public void ArtifactTypes_MatchTemplateOrderAndWeights()
        {
            var t = ArtifactTypes.All;
            CollectionAssert.AreEqual(
                new[] { "Datenkern", "Antike Raumsonde", "Xeno-Relikt", "Obelisk-Splitter", "Singularitätskern", "Energiezelle", "Reparatur-Drohne" },
                t.Select(x => x.Name).ToArray());
            CollectionAssert.AreEqual(new[] { 34, 28, 14, 7, 3, 9, 5 }, t.Select(x => x.Weight).ToArray());
            CollectionAssert.AreEqual(new[] { 80, 150, 300, 450, 800, 0, 0 }, t.Select(x => x.Value).ToArray());
            Assert.AreEqual(14f, ArtifactTypes.Get(ArtifactKind.Orb).Lifetime);
            for (int i = 0; i < t.Count; i++) Assert.AreEqual(i, (int)t[i].Kind);
        }

        [TestCase(1234.4, "1.234")]
        [TestCase(1234.5, "1.235")]
        [TestCase(0, "0")]
        public void Fmt_UsesGermanThousandsAndJsRounding(double n, string s) =>
            Assert.AreEqual(s, MathUtil.Fmt(n));

        [Test]
        public void AngleDiff_WrapsToMinusPiPi()
        {
            Assert.AreEqual(-0.2f, MathUtil.AngleDiff(0.1f, 0.3f), 1e-5f);
            Assert.AreEqual(0.2f, MathUtil.AngleDiff(-Mathf.PI + 0.1f, Mathf.PI - 0.1f), 1e-5f);
        }
    }
}
