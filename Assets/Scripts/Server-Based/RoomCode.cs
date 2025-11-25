using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Networking;
using Mirror;

public class RoomCode : MonoBehaviour
{
    public TMP_Text textComp;

    private void Start() {
        textComp = GetComponent<TextMeshPro>();
    }

    void Update() {
        if (textComp != null) {
            if (!Network.IsConnected) return;
            textComp.text = NetworkManager.singleton.networkAddress;
        }
    }
}
