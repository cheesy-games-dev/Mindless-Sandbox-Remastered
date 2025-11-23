using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    public static bool IsPaused;
    [SerializeField] private GameObject menu;
    [SerializeField] private Button backToGameBtn;
    [SerializeField] private InputActionProperty pauseInput;
    [SerializeField] private EventSystem eventSystem;

    // Start is called before the first frame update
    void Start()
    {
        backToGameBtn.onClick.AddListener(() => {
            ToggleMenu(true);
        });
        menu.SetActive(false);
        IsPaused = false;
    }

    // Update is called once per frame
    void Update()
    {
        menu.SetActive(IsPaused);
        if(pauseInput.action.WasPressedThisFrame()) {
            ToggleMenu(false);
        }
    }

    public void ToggleMenu(bool backToGame) {
        if(backToGame) {
            IsPaused = false;
        }
        else {
            IsPaused = !IsPaused;
        }
        if (IsPaused) {
            eventSystem.SetSelectedGameObject(backToGameBtn.gameObject);
            Cursor.lockState = CursorLockMode.None;
        }
        else {
            Cursor.lockState = CursorLockMode.Locked;
        }
        if (eventSystem == null) {
            eventSystem = FindAnyObjectByType<EventSystem>();
        }
    }
}
