using UnityEngine;

public class ButtonSounds : MonoBehaviour
{
    public AudioSource fuente;
    public AudioClip clip;
    void Start()
    {
        fuente.clip = clip;
    }

    public void Reproducir()
    {
        fuente.Play();
    }
}
