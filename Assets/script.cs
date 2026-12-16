using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class script : MonoBehaviour
{
    public TMP_Text text_timer;
    public Image targetImage;
    public Sprite idleSprite;      // image 1
    public Sprite activeSprite;    // image 2

    float timer = 0f;
    bool timerrunning = false;

    private void Start()
    {
        text_timer.text = FormatTime(0f);
        targetImage.sprite = idleSprite;
    }

    private void Update()
    {
        if (!timerrunning) return;

        timer += Time.deltaTime;
        text_timer.text = FormatTime(timer);

        // Image 2 for the first minute, then image 1
        targetImage.sprite = timer < 60f ? activeSprite : idleSprite;
    }

    string FormatTime(float totalSeconds)
    {
        int minutes = Mathf.FloorToInt(totalSeconds / 60f);
        int seconds = Mathf.FloorToInt(totalSeconds % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Single button handler
    public void OnButtonPress()
    {
        timer = 0f;
        timerrunning = true;
        text_timer.text = FormatTime(0f);
        targetImage.sprite = activeSprite;
    }
}