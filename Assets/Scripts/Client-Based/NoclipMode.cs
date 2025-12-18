using UnityEngine;
using UnityEngine.InputSystem;
namespace Game {
    public class NoclipMode : MonoBehaviour {
        public bool noclip = false;

        public Player Player;
        public float speed = 2f;

        public Rigidbody rb;

        public Transform moveDirection;

        public bool canExecuteInFixedUpdate;

        private Vector2 moveVector = new Vector2();

        void Start() {
            Player = GetComponentInParent<Player>();
            rb = GetComponent<Rigidbody>();
            noclip = false;
        }

        Vector3 move;

        void LateUpdate() {
            if (GameManager.instance.gameState != GameManager.GameState.Sandbox)
                return;
            Player.movement.canMove = !noclip;
            if (Player.input.refs.noclipInput.action.WasPressedThisFrame()) {
                noclip = !noclip;
            }
            else {
                canExecuteInFixedUpdate = false;
                return;
            }

            float x = Player.movement.x;
            float z = Player.movement.y;

            move = (moveDirection.right * moveVector.x) + (moveDirection.forward * moveVector.y);
            if(noclip) Player.movement.rb.MovePosition(Player.movement.rb.position + (move * speed) * Time.deltaTime);
        }
    }
}