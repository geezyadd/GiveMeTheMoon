using UnityEngine;

namespace Features.MenuSkitModule {
    // Stands a studio straight in the world, however the menu's camera (and the skit in its space) is turned: the physics
    // of the ragdoll dancers in it knows only the world's up. Before the bodies in it take their bind poses.
    [DefaultExecutionOrder(-200)]
    public sealed class MenuSkitUpright : MonoBehaviour {
        private void Awake() =>
            transform.rotation = Quaternion.identity;
    }
}
