using UnityEditor;
using UnityEngine;

namespace Features.PlayerBodyModule.Editor {
    // Hero_v1.fbx names its head mesh "Head", like the head bone. A Humanoid avatar needs unique names for its bones,
    // so without this rename the avatar fails ("Ambiguous Transform ... for human bone 'Head'"). Runs before the
    // avatar is built; the head bone is not a root of the file, so only the mesh object matches. Drop it once the
    // model comes with a renamed mesh.
    public class HeroModelPostprocessor : AssetPostprocessor {
        private const string HERO_MODEL_PATH = "Assets/Features/PlayerModule/GameResources/Models/Hero/Hero_v1.fbx";
        private const string HEAD_MESH_NAME = "Head";
        private const string HEAD_MESH_NEW_NAME = "HeadMesh";

        private void OnPostprocessMeshHierarchy(GameObject root) {
            if (assetPath != HERO_MODEL_PATH || root.name != HEAD_MESH_NAME)
                return;

            root.name = HEAD_MESH_NEW_NAME;
        }
    }
}
