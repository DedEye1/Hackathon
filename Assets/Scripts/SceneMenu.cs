using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class SceneMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button firstPauseButton;
    [SerializeField] private Movement playerMovement;
    [SerializeField] private Text panelTitle;
    [SerializeField] private Text resultsText;

    private bool isPaused;
    private bool runFinished;
    private float previousTimeScale;

    private void Update()
    {
        if (!runFinished && pausePanel != null && Input.GetKeyDown(KeyCode.Escape))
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

    public void ShowResults(int photoCount)
    {
        ShowEndOfRun("Результаты", photoCount);
    }

    public void ShowDefeat(int photoCount)
    {
        ShowEndOfRun("Поражение", photoCount);
    }

    private void ShowEndOfRun(string title, int photoCount)
    {
        if (runFinished || pausePanel == null || panelTitle == null || resultsText == null)
            return;

        runFinished = true;
        int elapsedSeconds = (int)Time.timeSinceLevelLoadAsDouble;
        panelTitle.text = title;
        resultsText.text = $"Время: {RunHud.FormatElapsedTime(elapsedSeconds)}    Фото: {photoCount}";
        resultsText.gameObject.SetActive(true);
        SetPaused(true);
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
