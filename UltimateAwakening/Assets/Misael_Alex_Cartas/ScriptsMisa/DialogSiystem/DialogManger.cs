using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class DialogManger : MonoBehaviour
{
    [SerializeField] private DialogUI dialogueUI;
    [SerializeField] private float typingSpeed = 0.03f;
    [SerializeField] private AudioSource typingAudioSource;
    public static DialogManger Instance { get; private set; }
    public static Queue<DialogueTurn> dialogueTurnsQueue;

    public bool IsDialogInProgress { get; private set; } = false;

    private SaltarPanelOpciones saltarPanelOpciones;
    private void Awake()
    {
        Instance = this;
        dialogueUI.HideDialogBox();
        saltarPanelOpciones = FindObjectOfType<SaltarPanelOpciones>();
    }

    public void StartDialogue(DialogueRound dialogue)
    {   
        if (IsDialogInProgress)
        {
            Debug.LogWarning($"Dialogue already in progress");
            return;
        }
        IsDialogInProgress = true;
        dialogueTurnsQueue = new Queue<DialogueTurn>(dialogue.DialogueTurnsList);
        StartCoroutine(DialogueCoroutine());
    }

    private IEnumerator DialogueCoroutine()
    {
        dialogueUI.ShowDialogBox();
        while (dialogueTurnsQueue.Count > 0)
        {
            var CurrentTurn = dialogueTurnsQueue.Dequeue();
            dialogueUI.SetCharacterInfo(CurrentTurn.Character);
            dialogueUI.ClearDialogArea();
            dialogueUI.SetImage1(CurrentTurn.ImagePerson1);
            dialogueUI.SetImage2(CurrentTurn.ImagePerson2);
            yield return StartCoroutine(TypeSentence(CurrentTurn));


            yield return new WaitUntil(() =>Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return));
            yield return null;
        }
        dialogueUI.HideDialogBox();
        IsDialogInProgress = false;

        if (saltarPanelOpciones != null)
        {
            saltarPanelOpciones.OnDialogEnd();
        }
        else
        {
            Debug.LogWarning("DialogFlowController no encontrado en la escena.");
        }
    }

    private IEnumerator TypeSentence(DialogueTurn dialogTurn)
    {
        var typingWaitSeconds = new WaitForSeconds(typingSpeed);

        foreach (char letter in dialogTurn.DialogueLine.ToCharArray())
        {
            dialogueUI.AppendToDialogArea(letter);
            if (!char.IsWhiteSpace(letter)) typingAudioSource.Play();
            yield return typingWaitSeconds;

        }
    }

   
}
