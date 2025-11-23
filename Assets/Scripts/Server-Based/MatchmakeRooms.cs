using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.Networking;

public class MatchmakeRooms : MonoBehaviour {

    public bool offlineMode = false;
    public string selectedMap;
    public string map;

    public void OnDisable() {
        if(!Network.IsConnected)
            Network.Disconnect();
    }

    public void updateMap(string map) {
        selectedMap = map;
    }

    public void MatchmakeRoom() {
        if(Network.IsConnected) return;
        Network.CreateRoom();
        if(Network.IsConnected){
            Invoke(nameof(LoadMapScene), 0.25f);
        }
        else{
            Invoke(nameof(LoadMapScene), 1f);
        }
    }

    private void LoadMapScene(){
        if(!Network.IsConnected){
            MatchmakeRoom();
            return;
        }
        Network.LoadLevel(map);
    }

    public void JoinRoom() {
        if (Mirror.NetworkManager.singleton.networkAddress != "") {
            Network.JoinRoom(Mirror.NetworkManager.singleton.networkAddress);
        }
    }

    public void OnDisconnected() {
        DisconnectToServer();
    }
    public void DisconnectToServer() {
        Network.Disconnect();
    }
    public void changeMatchmakeInput(string input) {
        Mirror.NetworkManager.singleton.networkAddress = input;
    }

    public void JoinCustomRoom(string roomCode) {
        Network.JoinRoom(roomCode);
    }

    private void Start() {
        updateMap("sb_playground");
    }
    private void LateUpdate() {
        Network.OfflineMode = offlineMode;
    }
}