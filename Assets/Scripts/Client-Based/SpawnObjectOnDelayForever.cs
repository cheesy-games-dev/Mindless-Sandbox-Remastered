using Mirror;
using UnityEngine;
using UnityEngine.Networking;

public class SpawnObjectOnDelayForever : MonoBehaviour
{
    public Transform parent;
    public GameObject spawnObject;
    public bool canSpawnObject = true;

    private void Start() {
        canSpawnObject = true;
    }

    private void Update()
    {
        if (canSpawnObject) {
            canSpawnObject = false;
            GameObject spawnedObject = Network.Instantiate(spawnObject, transform.position, transform.rotation);           
            spawnedObject.GetComponentInParent<NetworkIdentity>().transform.parent = parent;
            Invoke(nameof(ResetCanSpawnValue), 30f);           
        }
    }

    private void ResetCanSpawnValue() {
        canSpawnObject = true;
    }
}
