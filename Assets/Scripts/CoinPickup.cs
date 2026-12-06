using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class CoinPickup : MonoBehaviour
{
    [SerializeField] private AudioClip pickupSound;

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
        currency.AddCoin(pickupSound);
        Destroy(gameObject);
    }
}
