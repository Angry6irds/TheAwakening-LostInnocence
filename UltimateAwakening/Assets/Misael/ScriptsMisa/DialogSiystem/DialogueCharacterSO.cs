using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Dialogue Character", menuName = "Scriptable Objects/Dialogue Character")]
public class DialogueCharacterSO : ScriptableObject
{
    [Header("Character Info")]
    [SerializeField] private string characterName;
    [SerializeField] private GameObject cuadroNombre;
    [SerializeField] private bool isPerson1;
    public string Name => characterName;
    public GameObject Cuadro => cuadroNombre;

    public bool IsPerson1 => isPerson1;

    public void ShowNameBox()
    {
        if (cuadroNombre != null)
        {
            cuadroNombre.SetActive(true);
        }
    }
    public void HideNameBox()
    {
        if (cuadroNombre != null)
        {
            cuadroNombre.SetActive(false);
        }
    }
}
