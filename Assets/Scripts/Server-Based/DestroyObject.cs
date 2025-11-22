using UnityEngine;
using WrappedNetworking;

public class DestroyObject : MonoBehaviour
{
    [SerializeField] float timeUntilDeletion = 0;
    NetworkView view;

    void Start()
    {
        view = GetComponent<NetworkView>();
        Invoke(nameof(DeleteObject), timeUntilDeletion);
    }

    void DeleteObject() {
        Network.Destroy(view.gameObject);
    }
}
