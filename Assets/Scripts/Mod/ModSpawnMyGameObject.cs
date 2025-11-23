using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

namespace MindlessMods {
    public class ModSpawnMyGameObject : MonoBehaviour {

        public Transform spawnPostion;
        public Transform objectsHolder;

        public string extraText;
        public TMP_Text objectsHolderCounter;

        private void Update() {
            if(objectsHolderCounter != null) {
                objectsHolderCounter.text = (extraText + " " + objectsHolder.childCount).ToString();
            }
        }

        public void SpawnMyGameObject(GameObject myGameObject) {
            if(!Network.IsConnected) return;
            GameObject go = Network.Instantiate(myGameObject.name, spawnPostion.position, Quaternion.identity).gameObject;
            if(!GameManager.Exists(go)) return;
            go.transform.parent = objectsHolder;
            go.transform.localScale = objectsHolder.lossyScale;
        }
    }
}

