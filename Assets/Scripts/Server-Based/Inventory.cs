using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
namespace Game {
    public class Inventory : MonoBehaviourNetwork {
        [SerializeField] PlayerList playerList;

        private void Start() {
            playerList = FindAnyObjectByType<PlayerList>();
        }


        public void SwitchPrimaryWeapon(int selectedWeapon) {
            RPC("SwitchPrimaryWeapon", RpcTarget.All, selectedWeapon);
        }

        public void SwitchSecondaryWeapon(int selectedWeapon) {
            RPC("SwitchSecondaryWeapon", RpcTarget.All, selectedWeapon);
        }
    }
}