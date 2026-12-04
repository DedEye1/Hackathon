
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxLayer : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera targetCamera;

    [Header("Parallax")]
    [Range(0f, 1f)]
    [SerializeField] private float parallaxFactorX = 0.2f;

    [Range(0f, 1f)]
    [SerializeField] private float parallaxFactorY = 0.1f;

    [Header("Loop")]
    [SerializeField] private bool infiniteLoop = true;

    private Vector3 startPosition;
    private Vector3 cameraStartPosition;

    private SpriteRenderer spriteRenderer;
    private Transform[] tiles;

    private float spriteWidth;

    private void Start()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (targetCamera == null || spriteRenderer.sprite == null)
        {
            enabled = false;
            return;
        }

        startPosition = transform.position;
        cameraStartPosition = targetCamera.transform.position;

        spriteWidth = spriteRenderer.bounds.size.x;

        if (infiniteLoop && spriteWidth > 0f)
            CreateTiles();
    }

    private void CreateTiles()
    {
        float cameraWidth =
            targetCamera.orthographicSize * 2f
            * targetCamera.aspect;

        int halfCount = Mathf.CeilToInt(
            cameraWidth / (2f * spriteWidth)
        ) + 1;

        tiles = new Transform[halfCount * 2 + 1];

        for (int i = 0; i < tiles.Length; i++)
        {
            GameObject tile = new GameObject("Tile_" + i);

            tile.transform.SetParent(transform, false);

            SpriteRenderer renderer =
                tile.AddComponent<SpriteRenderer>();

            renderer.sprite = spriteRenderer.sprite;
            renderer.sharedMaterial = spriteRenderer.sharedMaterial;
            renderer.sortingLayerID = spriteRenderer.sortingLayerID;
            renderer.sortingOrder = spriteRenderer.sortingOrder;
            renderer.color = spriteRenderer.color;
            renderer.flipX = spriteRenderer.flipX;
            renderer.flipY = spriteRenderer.flipY;

            tiles[i] = tile.transform;
        }

        spriteRenderer.enabled = false;
    }

    private void LateUpdate()
    {
        Vector3 cameraPosition =
            targetCamera.transform.position;

        Vector3 delta =
            cameraPosition - cameraStartPosition;

        Vector3 position = startPosition + new Vector3(
            delta.x * (1f - parallaxFactorX),
            delta.y * (1f - parallaxFactorY),
            0f
        );

        if (infiniteLoop && tiles != null)
        {
            float distance = cameraPosition.x - position.x;

            position.x += Mathf.Round(
                distance / spriteWidth
            ) * spriteWidth;
        }

        transform.position = position;

        if (tiles != null)
        {
            int center = tiles.Length / 2;

            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i].position = position + Vector3.right
                    * ((i - center) * spriteWidth);
            }
        }
    }
}
