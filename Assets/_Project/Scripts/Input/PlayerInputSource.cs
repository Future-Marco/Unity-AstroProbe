using AstroProbe.Core;
using UnityEngine.InputSystem;

namespace AstroProbe.Input
{
    /// <summary>
    /// Liest die Action Map "Ship" aus den projektweiten Input Actions (Assets/InputSystem_Actions.inputactions).
    /// Tastenbelegung wie in der Vorlage (L1252-1265, L1674-1690).
    /// </summary>
    public sealed class PlayerInputSource : IShipInputSource
    {
        readonly InputActionMap map;
        readonly InputAction left, right, thrust, brake, beam, pulse;
        public readonly InputAction Pause, Menu, Mute, Start;

        public PlayerInputSource()
        {
            map = InputSystem.actions.FindActionMap("Ship", throwIfNotFound: true);
            left = map.FindAction("TurnLeft", true);
            right = map.FindAction("TurnRight", true);
            thrust = map.FindAction("Thrust", true);
            brake = map.FindAction("Brake", true);
            beam = map.FindAction("Beam", true);
            pulse = map.FindAction("Pulse", true);
            Pause = map.FindAction("Pause", true);
            Menu = map.FindAction("Menu", true);
            Mute = map.FindAction("Mute", true);
            Start = map.FindAction("Start", true);
            map.Enable();
        }

        public ShipInput Read(float dt) => new ShipInput
        {
            Left = left.IsPressed(),
            Right = right.IsPressed(),
            Thrust = thrust.IsPressed(),
            Brake = brake.IsPressed(),
            Beam = beam.IsPressed(),
            Pulse = pulse.WasPressedThisFrame(), // pulseQueued: nur beim Drücken
        };
    }
}
