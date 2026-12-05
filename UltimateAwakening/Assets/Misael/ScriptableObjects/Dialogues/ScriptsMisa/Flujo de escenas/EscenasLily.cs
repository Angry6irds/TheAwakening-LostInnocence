using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EscenasLily : MonoBehaviour
{
    public void CambiarEscena1()
    {

        SceneManager.LoadScene("LillyPOV1");
    }

    public void CambiarEscena2()
    {

        SceneManager.LoadScene("LilyPov2");
    }
    public void CambiarEscena3()
    {
        SceneManager.LoadScene("LilyPov3");
    }
    public void CambiarEscena7()
    {
        SceneManager.LoadScene("LilyPov7");
    }

    public void CambiarEscena9()
    {
        SceneManager.LoadScene("LilyPoV9");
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
