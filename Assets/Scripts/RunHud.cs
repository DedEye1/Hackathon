using UnityEngine;
using UnityEngine.UI;

public sealed class RunHud : MonoBehaviour
{
    [SerializeField] private Text elapsedTimeText;
    [SerializeField] private Text coinCountText;
    [SerializeField] private Text healthText;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerCurrency playerCurrency;

    private int displayedSeconds = -1;
    private int displayedHealthPercent = -1;
    private int displayedCoins = -1;

    private void Update()
    {
        RefreshTimer();
        RefreshHealth();
        RefreshCoins();
    }

    private void RefreshCoins()
    {
        if (playerCurrency == null || coinCountText == null)
            return;

        int count = playerCurrency.Count;
        if (displayedCoins == count)
            return;

        displayedCoins = count;
        coinCountText.text = count.ToString();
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
        elapsedTimeText.text = FormatElapsedTime(seconds);
    }

    public static string FormatElapsedTime(int seconds) => $"{seconds / 60:00}:{seconds % 60:00}";
}
