using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(Rigidbody), typeof(XRGrabInteractable))]
public class RestUntilGrabbed : MonoBehaviour
{
    Rigidbody body;
    XRGrabInteractable grab;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        grab = GetComponent<XRGrabInteractable>();
        body.isKinematic = true;
    }

    void OnEnable()
    {
        grab.selectExited.AddListener(OnReleased);
    }

    void OnDisable()
    {
        grab.selectExited.RemoveListener(OnReleased);
    }

    void OnReleased(SelectExitEventArgs args)
    {
        if (!(args.interactorObject is XRSocketInteractor))
            body.isKinematic = false;
    }
}
