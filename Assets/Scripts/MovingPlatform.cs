using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Cleanup")]
    [SerializeField] private float destroyDelay = 3f;
    [SerializeField] private float viewportMargin = 0.15f;

    private float speed;
    private int direction;

    private bool isStopped;
    private bool playerLanded;
    private bool hasBeenVisible;

    private float outsideCameraTimer;

    private PlatformSpawner spawner;
    private Camera mainCamera;
    private Collider2D platformCollider;
    private Renderer platformRenderer;

    public void Initialize(
        float newSpeed,
        int newDirection,
        PlatformSpawner newSpawner
    )
    {
        speed = newSpeed;
        direction = newDirection;
        spawner = newSpawner;

        isStopped = false;
        playerLanded = false;
        hasBeenVisible = false;
        outsideCameraTimer = 0f;
    }

    private void Awake()
    {
        mainCamera = Camera.main;
        platformCollider = GetComponent<Collider2D>();
        platformRenderer = GetComponent<Renderer>();
    }

    private void Update()
    {
        MovePlatform();
        CheckCameraBounds();
    }

    private void MovePlatform()
    {
        if (isStopped)
            return;

        transform.Translate(
            Vector2.right *
            direction *
            speed *
            Time.deltaTime
        );
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryHandlePlayerLanding(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryHandlePlayerLanding(collision);
    }

    private void TryHandlePlayerLanding(
        Collision2D collision
    )
    {
        if (playerLanded)
            return;

        if (!collision.gameObject.CompareTag("Player"))
            return;

        Rigidbody2D playerRigidbody =
            collision.gameObject.GetComponent<Rigidbody2D>();

        Collider2D playerCollider =
            collision.collider;

        Collider2D currentPlatformCollider =
            collision.otherCollider;

        if (
            playerRigidbody == null ||
            playerCollider == null ||
            currentPlatformCollider == null
        )
        {
            return;
        }

        bool playerIsFalling =
            playerRigidbody.linearVelocity.y <= 0.1f;

        float playerBottom =
            playerCollider.bounds.min.y;

        float platformTop =
            currentPlatformCollider.bounds.max.y;

        bool playerIsAbove =
            playerBottom >= platformTop - 0.3f;

        if (playerIsFalling && playerIsAbove)
        {
            StopPlatform();
        }
    }

    private void StopPlatform()
    {
        if (playerLanded)
            return;

        playerLanded = true;
        isStopped = true;
        speed = 0f;

        Debug.Log("Игрок приземлился. Платформа остановлена.");

        if (spawner != null)
        {
            spawner.PlatformLanded(this);
        }
    }

    private void CheckCameraBounds()
    {
        if (mainCamera == null)
            return;

        Vector3 checkPosition =
            platformRenderer != null
                ? platformRenderer.bounds.center
                : transform.position;

        Vector3 viewportPosition =
            mainCamera.WorldToViewportPoint(checkPosition);

        bool insideCamera =
            viewportPosition.z > 0f &&
            viewportPosition.x >= -viewportMargin &&
            viewportPosition.x <= 1f + viewportMargin &&
            viewportPosition.y >= -viewportMargin &&
            viewportPosition.y <= 1f + viewportMargin;

        if (insideCamera)
        {
            hasBeenVisible = true;
            outsideCameraTimer = 0f;
            return;
        }

        if (!hasBeenVisible)
            return;

        outsideCameraTimer += Time.deltaTime;

        if (outsideCameraTimer >= destroyDelay)
        {
            Destroy(gameObject);
        }
    }
}