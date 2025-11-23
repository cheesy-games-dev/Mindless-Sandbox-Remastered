using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class SetUsername : MonoBehaviour
{
    [SerializeField]
    TMP_InputField inputField;
    private void Awake() {
        if (PlayerPrefs.GetString("username") == "") {
            PlayerPrefs.SetString("username", "PLAYER" + Random.Range(0, 9999));
        }
        inputField = GetComponent<TMP_InputField>();
        inputField.text = PlayerPrefs.GetString("username");
    }
    public void ChangeUsername(string username) {
        username = username.ToUpper();
        if (username == "") {
            inputField.text = PlayerPrefs.GetString("username");
            return;
        }
        PlayerPrefs.SetString("username", username);
        Network.NickName = PlayerPrefs.GetString("username") + Random.Range(0, 9999);
    }
}
