using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class Bullet : MonoBehaviour
{
    public float damage = 0;

    public void SetDamage(float amount) {
        damage = amount;
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.tag == "IgnoreBullet") return;
        Destroy(gameObject);
    }
}
