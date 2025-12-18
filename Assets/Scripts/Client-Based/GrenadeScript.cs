using UnityEngine;
using TMPro;
using Game;
public class GrenadeScript : MonoBehaviour
{
    public float delay = 3f;
    public float radius = 6f;
    public float force = 500f;
    public uint damage = 50;

    public GameObject explosionEffect;

    float countdown;
    bool hasExploded = false;
    Animator scoreAnimator;
    TMP_Text scoreText;

    // Start is called before the first frame update
    private void Start() {
        countdown  = delay;
        scoreAnimator = GameObject.FindGameObjectWithTag("scoreUI").GetComponent<Animator>();
        scoreText = GameObject.FindGameObjectWithTag("scoreUI").GetComponentInChildren<TMP_Text>();
    }

    // Update is called once per frame
    private void Update()
    {
        countdown -= Time.deltaTime;
        if (countdown <= 0f && !hasExploded) {
            Explode();
            hasExploded = true;
        }
    }

    public void Explode() {
        GameObject explosion = Instantiate(explosionEffect, transform.position, Quaternion.identity);
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider nearbyObject in colliders) {
            Rigidbody rb = nearbyObject.GetComponent<Rigidbody>();
            if (rb != null) {
                rb.AddExplosionForce(force, transform.position, radius);
            }

            IDamagable weaponTarget = nearbyObject.GetComponent<IDamagable>();
            if(weaponTarget != null) {
                weaponTarget.TakeHP(damage);           
            }
            Destroy(gameObject);
        }       
    }
}
