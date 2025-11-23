using UnityEngine;
using UnityEngine.Networking;

public class ChatScript : MonoBehaviour
{
    public ChatItem chatItem;
    public Transform contentTransform;
    public bool canMessage = true;

    public void Start() {
        canMessage = true;
    }

    public void SendMessageToServer(string message) {
        if (!canMessage && message == "") return;
        canMessage = false;
        for (int i = 0; i < ChatItem.nonoWords.Length; i++) {
            if (message.Contains(ChatItem.nonoWords[i], System.StringComparison.OrdinalIgnoreCase)) {
                return;
            }
        }
        GameObject chatItemObject = Network.Instantiate(chatItem.name, Vector3.zero, Quaternion.identity);
        chatItemObject.GetComponent<NetworkView>().RPC(nameof(chatItem.ReceiveMessageServerRPC), RpcTarget.All, Network.NickName, message);
        Invoke(nameof(Cooldown), 5f);
    }

    void Cooldown() {
        canMessage = true;
    }
}
