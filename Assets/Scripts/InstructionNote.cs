using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
public class InstructionNote : MonoBehaviour
{
    [SerializeField] float readingDistance = 0.35f;
    [SerializeField] float zoomSpeed = 10f;
    [SerializeField] Renderer paper;
    [SerializeField] Color readingColor = new Color(0.8f, 0.75f, 0.64f);

    XRGrabInteractable grab;
    Transform view;
    bool reading;
    MaterialPropertyBlock tint;
    Color restingColor;
    float brightness;

    public bool IsReading => reading;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        if (paper == null)
        {
            Transform paperObject = transform.Find("Paper");
            if (paperObject != null)
                paper = paperObject.GetComponent<Renderer>();
        }

        tint = new MaterialPropertyBlock();
        if (paper != null && paper.sharedMaterial.HasProperty("_BaseColor"))
            restingColor = paper.sharedMaterial.GetColor("_BaseColor");
    }

    void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrabbed);
        grab.selectExited.AddListener(OnReleased);
    }

    void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrabbed);
        grab.selectExited.RemoveListener(OnReleased);
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        if (!(args.interactorObject is XRSocketInteractor))
            StartReading();
    }

    void OnReleased(SelectExitEventArgs args)
    {
        if (!grab.isSelected)
            StopReading();
    }

    public void StartReading()
    {
        if (Camera.main == null)
            return;

        view = Camera.main.transform;
        reading = true;
        grab.trackPosition = false;
        grab.trackRotation = false;
    }

    public void StopReading()
    {
        reading = false;
        grab.trackPosition = true;
        grab.trackRotation = true;
    }

    void LateUpdate()
    {
        UpdateBrightness();

        if (!reading || view == null)
            return;

        float blend = 1f - Mathf.Exp(-zoomSpeed * Time.deltaTime);
        Vector3 readingPosition = view.position + view.forward * readingDistance;
        Quaternion readingRotation = Quaternion.LookRotation(view.forward, view.up);
        transform.SetPositionAndRotation(
            Vector3.Lerp(transform.position, readingPosition, blend),
            Quaternion.Slerp(transform.rotation, readingRotation, blend));
    }

    void UpdateBrightness()
    {
        if (paper == null)
            return;

        float target = reading ? 1f : 0f;
        if (Mathf.Approximately(brightness, target))
            return;

        brightness = Mathf.MoveTowards(brightness, target, Time.deltaTime * 4f);
        paper.GetPropertyBlock(tint);
        tint.SetColor("_BaseColor", Color.Lerp(restingColor, readingColor, brightness));
        paper.SetPropertyBlock(tint);
    }
}
