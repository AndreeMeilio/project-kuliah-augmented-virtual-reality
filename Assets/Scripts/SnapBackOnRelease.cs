using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SnapBackOnRelease : MonoBehaviour
{
    private Vector3 startPosition;
    private Quaternion startRotation;

    private Rigidbody rb;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grab;

    void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;

        rb = GetComponent<Rigidbody>();
        grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);

        rb.isKinematic = true;
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        rb.isKinematic = false;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        ResetObject();
    }

    private void ResetObject()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.isKinematic = true;

        transform.position = startPosition;
        transform.rotation = startRotation;
    }
}
