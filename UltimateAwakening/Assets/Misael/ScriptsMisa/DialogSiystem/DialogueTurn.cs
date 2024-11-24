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

    public void UpdateDialogueState(DialogUI dialogUI)
    {
        if (Character == null) return;

        
        if (Character.IsPerson1)
        {
            dialogUI.ShowPerson1();
            dialogUI.HidePerson2();
        }
        else
        {
            dialogUI.ShowPerson2();
            dialogUI.HidePerson1();
        }
    }
}
