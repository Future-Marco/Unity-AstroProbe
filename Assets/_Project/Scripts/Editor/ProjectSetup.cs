using System.IO;
using AstroProbe.Core;
using AstroProbe.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace AstroProbe.EditorTools
{
    /// <summary>
    /// Erzeugt Materialien, Meshes, Prefabs und die Spielszene aus Code.
    /// Menü: AstroProbe/Projekt einrichten. Batchmode: -executeMethod AstroProbe.EditorTools.ProjectSetup.Run
    /// Mehrfach ausführbar; vorhandene Assets werden überschrieben.
    /// </summary>
    public static class ProjectSetup
    {
        const string Root = "Assets/_Project";
        const string MatDir = Root + "/Materials";
        const string MeshDir = Root + "/Meshes";
        const string PrefabDir = Root + "/Prefabs";
        const string ScenePath = "Assets/Scenes/AstroProbe.unity";

        [MenuItem("AstroProbe/Projekt einrichten")]
        public static void Run()
        {
            foreach (var d in new[] { MatDir, MeshDir, PrefabDir }) Directory.CreateDirectory(d);

            var ship = BuildShipPrefab();
            BuildScene(ship);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[AstroProbe] Projekt eingerichtet: " + ScenePath);
        }

        // ---------- Materialien ----------

        static Shader Lit => Shader.Find("Universal Render Pipeline/Lit");

        static Color Hex(uint c) => new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 0xff);

        /// <summary>std() der Vorlage: MeshStandardMaterial mit metalness/roughness.</summary>
        static Material Std(string name, uint color, float metalness = 0.6f, float roughness = 0.4f)
        {
            var m = LoadOrCreate(name);
            m.SetColor("_BaseColor", Hex(color));
            m.SetFloat("_Metallic", metalness);
            m.SetFloat("_Smoothness", 1f - roughness);
            return m;
        }

        /// <summary>emi() der Vorlage: dunkle Basis (0x111111) mit HDR-Emission.</summary>
        static Material Emi(string name, uint color, float intensity = 2f)
        {
            var m = Std(name, 0x111111, 0.2f, 0.5f);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            m.SetColor("_EmissionColor", Hex(color) * intensity);
            return m;
        }

        static Material LoadOrCreate(string name)
        {
            string path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Lit) { name = name };
                AssetDatabase.CreateAsset(m, path);
            }
            else m.shader = Lit;
            EditorUtility.SetDirty(m);
            return m;
        }

        static Mesh SaveMesh(Mesh mesh)
        {
            string path = $"{MeshDir}/{mesh.name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(mesh, existing);
                return existing;
            }
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        // ---------- Schiff (buildShip, L456-517) ----------

        static ShipView BuildShipPrefab()
        {
            var hullMat = Std("Ship_Hull", 0xd7e0f2, 0.75f, 0.28f);
            var cockpitMat = Emi("Ship_Cockpit", 0x33ccff, 2.2f);
            var tipLMat = Emi("Ship_TipLeft", 0xff4444, 3f);
            var tipRMat = Emi("Ship_TipRight", 0x44ff66, 3f);
            var hullMesh = SaveMesh(MeshFactory.ShipHull());

            var root = new GameObject("Ship");
            var model = new GameObject("Model").transform;
            model.SetParent(root.transform, false);

            var hull = new GameObject("Hull", typeof(MeshFilter), typeof(MeshRenderer));
            hull.transform.SetParent(model, false);
            hull.GetComponent<MeshFilter>().sharedMesh = hullMesh;
            hull.GetComponent<MeshRenderer>().sharedMaterial = hullMat;

            // Cockpit: Kugel r = 0.36, skaliert (1, 1.7, 0.7), Position (0, 0.55, 0.42)
            Sphere("Cockpit", model, cockpitMat, SpaceCoords.Pos(0f, 0.55f, 0.42f), new Vector3(1f, 1.7f, 0.7f) * 0.72f);
            // Flügelspitzen: r = 0.13
            Sphere("TipLeft", model, tipLMat, SpaceCoords.Pos(-1.35f, -1.25f, 0.1f), Vector3.one * 0.26f);
            Sphere("TipRight", model, tipRMat, SpaceCoords.Pos(1.35f, -1.25f, 0.1f), Vector3.one * 0.26f);

            var view = root.AddComponent<ShipView>();
            var so = new SerializedObject(view);
            so.FindProperty("model").objectReferenceValue = model;
            so.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabDir}/Ship.prefab");
            Object.DestroyImmediate(root);
            return prefab.GetComponent<ShipView>();
        }

        static void Sphere(string name, Transform parent, Material mat, Vector3 pos, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        // ---------- Szene (L191-234) ----------

        static void BuildScene(ShipView shipPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            GameController.ConfigureCamera(cam);

            // Licht: HemisphereLight(0x8899ff, 0x221108, 0.8) als Trilight-Umgebungslicht
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Hex(0x8899ff) * 0.8f;
            RenderSettings.ambientEquatorColor = (Hex(0x8899ff) + Hex(0x221108)) * 0.4f;
            RenderSettings.ambientGroundColor = Hex(0x221108) * 0.8f;
            DirLight("Sun", Hex(0xfff1e0), 2.4f, new Vector3(-40f, 50f, 60f), shadows: false); // Vorlage rendert ohne Schatten
            DirLight("Rim", Hex(0x5fa8ff), 0.8f, new Vector3(50f, -30f, 20f), shadows: false);

            var game = new GameObject("Game").AddComponent<GameController>();
            var so = new SerializedObject(game);
            so.FindProperty("cam").objectReferenceValue = cam;
            so.FindProperty("shipPrefab").objectReferenceValue = shipPrefab;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        /// <summary>Gerichtetes Licht, das von der Three.js-Position zum Ursprung scheint.</summary>
        static void DirLight(string name, Color color, float intensity, Vector3 threePos, bool shadows)
        {
            var go = new GameObject(name, typeof(Light));
            var l = go.GetComponent<Light>();
            l.type = LightType.Directional;
            l.color = color;
            l.intensity = intensity;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            var pos = SpaceCoords.Pos(threePos.x, threePos.y, threePos.z);
            go.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(-pos.normalized));
        }
    }
}
