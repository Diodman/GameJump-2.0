using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;

    [Header("Camera movement")]
    [SerializeField] private float smoothTime = 0.5f;

    [Tooltip(
        "Положительное значение поднимает камеру выше игрока, " +
        "поэтому игрок отображается ниже центра экрана."
    )]
    [SerializeField] private float verticalOffset = 2f;

    private float targetY;
    private float velocityY;

    private void Awake()
    {
        targetY = transform.position.y;
    }

    private void LateUpdate()
    {
        Vector3 cameraPosition = transform.position;

        cameraPosition.y = Mathf.SmoothDamp(
            cameraPosition.y,
            targetY,
            ref velocityY,
            smoothTime
        );

        transform.position = cameraPosition;
    }

    public void MoveToPlayer()
    {
        if (player == null)
            return;

        float newTargetY =
            player.position.y + verticalOffset;

        // Камера перемещается только вверх
        targetY = Mathf.Max(
            targetY,
            newTargetY
        );
    }
}