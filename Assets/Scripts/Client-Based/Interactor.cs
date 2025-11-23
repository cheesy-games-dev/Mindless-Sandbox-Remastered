using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
namespace Game {
    public class Interactor : MonoBehaviourNetwork {
        [SerializeField]
        InputActionProperty specialInput;
        [SerializeField]
        InputActionProperty interactInput;
        [SerializeField]
        Transform target;
        [SerializeField]
        GameObject interactionUI;
        public bool isSeated;
        NetworkPlayer networkPlayer;
        Car car;

        private void Start() {
            isSeated = false;
            networkPlayer = GetComponent<NetworkPlayer>();
            interactionUI = GameObject.FindGameObjectWithTag("interactionUI");
        }

        private void Update() {
            if (!networkView.IsMine)
                return;
            BasicInteractor();
            CarInteractor();
            InteractionUI();
        }

        void BasicInteractor() {
            if (Physics.Raycast(target.position, target.forward, out RaycastHit hit, 5f)) {
                NetworkView interactableView = hit.transform.gameObject.GetComponent<NetworkView>();
                Interactable interactable = hit.transform.gameObject.GetComponent<Interactable>();
                if (interactable != null) {
                    if (interactInput.action.WasPressedThisFrame()) {
                        Debug.Log("WasPressedThisFrame");
                        interactableView.RequestOwnership();
                        interactableView.RPC("Pressed", RpcTarget.All);
                    }
                    if (interactInput.action.WasPerformedThisFrame()) {
                        Debug.Log("WasPerformedThisFrame");
                        interactableView.RequestOwnership();
                        interactableView.RPC("Performed", RpcTarget.All);
                    }
                    if (interactInput.action.WasReleasedThisFrame()) {
                        Debug.Log("WasReleasedThisFrame");
                        interactableView.RequestOwnership();
                        interactableView.RPC("Released", RpcTarget.All);
                    }
                }
            }
        }

        void CarInteractor() {
            if (Physics.Raycast(target.position, target.forward, out RaycastHit hit, 5f) && interactInput.action.WasPerformedThisFrame()) {
                NetworkView interactableView = hit.transform.gameObject.GetComponent<NetworkView>();
                car = hit.transform.gameObject.GetComponent<Car>();
                if (car != null) {
                    networkView.RPC(nameof(Car.ToggleSeat), RpcTarget.All);
                    Debug.Log("WasPerformedThisFrame");
                    interactableView.RequestOwnership();
                    interactableView.RPC("ToggleSeat", RpcTarget.All, !car.isSeated ? networkPlayer.playerId : -1);
                    isSeated = car.isSeated;
                }
            }
        }

        void InteractionUI() {
            if (Physics.Raycast(target.position, target.forward, out RaycastHit hit, 5f)) {
                NetworkView interactableView = hit.transform.gameObject.GetComponent<NetworkView>();
                Interactable interactable = hit.transform.gameObject.GetComponent<Interactable>();
                Car carInteractable = hit.transform.gameObject.GetComponent<Car>();
                if (interactableView != null && (interactable != null || carInteractable != null)) {
                    interactionUI.SetActive(true);
                }
                else {
                    interactionUI.SetActive(false);
                }
            }
            else {
                interactionUI.SetActive(false);
            }
        }

        private void LateUpdate() {
            if (car != null)
                car.engineSound.enabled = isSeated;
            if (isSeated && car.networkView.IsMine && !GetComponent<WeaponTarget>().isDead) {
                if (transform.parent != car.transform.parent)
                    transform.parent = car.transform.parent;

                networkPlayer.movement.view.RPC(nameof(PlayerMovement.StartCrouch), RpcTarget.All);
                transform.position = car.seat.position;
                GetComponent<Rigidbody>().position = car.seat.position;
                GetComponent<Rigidbody>().rotation = car.seat.rotation;
                networkPlayer.movement.x = 0;
                networkPlayer.movement.y = 0;
                var input = networkPlayer.input.refs;
                car.horizontal = input.moveInput.action.ReadValue<Vector2>().x;
                car.vertical = input.moveInput.action.ReadValue<Vector2>().y;
                if (input.crouchInput.action.WasPressedThisFrame() || input.jumpInput.action.WasPressedThisFrame() || GetComponent<WeaponTarget>().isDead) {
                    car.GetComponent<NetworkView>().RPC(nameof(Car.ToggleSeat), RpcTarget.All, -1);
                    networkPlayer.movement.view.RPC(nameof(PlayerMovement.StopCrouch), RpcTarget.All);
                    isSeated = false;
                }
            }
            else if (!isSeated || car.networkView.IsMine || GetComponent<WeaponTarget>().isDead) {
                GetComponent<Rigidbody>().rotation = Quaternion.identity;
                car = null;
            }
        }

    }
}