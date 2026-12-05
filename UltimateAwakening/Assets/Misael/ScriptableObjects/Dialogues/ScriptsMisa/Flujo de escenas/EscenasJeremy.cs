using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EscenasJeremy : MonoBehaviour
{
    public void CambiarEscena1()
    {

        SceneManager.LoadScene("1JeremyPov");
    }

    public void CambiarEscena2()
    {
       
        SceneManager.LoadScene("2JeremyPov");
    }
    public void CambiarEscena3()
    {
        SceneManager.LoadScene("3JeremyPov");
    }
    public void CambiarEscena7()
    {
        SceneManager.LoadScene("7JeremyPov");
    }

    public void CambiarEscenaConDelay(string sceneName)
    {
        StartCoroutine(CargarEscenaConDelay(sceneName, 1f));
    }

    private IEnumerator CargarEscenaConDelay(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay); 
        SceneManager.LoadScene(sceneName);     
    }
    
}
