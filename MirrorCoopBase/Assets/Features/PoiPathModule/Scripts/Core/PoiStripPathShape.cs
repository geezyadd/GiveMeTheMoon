using UnityEngine;

namespace Features.PoiPathModule.Core {
    // A straight path of strips: the start pad, then the strips one after another along z, then the finish pad, all
    // the same width. Forward only onto the next section, back onto any.
    public readonly struct PoiStripPathShape : IPoiPathShape {
        private readonly float _startLength;
        private readonly float _stripLength;
        private readonly int _stripCount;
        private readonly float _finishLength;
        private readonly float _halfWidth;
        private readonly float _zoneHeight;
        private readonly float _zoneDepth;

        public PoiStripPathShape(float startLength, float stripLength, int stripCount, float finishLength, float width, float zoneHeight,
                                 float zoneDepth) {
            _startLength = startLength;
            _stripLength = stripLength;
            _stripCount = stripCount;
            _finishLength = finishLength;
            _halfWidth = width * 0.5f;
            _zoneHeight = zoneHeight;
            _zoneDepth = zoneDepth;
        }

        public int FinishSection =>
            _stripCount + 1;

        private float TotalLength =>
            _startLength + _stripLength * _stripCount + _finishLength;

        public bool TryGetSection(Vector3 local, out int section, out float depthInside) {
            section = PoiPathSections.OUTSIDE;
            depthInside = 0f;
            if (IsOverFootprint(local) == false)
                return false;

            section = SectionAlong(local.z);
            float near = SectionStart(section);
            float far = near + SectionLength(section);
            float side = _halfWidth - Mathf.Abs(local.x);
            depthInside = Mathf.Min(Mathf.Min(local.z - near, far - local.z), side);
            return true;
        }

        public bool IsInZone(Vector3 local) =>
            IsOverFootprint(local) && local.y >= -_zoneDepth && local.y <= _zoneHeight;

        public bool CanStep(int from, int to) =>
            to <= from || to == from + 1;

        private bool IsOverFootprint(Vector3 local) =>
            Mathf.Abs(local.x) <= _halfWidth && local.z >= 0f && local.z <= TotalLength;

        private int SectionAlong(float along) {
            if (along < _startLength)
                return PoiPathSections.START;

            int strip = Mathf.FloorToInt((along - _startLength) / _stripLength);
            return strip >= _stripCount ? FinishSection : strip + 1;
        }

        private float SectionStart(int section) =>
            section == PoiPathSections.START ? 0f : _startLength + _stripLength * (section - 1);

        private float SectionLength(int section) {
            if (section == PoiPathSections.START)
                return _startLength;

            return section == FinishSection ? _finishLength : _stripLength;
        }
    }
}
