using Mirror;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public class Interactable : MonoBehaviourNetwork {
    // Serialized
    [SerializeField]
    UnityEvent onPressedEvent;
    [SerializeField]
    UnityEvent onPerformedEvent;
    [SerializeField]
    UnityEvent onReleasedEvent;
    [SerializeField]
    UnityEvent ToggleOn;
    [SerializeField]
    UnityEvent ToggleOff;
    [SerializeField]
    bool isToggleInteractable;
    [SerializeField, SyncVar]
    public bool isToggled = false;

    void Start () {
    }

    [RPC]
    public void Pressed() {
        networkView.RequestOwnership();
        onPressedEvent.Invoke();
    }
    [RPC]
    public void Performed() {
        networkView.RequestOwnership();
        onPerformedEvent.Invoke();
        if (isToggleInteractable) {
            networkView.RPC("Toggle", RpcTarget.All);
        }
    }
    [RPC]
    public void Released() {
        networkView.RequestOwnership();
        onReleasedEvent.Invoke();
    }

    [RPC]
    public void Toggle() {
        networkView.RequestOwnership();
        if(networkView.IsMine) {
            isToggled = !isToggled;
        }
        if (isToggled) {
            ToggleOn.Invoke();
        }
        else {
            ToggleOff.Invoke();
        }
    }
}
