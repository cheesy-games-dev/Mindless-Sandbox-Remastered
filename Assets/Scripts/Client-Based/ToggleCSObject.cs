using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Networking;

public class ToggleLight : MonoBehaviour
{
    public InputActionProperty myActionProperty;
    public Light myLight;
    public bool toggled;
    public NetworkView view;
    private void Start() {
        myLight = GetComponent<Light>();
        if (!view.IsMine) {
            Destroy(myLight);
            Destroy(this);
        }
    }

    private void Update() {
        if (myActionProperty.action.WasPressedThisFrame() && view.IsMine) {
            toggled = !toggled;
            myLight.enabled = toggled;
        }
    }

}
