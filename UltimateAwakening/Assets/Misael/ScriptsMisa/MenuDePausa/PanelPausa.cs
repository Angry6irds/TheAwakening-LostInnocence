using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class PanelPausa : MonoBehaviour
{
    public GameObject pausaPanel;
    public GameObject optionsPanel;
    public AudioClip clipPausa;

    private void Start()
    {
        pausaPanel.SetActive(false);
        optionsPanel.SetActive(false);
    }

    /*private void Update()
<<<<<<< HEAD
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PausaMenu();
        }
    }
    public void PausaMenu()
    {
        pausaPanel.SetActive(true);
        Time.timeScale = 0f;

        AudioSource [] audios = FindObjectsOfType<AudioSource>();

        foreach (AudioSource a in audios) 
        {
         a.Pause();
        }

        
        
=======
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pausaPanel.SetActive(true);
            Time.timeScale = 0;
        }   
>>>>>>> a5ca36a8be4c37fec599308337f993363289a27e
    }*/
    public void Resume()
    {
        pausaPanel.SetActive(false );
        Time.timeScale = 1f;
        AudioSource[] audios = FindObjectsOfType<AudioSource>();

        foreach (AudioSource a in audios)
        {
            a.Play();
        }
    }

    public void Opciones ()
    {
        pausaPanel.SetActive(false);
        optionsPanel.SetActive (true);
    }

    public void BackToPausa()
    {
        optionsPanel.SetActive(false);
        pausaPanel.SetActive(true);
    }
}
