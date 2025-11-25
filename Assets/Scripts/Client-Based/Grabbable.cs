using MindlessMods;
using Mirror;
using UnityEngine;
using UnityEngine.Networking;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NetworkTransformUnreliable))]
public class Grabbable : MonoBehaviourNetwork
{
    [SerializeField]
    public bool isStatic;
    public bool getPhotonViewAutomatically = true;
    public NetworkTransformUnreliable transformView;

    public override bool AllowClientAuthorityOverride => true;

    private void Start() {
        if(getPhotonViewAutomatically){
            transformView = GetComponent<NetworkTransformUnreliable>();
        }     
        transformView.syncPosition = true;
        transformView.syncRotation = true;
        transformView.syncScale = true;
        transformView.coordinateSpace = CoordinateSpace.World;
        transformView.enabled = false;
    }

    private void Update() {
        if (isStatic) {
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = true;
        }
        else if (FindAnyObjectByType<ModSaveSystem>() != null) {
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }
}
