using UnityEngine;

namespace Game {

    public class ExplodeScript : MonoBehaviour {
        public float delay = 3f;
        public float radius = 6f;
        public float force = 500f;
        public uint damage = 50;

        public GameObject explosionEffect;

        float countdown;
        bool detonate = false;
        bool hasExploded = false;
        // Start is called before the first frame update
        private void Start() {
            countdown = delay;
        }

        // Update is called once per frame
        private void Update() {
            countdown -= Time.deltaTime;
            if (countdown <= 0f && !hasExploded) {
                Explode();
                hasExploded = true;
            }
        }

        public void DetonateEvent() {
            detonate = true;
        }

        public void Explode() {
            GameObject explosion = Instantiate(explosionEffect, transform.position, Quaternion.identity);
            Collider[] colliders = Physics.OverlapSphere(transform.position, radius);

            foreach (Collider nearbyObject in colliders) {
                Rigidbody rb = nearbyObject.GetComponent<Rigidbody>();
                if (rb != null) {
                    rb.AddExplosionForce(force, transform.position, radius);
                }
                var damagable = nearbyObject.GetComponent<IDamagable>();
                if (damagable != null) {
                    damagable.TakeHP(damage);
                }
                Destroy(gameObject);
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