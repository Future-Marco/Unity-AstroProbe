using UnityEngine;

namespace AstroProbe.Core
{
    /// <summary>
    /// Bewegung des Schiffs 1:1 nach updateShip() der Vorlage (L1385-1433).
    /// Energie, Strahl, Impuls, Kollision und Andocken folgen in Meilenstein 3.
    /// </summary>
    public sealed class ShipSim
    {
        public Vector2 Pos;
        public Vector2 Vel;
        public float Angle;      // rad, 0 = Nase nach oben, positiv = gegen den Uhrzeigersinn
        public float Bank;
        public float Invuln;
        public bool Thrusting;
        public int Rot;          // -1, 0, +1 im letzten Schritt

        /// <summary>Blickrichtung (fx, fy) = (-sin a, cos a).</summary>
        public Vector2 Forward => new Vector2(-Mathf.Sin(Angle), Mathf.Cos(Angle));

        /// <summary>Startwerte wie startGame() (L1081).</summary>
        public void Reset()
        {
            Pos = GameConstants.ShipStartPos;
            Vel = Vector2.zero;
            Angle = GameConstants.ShipStartAngle;
            Bank = 0f;
            Invuln = GameConstants.ShipStartInvuln;
            Thrusting = false;
            Rot = 0;
        }

        /// <param name="ctrl">true im Zustand "play"; sonst wird die Eingabe ignoriert (Warp).</param>
        public void Step(ShipInput input, float dt, bool ctrl, Playfield field)
        {
            if (!ctrl) input = ShipInput.None;

            Rot = (input.Left ? 1 : 0) - (input.Right ? 1 : 0);
            Angle += Rot * GameConstants.ShipTurnRate * dt;
            Vector2 f = Forward;
            Thrusting = ctrl && input.Thrust;

            if (Thrusting) Vel += f * (GameConstants.ShipThrustAccel * dt);
            if (ctrl && input.Brake) Vel *= Mathf.Exp(-GameConstants.ShipBrakeRate * dt);

            Vel *= Mathf.Exp(-GameConstants.ShipDrag * dt);
            float sp = Vel.magnitude;
            if (sp > GameConstants.ShipMaxSpeed) Vel *= GameConstants.ShipMaxSpeed / sp;

            Pos += Vel * dt;
            field.Wrap(ref Pos, GameConstants.ShipWrapMargin);

            Bank += (Rot * GameConstants.ShipBankAmount - Bank) * Mathf.Min(1f, GameConstants.ShipBankResponse * dt);

            if (Invuln > 0f) Invuln -= dt;
        }

        /// <summary>Sichtbarkeit beim Blinken während der Unverwundbarkeit (L1430-1433).</summary>
        public bool ModelVisible(float time) =>
            Invuln <= 0f || Mathf.FloorToInt(time * GameConstants.ShipInvulnBlinkRate) % 2 == 0;
    }
}
