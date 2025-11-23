using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Networking;
using Game;

[RequireComponent(typeof(NetworkView))]
public class GameManager : MonoBehaviourNetwork
{
    public float maxPoints;
    public TMP_Text maxPoint_TMP;

    public enum GameMode {
        Sandbox = 0,
        Deathmatch = 1,
    }

    public GameMode gameMode;

    public GameObject pointsUIElement;

    public SpawnMenu spawnMenu;

    public GameObject[] onlySandboxElements;

    public GameObject[] onlyDeathmatchElements;

    public GameObject[] hostPreJoinAndClientPreJoin;

    public UnityEvent gameEndEvent;

    public bool isStarted;

    public bool gameRunning;

    private AudioSource musicSource;

    public float maxTimer = 120f;

    public float timer = 120f;

    public static GameMode SelectedGameMode(){
        return FindFirstObjectByType<GameManager>().gameMode;
    }

    void Start()
    {
        NetworkView photonView = GetComponent<NetworkView>();
        if (!Exists(photonView))
        {
            photonView = gameObject.AddComponent<NetworkView>();
        }
        musicSource = GetComponent<AudioSource>();

        if (maxPoint_TMP != null) {
            maxPoint_TMP.text = maxPoints.ToString("0,000");
        }
        if (gameMode == GameMode.Sandbox) {
            musicSource.Stop();
            musicSource.enabled = false;
            isStarted = true;
            gameRunning = true;
            spawnMenu.enabled = true;
            hostPreJoinAndClientPreJoin[0].SetActive(false);
            hostPreJoinAndClientPreJoin[1].SetActive(true);
            pointsUIElement.SetActive(false);
            UIRefs.instance.spawnButton.interactable = true;
            for (int i = 0; i < onlySandboxElements.Length; i++) {
                onlySandboxElements[i].SetActive(true);
            }             
        }
        else if (gameMode != GameMode.Sandbox) {
            isStarted = false;
            musicSource.Play();
            musicSource.enabled = true;
            for (int i = 0; i < onlySandboxElements.Length; i++) {
                onlySandboxElements[i].SetActive(false);
            }
        }
        if(gameMode == GameMode.Deathmatch) {
            pointsUIElement.SetActive(true);
            spawnMenu.enabled = true;
            hostPreJoinAndClientPreJoin[0].SetActive(Network.IsHost);
            hostPreJoinAndClientPreJoin[1].SetActive(!Network.IsHost);
            if (Network.IsHost) {
                networkView.RequestOwnership();
            }
        }
        else if (gameMode != GameMode.Deathmatch) {
            for (int i = 0; i < onlyDeathmatchElements.Length; i++) {
                onlyDeathmatchElements[i].SetActive(false);
            }
        }
    }

    public void StartGame() {
        isStarted = true;
        UIRefs.instance.spawnButton.interactable = true;
        networkView.RPC("StartGameRPC", RpcTarget.All);
    }

    [RPC]
    void StartGameRPC() {
        isStarted = true;
        gameRunning = true;
        UIRefs.instance.spawnButton.interactable = true;
        timer = maxTimer;
    }

    [RPC]
    void EndGameRPC() {
        isStarted = false;
        gameRunning = false;
        UIRefs.instance.spawnButton.interactable = false;
        timer = maxTimer;
    }


    void EndGame() {
        Network.DestroyAll();
        PlayerList.instance.player = null;
        gameEndEvent.Invoke();
        Cursor.lockState = CursorLockMode.None;
    }

    public void ChangeMaxPoints(float value) {
        if (maxPoint_TMP != null) {
            networkView.RPC("ChangeMaxPointsRPC", RpcTarget.All, value);
        }
    }

    [RPC]
    public void ChangeMaxPointsRPC(float value) {
        maxPoints = Mathf.RoundToInt(value);
        maxPoint_TMP.text = maxPoints.ToString("0,000");
    }

    public void ChangeMaxTimer(float value) {
        if (maxPoint_TMP != null) {
            networkView.RPC(nameof(ChangeMaxTimerRPC), RpcTarget.All, value);
        }
    }

    [RPC]
    public void ChangeMaxTimerRPC(float value) {
        maxTimer = Mathf.RoundToInt(value);
        timer = maxTimer;
        maxPoint_TMP.text = maxPoints.ToString("0,000") + "/" + Mathf.RoundToInt(timer);
    }

    public override void OnSerialize(NetworkWriter writer, bool initialState) {
        if (Network.IsHost) {
            writer.Write(maxPoints);
            writer.Write(isStarted);
            writer.Write(gameRunning);
            writer.Write(UIRefs.instance.spawnButton.interactable);
            writer.Write(timer);
        }
        base.OnSerialize(writer, initialState);
    }

    public override void OnDeserialize(NetworkReader reader, bool initialState) {
        maxPoints = reader.Read<float>();
        isStarted = reader.Read<bool>();
        gameRunning = reader.Read<bool>();
        UIRefs.instance.spawnButton.interactable = reader.Read<bool>();
        timer = reader.Read<float>();
        base.OnDeserialize(reader, initialState);
    }

    public static bool Exists(Object @object)
    {
        return @object != null;
    }
    private void Update() {
        if (PreviewCamera.instance)
        {
            AudioListener aL = PreviewCamera.instance.GetComponent<AudioListener>();
            bool spawned = NetworkManager.LocalPlayerHasSpawned();

            if (Exists(aL))
            {
                aL.enabled = !spawned;
            }

        }
        if (gameMode == GameMode.Sandbox) {
            // Host Migration
            if (hostPreJoinAndClientPreJoin.Length > 0)
            {
                if (Exists(hostPreJoinAndClientPreJoin[0]))
                {
                    hostPreJoinAndClientPreJoin[0].SetActive(false);
                }
                if (Exists(hostPreJoinAndClientPreJoin[1]))
                {
                    hostPreJoinAndClientPreJoin[1].SetActive(true);
                }
            }
            if (Network.IsHost) {
                networkView.RequestOwnership();
            }
        }
        if(gameMode == GameMode.Deathmatch) {
            if (gameRunning) {
                if (Network.IsHost) {
                    timer -= Time.deltaTime;
                }
                maxPoint_TMP.text = maxPoints.ToString("0,000") + "/" + Mathf.RoundToInt(timer);
                if (timer <= 0) {
                    timer = 0;
                }
            }
            if ((PlayerList.instance.player.points >= maxPoints && gameRunning) || (timer <= 0)) {
                UIRefs.instance.gameEndText.GetComponent<Animator>().Play("Splash");
                UIRefs.instance.gameEndText.text = PlayerList.instance.Text_playerName.text + " " + "Wins";
                NetworkView view = GetComponent<NetworkView>();
                networkView.RPC("EndGameRPC", RpcTarget.All);
                Invoke(nameof(EndGame), 3.5f);
            }
            if (PlayerList.instance.player.points >= maxPoints / 1.25f) {
                AudioSource music = GetComponent<AudioSource>();
                music.pitch = 1.25f;
            }
            else {
                AudioSource music = GetComponent<AudioSource>();
                music.pitch = 1f;
            }
            // Host Migration
            hostPreJoinAndClientPreJoin[0].SetActive(Network.IsHost);
            hostPreJoinAndClientPreJoin[1].SetActive(!Network.IsHost);
            if (Network.IsHost) {
                networkView.RequestOwnership();
            }
        }
        Debug.ClearDeveloperConsole();
    }
}