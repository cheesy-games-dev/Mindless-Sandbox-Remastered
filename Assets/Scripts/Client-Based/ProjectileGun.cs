using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using Mirror;
namespace Game {
    public class ProjectileGun : Gun {
        public float forwardForce = 20, verticalForce = 0;
        public NetworkIdentity projectileObject;

        public override void Shoot() {
            if (animator != null) {
                animator.ResetTrigger("Shoot");
            }
            if (muzzleFlash != null) {
                GameObject muzzleFlashGO = Network.Instantiate(muzzleFlash, bulletSpawn.position, bulletSpawn.rotation);
                if (parentMuzzleFlash) {
                    muzzleFlashGO.transform.parent = bulletSpawn.transform;
                }
            }
            if (animator != null) {
                animator.SetTrigger("Shoot");
            }
            currentAmmo--;
            for (int x = 0; x < bulletsShot; x++) {
                GameObject projectile = Network.Instantiate(projectileObject.name, bulletSpawn.position, bulletSpawn.rotation);
                projectile.BroadcastMessage("RequestOwnership");
                projectile.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward * forwardForce, ForceMode.Impulse);
                projectile.GetComponent<Rigidbody>().AddForce(Vector3.up * verticalForce, ForceMode.Impulse);
            }

            netIdentity.GetComponent<Rigidbody>().AddForce(-target.forward * impactForce * 1.5f);
        }
    }
}