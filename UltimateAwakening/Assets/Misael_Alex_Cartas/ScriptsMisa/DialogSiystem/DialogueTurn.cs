using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class DialogueTurn 
{

    [field: SerializeField]
    public DialogueCharacterSO Character { get; private set; }

    [SerializeField, TextArea(2, 4)]
    private string dialogueLine = string.Empty;

    public string DialogueLine => dialogueLine;

    [SerializeField] private Sprite Person1;
    [SerializeField] private Sprite Person2;
    public Sprite ImagePerson1 => Person1;
    public Sprite ImagePerson2 => Person2;
}
