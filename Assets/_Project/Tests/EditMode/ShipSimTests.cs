using AstroProbe.Core;
using NUnit.Framework;
using UnityEngine;

namespace AstroProbe.Tests
{
    /// <summary>Schiffsbewegung gegen updateShip() der Vorlage (L1385-1433).</summary>
    public class ShipSimTests
    {
        const float Dt = 0.05f;
        Playfield field;
        ShipSim ship;

        [SetUp]
        public void SetUp()
        {
            field = new Playfield();
            field.UpdateBounds(50f, 16f / 9f);
            ship = new ShipSim();
            ship.Reset();
        }

        [Test]
        public void Reset_MatchesStartGame()
        {
            Assert.AreEqual(new Vector2(0f, -11f), ship.Pos);
            Assert.AreEqual(Mathf.PI, ship.Angle, 1e-6f);
            Assert.AreEqual(2.5f, ship.Invuln, 1e-6f);
            // Nase zeigt nach unten (fx, fy) = (-sin π, cos π)
            Assert.AreEqual(0f, ship.Forward.x, 1e-6f);
            Assert.AreEqual(-1f, ship.Forward.y, 1e-6f);
        }

        [Test]
        public void Bounds_FromFov50AtDistance80()
        {
            float h = Mathf.Tan(25f * Mathf.Deg2Rad) * 80f;
            Assert.AreEqual(h, field.H, 1e-4f);
            Assert.AreEqual(h * 16f / 9f, field.W, 1e-4f);
        }

        [Test]
        public void Thrust_AcceleratesThenDrag()
        {
            ship.Angle = 0f;
            ship.Step(new ShipInput { Thrust = true }, Dt, true, field);
            float expected = 30f * Dt * Mathf.Exp(-0.22f * Dt);
            Assert.AreEqual(0f, ship.Vel.x, 1e-6f);
            Assert.AreEqual(expected, ship.Vel.y, 1e-6f);
            Assert.AreEqual(-11f + expected * Dt, ship.Pos.y, 1e-6f);
            Assert.IsTrue(ship.Thrusting);
        }

        [Test]
        public void Brake_AppliesExtraDamping()
        {
            ship.Vel = new Vector2(10f, 0f);
            ship.Step(new ShipInput { Brake = true }, Dt, true, field);
            Assert.AreEqual(10f * Mathf.Exp(-2.4f * Dt) * Mathf.Exp(-0.22f * Dt), ship.Vel.x, 1e-5f);
        }

        [Test]
        public void Speed_IsClampedTo34()
        {
            ship.Vel = new Vector2(100f, 0f);
            ship.Step(ShipInput.None, Dt, true, field);
            Assert.AreEqual(34f, ship.Vel.magnitude, 1e-4f);
        }

        [Test]
        public void Turn_Is3Point8RadPerSecond_LeftIsPositive()
        {
            ship.Angle = 0f;
            for (int i = 0; i < 20; i++) ship.Step(new ShipInput { Left = true }, Dt, true, field);
            Assert.AreEqual(3.8f, ship.Angle, 1e-4f);
            ship.Step(new ShipInput { Left = true, Right = true }, Dt, true, field);
            Assert.AreEqual(3.8f, ship.Angle, 1e-4f);
        }

        [Test]
        public void Bank_FollowsTurnWithResponse6()
        {
            ship.Step(new ShipInput { Right = true }, Dt, true, field);
            Assert.AreEqual(-0.45f * Mathf.Min(1f, 6f * Dt), ship.Bank, 1e-6f);
        }

        [Test]
        public void Wrap_UsesMargin1Point5()
        {
            float w = field.W + 1.5f;
            ship.Pos = new Vector2(w - 0.01f, 0f);
            ship.Vel = new Vector2(1f, 0f);
            ship.Step(ShipInput.None, Dt, true, field);
            float x = w - 0.01f + 1f * Mathf.Exp(-0.22f * Dt) * Dt;
            Assert.AreEqual(x - 2f * w, ship.Pos.x, 1e-4f);
        }

        [Test]
        public void NoControl_IgnoresInput()
        {
            ship.Angle = 0f;
            ship.Step(new ShipInput { Thrust = true, Left = true }, Dt, false, field);
            Assert.AreEqual(0f, ship.Angle);
            Assert.AreEqual(Vector2.zero, ship.Vel);
            Assert.IsFalse(ship.Thrusting);
        }

        [Test]
        public void Invuln_Blinks14TimesPerSecond()
        {
            Assert.IsTrue(ship.ModelVisible(0.0f));
            Assert.IsFalse(ship.ModelVisible(1f / 14f + 0.001f));
            ship.Invuln = 0f;
            Assert.IsTrue(ship.ModelVisible(1f / 14f + 0.001f));
        }
    }
}
