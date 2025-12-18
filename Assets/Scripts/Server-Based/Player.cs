using System.Collections.Generic;
using UnityEngine;

namespace Game {
    public class Player : MonoBehaviour {
        public static Player LocalPlayer {
            get; set;
        }
        public static Dictionary<int, Player> Players {
            get; set;
        } = new();
        public int playerId;
        public GameObject weaponHolder;
        public Transform weaponPivot;
        public uint Points {
            get; protected set;
        }
        public uint Deaths {
            get; protected set;
        }
        public uint Kills {
            get; protected set;
        }
        public PlayerMovement movement;
        public InputManager input;
        public Interactor interactor;

        public void GivePoints(uint amount) {
            Points += amount;
        }
        public void TakePoints(uint amount) {
            Points -= amount;
        }
        public void AddDeath() {
            Deaths++;
        }
        public void AddKill() {
            Deaths++;
        }
    }
}