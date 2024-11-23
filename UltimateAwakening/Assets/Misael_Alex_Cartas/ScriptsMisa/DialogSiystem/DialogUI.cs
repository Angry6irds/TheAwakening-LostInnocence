using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class DialogUI : MonoBehaviour
{
    [SerializeField][Tooltip("Dialogo que se va amostrar en pantalla")] private RectTransform dialogBox;
    [SerializeField] private Image Personaje1;
    [SerializeField] private Image Personaje2;
    [SerializeField] private TextMeshProUGUI characterName;
    [SerializeField] private TextMeshProUGUI dialogArea;
    [SerializeField] private RectTransform posicionName;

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
}
