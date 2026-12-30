using System.Collections.Generic;
using UnityEngine;

namespace Features.PlaneModule {
    // The hero as seen on a plane: a bare model that plays whole clips, in place of the player's own physical body, which
    // cannot sit still in something that fast. It takes that body's look and pose over, and gives the pose back.
    public sealed class PlanePilotFigure : MonoBehaviour {
        public static readonly int StandState = Animator.StringToHash("Stand");
        public static readonly int DriftState = Animator.StringToHash("Drift");
        public static readonly int PulledState = Animator.StringToHash("Pulled");
        public static readonly int LandState = Animator.StringToHash("Land");
        public static readonly int HopState = Animator.StringToHash("Hop");
        public static readonly int PilotState = Animator.StringToHash("Pilot");
        public static readonly int JumpOutState = Animator.StringToHash("JumpOut");

        // A bone taken over on the move turns on for about this long, and this far at most.
        private const float CarrySeconds = 0.1f;
        private const float CarryDegrees = 20f;
        private const float ReachFollowSeconds = 0.06f;

        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _hips;
        [Tooltip("The rope is drawn from here.")]
        [SerializeField] private Transform _hand;
        [Tooltip("Both arms, which hold the rope: the upper arms, and in the same order the forearms and the hands.")]
        [SerializeField] private Transform[] _upperArms;
        [SerializeField] private Transform[] _forearms;
        [SerializeField] private Transform[] _hands;
        [SerializeField] private LineRenderer _rope;
        [SerializeField] private Renderer[] _renderers;
        [Tooltip("Where the player's own capsule is kept meanwhile. It does not turn with the figure.")]
        [SerializeField] private Transform _bodySpot;

        private Transform[] _bones;
        private Quaternion[] _blendFrom;
        // The pose as it was last seen. The animator writes over the bones before every step, so they cannot be read back.
        private Quaternion[] _shown;
        // The physical body's bones do not sit where the model's do (the head is off its neck by up to 0.15 m), so the places are
        // eased as well as the turns. The clips do not move them; the hips, the first bone, are placed by the figure.
        private Vector3[] _homes;
        private Vector3[] _placesFrom;
        private Vector3[] _shownPlaces;
        private Vector3[] _speeds;
        private Vector3[] _blendSpeeds;
        private Quaternion[] _reached;
        private bool _isReaching;
        // Just taken over, the pose is already the one of this frame.
        private bool _isFresh;
        private Vector3 _hipsHome;
        private float _blendSeconds;
        private float _blended;

        public Vector3 Hips => _hips.position;
        public Vector3 Hand => _hand.position;
        public LineRenderer Rope => _rope;
        public Transform BodySpot => _bodySpot;

        private void Awake() {
            _animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            _bones = _hips.GetComponentsInChildren<Transform>();
            _blendFrom = new Quaternion[_bones.Length];
            _shown = new Quaternion[_bones.Length];
            _homes = new Vector3[_bones.Length];
            _placesFrom = new Vector3[_bones.Length];
            _shownPlaces = new Vector3[_bones.Length];
            _speeds = new Vector3[_bones.Length];
            _blendSpeeds = new Vector3[_bones.Length];
            _reached = new Quaternion[_upperArms.Length * 2];
            for (int i = 0; i < _bones.Length; i++)
                _homes[i] = _bones[i].localPosition;

            _rope.enabled = false;
            // The skins' imported bounds sit around the model's feet, and the jump goes far from there.
            foreach (Renderer part in _renderers)
                if (part is SkinnedMeshRenderer skin)
                    skin.updateWhenOffscreen = true;
        }

        // How the figure must be turned for the state to begin with its hips turned like this.
        public Quaternion RotationWithHips(int state, Quaternion hips) {
            _animator.Play(state, 0, 0f);
            _animator.Update(0f);
            return hips * Quaternion.Inverse(_hips.rotation) * transform.rotation;
        }

        // Dresses like the model, stands in its pose and goes on moving as it did.
        public void TakeFrom(ShownBodyMotion body) {
            Transform model = body.Model;
            CopyLook(model);
            Dictionary<string, Transform> source = BonesByName(model);
            for (int i = 1; i < _bones.Length; i++)
                if (source.TryGetValue(_bones[i].name, out Transform from))
                    _bones[i].SetLocalPositionAndRotation(from.localPosition, from.localRotation);

            if (source.TryGetValue(_hips.name, out Transform hips))
                _hips.rotation = hips.rotation;

            KeepShown(0f);
            _isFresh = true;
            // The turn of the hips is the turn of the whole figure.
            for (int i = 1; i < _bones.Length; i++)
                _speeds[i] = body.LocalSpeed(_bones[i].name);
        }

        // Every frame, once the pose is done: the next state eases out of it.
        public void KeepShown(float deltaTime) {
            for (int i = 0; i < _bones.Length; i++) {
                _bones[i].GetLocalPositionAndRotation(out Vector3 place, out Quaternion turn);
                _speeds[i] = BoneTurn.Speed(_shown[i], turn, deltaTime);
                _shown[i] = turn;
                _shownPlaces[i] = place;
            }
        }

