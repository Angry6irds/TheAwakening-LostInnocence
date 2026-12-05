using UnityEngine;
using UnityEngine.SceneManagement;

public class EscenasCambiar : MonoBehaviour
{
    public void CambiarEscena1()
    {
        SceneManager.LoadScene("Misael");
    }

    public void CambiarEscena2()
    {
        SceneManager.LoadScene("LilyPov2");
    }
    public void CambiarEscena3()
    {
        SceneManager.LoadScene("LilyPov3");
    }

}
