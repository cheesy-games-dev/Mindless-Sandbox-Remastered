using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;

public class ChangeCamera : MonoBehaviour
{
    [SerializeField] private GameObject fpsCamera;
    [SerializeField] private GameObject tpsCamera;
    bool thirdPerson;

    public InputRefs refs;

    private void Start() {
        refs = GetComponentInParent<InputRefs>();
    }

    private void Update() {
        fpsCamera.SetActive(!thirdPerson);
        tpsCamera.SetActive(thirdPerson);
        tpsCamera.transform.position = fpsCamera.transform.position;
        tpsCamera.transform.eulerAngles = new Vector3(fpsCamera.transform.eulerAngles.x, fpsCamera.transform.eulerAngles.y, 0);
        if (refs.changeCameraInput.action.WasPressedThisFrame()) TogglePerspective(!thirdPerson);
    }

    public void TogglePerspective(bool toggleTPS) {
        thirdPerson = toggleTPS;
    }
}
