using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
// Update before the background layers sample the camera position in LateUpdate.
[DefaultExecutionOrder(-100)]
public class VerticalFollowCamera : MonoBehaviour
{
    [SerializeField] private Rigidbody2D target;
    [SerializeField] private Vector2 framingOffset;
    [SerializeField, Min(0f)] private float verticalLookAheadTime = 0.35f;
    [SerializeField, Min(0f)] private float maxVerticalLookAhead = 3f;
    [SerializeField, Min(0.01f)] private float smoothTime = 0.2f;

    private Camera followCamera;
    private float horizontalFollowVelocity;
    private float verticalLookAhead;
    private float verticalLookAheadVelocity;

    private void Awake()
    {
        followCamera = GetComponent<Camera>();
    }

    private void OnEnable()
    {
        horizontalFollowVelocity = 0f;
        verticalLookAhead = 0f;
        verticalLookAheadVelocity = 0f;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        float desiredLookAhead = Mathf.Clamp(
            target.linearVelocity.y * verticalLookAheadTime,
            -maxVerticalLookAhead,
            maxVerticalLookAhead);

        verticalLookAhead = Mathf.SmoothDamp(
            verticalLookAhead, desiredLookAhead, ref verticalLookAheadVelocity, smoothTime);

        Vector3 targetPosition = target.transform.position;
        Vector3 cameraPosition = transform.position;
        float nextX = Mathf.SmoothDamp(
            cameraPosition.x, targetPosition.x + framingOffset.x,
            ref horizontalFollowVelocity, smoothTime);

        float verticalOffset = framingOffset.y + verticalLookAhead;
        if (followCamera.orthographic)
        {
            float safeVerticalOffset = followCamera.orthographicSize * 0.8f;
            verticalOffset = Mathf.Clamp(verticalOffset, -safeVerticalOffset, safeVerticalOffset);
        }

        transform.position = new Vector3(
            nextX, targetPosition.y + verticalOffset, cameraPosition.z);
    }
}
