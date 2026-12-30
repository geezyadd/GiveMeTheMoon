using System.IO;
using Features.DioramaModule.Claw;
using Features.DioramaModule.Editor.Cube;
using Features.DioramaModule.Level;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Features.DioramaModule.Editor.Claw {
    // Bakes the toy machine: the cabinet with its colliders, the toys and the claw. Needs the cube's materials. What the
    // network needs is on the level's prefab, which has this one in it.
    public static class DioramaClawBaker {
        public const string FOLDER = "Assets/Features/DioramaModule/GameResources/Claw";
        public const string BODY = FOLDER + "/DioramaClawBody.prefab";

        // Nobody gets over the glass.
        private const float COLLIDER_HEIGHT = 24f;
        private const float GRIP_HALF = 1.05f;
        private const float GRIP_WALL_HEIGHT = 4.5f;
        private const int FINGERS = 4;

        [MenuItem("Tools/Diorama/Bake claw machine")]
        public static void Bake() {
            Directory.CreateDirectory(FOLDER);
            AssetDatabase.Refresh();
            Material plates = GetCubeMaterial("ToyPlates");
            Mesh room = Save(DioramaClawBlocks.BuildRoom());
            Mesh shell = Save(DioramaClawShell.Build());
            Mesh head = Save(DioramaClawParts.BuildHead());
            Mesh finger = Save(DioramaClawParts.BuildFinger());
            Mesh cable = Save(DioramaClawParts.BuildCable());

            ToyAssets.Save(BODY, root => {
                Transform still = ToyAssets.AddChild(root.transform, "Cabinet");
                ToyAssets.AddMesh(still, room, plates);
                AddColliders(still.gameObject);
                // Its shadow would lie over the whole back wall.
                Transform face = ToyAssets.AddChild(root.transform, "Shell");
                ToyAssets.AddMesh(face, shell, plates);
                DioramaClawBulbs bulbs = AddBulbs(face);
                DioramaClawPanel panel = AddPanel(face, plates);
                RemoveShadows(face);
                DioramaClawScenery.Add(ToyAssets.AddChild(root.transform, "Scenery"), GetCubeMaterial("ToyStone"));
                DioramaClawToyModels.Add(ToyAssets.AddChild(root.transform, "Toys"));
                AddClaw(root.transform, head, finger, cable, plates);
                AddRoof(ToyAssets.AddChild(root.transform, "Roof").gameObject);
                DioramaClawEyes eyes = DioramaClawBank.Add(ToyAssets.AddChild(root.transform, "Bank"), plates);
                var show = root.AddComponent<DioramaClawShow>();
                Set(show, "_panel", panel);
                Set(show, "_eyes", eyes);
                Set(show, "_bulbs", bulbs);
                // The runner would stand in the dark. Far away and without shadows: the claw glares when it comes near a
                // light, and these get into the pit from all its sides.
                AddFill(root.transform, "FillBehind", new Vector3(-16f, 16f, 24f), new Color(0.62f, 0.78f, 1f), 90f, 700f);
                AddFill(root.transform, "FillFront", new Vector3(20f, 16f, -24f), new Color(1f, 0.82f, 0.66f), 90f, 500f);
            });
            AssetDatabase.SaveAssets();
        }

        private static void AddColliders(GameObject root) {
            const float LEFT = DioramaClawBlocks.LEFT;
            const float RIGHT = DioramaClawBlocks.RIGHT;
            const float DEPTH = DioramaClawBlocks.DEPTH;
            AddBox(root, new(LEFT, -1f, -DEPTH), new(RIGHT, 0f, DEPTH));
            AddBox(root, new(LEFT - 1f, 0f, -DEPTH), new(LEFT, COLLIDER_HEIGHT, DEPTH));
            AddBox(root, new(RIGHT, 0f, -DEPTH), new(RIGHT + 1f, COLLIDER_HEIGHT, DEPTH));
            AddBox(root, new(LEFT - 1f, 0f, DEPTH), new(RIGHT + 1f, COLLIDER_HEIGHT, DEPTH + 1f));
            AddBox(root, new(LEFT - 1f, 0f, -DEPTH - 1f), new(RIGHT + 1f, COLLIDER_HEIGHT, -DEPTH));
        }

        public static BoxCollider AddBox(GameObject root, Vector3 from, Vector3 to) {
            var box = root.AddComponent<BoxCollider>();
            box.center = (from + to) * 0.5f;
            box.size = to - from;
            return box;
        }

        // Under the tops of the pit's walls, over the head of who jumps from the floor.
        private static void AddRoof(GameObject root) {
            const float ROOF = 4.65f;
            const float THICK = 0.3f;
            BoxCollider solid = AddBox(root, new(DioramaClawBlocks.LEFT, ROOF, -DioramaClawBlocks.DEPTH), new(DioramaClawBlocks.RIGHT, ROOF + THICK, DioramaClawBlocks.DEPTH));
            Set(root.AddComponent<DioramaClawRoof>(), "_solid", solid);
        }

        private static DioramaClawBulbs AddBulbs(Transform face) {
            Material lit = GetMaterial("ClawBulbLit", new Color(1f, 0.93f, 0.75f), new Color(1.1f, 0.85f, 0.45f));
            var groups = new Object[DioramaClawShell.BULB_GROUPS];
            for (int i = 0; i < groups.Length; i++)
                groups[i] = AddPart(face, DioramaClawShell.BuildBulbs(i), lit).GetComponentInChildren<MeshRenderer>();
            var bulbs = face.gameObject.AddComponent<DioramaClawBulbs>();
            SetAll(bulbs, "_groups", groups);
            Set(bulbs, "_lit", lit);
            Set(bulbs, "_dark", GetMaterial("ClawBulbDark", new Color(0.5f, 0.36f, 0.26f), Color.black));
            return bulbs;
        }

        private static DioramaClawPanel AddPanel(Transform face, Material plates) {
            Material red = GetMaterial("ClawRed", new Color(0.86f, 0.13f, 0.12f), Color.black);
            AddPart(face, DioramaClawPanelParts.BuildBoard(), plates);
            Transform stick = ToyAssets.AddChild(face, "Stick");
            stick.localPosition = DioramaClawPanelParts.STICK;
            ToyAssets.AddMesh(stick, Save(DioramaClawPanelParts.BuildStick()), plates);
            ToyAssets.AddMesh(stick, Save(DioramaClawPanelParts.BuildBall()), red);
            Transform place = ToyAssets.AddChild(face, "ButtonPlace");
            place.localPosition = DioramaClawPanelParts.BUTTON;
            Transform button = AddPart(place, DioramaClawPanelParts.BuildButton(), red);
            var panel = face.gameObject.AddComponent<DioramaClawPanel>();
            Set(panel, "_stick", stick);
            Set(panel, "_button", button);
            return panel;
        }

        // A child of its own with the mesh in it.
        public static Transform AddPart(Transform parent, Mesh mesh, Material material) {
            Mesh saved = Save(mesh);
            Transform part = ToyAssets.AddChild(parent, saved.name + "Part");
            ToyAssets.AddMesh(part, saved, material);
            return part;
        }

        // One that is there keeps what was tuned in it.
        public static Material GetMaterial(string name, Color color, Color glow) {
            string path = $"{FOLDER}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
                return material;

            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0.4f);
            if (glow != Color.black) {
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                material.SetColor("_EmissionColor", glow);
            }

            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static Mesh Save(Mesh mesh) =>
            ToyAssets.SaveMesh(FOLDER, mesh);

        private static void AddClaw(Transform root, Mesh headMesh, Mesh fingerMesh, Mesh cableMesh, Material material) {
            Transform claw = ToyAssets.AddChild(root, "Claw");
            claw.localPosition = new Vector3(2.5f, 8.9f, -2.5f);
            var body = claw.gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;

            var solids = new BoxCollider[5];
            solids[0] = AddGripBox(claw, new Vector3(0f, -0.1f, 0f), new Vector3(GRIP_HALF * 2f, 0.3f, GRIP_HALF * 2f));
            for (int i = 0; i < 4; i++) {
                Vector3 side = Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward;
                bool isAlongZ = i % 2 == 0;
                var size = new Vector3(isAlongZ ? GRIP_HALF * 2f : 0.2f, GRIP_WALL_HEIGHT, isAlongZ ? 0.2f : GRIP_HALF * 2f);
                solids[i + 1] = AddGripBox(claw, side * (GRIP_HALF + 0.1f) + Vector3.up * (GRIP_WALL_HEIGHT * 0.5f), size);
            }

            var platform = claw.gameObject.AddComponent<DioramaPlatform>();
            Set(platform, "_body", body);
            Set(platform, "_collider", solids[0]);
            var grip = claw.gameObject.AddComponent<DioramaClawGrip>();
            Set(grip, "_platform", platform);
            SetAll(grip, "_solids", solids);

            Transform head = ToyAssets.AddChild(claw, "Head");
            head.localPosition = Vector3.up * DioramaClawParts.HEAD_HEIGHT;
            ToyAssets.AddMesh(head, headMesh, material);
            var fingers = new Transform[FINGERS];
            for (int i = 0; i < FINGERS; i++) {
                Quaternion turn = Quaternion.Euler(0f, i * 360f / FINGERS, 0f);
                fingers[i] = ToyAssets.AddChild(head, $"Finger{i}");
                fingers[i].SetLocalPositionAndRotation(turn * Vector3.forward * DioramaClawParts.FINGER_PIVOT, turn);
                ToyAssets.AddMesh(fingers[i], fingerMesh, material);
            }

            Transform cable = ToyAssets.AddChild(claw, "Cable");
            cable.localPosition = Vector3.up * (DioramaClawParts.HEAD_HEIGHT + 0.7f);
            ToyAssets.AddMesh(cable, cableMesh, material);

            // Its shadow would tell the watcher how deep it is.
            RemoveShadows(claw);

            var look = claw.gameObject.AddComponent<DioramaClawLook>();
            Set(look, "_head", head);
            SetAll(look, "_fingers", fingers);
            Set(look, "_cable", cable);
            Set(look, "_lamp", AddLamp(head));
        }

        private static void AddFill(Transform root, string name, Vector3 spot, Color color, float range, float intensity) {
            Transform place = ToyAssets.AddChild(root, name);
            place.localPosition = spot;
            var fill = place.gameObject.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.color = color;
            fill.range = range;
            fill.intensity = intensity;
            fill.shadows = LightShadows.None;
        }

        private static void RemoveShadows(Transform root) {
            foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>())
                renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        private static Light AddLamp(Transform head) {
            Transform place = ToyAssets.AddChild(head, "Lamp");
            place.SetLocalPositionAndRotation(Vector3.down * 0.4f, Quaternion.Euler(90f, 0f, 0f));
            var lamp = place.gameObject.AddComponent<Light>();
            lamp.type = LightType.Spot;
            lamp.color = new Color(1f, 0.82f, 0.45f);
            lamp.range = 18f;
            lamp.spotAngle = 13f;
            lamp.innerSpotAngle = 10f;
            lamp.intensity = 450f;
            lamp.shadows = LightShadows.None;
            return lamp;
        }

        private static BoxCollider AddGripBox(Transform claw, Vector3 center, Vector3 size) {
            var box = claw.gameObject.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
            box.enabled = false;
            return box;
        }

        public static void Set(Object target, string field, Object value) {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetAll(Object target, string field, Object[] values) {
            var serialized = new SerializedObject(target);
            SerializedProperty list = serialized.FindProperty(field);
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Material GetCubeMaterial(string name) =>
            AssetDatabase.LoadAssetAtPath<Material>($"{DioramaCubeBaker.FOLDER}/{name}.mat");
    }
}