        // The model takes this pose around its own hips, which stay where they are.
        public void GiveTo(Transform model) {
            Dictionary<string, Transform> target = BonesByName(model);
            foreach (Transform bone in _bones)
                if (target.TryGetValue(bone.name, out Transform to))
                    to.localRotation = bone.localRotation;

            if (target.TryGetValue(_hips.name, out Transform hips))
                hips.rotation = _hips.rotation;
        }

        public Transform HipsOf(Transform model) =>
            BonesByName(model)[_hips.name];

        // Plays the state from this share of it, easing out of the pose last shown.
        public void Show(int state, float blendSeconds, float fromShare = 0f) {
            _shown.CopyTo(_blendFrom, 0);
            _shownPlaces.CopyTo(_placesFrom, 0);
            _speeds.CopyTo(_blendSpeeds, 0);
            _isReaching = false;

            _animator.Play(state, 0, fromShare);
            _animator.Update(0f);
            _hipsHome = transform.InverseTransformPoint(_hips.position);
            _blendSeconds = blendSeconds;
            _blended = 0f;
            Blend(0f);
        }

        // Puts the figure so that the hips are at the point as the state began; what the clip moves them since stays.
        public void Place(Vector3 hips, Quaternion rotation) {
            transform.rotation = rotation;
            transform.position += hips - transform.TransformPoint(_hipsHome);
        }

        // The hips exactly at the point: the clip gives only the pose.
        public void PlaceHips(Vector3 hips, Quaternion rotation) {
            transform.rotation = rotation;
            transform.position += hips - _hips.position;
        }

        // The clip's ground at the point.
        public void Stand(Vector3 ground, Quaternion rotation) =>
            transform.SetPositionAndRotation(ground, rotation);

        // Every frame, after the animator.
        public void Blend(float deltaTime) {
            if (_blended >= _blendSeconds)
                return;

            if (_isFresh && deltaTime > 0f) {
                _isFresh = false;
                deltaTime = 0f;
            }

            _blended += deltaTime;
            float share = Mathf.SmoothStep(0f, 1f, _blended / _blendSeconds);
            for (int i = 0; i < _bones.Length; i++) {
                Quaternion from = BoneTurn.Carried(_blendSpeeds[i], _blended, CarrySeconds, CarryDegrees) * _blendFrom[i];
                _bones[i].localRotation = Quaternion.Slerp(from, _bones[i].localRotation, share);
                if (i > 0)
                    _bones[i].localPosition = Vector3.Lerp(_placesFrom[i], _homes[i], share);
            }
        }

        // Stretches the arms toward the point, over the animation; every frame, after the figure is placed.
        public void ReachFor(Vector3 point, float weight, float deltaTime) {
            float follow = _isReaching ? 1f - Mathf.Exp(-deltaTime / ReachFollowSeconds) : 0f;
            for (int i = 0; i < _upperArms.Length; i++) {
                Vector3 way = point - _upperArms[i].position;
                TurnTo(_upperArms[i], _forearms[i].position, way, weight, ref _reached[i * 2], follow);
                TurnTo(_forearms[i], _hands[i].position, way, weight, ref _reached[i * 2 + 1], follow);
            }

            _isReaching = true;
        }

        // Follows softly: as the point goes by, the shortest turn to it changes sides at once.
        private void TurnTo(Transform bone, Vector3 end, Vector3 way, float weight, ref Quaternion reached, float follow) {
            if (_isReaching == false)
                reached = bone.localRotation;

            Quaternion turn = Quaternion.FromToRotation(end - bone.position, way);
            bone.rotation = Quaternion.Slerp(Quaternion.identity, turn, weight) * bone.rotation;
            reached = Quaternion.Slerp(reached, bone.localRotation, follow);
            bone.localRotation = reached;
        }

        private void CopyLook(Transform model) {
            MaterialPropertyBlock block = new();
            foreach (Renderer source in model.GetComponentsInChildren<Renderer>(true)) {
                foreach (Renderer part in _renderers) {
                    if (part.name != source.name)
                        continue;

                    // The cap or the hat.
                    part.gameObject.SetActive(source.gameObject.activeSelf);
                    part.sharedMaterials = source.sharedMaterials;
                    for (int slot = 0; slot < part.sharedMaterials.Length; slot++) {
                        source.GetPropertyBlock(block, slot);
                        part.SetPropertyBlock(block, slot);
                    }
                }
            }
        }

        // No more clips: whoever takes the bones (the hips first) moves them from here on.
        public Transform[] StopClips() {
            _animator.enabled = false;
            return _bones;
        }

        // How far the bone goes on turning by itself since it was last shown.
        public Quaternion CarriedTurn(int bone, float seconds) =>
            BoneTurn.Carried(_speeds[bone], seconds, CarrySeconds, CarryDegrees);

        public static Dictionary<string, Transform> BonesByName(Transform model) {
            Dictionary<string, Transform> bones = new();
            foreach (Transform bone in model.GetComponentsInChildren<Transform>(true))
                bones.TryAdd(bone.name, bone);

            return bones;
        }
    }
}
