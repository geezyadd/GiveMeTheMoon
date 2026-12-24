using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Places {
    // The rocks of a place kept together while its spot is looked for. An island is one big ball.
    public sealed class DivePlaceGroup {
        public readonly IReadOnlyList<DivePlaceRock> Rocks;
        private readonly float _radius;

        // From the platform's middle.
        public Vector3 Position { get; set; }

        public DivePlaceGroup(IReadOnlyList<DivePlaceRock> rocks) {
            Rocks = rocks;
            _radius = DivePlaceBuilder.RadiusOf(rocks);
        }

        // The empty space to another place with this one at the given spot, edge to edge of their nearest rocks. Exact only
        // where it is under "enough": farther apart the balls round the two places tell it well.
        public float SpaceTo(DivePlaceGroup other, Vector3 spot, float enough) {
            float rough = Vector3.Distance(other.Position, spot) - other._radius - _radius;
            if (rough >= enough)
                return rough;

            float space = float.PositiveInfinity;
            foreach (DivePlaceRock theirs in other.Rocks) {
                Vector3 fromSpot = other.Position + theirs.Offset - spot;
                if (fromSpot.magnitude - theirs.Size * 0.5f - _radius >= Mathf.Min(space, enough))
                    continue;

                foreach (DivePlaceRock mine in Rocks)
                    space = Mathf.Min(space, Vector3.Distance(fromSpot, mine.Offset) - (theirs.Size + mine.Size) * 0.5f);
            }

            return Mathf.Min(space, Mathf.Max(rough, enough));
        }

        // From the field's empty middle to the nearest rock.
        public float SpaceToMiddle(Vector3 spot, float innerRadius) {
            float space = float.PositiveInfinity;
            foreach (DivePlaceRock rock in Rocks)
                space = Mathf.Min(space, (spot + rock.Offset).magnitude - rock.Size * 0.5f - innerRadius);
            return space;
        }

        public bool IsWithin(Vector3 spot, float outerRadius) {
            foreach (DivePlaceRock rock in Rocks)
                if ((spot + rock.Offset).sqrMagnitude > outerRadius * outerRadius)
                    return false;

            return true;
        }

        // Whether no more than this share of the rocks has something else in its way.
        public bool HasRoom(DiveFieldRocks field, Vector3 spot, float mostBlocked) {
            int blocked = 0;
            foreach (DivePlaceRock rock in Rocks) {
                if (field.IsFree(spot + rock.Offset, rock.Size * 0.5f + field.Configuration.MinGap))
                    continue;

                blocked++;
                if (blocked > mostBlocked * Rocks.Count)
                    return false;
            }

            return true;
        }
    }
}
