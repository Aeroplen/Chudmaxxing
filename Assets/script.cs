using UnityEngine;
using TMPro;

public class script : MonoBehaviour
{
    public TMP_Text text_timer;
    float timer = 0;
    bool timerrunning = false;

    private void Update()
    {
        //if (timerrunning)
        //{
            timer += Time.deltaTime;
            text_timer.text = FormatTime(timer);
        //}
    }

    string FormatTime(float totalSeconds)
    {
        int minutes = Mathf.FloorToInt(totalSeconds / 60f);
        int seconds = Mathf.FloorToInt(totalSeconds % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void ResetTimer()
    {
        timer = 0f;
        timerrunning = false;          // stop the timer on reset
        text_timer.text = FormatTime(timer);
    }

    public void StartTimer()
    {
        timerrunning = true;
    }

    public void StopTimer()
    {
        timerrunning = false;
    }
}