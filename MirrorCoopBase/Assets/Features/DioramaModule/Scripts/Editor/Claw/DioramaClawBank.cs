using Features.DioramaModule.Claw;
using Features.DioramaModule.Editor.Cube;
using UnityEngine;

namespace Features.DioramaModule.Editor.Claw {
    // Puts the money box together: the pot, the lid with the eyes, and what is solid of them. It is round, its colliders are
    // the box round it.
    public static class DioramaClawBank {
        private static readonly Vector3 PLACE = new(4.6f, 0f, 1f);

        private const float THICK = 0.2f;
        private const float TOP = 24f;

        public static DioramaClawEyes Add(Transform root, Material plates) {
            root.localPosition = PLACE;
            Material skin = DioramaClawBaker.GetMaterial("ClawBank", new Color(0.2f, 0.72f, 0.58f), Color.black);
            Material white = DioramaClawBaker.GetMaterial("ClawWhite", new Color(0.96f, 0.93f, 0.86f), Color.black);
            DioramaClawBaker.AddPart(root, DioramaClawBankParts.BuildPot(), skin);
            DioramaClawBaker.AddPart(root, DioramaClawBankParts.BuildPotTrim(), plates);
            DioramaClawBaker.AddPart(root, DioramaClawBankParts.BuildPotTeeth(), white);

            Transform lid = ToyAssets.AddChild(root, "Lid");
            lid.localPosition = new Vector3(DioramaClawBankParts.HALF, DioramaClawBankParts.HINGE_HEIGHT, 0f);
            DioramaClawBaker.AddPart(lid, DioramaClawBankParts.BuildLid(), skin);
            DioramaClawBaker.AddPart(lid, DioramaClawBankParts.BuildLidTrim(), plates);
            DioramaClawBaker.AddPart(lid, DioramaClawBankParts.BuildLidTeeth(), white);
            DioramaClawBaker.AddPart(lid, DioramaClawBankParts.BuildEyes(), white);

            AddSolids(root, lid);
            return AddPupils(root, lid, plates);
        }

        private static void AddSolids(Transform root, Transform lid) {
            const float HALF = DioramaClawBankParts.HALF;
            DioramaClawBaker.AddBox(root.gameObject, new(-HALF, 0f, -HALF), new(HALF, DioramaClawBankParts.FLOOR, HALF));
            AddWalls(root.gameObject, DioramaClawBankParts.FLOOR, DioramaClawBankParts.HINGE_HEIGHT);
            var mouth = root.gameObject.AddComponent<DioramaClawMouth>();
            DioramaClawBaker.SetAll(mouth, "_solids", AddWalls(root.gameObject, DioramaClawBankParts.HINGE_HEIGHT, TOP));
            DioramaClawBaker.Set(mouth, "_lid", lid);
        }

        private static Object[] AddWalls(GameObject root, float low, float high) {
            const float HALF = DioramaClawBankParts.HALF;
            const float INNER = HALF - THICK;
            return new Object[] {
                DioramaClawBaker.AddBox(root, new(-HALF, low, -HALF), new(-INNER, high, HALF)), DioramaClawBaker.AddBox(root, new(INNER, low, -HALF), new(HALF, high, HALF)),
                DioramaClawBaker.AddBox(root, new(-HALF, low, -HALF), new(HALF, high, -INNER)), DioramaClawBaker.AddBox(root, new(-HALF, low, INNER), new(HALF, high, HALF))
            };
        }

        private static DioramaClawEyes AddPupils(Transform root, Transform lid, Material dark) {
            var pupils = new Object[2];
            for (int i = 0; i < pupils.Length; i++) {
                Transform pupil = DioramaClawBaker.AddPart(lid, DioramaClawBankParts.BuildPupil(), dark);
                pupil.name = $"Pupil{i}";
                pupil.localPosition = DioramaClawBankParts.GetEye(i) + Vector3.back * (DioramaClawBankParts.EYE * 0.93f);
                pupils[i] = pupil;
            }

            var eyes = root.gameObject.AddComponent<DioramaClawEyes>();
            DioramaClawBaker.SetAll(eyes, "_pupils", pupils);
            var serialized = new UnityEditor.SerializedObject(eyes);
            serialized.FindProperty("_middle").vector2Value = new Vector2(PLACE.x, DioramaClawBankParts.HINGE_HEIGHT + 1.2f);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return eyes;
        }
    }
}
