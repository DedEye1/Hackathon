using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class SceneMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button firstPauseButton;
    [SerializeField] private Movement playerMovement;

    private bool isPaused;
    private float previousTimeScale;

    private void Update()
    {
        if (pausePanel != null && Input.GetKeyDown(KeyCode.Escape))
            SetPaused(!isPaused);
    }

    private void OnDisable()
    {
        if (isPaused)
            SetPaused(false);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void RestartGame()
    {
        SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        SetPaused(false);
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        SetPaused(false);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetPaused(bool paused)
    {
        if (isPaused == paused)
            return;

        if (paused)
            previousTimeScale = Time.timeScale;

        isPaused = paused;
        Time.timeScale = paused ? 0f : previousTimeScale;
        if (playerMovement != null)
            playerMovement.SetControlsLocked(paused);

        if (pausePanel != null)
            pausePanel.SetActive(paused);

        if (EventSystem.current != null)
        {
            GameObject selection = paused && firstPauseButton != null
                ? firstPauseButton.gameObject
                : null;
            EventSystem.current.SetSelectedGameObject(selection);
        }
    }
}
