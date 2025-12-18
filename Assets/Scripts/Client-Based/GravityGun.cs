using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game {

    public class GravityGun : Gun {
        public float maxDistance = 5;
        public Transform rayOrigin;
        public ConfigurableJoint joint;
        public float jointOffset = 0.3f;
        public float followForce = 1000f;
        public float launchForce = 300f;
        public LineRenderer lineRenderer;
        public override void Shoot() {
            Rigidbody body = null;
            if (!joint) {
                var hasHit = Physics.Raycast(rayOrigin.position, rayOrigin.forward, out var hit, maxDistance, -1, QueryTriggerInteraction.Ignore);
                if (!hasHit || !hit.rigidbody) {
                    return;
                }
                body = hit.rigidbody;
            }
            else { 
                body = joint.connectedBody;
                Drop();
            }
            body.AddForce(rayOrigin.forward * launchForce);
        }

        public void GG_Action() {
            if (joint)
                Drop();
            else
                Attach();
        }

        private void Attach() {
            var hasHit = Physics.Raycast(rayOrigin.position, rayOrigin.forward, out var hit, maxDistance, -1, QueryTriggerInteraction.Ignore);
            if (!hasHit || !hit.rigidbody) {
                return;
            }
            joint = hit.rigidbody.gameObject.AddComponent<ConfigurableJoint>();
            joint.xDrive = new() {
                positionSpring = followForce
            };
            joint.yDrive = new() {
                positionSpring = followForce
            };
            joint.zDrive = new() {
                positionSpring = followForce
            };
        }

        private void Drop() {
            Destroy(joint);
        }

        public override void Update() {
            base.Update();
            if (InputRefs.aimInput.action.WasCompletedThisFrame()) {
                GG_Action();
            }
            if (joint)
                joint.targetPosition = rayOrigin.position + (rayOrigin.forward * jointOffset);
            if (lineRenderer) {
                lineRenderer.SetPosition(0, rayOrigin.position);
                lineRenderer.SetPosition(1, rayOrigin.position);
            }
        }
    }
}