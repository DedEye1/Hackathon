using UnityEngine;
using UnityEngine.UI;

public sealed class RunHud : MonoBehaviour
{
    [SerializeField] private Text elapsedTimeText;
    [SerializeField] private Text coinCountText;
    [SerializeField] private Text healthText;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerCurrency playerCurrency;
    [SerializeField] private Movement playerMovement;
    [SerializeField] private Text jumpHintText;
    [SerializeField, Min(0f)] private float jumpUnlockMessageDuration = 2f;

    private int displayedSeconds = -1;
    private int displayedHealthPercent = -1;
    private int displayedCoins = -1;
    private bool waitingForJumpUnlock;
    private bool obstacleWarningShown;
    private float nextJumpHintAt;

    private void Start()
    {
        if (jumpHintText == null)
            return;

        waitingForJumpUnlock = playerMovement != null && !playerMovement.IsJumpUnlocked;
        jumpHintText.gameObject.SetActive(waitingForJumpUnlock);
    }

    private void Update()
    {
        RefreshTimer();
        RefreshHealth();
        RefreshCoins();
        RefreshJumpHint();
    }

    private void RefreshJumpHint()
    {
        if (jumpHintText == null || !jumpHintText.gameObject.activeSelf || playerMovement == null)
            return;

        if (!playerMovement.isActiveAndEnabled)
        {
            jumpHintText.gameObject.SetActive(false);
            return;
        }

        if (waitingForJumpUnlock)
        {
            if (!playerMovement.IsJumpUnlocked)
                return;

            waitingForJumpUnlock = false;
            jumpHintText.text = "Прыжок разблокирован!";
            nextJumpHintAt = Time.time + jumpUnlockMessageDuration;
            return;
        }

        if (Time.time < nextJumpHintAt)
            return;

        if (obstacleWarningShown)
        {
            jumpHintText.gameObject.SetActive(false);
            return;
        }

        obstacleWarningShown = true;
        jumpHintText.text = "Остерегайся красных знаков!";
        nextJumpHintAt = Time.time + 2f;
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
