using UnityEngine;
using System.Collections;

public class SongSwitcher : MonoBehaviour
{
    static public SongSwitcher Instance;
    public AudioSource loop;
    public AudioSource green;
    public float fadeTime = 0.5f;

    public AudioSource loopSFX;
    
    public bool inGreen;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        float volumeDiff = fadeTime * Time.deltaTime;
        volumeDiff = (inGreen ? -volumeDiff : volumeDiff);
        loop.volume = Mathf.Clamp(loop.volume + volumeDiff, 0.1f, 1f);

        Debug.Log($"{loop.isPlaying} & {green.isPlaying}");
    }

    #region API
    public void LoopSound()
    {
        loopSFX.Play();
    }
    #endregion
}
