using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : MonoBehaviour
{
    [Header("Sliding")]
    [SerializeField, Min(0f)] private float minimumSpeed = 4f;
    [SerializeField, Min(0f)] private float maximumSpeed = 24f;
    [SerializeField, Min(1f)] private float downhillGravityMultiplier = 3f;
    [SerializeField, Min(0f)] private float groundAdhesionAcceleration = 25f;

    [Header("Visuals")]
    [SerializeField] private Transform characterVisual;

    [Header("Jump")]
    [SerializeField, Min(0f)] private float jumpSpeed = 7f;

    [Header("Ground detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField, Min(0.01f)] private float groundCheckDistance = 0.15f;

    private Rigidbody2D body;
    private bool jumpRequested;
    private bool wasSliding;
    private Quaternion visualRestRotation;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        if (characterVisual != null)
            visualRestRotation = Quaternion.Inverse(transform.rotation) * characterVisual.rotation;
    }

    private void OnDisable()
    {
        jumpRequested = false;
        wasSliding = false;
    }

    private void Update()
    {
        jumpRequested |= Input.GetKeyDown(KeyCode.Space)
            || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);
    }

    private void FixedUpdate()
    {
        bool shouldJump = jumpRequested;
        jumpRequested = false;
        bool canUseAdhesion = wasSliding;
        wasSliding = false;

        if (groundCheck == null)
            return;

        RaycastHit2D ground = Physics2D.Raycast(
            groundCheck.position, Vector2.down, groundCheckDistance, groundLayer);

        // A ray starting inside a collider can report an artificial upward normal.
        if (ground.collider == null || ground.fraction == 0f || ground.normal.y <= 0f)
            return;

        Vector2 velocity = body.linearVelocity;
        float separationSpeed = Vector2.Dot(velocity, ground.normal);
        float adhesionStep = groundAdhesionAcceleration * Time.fixedDeltaTime;
        float allowedSeparationSpeed = canUseAdhesion ? Mathf.Max(0.1f, adhesionStep) : 0.1f;
        // Keep the launch velocity when the surface falls away faster than adhesion can follow.
        if (separationSpeed > allowedSeparationSpeed)
            return;

        Vector2 tangent = new Vector2(ground.normal.y, -ground.normal.x);
        if (characterVisual != null)
        {
            float slopeAngle = Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg;
            characterVisual.rotation = Quaternion.AngleAxis(slopeAngle, Vector3.forward)
                * transform.rotation * visualRestRotation;
        }

        float speed = Vector2.Dot(velocity, tangent);
        float slopeAcceleration = Vector2.Dot(Physics2D.gravity * body.gravityScale, tangent);
        // The physics step already applies ordinary gravity.
        float extraAcceleration = Mathf.Max(0f, slopeAcceleration) * (downhillGravityMultiplier - 1f);
        speed = Mathf.Clamp(speed + extraAcceleration * Time.fixedDeltaTime,
            minimumSpeed, Mathf.Max(minimumSpeed, maximumSpeed));
        velocity = tangent * speed;

        if (shouldJump)
        {
            // Keep the takeoff speed away from the surface independent of its slope.
            velocity += ground.normal * jumpSpeed;
        }
        else
        {
            // Spend part of the adhesion on cancelling separation and use the rest to press down.
            float remainingAdhesion = Mathf.Max(0f, adhesionStep - Mathf.Max(0f, separationSpeed));
            velocity -= ground.normal * remainingAdhesion;
            wasSliding = true;
        }

        body.linearVelocity = velocity;
    }
}
