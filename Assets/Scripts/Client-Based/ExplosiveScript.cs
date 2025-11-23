using Mirror;
using UnityEngine;
using UnityEngine.Networking;

namespace Game {

    public class ExplodeScript : MonoBehaviourNetwork {
        public float delay = 3f;
        public float radius = 6f;
        public float force = 500f;
        public float damage = 50f;

        public GameObject explosionEffect;

        float countdown;
        bool detonate = false;
        bool hasExploded = false;
        // Start is called before the first frame update
        private void Start() {
            if (!networkView.IsMine)
                return;
            countdown = delay;
        }

        // Update is called once per frame
        private void Update() {
            if (!networkView.IsMine || !detonate)
                return;
            countdown -= Time.deltaTime;
            if (countdown <= 0f && !hasExploded) {
                networkView.RPC(nameof(Explode), RpcTarget.All);
                hasExploded = true;
            }
        }

        public void DetonateEvent() {
            detonate = true;
        }

        [RPC]
        public void Explode() {
            GameObject explosion = Network.Instantiate(explosionEffect, transform.position, Quaternion.identity);
            Collider[] colliders = Physics.OverlapSphere(transform.position, radius);

            foreach (Collider nearbyObject in colliders) {
                Rigidbody rb = nearbyObject.GetComponent<Rigidbody>();
                if (rb != null) {
                    rb.AddExplosionForce(force, transform.position, radius);
                }
                WeaponTarget weaponTarget = nearbyObject.GetComponent<WeaponTarget>();
                if (weaponTarget != null) {
                    weaponTarget.TakeDamage(damage);
                }
                Network.Destroy(gameObject);
            }
        }

        private void OnCollisionEnter(Collision collision) {
            if (collision == null)
                return;
            if (GetComponent<Rigidbody>().linearVelocity.magnitude > 10) {
                DetonateEvent();
            }
        }
    }
}