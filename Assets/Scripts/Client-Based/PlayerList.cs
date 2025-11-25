using System.Linq;
using TMPro;
using UnityEngine;

namespace Game {
    public class PlayerList : MonoBehaviour {
        public static PlayerList instance;
        public TMP_Text Text_playerName;
        public TMP_Text Text_playerPoints;
        public TMP_Text Text_playerDeaths;
        public NetworkPlayer player;
        private void Start() {
            instance= this;
        }
        void Update() {
            if (NetworkPlayer.Players.Count < 1)
                return;
            player = NetworkPlayer.Players.Values.ToList().Find(x => x.points >= player.points);
            Text_playerName.text = player.Owner.address;
            Text_playerPoints.text = player.points.ToString();
            Text_playerDeaths.text = player.deathCounter.ToString();
        }
    }
}