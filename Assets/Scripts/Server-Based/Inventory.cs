using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WrappedNetworking;

public class Inventory : MonoBehaviour
{
    [SerializeField] NetworkView view;
    [SerializeField] PlayerList playerList;

    private void Start() {
        playerList = FindAnyObjectByType<PlayerList>();
    }

    private void Update() {
        view = NetworkPlayer.LocalPlayer.view;

    }

    public void SwitchPrimaryWeapon(int selectedWeapon) {
        view.RPC("SwitchPrimaryWeapon", RpcTarget.All, selectedWeapon);
    }

    public void SwitchSecondaryWeapon(int selectedWeapon) {
        view.RPC("SwitchSecondaryWeapon", RpcTarget.All, selectedWeapon);
    }
}
