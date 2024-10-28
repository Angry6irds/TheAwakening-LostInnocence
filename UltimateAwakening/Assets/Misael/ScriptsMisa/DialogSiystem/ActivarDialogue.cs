using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagment : MonoBehaviour
{
    [SerializeField] private DialogueRound dialogue;

     void Start()
    {
        DialogManger.Instance.StartDialogue(dialogue);
    }

    public void ActiveeDialog()
    {
        DialogManger.Instance.StartDialogue(dialogue);
    }
}
