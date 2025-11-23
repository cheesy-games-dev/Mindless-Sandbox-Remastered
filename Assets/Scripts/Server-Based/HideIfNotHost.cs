using UnityEngine;
using UnityEngine.Networking;

public class HideIfNotHost : MonoBehaviour
{
    private void Update() {
        if (!Network.IsHost) {
            gameObject.SetActive(false);
        }
    }
}
