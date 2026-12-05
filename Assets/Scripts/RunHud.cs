using UnityEngine;
using UnityEngine.UI;

public sealed class RunHud : MonoBehaviour
{
    [SerializeField] private Text elapsedTimeText;
    [SerializeField] private Text coinCountText;
    [SerializeField] private Text healthText;

    private int displayedSeconds = -1;

    private void Start()
    {
        coinCountText.text = "0";
        healthText.text = "100%";
        RefreshTimer();
    }

    private void Update()
    {
        RefreshTimer();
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
