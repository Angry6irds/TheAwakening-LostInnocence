using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class DialogUI : MonoBehaviour
{
    [SerializeField][Tooltip("Dialogo que se va amostrar en pantalla")] private RectTransform dialogBox;

    [Header("Personaje 1")]
    [SerializeField] private Image personaje1Cuadro;
    [SerializeField] private TextMeshProUGUI personaje1Texto;

    [Header("Personaje 2")]
    [SerializeField] private Image personaje2Cuadro;
    [SerializeField] private TextMeshProUGUI personaje2Texto;

    [SerializeField] private Image Personaje1;
    [SerializeField] private Image Personaje2;
    [SerializeField] private TextMeshProUGUI characterName;
    [SerializeField] private TextMeshProUGUI dialogArea;



    public void ShowDialogBox()
    {
        dialogBox.gameObject.SetActive(true);
    }

    public void HideDialogBox()
    {
        dialogBox.gameObject.SetActive(false);
    }

    public void SetCharacterInfo(DialogueCharacterSO character)
    {
        if (character == null) return;
        characterName.text = character.Name;
        character.ShowNameBox();
    }

    public void HideCharacterInfo(DialogueCharacterSO character)
    {
        if (character == null) return;
        character.HideNameBox();
    }

    public void ClearDialogArea()
    {
        dialogArea.text = string.Empty;
    }
    public void SetDialogArea(string text)
    {
        dialogArea.text = text;
      
    }
    public void SetImage1(Sprite personaje1)
    {
        Personaje1.sprite = personaje1;
    }
    public void SetImage2(Sprite personaje2)
    {
        Personaje2.sprite = personaje2;
    }

    public void AppendToDialogArea(char letter)
    {
        dialogArea.text += letter;
    }

    public void ShowPerson1()
    {
        personaje1Cuadro.gameObject.SetActive(true);
        personaje1Texto.gameObject.SetActive(true);
    }

    public void HidePerson1()
    {
        personaje1Cuadro.gameObject.SetActive(false);
        personaje1Texto.gameObject.SetActive(false);
    }

    // Métodos para activar y desactivar Personaje 2
    public void ShowPerson2()
    {
        personaje2Cuadro.gameObject.SetActive(true);
        personaje2Texto.gameObject.SetActive(true);
    }

    public void HidePerson2()
    {
        personaje2Cuadro.gameObject.SetActive(false);
        personaje2Texto.gameObject.SetActive(false);
    }
}
