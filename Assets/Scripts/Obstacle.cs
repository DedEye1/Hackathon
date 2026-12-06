using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class Obstacle : MonoBehaviour
{
    [SerializeField, Min(0)] private int damage;
    [SerializeField, Range(0.1f, 1f)] private float speedMultiplier = 1f;
    [SerializeField, Min(0f)] private float slowdownDuration;
    [SerializeField] private AudioSource hitAudio;

    private readonly HashSet<Rigidbody2D> affectedPlayers = new HashSet<Rigidbody2D>();

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;
        if (!isActiveAndEnabled || body == null || !body.TryGetComponent<Movement>(out var movement)
            || !movement.isActiveAndEnabled || !affectedPlayers.Add(body))
            return;

        if (slowdownDuration > 0f && speedMultiplier < 1f)
        {
            if (!body.TryGetComponent<PlayerObstacleSlowdown>(out var slowdown))
                slowdown = body.gameObject.AddComponent<PlayerObstacleSlowdown>();

            slowdown.Apply(speedMultiplier, slowdownDuration);
        }

        if (damage > 0 && body.TryGetComponent<PlayerHealth>(out var health) && !health.IsDepleted)
        {
            health.TakeDamage(damage);
            if (hitAudio != null)
                hitAudio.Play();
        }
    }
}
