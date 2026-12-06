using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class CoinPickup : MonoBehaviour
{
    [SerializeField] private AudioClip pickupSound;
    [SerializeField, Range(0f, 1f)] private float pickupVolume = 1f;

    private bool collected;

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;
        if (!isActiveAndEnabled || collected || body == null
            || !body.TryGetComponent<PlayerCurrency>(out var currency))
            return;

        collected = true;
        currency.AddCoin(pickupSound, pickupVolume);
        Destroy(gameObject);
    }
}
