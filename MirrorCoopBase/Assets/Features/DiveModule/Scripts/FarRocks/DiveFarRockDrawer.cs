using System.Collections.Generic;
using Features.DiveModule.Opening;
using Features.DiveModule.Veins;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.FarRocks {
    // Draws this peer's far rocks: every frame the ones the main camera sees are sorted by kind and LOD (DiveFarRockSorter),
    // and each such group goes to the GPU in one go. They look like their objects would, so a rock may turn into one in plain sight.
    public sealed class DiveFarRockDrawer : MonoBehaviour {
        // The view is taken before the camera's last move of the frame: a rock this far outside it is drawn too, a share
        // of its distance.
        private const float VIEW_MARGIN = 0.15f;
        private const int VIEW_PLANES = 6;
        // Read by GeologyFarView.hlsl.
        private static readonly int FAR_VIEW = Shader.PropertyToID("_DiveRockFarView");

        [SerializeField] private DiveAsteroidSpawner _spawner;
        [SerializeField] private DiveFieldReveal _reveal;

        private readonly Dictionary<(int sizeClass, int shape, int variant), int> _looks = new();
        private readonly List<DiveFarRockLook> _lookList = new();
        private readonly Plane[] _planes = new Plane[VIEW_PLANES];
        private NativeArray<float4> _viewPlanes;
        private DiveFarRockSorter _sorter;
        private DiveFarRockModel _model;
        private DiveAsteroidFieldConfiguration _configuration;
        private DiveFarRockLookBuilder _builder;

        [Inject]
        private void InjectDependencies(DiveFarRockModel model, DiveRockMaterials materials,
            DiveAsteroidFieldConfiguration configuration, DiveRockVeinConfiguration veinConfiguration) {
            _model = model;
            _sorter = new DiveFarRockSorter();
            _viewPlanes = new NativeArray<float4>(VIEW_PLANES, Allocator.Persistent);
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
            _sorter.Dispose();
            _viewPlanes.Dispose();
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

            _sorter.Sort(ViewOf(view, screenShare, shown));
            for (int look = 0; look < _lookList.Count; look++)
                Draw(look);
        }

        private DiveFarRockView ViewOf(Camera view, float screenShare, float shown) {
            GeometryUtility.CalculateFrustumPlanes(view, _planes);
            for (int i = 0; i < VIEW_PLANES; i++)
                _viewPlanes[i] = new float4(_planes[i].normal, _planes[i].distance);

            return new DiveFarRockView {
                Planes = _viewPlanes,
                Eye = view.transform.position,
                ScreenShare = screenShare,
                Shown = shown,
                Margin = VIEW_MARGIN
            };
        }

        private void Draw(int look) {
            for (int lod = 0; lod < _lookList[look].LeastHeights.Count; lod++) {
                (int first, int count) = _sorter.RangeOf(look, lod);
                if (count > 0)
                    _lookList[look].Draw(lod, _sorter.Gathered, first, count);
            }
        }

        private void OnSlotChanged(int slot) {
            if (_model.TryGet(slot, out DiveFarRock rock))
                _sorter.Set(slot, LookOf(rock), rock);
            else
                _sorter.Remove(slot);
        }

        private void OnCleared() =>
            _sorter.Clear();

        // The look's place in the list, the same as in the sorter.
        private int LookOf(in DiveFarRock rock) {
            DiveAsteroidSizeClass sizeClass = _configuration.SizeClasses[rock.SizeClassIndex];
            // Without veins every variant looks the same.
            var key = (rock.SizeClassIndex, rock.ShapeIndex, sizeClass.VeinCount > 0 ? rock.VeinVariant : 0);
            if (_looks.TryGetValue(key, out int look))
                return look;

            DiveFarRockLook built = _builder.Build(_spawner.ShapesOf(rock.SizeClassIndex)[rock.ShapeIndex], sizeClass, key.Item3);
            _lookList.Add(built);
            look = _sorter.AddLook(built.LeastHeights);
            _looks[key] = look;
            return look;
        }
    }
}
