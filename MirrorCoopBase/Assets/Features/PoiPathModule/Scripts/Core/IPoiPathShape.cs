using UnityEngine;

namespace Features.PoiPathModule.Core {
    // The form of a path a player must walk from its start (strips of a bridge now, cells of a field later). Positions
    // are in the path's own axes: x across, y up from the floor, z along from the start's near edge. The start is
    // section 0 (PoiPathSections.START) and the finish the last one.
    public interface IPoiPathShape {
        public int FinishSection { get; }

        // The section under the position on the floor plane and how far inside it the position is from its nearest
        // border, m; false outside every section.
        public bool TryGetSection(Vector3 local, out int section, out float depthInside);

        // Inside the path's zone: over its sections, from a little under the floor up to the zone's height.
        public bool IsInZone(Vector3 local);

        // Whether a walker may go from one section straight to the other.
        public bool CanStep(int from, int to);
    }
}
