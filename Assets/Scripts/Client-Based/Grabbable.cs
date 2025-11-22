using MindlessMods;
using Mirror;
using UnityEngine;
using WrappedNetworking;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NetworkTransformUnreliable))]
public class Grabbable : MonoBehaviour
{
    [SerializeField]
    public bool isStatic;
    public bool getPhotonViewAutomatically = true;
    public NetworkView view;
    public NetworkTransformUnreliable transformView;

    private void Start() {
        if(getPhotonViewAutomatically){
            view = GetComponentInParent<NetworkView>();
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
