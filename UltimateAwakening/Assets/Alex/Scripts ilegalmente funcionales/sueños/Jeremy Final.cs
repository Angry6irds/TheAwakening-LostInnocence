using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class JeremyFinal : MonoBehaviour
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
        SceneManager.LoadScene("CreditsScene");
    }
}
