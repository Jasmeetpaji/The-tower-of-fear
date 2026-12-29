using UnityEngine;
public class TorchController : MonoBehaviour
{
    [Header("Torch Settings")]
    public Light torchLight;
    [Header("Torch Audio")]
    public AudioSource torchAudioSource;
    public AudioClip torchOnSound;
    public AudioClip torchOffSound;
    private bool isTorchOn = true;
    void Start()
    {
        if (torchLight != null)
            torchLight.enabled = isTorchOn;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            ToggleTorch();
        }
    }
    void ToggleTorch()
    {
        isTorchOn = !isTorchOn;

        if (torchLight != null)
            torchLight.enabled = isTorchOn;
        if (torchAudioSource != null)
        {
            if (isTorchOn && torchOnSound != null)
            {
                torchAudioSource.PlayOneShot(torchOnSound);
            }
            else if (!isTorchOn && torchOffSound != null)
            {
                torchAudioSource.PlayOneShot(torchOffSound);
            }
        }
    }
}