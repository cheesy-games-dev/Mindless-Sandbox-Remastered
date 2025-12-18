using UnityEngine;

namespace Game {
    public class ProjectileGun : Gun {
        public float forwardForce = 20, verticalForce = 0;
        public GameObject projectileObject;

        public override void Shoot() {
            if (animator != null) {
                animator.ResetTrigger("Shoot");
            }
            if (muzzleFlash != null) {
                GameObject muzzleFlashGO = Instantiate(muzzleFlash, bulletSpawn.position, bulletSpawn.rotation);
                if (parentMuzzleFlash) {
                    muzzleFlashGO.transform.parent = bulletSpawn.transform;
                }
            }
            if (animator != null) {
                animator.SetTrigger("Shoot");
            }
            currentAmmo--;
            for (int x = 0; x < bulletsShot; x++) {
                GameObject projectile = Instantiate(projectileObject, bulletSpawn.position, bulletSpawn.rotation);
                projectile.BroadcastMessage("RequestOwnership");
                projectile.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward * forwardForce, ForceMode.Impulse);
                projectile.GetComponent<Rigidbody>().AddForce(Vector3.up * verticalForce, ForceMode.Impulse);
            }

            GetComponentInParent<PlayerMovement>().rb.AddForce(-target.forward * impactForce * 1.5f);
        }
    }
}