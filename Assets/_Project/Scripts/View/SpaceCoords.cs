using UnityEngine;

namespace AstroProbe.View
{
    /// <summary>
    /// Umrechnung Three.js (rechtshändig, Kamera auf +z) nach Unity (linkshändig, Kamera auf -z).
    /// x und y bleiben gleich, z wird gespiegelt. Rotationen um z bleiben gleich,
    /// Rotationen um x und y wechseln das Vorzeichen.
    /// </summary>
    public static class SpaceCoords
    {
        public static Vector3 Pos(float x, float y, float threeZ) => new Vector3(x, y, -threeZ);

        public static Quaternion RotZ(float rad) => Quaternion.Euler(0f, 0f, rad * Mathf.Rad2Deg);

        /// <summary>Entspricht THREE rotation (x, y, z) in Radiant.</summary>
        public static Quaternion Euler(float rx, float ry, float rz) =>
            Quaternion.Euler(-rx * Mathf.Rad2Deg, -ry * Mathf.Rad2Deg, rz * Mathf.Rad2Deg);
    }
}
