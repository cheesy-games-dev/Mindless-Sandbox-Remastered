using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Game {
    public class UIRefs : MonoBehaviour {
        public static UIRefs instance;

        public TMP_Text scoreText;
        public TMP_Text ammoText; 
        public TMP_Text gameEndText;
        public Button spawnButton;
        public Button respawnButton;
        public TMP_Text NameText = null;
        public TMP_Text PointText = null;
        public TMP_Text DeathText = null;
        public Animator damageVignette = null;
        public Slider healthBar;
        private void Awake() {
            instance = this;
        }
    }
}
