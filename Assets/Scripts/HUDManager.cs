using TMPro;
using UnityEngine;

public class HUDManager : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text killsText;

    public void UpdateTimer(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        timerText.text = $"Tiempo: {minutes:00}:{seconds:00}";
    }

    public void UpdateKills(int count)
    {
        killsText.text = $"Eliminados: {count}";
    }
}
