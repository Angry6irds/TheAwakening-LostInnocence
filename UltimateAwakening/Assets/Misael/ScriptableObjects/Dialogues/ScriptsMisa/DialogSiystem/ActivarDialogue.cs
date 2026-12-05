using UnityEngine;

public class SceneManagment : MonoBehaviour
{
    public DialogueRound dialogue;

     void Start()
    {
        DialogManger.Instance.StartDialogue(dialogue);
    }

    public void ActiveeDialog()
    {
        DialogManger.Instance.StartDialogue(dialogue);
    }
}
