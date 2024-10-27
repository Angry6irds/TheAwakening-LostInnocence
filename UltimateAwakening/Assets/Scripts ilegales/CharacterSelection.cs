using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelection : MonoBehaviour
{
    public void SelectJeremy()
    {
        PlayerPrefs.SetString("SelectedCharacter", "Jeremy");
        StartGame();
    }
    public void SelectLily()
    {
        PlayerPrefs.SetString("SelectedCharacter", "Lily");
        StartGame();
    }
    void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

}
