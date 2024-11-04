using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    public AudioSource menuAudio;
    public void SaveGame(int saveSlot)
    {
        PlayerPrefs.SetString("SelectedCharacter", PlayerPrefs.GetString("SelectedCharacter"));

        PlayerPrefs.SetInt("SaveSlot_" + saveSlot, GetCurrentGameProgress());

        PlayerPrefs.Save();
        Debug.Log("Juego guardado en la ranura: " + saveSlot);
    }

    public void LoadGame(int saveSlot)
    {
        if (PlayerPrefs.HasKey("SaveSlot_" + saveSlot))
        {
            int progress = PlayerPrefs.GetInt("SaveSlot_" + saveSlot);
            LoadGameProgress(progress);

            string selectedCharacter = PlayerPrefs.GetString("SelectedCharacter");
            Debug.Log("Juego cargado con el personaje: " + selectedCharacter + " y progreso: " + progress);
        }
        else
        {
            Debug.Log("No hay datos guardados en la ranura: " + saveSlot);
        }
    }

    private int GetCurrentGameProgress()
    {
        return 1; 
    }

    private void LoadGameProgress(int progress)
    {
        Debug.Log("Progreso cargado: " + progress);
    }
}