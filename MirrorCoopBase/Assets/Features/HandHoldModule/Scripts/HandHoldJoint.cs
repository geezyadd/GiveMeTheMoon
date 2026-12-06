using UnityEngine;
using Zenject;

namespace Features.HandHoldModule {
    // On every peer: while this player leads a grip and this peer simulates both bodies (both ragdolls awake), their
    // chest limbs are tied by a local joint with a soft linear limit; its rest length is the chest distance at the
    // grip, clamped. The joint goes when the grip ends, either body stops being simulated or the chests get farther
    // apart than the break distance (a teleport must not yank the other body along). Runs after PlayerRagdollBody has
    // woken or put to sleep the ragdoll this frame.
    public sealed class HandHoldJoint : MonoBehaviour {
        [SerializeField] private PlayerHandHold _handHold;

        private HandHoldConfiguration _handHoldConfiguration;
        private ConfigurableJoint _joint;
        private Rigidbody _jointPartnerBody;

        [Inject]
        private void InjectDependencies(HandHoldConfiguration handHoldConfiguration) =>
            _handHoldConfiguration = handHoldConfiguration;

        private void OnDisable() =>
            RemoveJoint();

        private void Update() {
            if (TryGetPartnerBody(out Rigidbody partnerBody) == false) {
                RemoveJoint();
                return;
            }

            bool isJointCurrent = _joint != null && _jointPartnerBody == partnerBody && _joint.connectedBody == partnerBody;
            if (isJointCurrent)
                return;

            RemoveJoint();
            CreateJoint(partnerBody);
        }

        private bool TryGetPartnerBody(out Rigidbody partnerBody) {
            partnerBody = null;
            if (_handHold.IsPairLead == false || _handHold.TryGetPartner(out PlayerHandHold partner) == false)
                return false;

            bool areBothSimulated = _handHold.IsBodyAwake && partner.IsBodyAwake;
            if (areBothSimulated == false || partner.Chest == null || _handHold.Chest == null)
                return false;

            partnerBody = partner.Chest.Rigidbody;
            float distance = Vector3.Distance(_handHold.Chest.Rigidbody.position, partnerBody.position);
            return distance <= _handHoldConfiguration.BreakDistance;
        }

        private void CreateJoint(Rigidbody partnerBody) {
            Rigidbody ownBody = _handHold.Chest.Rigidbody;
            float restDistance = Mathf.Clamp(Vector3.Distance(ownBody.position, partnerBody.position),
                _handHoldConfiguration.MinRestDistance, _handHoldConfiguration.MaxRestDistance);
            _joint = ownBody.gameObject.AddComponent<ConfigurableJoint>();
            _jointPartnerBody = partnerBody;
            _joint.autoConfigureConnectedAnchor = false;
            _joint.connectedBody = partnerBody;
            _joint.anchor = Vector3.zero;
            _joint.connectedAnchor = Vector3.zero;
            _joint.enableCollision = true;
            _joint.xMotion = ConfigurableJointMotion.Limited;
            _joint.yMotion = ConfigurableJointMotion.Limited;
            _joint.zMotion = ConfigurableJointMotion.Limited;
            _joint.angularXMotion = ConfigurableJointMotion.Free;
            _joint.angularYMotion = ConfigurableJointMotion.Free;
            _joint.angularZMotion = ConfigurableJointMotion.Free;
            _joint.linearLimit = new SoftJointLimit { limit = restDistance };
            _joint.linearLimitSpring = new SoftJointLimitSpring {
                spring = _handHoldConfiguration.LimitSpring,
                damper = _handHoldConfiguration.LimitDamper
            };
        }

        private void RemoveJoint() {
            if (_joint != null)
                Destroy(_joint);
            _joint = null;
            _jointPartnerBody = null;
        }
    }
}
