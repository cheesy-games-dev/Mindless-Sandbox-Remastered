using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class ChatItem : MonoBehaviourNetwork
{
    public TMP_Text messenger_TMP;
    public TMP_Text message_TMP;

    public static string[] nonoWords = { 
        "Cock",
        "Dick",
        "Nigger",
        "Ass",
        "Sex",
        "Porn",
        "Hitler",
        "Nazi",
    }; 

    [RPC]
    public void ReceiveMessageServerRPC(string messenger, string message) {
        transform.SetParent(FindAnyObjectByType<ChatScript>().contentTransform, false);
        messenger_TMP.text = messenger;
        message_TMP.text = message;
        for (int i = 0; i < nonoWords.Length; i++) {
            if (message_TMP.text.Contains(nonoWords[i], System.StringComparison.OrdinalIgnoreCase)) {
                Network.Destroy(gameObject);
            }
        }
    }
}
