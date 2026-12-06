using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : MonoBehaviour
{
    private const float JumpBufferDuration = 0.1f;

    [Header("Sliding")]
    [SerializeField, Min(0f)] private float minimumSpeed = 4f;
    [SerializeField, Min(0f)] private float maximumSpeed = 24f;
    [SerializeField, Min(1f)] private float downhillGravityMultiplier = 3f;
    [SerializeField, Range(0f, 1f)] private float uphillGravityCompensation = 0.75f;
    [SerializeField, Min(0f)] private float groundAdhesionAcceleration = 25f;
    [SerializeField, Min(0f)] private float groundSnapDistance = 0.35f;
    [SerializeField, Range(0f, 90f)] private float rampLaunchAngle = 25f;
    [SerializeField, Range(0f, 90f)] private float rampExitAngleChange = 20f;

    [Header("Suspension")]
    [SerializeField, Min(0f)] private float slopeSampleSpacing = 0.4f;
    [SerializeField, Min(0f)] private float suspensionStrength = 100f;
    [SerializeField, Min(0f)] private float suspensionDamping = 12f;

    [Header("Visuals")]
    [SerializeField] private Transform characterVisual;
    [SerializeField] private SpriteRenderer playerSpriteRenderer;
    [SerializeField] private Sprite slideSprite;
    [SerializeField] private Sprite jumpSprite;

    [Header("Audio")]
    [SerializeField] private AudioSource slideAudio;

    [Header("Jump")]
    [SerializeField, Min(0f)] private float jumpSpeed = 7f;

    [Header("Ground detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField, Min(0.01f)] private float groundCheckDistance = 0.15f;

    private Rigidbody2D body;
    [SerializeField] private bool controlsLocked = true;
    private bool inputPaused;

    private float jumpBufferRemaining;
    private bool wasSliding;
    private float lastSlopeAngle;
    private readonly RaycastHit2D[] groundSnapHits = new RaycastHit2D[8];
    private readonly RaycastHit2D[] groundProbeHits = new RaycastHit2D[8];
    private Quaternion visualRestRotation;

    public bool IsJumpUnlocked => !controlsLocked;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        if (characterVisual != null)
            visualRestRotation = Quaternion.Inverse(transform.rotation) * characterVisual.rotation;
    }

    private void OnDisable()
    {
        jumpBufferRemaining = 0f;
        wasSliding = false;
        if (slideAudio != null)
            slideAudio.Stop();
    }

    private void Update()
    {
        if (controlsLocked || inputPaused)
            return;

        if (Input.GetKeyDown(KeyCode.Space)
            || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
            jumpBufferRemaining = JumpBufferDuration;
    }

    public void SetControlsLocked(bool locked)
    {
        controlsLocked = locked;
        jumpBufferRemaining = 0f;
    }

    public void SetInputPaused(bool paused)
    {
        inputPaused = paused;
        jumpBufferRemaining = 0f;
    }

    public void NotifyExternalLaunch()
    {
        jumpBufferRemaining = 0f;
        wasSliding = false;
    }

    private void FixedUpdate()
    {
        bool shouldJump = jumpBufferRemaining > 0f;
        jumpBufferRemaining = Mathf.Max(0f, jumpBufferRemaining - Time.fixedDeltaTime);
        bool continuingSlide = wasSliding;
        wasSliding = false;

        if (groundCheck == null)
            return;

        float probeDistance = groundCheckDistance + (continuingSlide ? groundSnapDistance : 0f);
        Vector2 probeOrigin = groundCheck.position;
        RaycastHit2D ground = ProbeGround(probeOrigin, probeDistance, 0.05f);

        if (!IsGroundHit(ground))
            return;

        Vector2 velocity = body.linearVelocity;
        if (!continuingSlide && Vector2.Dot(velocity, ground.normal) > 0.1f)
            return;

        float rawSlopeAngle = Mathf.Atan2(-ground.normal.x, ground.normal.y) * Mathf.Rad2Deg;
        if (continuingSlide && !shouldJump && velocity.y > 0f
            && lastSlopeAngle >= rampLaunchAngle
            && lastSlopeAngle - rawSlopeAngle >= rampExitAngleChange)
            return;

        Vector2 normal = ground.normal;
        if (slopeSampleSpacing > 0f)
        {
            Vector2 sampleOffset = Vector2.right * slopeSampleSpacing;
            RaycastHit2D rear = ProbeGround(probeOrigin - sampleOffset, probeDistance, slopeSampleSpacing);
            RaycastHit2D front = ProbeGround(probeOrigin + sampleOffset, probeDistance, slopeSampleSpacing);
            Vector2 combinedNormal = ground.normal * 2f;
            if (IsGroundHit(rear))
                combinedNormal += rear.normal;
            if (IsGroundHit(front))
                combinedNormal += front.normal;
            normal = combinedNormal.normalized;
        }

        Vector2 tangent = new Vector2(normal.y, -normal.x);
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
        if (!shouldJump)
            extraAcceleration -= Mathf.Min(0f, slopeAcceleration) * uphillGravityCompensation;

        speed = Mathf.Clamp(speed + extraAcceleration * Time.fixedDeltaTime,
            minimumSpeed, Mathf.Max(minimumSpeed, maximumSpeed));
        float normalSpeed = Vector2.Dot(velocity, normal);
        velocity = tangent * speed;

        if (shouldJump)
        {
            jumpBufferRemaining = 0f;
            // Keep the takeoff speed away from the surface independent of its slope.
            velocity += normal * jumpSpeed;
        }
        else
        {
            float gap = continuingSlide ? GetGroundGap() : 0f;
            float suspensionSpeed = -groundAdhesionAcceleration * Time.fixedDeltaTime;
            if (gap > 0f)
            {
                float closingSpeed = Mathf.Max(0f, -normalSpeed);
                float springAcceleration = groundAdhesionAcceleration
                    + suspensionStrength * gap - suspensionDamping * closingSpeed;
                suspensionSpeed = -Mathf.Max(0f, closingSpeed + springAcceleration * Time.fixedDeltaTime);
            }

            velocity += normal * suspensionSpeed;
            wasSliding = true;
            lastSlopeAngle = rawSlopeAngle;
        }

        body.linearVelocity = velocity;
    }

    private void LateUpdate()
    {
        if (slideAudio != null)
        {
            bool shouldPlay = wasSliding && Time.timeScale > 0f;
            if (shouldPlay && !slideAudio.isPlaying)
                slideAudio.Play();
            else if (!shouldPlay && slideAudio.isPlaying)
                slideAudio.Stop();
        }

        if (playerSpriteRenderer == null || slideSprite == null || jumpSprite == null)
            return;

        Sprite currentSprite = wasSliding ? slideSprite : jumpSprite;
        if (playerSpriteRenderer.sprite != currentSprite)
            playerSpriteRenderer.sprite = currentSprite;
    }

    private RaycastHit2D ProbeGround(Vector2 origin, float distance, float lift)
    {
        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(groundLayer);
        filter.useTriggers = false;
        int hitCount = Physics2D.Raycast(origin + Vector2.up * lift, Vector2.down,
            filter, groundProbeHits, distance + lift);

        for (int i = 0; i < hitCount; i++)
        {
            if (IsGroundHit(groundProbeHits[i]))
                return groundProbeHits[i];
        }

        return default;
    }

    private static bool IsGroundHit(RaycastHit2D hit)
    {
        // A ray starting inside a collider can report an artificial upward normal.
        return hit.collider != null && hit.fraction > 0f && hit.normal.y > 0f;
    }

    private float GetGroundGap()
    {
        if (groundSnapDistance <= 0f)
            return 0f;

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(groundLayer);
        filter.useTriggers = false;
        int hitCount = body.Cast(Vector2.down, filter, groundSnapHits, groundSnapDistance);

        float nearestDistance = float.PositiveInfinity;
        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit2D hit = groundSnapHits[i];
            if (hit.normal.y > 0f)
                nearestDistance = Mathf.Min(nearestDistance, hit.distance);
        }

        return nearestDistance <= groundSnapDistance ? nearestDistance : 0f;
    }
}
