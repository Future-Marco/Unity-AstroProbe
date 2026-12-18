using System.Collections.Generic;
using UnityEngine;

namespace AstroProbe.View
{
    /// <summary>Prozedurale Meshes für die Modelle der Vorlage. Wird in Meilenstein 6 um alle Formen erweitert.</summary>
    public static class MeshFactory
    {
        /// <summary>
        /// Schiffsrumpf: Umriss aus buildShip() (L461-470), flach schattiert extrudiert.
        /// Platzhalter ohne Fase: die Dicke entspricht der Vorlage inkl. Fase (depth 0.45 + 2 × 0.2).
        /// </summary>
        public static Mesh ShipHull()
        {
            var outline = new[]
            {
                new Vector2(0f, 2.2f), new Vector2(1.45f, -1.4f), new Vector2(0.5f, -0.9f),
                new Vector2(0f, -1.15f), new Vector2(-0.5f, -0.9f), new Vector2(-1.45f, -1.4f),
            };
            // Vorlage: z von -0.42 bis +0.43 (geo.translate(0, 0, -0.22) plus Fase), in Unity gespiegelt
            var mesh = ExtrudeStarShaped(outline, -0.43f, 0.42f);
            mesh.name = "ShipHull";
            return mesh;
        }

        /// <summary>Extrudiert ein Polygon, das von Punkt 0 aus sternförmig ist (Fächer-Triangulierung).</summary>
        public static Mesh ExtrudeStarShaped(IReadOnlyList<Vector2> outline, float zFront, float zBack)
        {
            var b = new FlatMeshBuilder();
            int n = outline.Count;
            var center = Vector3.zero;
            foreach (var p in outline) center += (Vector3)p;
            center /= n;
            center.z = (zFront + zBack) * 0.5f;

            for (int i = 1; i < n - 1; i++)
            {
                Vector3 a = outline[0], c1 = outline[i], c2 = outline[i + 1];
                b.Tri(V(a, zFront), V(c1, zFront), V(c2, zFront), Vector3.back);
                b.Tri(V(a, zBack), V(c1, zBack), V(c2, zBack), Vector3.forward);
            }
            for (int i = 0; i < n; i++)
            {
                Vector2 p = outline[i], q = outline[(i + 1) % n];
                Vector2 e = q - p;
                var outward = new Vector3(-e.y, e.x, 0f);
                if (Vector3.Dot(outward, (Vector3)(p + q) * 0.5f - center) < 0f) outward = -outward;
                b.Quad(V(p, zFront), V(q, zFront), V(q, zBack), V(p, zBack), outward);
            }
            return b.ToMesh();
        }

        static Vector3 V(Vector2 p, float z) => new Vector3(p.x, p.y, z);

        /// <summary>Sammelt Dreiecke mit eigenen Vertices pro Fläche (flatShading) und richtet die Windung nach der gewünschten Normalen aus.</summary>
        sealed class FlatMeshBuilder
        {
            readonly List<Vector3> verts = new List<Vector3>();
            readonly List<Vector3> normals = new List<Vector3>();
            readonly List<int> tris = new List<int>();

            public void Tri(Vector3 a, Vector3 b, Vector3 c, Vector3 wantNormal)
            {
                var nrm = Vector3.Cross(b - a, c - a);
                if (Vector3.Dot(nrm, wantNormal) < 0f) (b, c) = (c, b);
                nrm = Vector3.Cross(b - a, c - a).normalized;
                int i = verts.Count;
                verts.Add(a); verts.Add(b); verts.Add(c);
                normals.Add(nrm); normals.Add(nrm); normals.Add(nrm);
                tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
            }

            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 wantNormal)
            {
                Tri(a, b, c, wantNormal);
                Tri(a, c, d, wantNormal);
            }

            public Mesh ToMesh()
            {
                var m = new Mesh();
                m.SetVertices(verts);
                m.SetNormals(normals);
                m.SetTriangles(tris, 0);
                m.RecalculateBounds();
                m.RecalculateTangents();
                return m;
            }
        }
    }
}
