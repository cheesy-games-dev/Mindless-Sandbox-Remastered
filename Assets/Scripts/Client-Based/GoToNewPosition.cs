using UnityEngine;

public class GoToNewPosition : MonoBehaviour
{
    public Vector3 NewPosition;

    public Vector3 OldPosition;

    public float followRate;

    Vector3 selectedPos;

    private void Start() {
        selectedPos = transform.localPosition;
    }

    public void GoToOldPos() {
        selectedPos = OldPosition;
    }

    public void GoToNewPos() {
        selectedPos = NewPosition;
    }

    private void LateUpdate() {
        transform.localPosition = Vector3.Lerp(transform.localPosition, selectedPos, followRate * Time.deltaTime);
    }
}
