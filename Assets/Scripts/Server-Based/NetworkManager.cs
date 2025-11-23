using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;

public class NetworkManager : MonoBehaviour
{
    public Transform playerList;

    public GameObject playerPrefab;

    public GameObject[] disableInOfflineMode;

    public Transform defaultSpawnPoint;

    public Transform[] spawnPoints;

    public string currentRoomCode;

    public bool hasSpawned;

    void Start() {
        Cursor.lockState = CursorLockMode.None;

        defaultSpawnPoint = GameObject.FindGameObjectWithTag("DefaultSpawn").GetComponent<Transform>();
        spawnPoints = defaultSpawnPoint.gameObject.GetComponentsInChildren<Transform>();

        //Debug.Log(PhotonNetwork.CurrentRoom.Name.ToString());
    }

    public void CopyRoomCodeToClipboard() {
        TextEditor textEditor = new TextEditor();
        textEditor.text = currentRoomCode;
        textEditor.SelectAll();
        textEditor.Copy();
    }

    public void SpawnPlayer() {
        GameManager gameManager = GetComponent<GameManager>();
        if (!gameManager.isStarted) return;
        int spawnPoint = Random.Range(0, spawnPoints.Length);
        Vector3 spawnPosition = spawnPoints[spawnPoint].position;
        Network.Instantiate(this.playerPrefab.name, spawnPosition, Quaternion.Euler(0, spawnPoints[spawnPoint].rotation.y, 0));
        Cursor.lockState = CursorLockMode.Locked;
        if (Network.OfflineMode) {
            foreach (GameObject gameObject in disableInOfflineMode) {
                gameObject.SetActive(false);
            }
        }
        hasSpawned = true;
    }

    private void Update() {
        if (!Network.IsConnected)
            return;
        NetworkPlayer[] playerObjects = NetworkPlayer.Players.Values.ToArray();
        for (int i = 0; i < playerObjects.Length; i++) {
            playerObjects[i].transform.SetParent(playerList);
        }
    }

    public void Disconnect() {
        Network.Disconnect();
    }

    public static bool LocalPlayerHasSpawned()
    {
        return FindAnyObjectByType<NetworkManager>().hasSpawned;
    }

}
