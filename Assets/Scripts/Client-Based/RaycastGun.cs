using UnityEngine;
using UnityEngine.Networking;
namespace Game {
    public class RaycastGun : Gun {

        public float range = 100f;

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
                RaycastHit hit;
                Vector3 fwd = target.transform.forward;
                fwd = fwd + target.TransformDirection(new Vector3(UnityEngine.Random.Range(-bulletSpreadAmount, bulletSpreadAmount), UnityEngine.Random.Range(-bulletSpreadAmount, bulletSpreadAmount)));
                if (Physics.Raycast(target.position, fwd, out hit, range)) {
                    if (hit.collider != null) {
                        Debug.LogError(hit.transform.name);
                        Network.Instantiate(impactEffect.name, hit.point, Quaternion.LookRotation(hit.normal));
                        WeaponTarget weaponTarget = hit.transform.GetComponent<WeaponTarget>();
                        if (impactAudioSource != null) {
                            if (soundOnImpact) {
                                impactAudioSource.Play();
                            }
                        }
                        if (hit.rigidbody != null) {
                            hit.rigidbody.AddForce(-hit.normal * impactForce);
                        }
                        if (weaponTarget != null && damage != 0) {
                            weaponTarget.TakeDamage(damage);
                            if (weaponTarget.networkView.IsMine && weaponTarget.gameObject.name.Contains("Player")) {
                                Debug.Log("Friendly Fire");
                            }
                            else {
                                if (weaponTarget.health > 0) {
                                    networkView.RPC("GetPoints", RpcTarget.All, damage);
                                    UIRefs.instance.scoreText.text = "+" + damage.ToString();
                                    scoreAnimator.ResetTrigger("Score");
                                    scoreAnimator.Play("Idle", 0);
                                    scoreAnimator.SetTrigger("Score");
                                }
                                else {
                                    UIRefs.instance.scoreText.text = "Target Down!";
                                    scoreAnimator.ResetTrigger("Score");
                                    scoreAnimator.Play("Idle", 0);
                                    scoreAnimator.SetTrigger("Score");
                                }
                            }
                        }
                    }
                }
            }
            networkView.GetComponent<Rigidbody>().AddForce(-target.forward * impactForce * 1.5f);
        }

    }
}