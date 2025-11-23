using Mirror;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
namespace Game {
    public class NetworkPlayer : MonoBehaviourNetwork {
        public static NetworkPlayer LocalPlayer {
            get; set;
        }
        public static Dictionary<int, NetworkPlayer> Players {
            get; set;
        } = new();
        public int playerId;
        public GameObject weaponHolder;
        public Transform weaponPivot;
        [SyncVar] public float points;
        public int deathCounter = 0;
        public GameManager gameManager;
        public WeaponTarget target;

        public PlayerMovement movement;
        public InputManager input;
        public Interactor interactor;

        [SerializeField] GameObject[] deleteInSandbox;
        [SerializeField] GameObject[] deleteInDeathmatch;
        [SerializeField] PageSwitch primaryWeapon;
        [SerializeField] PageSwitch secondaryWeapon;

        private void Start() {
            target = GetComponent<WeaponTarget>();
            gameManager = FindAnyObjectByType<GameManager>();
            Debug.Log(this.name + " " + "Player Count" + " " + NetworkServer.connections.Count);
            playerId = networkView.Owner.connectionId;
        }

        private void Update() {
            if (networkView.IsMine) {
                LocalPlayer = this;
                UIRefs.instance.NameText.text = Network.NickName;
                UIRefs.instance.PointText.text = Mathf.RoundToInt(points).ToString();
                UIRefs.instance.DeathText.text = deathCounter.ToString();
            }
            if (target.health > 0) {
                if (!weaponPivot.parent.gameObject.activeSelf) {
                    networkView.RPC("ActivateWeaponHolder", RpcTarget.All);
                }
            }
            if (gameManager.gameMode == GameManager.GameMode.Sandbox) {
                foreach (GameObject gO in deleteInSandbox) {
                    Destroy(gO);
                }
            }
            else if (gameManager.gameMode == GameManager.GameMode.Deathmatch) {
                foreach (GameObject gO in deleteInDeathmatch) {
                    Destroy(gO);
                }
            }
        }
        [RPC]
        void ActivateWeaponHolder() {
            weaponHolder.SetActive(true);
        }

        [RPC]
        void SelectWeapon(int selectedWeapon) {
            int i = 0;
            weaponPivot.parent.gameObject.SetActive(true);
            networkView.RPC("ActivateWeaponHolder", RpcTarget.All);
            foreach (Transform weapon in weaponPivot) {
                if (i == selectedWeapon) {
                    weapon.gameObject.SetActive(true);
                }
                else {
                    weapon.gameObject.SetActive(false);
                }
                i++;
            }
        }
        [RPC]
        public void SwitchPrimaryWeapon(int selectedPrimary) {
            primaryWeapon.SwitchCategory(selectedPrimary);
        }

        [RPC]
        public void SwitchSecondaryWeapon(int selectedSecondary) {
            secondaryWeapon.SwitchCategory(selectedSecondary);
        }

        [RPC]
        void GetPoints(float amount) {
            points += amount;
            points = Mathf.RoundToInt(points);
        }

        [RPC]
        void SetDeathCounter() {
            deathCounter += 1;
        }
    }
}