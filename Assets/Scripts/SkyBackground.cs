
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SkyBackground : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float padding = 1.05f;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private void LateUpdate()
    {
        float height = targetCamera.orthographicSize * 2f;
        float width = height * targetCamera.aspect;

        Vector2 spriteSize = spriteRenderer.sprite.bounds.size;

        transform.localScale = new Vector3(
            width / spriteSize.x * padding,
            height / spriteSize.y * padding,
            1f
        );

        transform.position = new Vector3(
            targetCamera.transform.position.x,
            targetCamera.transform.position.y,
            transform.position.z
        );
    }
}
