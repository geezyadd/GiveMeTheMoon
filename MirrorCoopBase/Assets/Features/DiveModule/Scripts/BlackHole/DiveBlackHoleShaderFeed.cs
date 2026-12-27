using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.BlackHole {
    // Tells BlackHole.shader about every hole open on this peer, so that each one also shows those behind it.
    public sealed class DiveBlackHoleShaderFeed {
        // The same number as MAX_HOLES in the shader; a hole past it is not drawn.
        public const int MAX_HOLES = 8;
        private const int NO_INDEX = -1;

        private static readonly int _countId = Shader.PropertyToID("_DiveHoleCount");
        private static readonly int _sphereId = Shader.PropertyToID("_DiveHoleSphere");
        private static readonly int _axisId = Shader.PropertyToID("_DiveHoleAxis");
        private static readonly int _stageId = Shader.PropertyToID("_DiveHoleStage");
        private static readonly int _ringId = Shader.PropertyToID("_DiveHoleRing");

        private readonly List<DiveBlackHoleView> _views = new();
        private readonly Vector4[] _spheres = new Vector4[MAX_HOLES];
        private readonly Vector4[] _axes = new Vector4[MAX_HOLES];
        private readonly Vector4[] _stages = new Vector4[MAX_HOLES];
        private readonly Vector4[] _rings = new Vector4[MAX_HOLES];

        public void Add(DiveBlackHoleView view) =>
            _views.Add(view);

        // Once a frame, after the views have moved on; closed holes have destroyed themselves.
        public void Push() {
            if (_views.Count == 0)
                return;

            _views.RemoveAll(view => view == null);
            int count = Mathf.Min(_views.Count, MAX_HOLES);
            for (int i = 0; i < _views.Count; i++) {
                _views[i].SetHoleIndex(i < MAX_HOLES ? i : NO_INDEX);
                if (i < MAX_HOLES)
                    Write(i, _views[i]);
            }

            Shader.SetGlobalInt(_countId, count);
            Shader.SetGlobalVectorArray(_sphereId, _spheres);
            Shader.SetGlobalVectorArray(_axisId, _axes);
            Shader.SetGlobalVectorArray(_stageId, _stages);
            Shader.SetGlobalVectorArray(_ringId, _rings);
        }

        private void Write(int index, DiveBlackHoleView view) {
            Transform hole = view.Hole;
            Vector3 axis = hole.up;
            DiveBlackHoleLook look = view.Look;
            // The mesh is 1 m across.
            Vector4 sphere = hole.position;
            sphere.w = 0.5f * hole.lossyScale.x;
            _spheres[index] = sphere;
            _axes[index] = new Vector4(axis.x, axis.y, axis.z, view.Phase);
            _stages[index] = new Vector4(look.Core, look.Disc, look.Lens, look.Flash);
            _rings[index] = new Vector4(look.Ring, look.RingLight, view.IsClosing ? 1f : -1f, 0f);
        }
    }
}
