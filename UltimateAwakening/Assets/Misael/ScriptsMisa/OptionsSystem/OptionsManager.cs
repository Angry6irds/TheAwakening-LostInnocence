using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class OptionsManager : MonoBehaviour
{
    public GameObject panelOpt;
    public TextMeshProUGUI preguntas;
    public TextMeshProUGUI options1;
    public TextMeshProUGUI options2;
    public TextMeshProUGUI options3;
    public List<int> OptionsIndex;

    private static OptionsManager Instance;

  /*  private void Awake()
    {
        //panelOpt.SetActive(false);
        if (OptionsManager.Instance == null)
        {
            OptionsManager.Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else 
        {
            Destroy(gameObject);            
        }
    }*/

    private int Index;
    void Start()
    {
       // panelOpt.SetActive(false);
        preguntas.text = ListOptions.Preguntas[OptionsIndex[0]];
        options1.text = ListOptions.Options1[OptionsIndex[0]];
        options2.text = ListOptions.Options2[OptionsIndex[0]];
        options3.text = ListOptions.Options2[OptionsIndex[0]];
    }

    private void Update()
    {
        if (SceneManager.sceneCountInBuildSettings != 0)
        {           
            preguntas.text = ListOptions.Preguntas[OptionsIndex[0] =+ 1];
            options1.text = ListOptions.Options1[OptionsIndex[0] =+ 1];
            options2.text = ListOptions.Options2[OptionsIndex[0] =+ 1];
            options3.text = ListOptions.Options2[OptionsIndex[0] =+ 1];
        }

    }

    private void ActivarPanel()
    {
        if (DialogManger.dialogueTurnsQueue.Count == 0)
        {
            panelOpt.SetActive(true);
        }
   
    }
}
