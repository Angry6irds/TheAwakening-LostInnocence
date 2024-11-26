using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class OptionA : MonoBehaviour
{
    public VideoPlayer videoPlayer; 
    public GameObject buttonPanel; 
    public VideoClip firstVideo; 


   
    void Start()
    {
        if (videoPlayer != null)
        {
            videoPlayer.clip = firstVideo;  
            videoPlayer.Play(); 
        }
        else if(videoPlayer == null)
        {
            SceneManager.LoadScene("OptionAScene"); 
        }
        
    }
}
