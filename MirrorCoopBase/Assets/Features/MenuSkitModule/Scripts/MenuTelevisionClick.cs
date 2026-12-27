using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Features.MenuSkitModule {
    // A click on the television behind the menu: it is hit there and shows another programme.
    public sealed class MenuTelevisionClick : MonoBehaviour {
        [SerializeField] private MenuSkitStage _stage;
        [SerializeField] private MenuTelevisionMotion _motion;
        [Tooltip("The television's body in its own space, without the antenna.")]
        [SerializeField] private Bounds _body = new Bounds(Vector3.zero, Vector3.one);

        private Camera _viewer;

        private void Update() {
            Mouse mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame || IsOverWindow())
                return;

            if (!TryFindPoint(mouse.position.ReadValue(), out Vector3 point))
                return;

            _motion.Hit(point);
            _stage.PlayRandom();
        }

        // Where on the television's body this place of the screen is, in the television's own space.
        public bool TryFindPoint(Vector2 screenPoint, out Vector3 point) {
            point = Vector3.zero;
            if (_viewer == null)
                _viewer = Camera.main;
            Transform television = _motion.Television;
            if (_viewer == null || television == null)
                return false;

            Ray ray = _viewer.ScreenPointToRay(screenPoint);
            Ray local = new Ray(television.InverseTransformPoint(ray.origin), television.InverseTransformDirection(ray.direction));
            if (!_body.IntersectRay(local, out float distance))
                return false;

            point = local.GetPoint(distance) - _body.center;
            return true;
        }

        private static bool IsOverWindow() =>
            EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
