using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(BoxCollider))]
public class FlowerPlacement : MonoBehaviour
{
    [SerializeField] FlowerAssembly flower;
    [SerializeField] Transform snapPoint;
    [SerializeField] GateOpen gate;

    BoxCollider zone;
    XRGrabInteractable grab;
    Rigidbody flowerBody;

    void Awake()
    {
        zone = GetComponent<BoxCollider>();
        grab = flower.GetComponent<XRGrabInteractable>();
        flowerBody = flower.GetComponent<Rigidbody>();
    }

    void LateUpdate()
    {
        if (!zone.enabled || !flower.IsComplete || !grab.isSelected)
            return;

        var holder = grab.firstInteractorSelecting;
        if (!(holder is XRBaseInputInteractor hand))
            return;

        Vector3 handPosition = hand.transform.position;
        if (zone.ClosestPoint(handPosition) != handPosition)
            return;

        grab.interactionManager.SelectExit(holder, grab);
        grab.enabled = false;

        flowerBody.useGravity = false;
        flowerBody.isKinematic = true;

        flower.transform.SetParent(snapPoint, true);
        flower.transform.SetPositionAndRotation(snapPoint.position, snapPoint.rotation);

        gate.Unlock();
        enabled = false;
    }
}