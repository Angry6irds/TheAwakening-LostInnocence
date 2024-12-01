using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SceneAudio
{
    public List<string> sceneNames; // Lista de nombres de escenas asociadas
    public AudioClip audioClip; // Clip de audio para esas escenas
}

public class SceneAudioManager : MonoBehaviour
{
    public AudioSource sceneAudioSource; // AudioSource que reproducirá los clips
    public List<SceneAudio> sceneAudios; // Lista de audios y sus escenas asociadas

    private void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded; // Escuchar el evento de carga de escena
        UpdateAudioForCurrentScene(); // Configurar el audio para la escena inicial
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded; // Eliminar el evento al destruirse
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateAudioForCurrentScene(); // Actualizar el audio cuando cambie la escena
    }

    private void UpdateAudioForCurrentScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        foreach (SceneAudio audio in sceneAudios)
        {
            // Verifica si la escena actual está en la lista de escenas asociadas
            if (audio.sceneNames.Contains(currentScene))
            {
                if (sceneAudioSource.clip != audio.audioClip) // Evita reiniciar el mismo clip
                {
                    sceneAudioSource.clip = audio.audioClip;
                    sceneAudioSource.Play();
                }
                return; // Sal del método una vez encontrado el audio
            }
        }

        // Si no hay audio asociado a esta escena, detén el audio
        sceneAudioSource.Stop();
    }
}