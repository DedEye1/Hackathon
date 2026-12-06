using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class FinishLine : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;
        if (!isActiveAndEnabled || body == null
            || !body.TryGetComponent<Movement>(out var movement) || !movement.isActiveAndEnabled
            || !body.TryGetComponent<PlayerCurrency>(out var photos))
            return;

        if (body.TryGetComponent<PlayerHealth>(out var health) && health.IsDepleted)
            return;

        SceneMenu menu = FindAnyObjectByType<SceneMenu>();
        if (menu != null)
            menu.ShowResults(photos.Count);
    }
}
