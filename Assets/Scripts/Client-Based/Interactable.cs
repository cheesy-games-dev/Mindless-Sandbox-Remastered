using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public class Interactable : MonoBehaviour {
    public UnityEvent onInteract;
    public UnityEvent onRelease;

    public bool Interacting {
        get; protected set;
    }
    public void Pressed() {
        Interacting = true;
        onInteract.Invoke();
    }
    public void Released() {
        Interacting = false;
        onRelease.Invoke();
    }
}
