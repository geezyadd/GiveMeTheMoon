using UnityEngine;

namespace Features.PlaneModule {
    // The fuselage in pieces, put in the plane's place as it blows up: they fly apart along it and on with its speed.
    public sealed class PlaneWreck : MonoBehaviour {
        private const float SideShare = 0.6f;

        [SerializeField] private PlaneDebris[] _pieces;

        public void Scatter(Vector3 planeVelocity, PlaneBurstSettings burst, PlaneDamageSettings damage, PlaneDissolveSettings dissolve,
            LayerMask solid) {
            foreach (PlaneDebris piece in _pieces) {
                Vector3 along = Vector3.Project(piece.Center - transform.position, transform.forward).normalized;
                Vector3 thrown = (along + Random.insideUnitSphere * SideShare) * burst.WreckThrowSpeed;
                Vector3 tumble = Random.onUnitSphere * burst.WreckTumbleDegrees;
                PlaneDebrisMotion motion = new(planeVelocity * damage.BurstSpeedShare + thrown, tumble, damage.BurstSlowDown, solid);
                piece.Fly(motion, new PlaneBurstPace(burst), damage.WingSeconds, dissolve);
            }

            Destroy(gameObject);
        }
    }
}
