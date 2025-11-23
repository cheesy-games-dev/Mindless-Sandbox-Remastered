using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using UnityEngine.Serialization;

namespace Game {
    public abstract class Gun : MonoBehaviourNetwork {
        public Animator holderAnimator;
        public InputRefs InputRefs;
        [Header("Values")]
        public float damage = 10f;
        public float tempDamage;
        public float fireRate = 15f;
        public float bulletSpreadAmount = 0.015f;
        public float tempSpread;
        public int bulletsShot = 1;
        public Camera playerCamera;
        public GameObject muzzleFlash;
        public GameObject impactEffect;
        public Transform bulletSpawn;
        public Transform target;
        public Transform myWeaponHolder;
        public bool auto = true;
        public bool aiming;
        public float tempfov;

        public Animator animator;
        public float fovMultiplier = 1.5f;
        public float spreadDivision = 2;
        public bool SetInsteadOfDivide = false;
        public float animationSpeed = 1;
        public float nextTimeToFire = 0f;
        public bool parentMuzzleFlash = true;
        public bool soundOnImpact;
        public AudioSource impactAudioSource;
        public Animator scoreAnimator;

        public float impactForce = 30f;

        // Ammo
        public int maxAmmo = 15;
        public int currentAmmo;
        public float reloadTime = 1f;
        private bool reloading = false;

        public virtual void OnDisable() {
            playerCamera.fieldOfView = tempfov;
            damage = tempDamage;
            bulletSpreadAmount = tempSpread;
            aiming = false;
        }
        public virtual void OnEnable() {
            reloading = false;
        }

        public virtual void Awake() {
            animator = GetComponent<Animator>();
            scoreAnimator = GameObject.FindGameObjectWithTag("scoreUI").GetComponent<Animator>();

            impactAudioSource = GetComponent<AudioSource>();
            tempSpread = bulletSpreadAmount;
            tempfov = 90;
            tempDamage = damage;
            aiming = false;
            if (animator != null) {
                animator.speed = animationSpeed;
            }
        }
        public virtual void Start() {
            currentAmmo = maxAmmo;
        }
        public virtual void LateUpdate() {
            holderAnimator.SetBool("Reload", reloading);
        }
        public virtual void Update() {
            if (!networkView.IsMine || Pause.IsPaused) {
                playerCamera.fieldOfView = tempfov;
                damage = tempDamage;
                bulletSpreadAmount = tempSpread;
                aiming = false;
                return;
            }
            if (InputRefs.aimInput != null) {
                if (InputRefs.aimInput.action.WasPressedThisFrame()) {
                    aiming = !aiming;
                }
                if (aiming) {
                    playerCamera.fieldOfView = tempfov / fovMultiplier;
                    damage = tempDamage + 1.5f;
                    if (SetInsteadOfDivide) {
                        bulletSpreadAmount = spreadDivision;
                    }
                    else {
                        bulletSpreadAmount = tempSpread / spreadDivision;
                    }
                }
                else {
                    playerCamera.fieldOfView = tempfov;
                    damage = tempDamage;
                    bulletSpreadAmount = tempSpread;
                }
            }
            if (reloading) {
                return;
            }
            if (currentAmmo <= 0 || (InputRefs.reloadInput.action.WasPressedThisFrame() && currentAmmo < maxAmmo)) {
                StartCoroutine(Reload());
                return;
            }
            if (auto) {
                if (InputRefs.shootInput.action.IsPressed() && Time.time >= nextTimeToFire) {
                    nextTimeToFire = Time.time + 1f / fireRate;
                    Shoot();
                }
            }
            else {
                if (InputRefs.shootInput.action.WasPressedThisFrame() && Time.time >= nextTimeToFire) {
                    nextTimeToFire = Time.time + 1f / fireRate;
                    Shoot();
                }
            }
            UIRefs.instance.ammoText.text = currentAmmo.ToString() + "/" + maxAmmo.ToString();
        }
        public virtual IEnumerator Reload() {
            Debug.Log("Reloading..");
            reloading = true;
            UIRefs.instance.ammoText.text = "Reloading...";
            yield return new WaitForSeconds(reloadTime);
            reloading = false;
            currentAmmo = maxAmmo;
        }
        public abstract void Shoot();
    }
}