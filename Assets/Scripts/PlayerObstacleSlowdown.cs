using UnityEngine;

[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerObstacleSlowdown : MonoBehaviour
{
    private Rigidbody2D body;
    private float remainingTime;
    private float horizontalSpeedLimit;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    public void Apply(float speedMultiplier, float duration)
    {
        float speed = Mathf.Abs(body.linearVelocity.x);
        float speedLimit = Mathf.Max(1f, speed * speedMultiplier);
        horizontalSpeedLimit = remainingTime > 0f
            ? Mathf.Min(horizontalSpeedLimit, speedLimit)
            : speedLimit;
        remainingTime = Mathf.Max(remainingTime, duration);
    }

    private void FixedUpdate()
    {
        if (remainingTime <= 0f)
            return;

        // Apply after Movement, which enforces its own minimum sliding speed.
        Vector2 velocity = body.linearVelocity;
        velocity.x = Mathf.Clamp(velocity.x, -horizontalSpeedLimit, horizontalSpeedLimit);
        body.linearVelocity = velocity;
        remainingTime -= Time.fixedDeltaTime;
    }
}
