using System.Collections.Generic;
using Features.DiveModule.Opening;
using Features.DiveModule.Veins;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.FarRocks {
    // Draws this peer's far rocks: every frame it sorts the ones the main camera sees by kind and LOD, and each such
    // group goes to the GPU in one go. They look like their objects would, so a rock may turn into one in plain sight.
    public sealed class DiveFarRockDrawer : MonoBehaviour {
        // The view is taken before the camera's last move of the frame: a rock this far outside it is drawn too, a share
        // of its distance.
        private const float VIEW_MARGIN = 0.15f;
        private const int VIEW_PLANES = 6;
        // Read by GeologyFarView.hlsl.
        private static readonly int FAR_VIEW = Shader.PropertyToID("_DiveRockFarView");

        // What drawing needs of a slot's rock; no look: the slot is empty.
        private struct Drawn {
            public DiveFarRockLook Look;
            public Vector3 Position;
            public float Size;
            public Matrix4x4 Place;
        }

        [SerializeField] private DiveAsteroidSpawner _spawner;
        [SerializeField] private DiveFieldReveal _reveal;

        private readonly Dictionary<(int sizeClass, int shape, int variant), DiveFarRockLook> _looks = new();
        private readonly List<DiveFarRockLook> _lookList = new();
        private readonly Plane[] _planes = new Plane[VIEW_PLANES];
        private Drawn[] _drawn = System.Array.Empty<Drawn>();
        private DiveFarRockModel _model;
        private DiveAsteroidFieldConfiguration _configuration;
        private DiveFarRockLookBuilder _builder;

        [Inject]
        private void InjectDependencies(DiveFarRockModel model, DiveRockMaterials materials,
            DiveAsteroidFieldConfiguration configuration, DiveRockVeinConfiguration veinConfiguration) {
            _model = model;
            _configuration = configuration;
            _builder = new DiveFarRockLookBuilder(materials, configuration, veinConfiguration);
            _model.SlotChanged += OnSlotChanged;
            _model.Cleared += OnCleared;
            for (int slot = 0; slot < _model.SlotCount; slot++)
                OnSlotChanged(slot);
        }

        private void OnDestroy() {
            Shader.SetGlobalVector(FAR_VIEW, Vector4.zero);
            if (_model == null)
                return;

            _model.SlotChanged -= OnSlotChanged;
            _model.Cleared -= OnCleared;
        }

        private void LateUpdate() {
            Camera view = Camera.main;
            if (_model == null || view == null)
                return;

            float screenShare = DiveFarRockLodRule.ScreenShare(view.fieldOfView, QualitySettings.lodBias);
            Shader.SetGlobalVector(FAR_VIEW,
                new Vector4(screenShare, _configuration.FarRockMostFog, _configuration.FarRockVanishStart));
            float shown = _reveal.Share;
            if (_model.RockCount == 0 || shown <= 0f)
                return;

            GeometryUtility.CalculateFrustumPlanes(view, _planes);
            Vector3 eye = view.transform.position;
            Matrix4x4 shrink = Matrix4x4.Scale(Vector3.one * shown);
            int count = Mathf.Min(_model.SlotCount, _drawn.Length);
            for (int slot = 0; slot < count; slot++) {
                ref Drawn rock = ref _drawn[slot];
                if (rock.Look == null)
                    continue;

                float distance = Mathf.Max(Vector3.Distance(rock.Position, eye), 0.01f);
                if (IsInView(rock.Position, rock.Size + distance * VIEW_MARGIN))
                    rock.Look.Add(shown < 1f ? rock.Place * shrink : rock.Place, rock.Size * shown * screenShare / distance);
            }

            foreach (DiveFarRockLook look in _lookList)
                look.Draw();
        }

        private bool IsInView(Vector3 point, float radius) {
            for (int i = 0; i < VIEW_PLANES; i++)
                if (_planes[i].GetDistanceToPoint(point) < -radius)
                    return false;

            return true;
        }

        private void OnSlotChanged(int slot) {
            if (slot >= _drawn.Length)
                System.Array.Resize(ref _drawn, Mathf.Max(slot + 1, _drawn.Length * 2));

            _drawn[slot] = _model.TryGet(slot, out DiveFarRock rock)
                ? new Drawn {
                    Look = LookOf(rock),
                    Position = rock.Position,
                    Size = rock.Size,
                    Place = Matrix4x4.TRS(rock.Position, rock.Rotation, Vector3.one * rock.Size)
                }
                : default;
        }

        private void OnCleared() =>
            System.Array.Clear(_drawn, 0, _drawn.Length);

        private DiveFarRockLook LookOf(in DiveFarRock rock) {
            DiveAsteroidSizeClass sizeClass = _configuration.SizeClasses[rock.SizeClassIndex];
            // Without veins every variant looks the same.
            var key = (rock.SizeClassIndex, rock.ShapeIndex, sizeClass.VeinCount > 0 ? rock.VeinVariant : 0);
            if (_looks.TryGetValue(key, out DiveFarRockLook look))
                return look;

            look = _builder.Build(_spawner.ShapesOf(rock.SizeClassIndex)[rock.ShapeIndex], sizeClass, key.Item3);
            _looks[key] = look;
            _lookList.Add(look);
            return look;
        }
    }
}
