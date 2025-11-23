using UnityEngine;
using UnityEngine.Networking;

public class DestroyObject : MonoBehaviourNetwork
{
    [SerializeField] float timeUntilDeletion = 0;

    void Start()
    {
        Invoke(nameof(DeleteObject), timeUntilDeletion);
    }

    void DeleteObject() {
        Network.Destroy(networkView.gameObject);
    }
}
