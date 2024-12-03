using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
  
    public void BackToMainMenu()
    {
        StartCoroutine(CargarEscenaConDelay());
    }
    public IEnumerator CargarEscenaConDelay()
    {
        yield return new WaitForSeconds(1.2f);
        SceneManager.LoadScene("MainMenuScene");
    }
}