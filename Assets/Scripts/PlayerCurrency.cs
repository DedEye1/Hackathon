using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerCurrency : MonoBehaviour
{
    private AudioSource pickupAudio;

    public int Count { get; private set; }

    public void AddCoin(AudioClip pickupSound = null, float pickupVolume = 1f)
    {
        Count++;

        if (pickupSound == null)
            return;

        if (pickupAudio == null)
        {
            pickupAudio = gameObject.AddComponent<AudioSource>();
            pickupAudio.playOnAwake = false;
            pickupAudio.spatialBlend = 0f;
        }

        pickupAudio.PlayOneShot(pickupSound, pickupVolume);
    }
}
