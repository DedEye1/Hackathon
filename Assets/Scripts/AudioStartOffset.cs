using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public sealed class AudioStartOffset : MonoBehaviour
{
    [SerializeField, Min(0f)] private float startOffset;

    private void Start()
    {
        AudioSource source = GetComponent<AudioSource>();
        AudioClip clip = source.clip;
        if (clip == null || clip.samples == 0)
            return;

        source.timeSamples = Mathf.Clamp(Mathf.RoundToInt(startOffset * clip.frequency), 0, clip.samples - 1);
        source.Play();
    }
}
