using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] private GameObject platformPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private CameraFollow cameraFollow;

    [Header("Platform settings")]
    [SerializeField] private float platformSpeed = 3f;
    [SerializeField] private float verticalStep = 3f;
    [SerializeField] private float spawnPadding = 2f;

    [Header("First platform")]
    [SerializeField] private bool spawnFirstPlatformOnStart = true;

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Start()
    {
        if (spawnFirstPlatformOnStart)
        {
            float firstPlatformY = player.position.y + verticalStep;
            SpawnPlatform(firstPlatformY);
        }
    }

    public void PlatformLanded(MovingPlatform landedPlatform)
    {
        if (landedPlatform == null)
            return;

        // Поднимаем камеру к игроку
        if (cameraFollow != null)
        {
            cameraFollow.MoveToPlayer();
        }

        // Следующая платформа появляется выше той,
        // на которую запрыгнул игрок
        float nextPlatformY =
            landedPlatform.transform.position.y + verticalStep;

        SpawnPlatform(nextPlatformY);
    }

    private void SpawnPlatform(float spawnY)
    {
        if (platformPrefab == null || mainCamera == null)
            return;

        bool spawnFromLeft = Random.value < 0.5f;

        float cameraLeft = mainCamera.ViewportToWorldPoint(
            new Vector3(0f, 0.5f, 0f)
        ).x;

        float cameraRight = mainCamera.ViewportToWorldPoint(
            new Vector3(1f, 0.5f, 0f)
        ).x;

        float spawnX;
        int direction;

        if (spawnFromLeft)
        {
            spawnX = cameraLeft - spawnPadding;
            direction = 1;
        }
        else
        {
            spawnX = cameraRight + spawnPadding;
            direction = -1;
        }

        Vector3 spawnPosition = new Vector3(
            spawnX,
            spawnY,
            0f
        );

        GameObject newPlatform = Instantiate(
            platformPrefab,
            spawnPosition,
            Quaternion.identity
        );

        MovingPlatform movingPlatform =
            newPlatform.GetComponent<MovingPlatform>();

        if (movingPlatform == null)
        {
            Debug.LogError(
                "На префабе платформы отсутствует MovingPlatform."
            );

            Destroy(newPlatform);
            return;
        }

        movingPlatform.Initialize(
            platformSpeed,
            direction,
            this
        );
    }
}