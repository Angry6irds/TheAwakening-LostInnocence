using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaltarPanelOpciones : MonoBehaviour
{
    public bool skipOptionsPanel;
    public void OnDialogEnd()
    {
        if (skipOptionsPanel)
        {            
            SceneManager.LoadScene("3JeremyPov"); 
        }
        else
        {
            OptionsManager.Instance?.ActivarPanel();
        }
    }
}
