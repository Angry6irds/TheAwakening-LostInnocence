using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu1 : MonoBehaviour
{
    public static MainMenu1 instance;
    public AudioSource menuAudio;

    void Awake()
    {
        if (instance == false)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != true)
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (menuAudio != null && !menuAudio.isPlaying)
        {
            menuAudio.Play();
        }
    }

    void Update()
    {
        if (menuAudio == true && menuAudio.isPlaying && SceneManager.GetActiveScene().name == "CharacterSelectionScene")
        {
            menuAudio.Stop();
        }
        else if (menuAudio == false && menuAudio.isPlaying && SceneManager.GetActiveScene().name != "CharacterSelectionScene")
        {
            menuAudio.Play();
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("CharacterSelectionScene");
    }

    public void OpenSettings()
    {
        SceneManager.LoadScene("SettingsScene");
    }

    public void OpenSaves()
    {
        SceneManager.LoadScene("SavesScene");
    }
    public void OpenCredits()
    {
        SceneManager.LoadScene("CreditsScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void PlayAudio()
    {
        if (menuAudio != null && !menuAudio.isPlaying)
        {
            menuAudio.Play();
        }
    }

    public void StopAudio()
    {
        if (menuAudio != null && menuAudio.isPlaying)
        {
            menuAudio.Stop();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (menuAudio != null && scene.name == "MainMenuScene")
        {
            if (!menuAudio.isPlaying)
            {
                menuAudio.Play();
            }
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
