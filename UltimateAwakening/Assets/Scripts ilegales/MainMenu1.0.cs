using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu1 : MonoBehaviour
{
   public void PlayGame()
   {
        SceneManager.LoadScene("CharacterSelectionScene");
   }
   public void OpenSettings()
   {
        SceneManager.LoadScene("SettingsScene");
   }
   public void OpenSaves()
   {
        SceneManager.LoadScene("SavesScene");
   }
   public void QuitGame()
   {
        Application.Quit();
   }
}
