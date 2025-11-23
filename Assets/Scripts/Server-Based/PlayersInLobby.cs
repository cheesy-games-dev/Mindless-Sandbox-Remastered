using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class PlayersInLobby : MonoBehaviour
{
    public int playersIndex;
    public NetworkConnectionToClient[] playersObject;
    public TMP_Text playersUi;
    bool readyToUpdate;
    private void Start() {
        readyToUpdate = true;
        playersIndex = 1;
        playersUi.text = playersIndex.ToString();
        if (Network.OfflineMode) {
            Destroy(gameObject);
        }
    }

    private void Update() {
        if (readyToUpdate) {
            readyToUpdate=false;
            playersObject = Network.PlayerList;
            playersIndex = playersObject.Length;
            playersUi.text = playersIndex.ToString();
            Invoke(nameof(ResetReadyToUpdate), 0.5f);
        } 
    }

    private void ResetReadyToUpdate() {
        readyToUpdate = true;
    }
}
