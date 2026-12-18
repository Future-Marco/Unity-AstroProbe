namespace AstroProbe.Core
{
    /// <summary>Eingabe eines Frames, vom Spieler oder vom Autopiloten (Vorlage L1246).</summary>
    public struct ShipInput
    {
        public bool Left, Right, Thrust, Brake, Beam, Pulse;

        public static readonly ShipInput None = default;
    }

    public interface IShipInputSource
    {
        ShipInput Read(float dt);
    }
}
