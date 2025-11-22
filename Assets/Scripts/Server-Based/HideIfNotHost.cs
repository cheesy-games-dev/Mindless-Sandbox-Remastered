using UnityEngine;
using WrappedNetworking;

public class HideIfNotHost : MonoBehaviour
{
    private void Update() {
        if (!Network.IsHost) {
            gameObject.SetActive(false);
        }
    }
}
