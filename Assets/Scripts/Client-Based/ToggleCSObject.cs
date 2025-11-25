using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Networking;

public class ToggleLight : MonoBehaviourNetwork
{
    public InputActionProperty myActionProperty;
    public Light myLight;
    public bool toggled;
    private void Start() {
        myLight = GetComponent<Light>();
        if (!IsMine) {
            Destroy(myLight);
            Destroy(this);
        }
    }

    private void Update() {
        if (myActionProperty.action.WasPressedThisFrame() && IsMine) {
            toggled = !toggled;
            myLight.enabled = toggled;
        }
    }

}
