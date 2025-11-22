using Mirror;
using UnityEngine;
using UnityEngine.Events;
using WrappedNetworking;

public class Interactable : NetworkBehaviour {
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
    [SerializeField]
    public bool isToggled = false;
    // Not Serialized
    NetworkView view;

    void Start () {
        view = GetComponentInParent<NetworkView>();
    }

    [RPC]
    public void Pressed() {
        view.RequestOwnership();
        onPressedEvent.Invoke();
    }
    [RPC]
    public void Performed() {
        view.RequestOwnership();
        onPerformedEvent.Invoke();
        if (isToggleInteractable) {
            view.RPC("Toggle", RpcTarget.All);
        }
    }
    [RPC]
    public void Released() {
        view.RequestOwnership();
        onReleasedEvent.Invoke();
    }

    [RPC]
    public void Toggle() {
        view.RequestOwnership();
        if(view.IsMine) {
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
