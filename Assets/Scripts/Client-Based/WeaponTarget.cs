using Mirror;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Networking;
namespace Game {
    public class WeaponTarget : MonoBehaviourNetwork {
        [SyncVar] public float health = 50f;
        float maxHealth;
        [SerializeField]
        GameObject deathParticle;
        [SerializeField]
        GameObject deathObject;
        [SerializeField]
        UnityEvent DamageEvent;
        [SerializeField]
        UnityEvent DeathEvent;
        [SerializeField]
        UnityEvent RespawnEvent;

        [SerializeField]
        bool isPlayer = false;
        [SerializeField]
        bool canRespawn = false;
        [SerializeField]
        Transform[] defaultSpawnPoint;

        public bool isDead;

        private void Awake() {
            maxHealth = health;
            isDead = false;
            if (!networkView.IsMine && !isPlayer)
                return;
            try {
                defaultSpawnPoint = FindAnyObjectByType<NetworkManager>().spawnPoints;
            }
            catch (System.Exception e) {
                if (!isPlayer)
                    return;
                Debug.Log(e);
            }
        }

        private void Update() {
            if (networkView.IsMine && (isDead || health <= 0) && canRespawn) {
                networkView.RPC(nameof(RespawnRPC), RpcTarget.All);
            }
            if (health > maxHealth) {
                health = maxHealth;
            }
            else if (health < 0) {
                health = 0;
            }
            if (!GameManager.Exists(UIRefs.instance.respawnButton) && NetworkManager.LocalPlayerHasSpawned()) {
                try {
                    UIRefs.instance.respawnButton.onClick.AddListener(() => {
                        if (networkView.IsMine && canRespawn) {
                            networkView.RPC("SetDeathCounter", RpcTarget.All);
                            isDead = true;
                            networkView.RPC(nameof(RespawnRPC), RpcTarget.All);
                        }
                    });
                }
                catch (System.Exception e) {
                    if (!isPlayer)
                        return;
                    //Debug.Log(e);
                    error = e.ToString();
                }
            }
        }

        public string error = "none";

        [RPC]
        public void TeleportObject() {
            int x = Random.Range(0, defaultSpawnPoint.Length);
            GetComponent<Rigidbody>().position = defaultSpawnPoint[x].position;
            GetComponent<Rigidbody>().rotation = defaultSpawnPoint[x].rotation;
        }
        void RespawnTimer() {
            networkView.RPC(nameof(RespawnRPC), RpcTarget.All);
        }
        [RPC]
        void RespawnRPC() {
            isDead = false;
            health = maxHealth;
            Interactor interactor = GetComponent<Interactor>();
            if (interactor != null && interactor.isSeated) {
                interactor.isSeated = false;
            }
            networkView.RPC(nameof(TeleportObject), RpcTarget.All);
            health = maxHealth;
            TakeDamage(0);
            RespawnEvent.Invoke();
            isDead = false;
        }

        private void OnCollisionEnter(Collision collision) {
            if (!GameManager.Exists(collision.rigidbody))
                return;
            if (Mathf.Abs(collision.rigidbody.linearVelocity.magnitude) > 5) {
                if (collision.gameObject.GetComponent<Car>() != null || collision.gameObject.GetComponent<WeaponTarget>().isPlayer)
                    return;
                if (collision.rigidbody.mass >= 1) {
                    TakeDamage(Mathf.Abs(collision.rigidbody.mass) / 2.5f);
                }
            }
        }

        public void TakeDamage(float amount) {
            networkView.RPC("RPC_TakeDamage", RpcTarget.All, amount);
            if (isPlayer && networkView.IsMine)
                UIRefs.instance.healthBar.value = health;
            health -= amount;
            DamageEvent.Invoke();
            if (health <= 0 && !isDead) {
                isDead = true;
                health = 0;
                DeathEvent.Invoke();
                if (isPlayer) {
                    networkView.RPC("SetDeathCounter", RpcTarget.All);
                }
            }
        }

        [RPC]
        internal void RPC_TakeDamage(float damage) {
            if (!networkView.IsMine)
                return;
            health -= damage;
            DamageEvent.Invoke();
            if (health <= 0) {
                health = 0;
                DeathEvent.Invoke();
            }
            if (damage >= 0) {
                // Put Something Here Later
            }
            if (deathParticle != null) {
                Network.Instantiate(deathParticle.name, transform.position, Quaternion.identity);
            }
            if (isPlayer) {
                Rigidbody rb = GetComponent<Rigidbody>();
                rb.AddForce(-Vector3.forward * damage);
                if (damage <= 0) {
                    UIRefs.instance.damageVignette.GetComponent<Image>().color = new Color(0, 1, 0);
                }
                else {
                    UIRefs.instance.damageVignette.GetComponent<Image>().color = new Color(1, 0, 0);
                }
                UIRefs.instance.damageVignette.ResetTrigger("Damage");
                UIRefs.instance.damageVignette.SetTrigger("Damage");
                UIRefs.instance.healthBar.value = health;
            }
        }

        public void Delete() {
            if (deathParticle != null) {
                Network.Instantiate(deathParticle, transform.position, transform.rotation);
            }
            if (deathObject != null) {
                Network.Instantiate(deathObject, transform.position, transform.rotation);
            }
            Network.Destroy(gameObject);
        }

        public void SpawnDeathObject() {
            if (deathParticle != null) {
                Network.Instantiate(deathParticle, transform.position, transform.rotation);
            }
            if (deathObject != null) {
                Network.Instantiate(deathObject, transform.position, transform.rotation);
            }
        }
    }
}