using UnityEngine;

namespace AstroProbe.Core
{
    /// <summary>Sichtbarer Spielbereich in der Ebene z = 0 und Bildschirm-Umbruch (Vorlage L206-210, L765-769).</summary>
    public sealed class Playfield
    {
        /// <summary>Halbe Breite und halbe Höhe des sichtbaren Bereichs.</summary>
        public float W { get; private set; }
        public float H { get; private set; }

        public void UpdateBounds(float fovDeg, float aspect, float camDistance = GameConstants.CamDistance)
        {
            H = Mathf.Tan(fovDeg * 0.5f * Mathf.Deg2Rad) * camDistance;
            W = H * aspect;
        }

        public void Wrap(ref Vector2 p, float margin)
        {
            float w = W + margin, h = H + margin;
            if (p.x > w) p.x -= 2f * w; else if (p.x < -w) p.x += 2f * w;
            if (p.y > h) p.y -= 2f * h; else if (p.y < -h) p.y += 2f * h;
        }
    }
}
