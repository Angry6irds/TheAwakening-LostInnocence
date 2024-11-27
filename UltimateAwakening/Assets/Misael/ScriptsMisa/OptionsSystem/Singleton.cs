using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Singleton : MonoBehaviour
{
    public AudioSource menuAudio;
    public static Singleton Instance;   
    private void Awake()
    {
        if (Singleton.Instance == null)
        {
            Singleton.Instance = this;
           
            DontDestroyOnLoad(this.gameObject);
        }
        /*if (Singleton.Instance == this && SceneManager.GetActiveScene().name == "CreditsScene")
        {
            Destroy(this.gameObject);
        }
        /*else
        {
            Destroy(gameObject);
        }*/
    }
}
