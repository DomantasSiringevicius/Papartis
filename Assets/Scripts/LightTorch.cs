using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LightTorch : MonoBehaviour
{
    [SerializeField] GameObject Fire;
    [SerializeField] AudioClip ignitionSound;

    private const float RelightCooldown = 3f;
    private AudioSource audioSource;
    private TorchFireLightFlicker fireFlicker;
    private float nextRelightTime;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.Stop();

        if (Fire == null)
        {
            Debug.LogError("Torch fire is not assigned.", this);
            enabled = false;
            return;
        }

        fireFlicker = Fire.GetComponentInChildren<TorchFireLightFlicker>(true);
        if (fireFlicker == null)
        {
            Debug.LogError("Torch fire needs a TorchFireLightFlicker component.", this);
            enabled = false;
            return;
        }

        Fire.SetActive(false);
    }

    void OnTriggerStay(Collider other)
    {
        if (!enabled || Time.time < nextRelightTime || other.GetComponentInParent<FireSource>() == null)
        {
            return;
        }

        nextRelightTime = Time.time + RelightCooldown;

        if (Fire.activeSelf)
        {
            fireFlicker.Relight();
        }
        else
        {
            Fire.SetActive(true);
        }

        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
        audioSource.PlayOneShot(ignitionSound);
    }
}