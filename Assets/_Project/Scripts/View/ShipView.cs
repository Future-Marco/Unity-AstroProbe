using AstroProbe.Core;
using UnityEngine;

namespace AstroProbe.View
{
    /// <summary>Überträgt den Zustand von ShipSim auf das Modell (Vorlage L1420-1433).</summary>
    public sealed class ShipView : MonoBehaviour
    {
        [Tooltip("Innere Gruppe, die beim Drehen zur Seite kippt (ship.model in der Vorlage).")]
        [SerializeField] Transform model;

        Renderer[] modelRenderers;
        bool modelVisible = true;

        void Awake()
        {
            modelRenderers = model.GetComponentsInChildren<Renderer>(true);
        }

        public void Apply(ShipSim ship, float time)
        {
            transform.SetLocalPositionAndRotation(
                SpaceCoords.Pos(ship.Pos.x, ship.Pos.y, GameConstants.ShipZ),
                SpaceCoords.RotZ(ship.Angle));
            model.localRotation = SpaceCoords.Euler(0f, -ship.Bank, 0f); // model.rotation.y = -bank

            bool visible = ship.ModelVisible(time);
            if (visible != modelVisible)
            {
                modelVisible = visible;
                foreach (var r in modelRenderers) r.enabled = visible;
            }
        }
    }
}
