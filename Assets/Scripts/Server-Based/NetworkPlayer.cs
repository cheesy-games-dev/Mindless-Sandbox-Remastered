using Mirror;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using WrappedNetworking;

public class NetworkPlayer : NetworkBehaviour
{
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
    public NetworkView view;
    public TMP_Text NameText = null;
    public TMP_Text PointText = null;
    public TMP_Text DeathText = null;
    [SerializeField] GameObject[] deleteInSandbox;
    [SerializeField] GameObject[] deleteInDeathmatch;
    [SerializeField] PageSwitch primaryWeapon;
    [SerializeField] PageSwitch secondaryWeapon;

    private void Start() {
        view = GetComponent<NetworkView>();
        target = GetComponent<WeaponTarget>();
        gameManager = FindAnyObjectByType<GameManager>();
        NameText = GameObject.FindGameObjectWithTag("nameText").GetComponent<TMP_Text>();
        PointText = GameObject.FindGameObjectWithTag("pointText").GetComponent<TMP_Text>();
        DeathText = GameObject.FindGameObjectWithTag("deathText").GetComponent<TMP_Text>();
        Debug.Log(this.name + " " + "Player Count" + " " + NetworkServer.connections.Count);
        playerId = view.Owner.connectionId;
    }

    private void Update() {
        if(view.IsMine) {
            LocalPlayer = this;
            if(NameText != null) {
                NameText.text = (string)view.Owner.authenticationData;
                PointText.text = Mathf.RoundToInt(points).ToString();
                DeathText.text = deathCounter.ToString();
            }  
        }
        else {
            
        }
        if (target.health > 0) {
            if(!weaponPivot.parent.gameObject.activeSelf) {
                view.RPC("ActivateWeaponHolder", RpcTarget.All);
            }
        }
        if(gameManager.gameMode == GameManager.GameMode.Sandbox) {
            foreach(GameObject gO in deleteInSandbox) {
                Destroy(gO);
            }
        }
        else if(gameManager.gameMode == GameManager.GameMode.Deathmatch) {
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
        view.RPC("ActivateWeaponHolder", RpcTarget.All);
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
