using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputRefs", menuName = "Scriptable Objects/InputRefs")]
public class InputRefs : ScriptableObject
{
    public InputActionProperty moveInput;
    public InputActionProperty jumpInput;
    public InputActionProperty crouchInput;
    public InputActionProperty lookInput;
    public InputActionProperty shootInput;
    public InputActionProperty aimInput;
    public InputActionProperty reloadInput;
    public InputActionProperty grabInput;
    public InputActionProperty launchInput;
    public InputActionProperty rotateInput;
    public InputActionProperty noclipInput;
    public InputActionProperty changeCameraInput;
}
