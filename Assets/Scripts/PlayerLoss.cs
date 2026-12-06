using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Movement), typeof(Rigidbody2D), typeof(PlayerHealth))]
public class PlayerLoss : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float stoppedDistance = 0.1f;
    [SerializeField, Min(0.1f)] private float stoppedDuration = 1.5f;
    [SerializeField] private SceneMenu sceneMenu;

    private Rigidbody2D body;
    private Movement movement;
    private PlayerHealth health;
    private Vector2 lastProgressPosition;
    private float stoppedTime;

    public bool HasLost { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        movement = GetComponent<Movement>();
        health = GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        lastProgressPosition = body.position;
        stoppedTime = 0f;
        health.Depleted += Lose;
    }

    private void OnDisable()
    {
        health.Depleted -= Lose;
    }

    private void FixedUpdate()
    {
        if (HasLost)
            return;

        if (health.IsDepleted)
        {
            Lose();
            return;
        }

        // Physics can block the body even while Movement keeps assigning velocity.
        Vector2 displacement = body.position - lastProgressPosition;
        if (displacement.sqrMagnitude > stoppedDistance * stoppedDistance)
        {
            lastProgressPosition = body.position;
            stoppedTime = 0f;
            return;
        }

        stoppedTime += Time.fixedDeltaTime;
        if (stoppedTime >= stoppedDuration)
            Lose();
    }

    private void Lose()
    {
        if (HasLost)
            return;

        HasLost = true;
        movement.SetControlsLocked(true);
        movement.enabled = false;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.constraints = RigidbodyConstraints2D.FreezeAll;

        if (sceneMenu != null)
        {
            int photoCount = TryGetComponent<PlayerCurrency>(out var currency) ? currency.Count : 0;
            sceneMenu.ShowDefeat(photoCount);
        }
    }
}
