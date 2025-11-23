using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Networking;

public class RoomCode : MonoBehaviour
{
    public TMP_Text textComp;
    NetworkManager networkManager;

    private void Start() {
        textComp = GetComponent<TextMeshPro>();
        networkManager = FindAnyObjectByType<NetworkManager>();
    }

    void Update() {
        if (textComp != null) {
            if (!Network.IsConnected) return;
            textComp.text = networkManager.currentRoomCode;
        }
    }
}
