using AstroProbe.Core;
using AstroProbe.Input;
using AstroProbe.View;
using UnityEngine;

namespace AstroProbe
{
    /// <summary>
    /// Hauptschleife (Vorlage frame()/simulate(), L1625-1669).
    /// Meilenstein 1: Kamera, Spielfeld und frei steuerbares Schiff.
    /// </summary>
    public sealed class GameController : MonoBehaviour
    {
        [SerializeField] Camera cam;
        [SerializeField] ShipView shipPrefab;

        public Playfield Field { get; } = new Playfield();
        public ShipSim Ship { get; } = new ShipSim();

        IShipInputSource input;
        ShipView shipView;
        float time;

        void Awake()
        {
            if (cam == null) cam = Camera.main;
            ConfigureCamera(cam);
            Field.UpdateBounds(cam.fieldOfView, cam.aspect);
            input = new PlayerInputSource();
            shipView = Instantiate(shipPrefab, transform);
            shipView.name = "Ship";
        }

        void Start()
        {
            Ship.Reset();
            shipView.Apply(Ship, time);
        }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, GameConstants.MaxFrameDt);
            time += Time.deltaTime; // clock.elapsedTime läuft ungekappt weiter

            Field.UpdateBounds(cam.fieldOfView, cam.aspect); // resize-Handler der Vorlage

            Ship.Step(input.Read(dt), dt, ctrl: true, Field);
            shipView.Apply(Ship, time);
        }

        /// <summary>Kamera wie in der Vorlage (L201-203): Abstand 80, FOV 50 vertikal, Clipping 1-500.</summary>
        public static void ConfigureCamera(Camera c)
        {
            c.transform.SetPositionAndRotation(new Vector3(0f, 0f, -GameConstants.CamDistance), Quaternion.identity);
            c.orthographic = false;
            c.fieldOfView = GameConstants.CamFov;
            c.nearClipPlane = GameConstants.CamNear;
            c.farClipPlane = GameConstants.CamFar;
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = GameConstants.Background;
        }
    }
}
