using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class OptionA : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public VideoClip firstVideo;

    void Start()
    {
        if (videoPlayer != null)
        {
            videoPlayer.clip = firstVideo; 
            videoPlayer.Play(); 
            videoPlayer.loopPointReached += OnVideoEnd; 
        }
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        SceneManager.LoadScene("LyliPov15");
    }
}