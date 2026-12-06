using UnityEngine;
using UnityEngine.UI;

public sealed class RunHud : MonoBehaviour
{
    [SerializeField] private Text elapsedTimeText;
    [SerializeField] private Text coinCountText;
    [SerializeField] private Text healthText;
    [SerializeField] private PlayerHealth playerHealth;

    private int displayedSeconds = -1;
    private int displayedHealthPercent = -1;

    private void Start()
    {
        coinCountText.text = "0";
    }

    private void Update()
    {
        RefreshTimer();
        RefreshHealth();
    }

    private void RefreshHealth()
    {
        if (playerHealth == null || healthText == null)
            return;

        int percent = Mathf.RoundToInt(100f * playerHealth.CurrentHealth / playerHealth.MaximumHealth);
        if (displayedHealthPercent == percent)
            return;

        displayedHealthPercent = percent;
        healthText.text = $"{percent}%";
    }

    private void RefreshTimer()
    {
        int seconds = (int)Time.timeSinceLevelLoadAsDouble;
        if (displayedSeconds == seconds)
            return;

        displayedSeconds = seconds;
        elapsedTimeText.text = $"{seconds / 60:00}:{seconds % 60:00}";
    }
}
