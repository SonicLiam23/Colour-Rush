using UnityEngine;
using System.Collections;
using TMPro;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI text;
    static public Timer Instance;
    public float ResetTime;
    bool timerActive = false;
    float time = 0f;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (timerActive)
        {
            time += Time.deltaTime;
            float left = ResetTime - time;
            text.text = left.ToString("0.0");
            if (time >= ResetTime - SongSwitcher.Instance.loopSFX.clip.length + 0.01f && !SongSwitcher.Instance.loopSFX.isPlaying)
            {
                SongSwitcher.Instance.LoopSound();
            }
            else if (time >= ResetTime)
            {
                Player.Instance.Loop();
                time = 0f;
            }

        }
        else
        {
            time = 0f;
            text.text = "3.0";
            }
    }

    #region API
    public void StopTimer()
    {
        timerActive = false;
    }

    public void StartTimer()
    {
        timerActive = true; 
    }
    #endregion
}
