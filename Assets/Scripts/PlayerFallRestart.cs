using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerFallRestart : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;

    [Tooltip(
        "Насколько ниже камеры должен упасть игрок " +
        "перед перезапуском."
    )]
    [SerializeField] private float fallMargin = 1f;

    private bool isRestarting;

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (isRestarting || mainCamera == null)
            return;

        float cameraBottom =
            mainCamera.ViewportToWorldPoint(
                new Vector3(0.5f, 0f, 0f)
            ).y;

        if (transform.position.y <
            cameraBottom - fallMargin)
        {
            RestartGame();
        }
    }

    private void RestartGame()
    {
        isRestarting = true;

        Scene currentScene =
            SceneManager.GetActiveScene();

        SceneManager.LoadScene(
            currentScene.buildIndex
        );
    }
}