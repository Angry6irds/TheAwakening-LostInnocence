using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public void SceneChangere(string targetScene)
    {
        SceneManager.LoadScene(targetScene);
    }
    
     public void QuitGame()
    {
        Application.Quit();
    }

    public void CambiarEscenaConDelay(string sceneName)
    {
        StartCoroutine(CargarEscenaConDelay(sceneName, 1.2f));
    }

    private IEnumerator CargarEscenaConDelay(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneName);
    }

}
