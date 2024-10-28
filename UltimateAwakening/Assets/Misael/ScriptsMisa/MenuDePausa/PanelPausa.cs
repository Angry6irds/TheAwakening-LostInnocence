using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelPausa : MonoBehaviour
{
    public GameObject pausaPanel;
    public GameObject optionsPanel;

    private void Start()
    {
        pausaPanel.SetActive(false);
        optionsPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pausaPanel.SetActive(true);
            Time.timeScale = 0;
        }   
    }
    public void Resume()
    {
        pausaPanel.SetActive(false );
        Time.timeScale = 1f;       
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
