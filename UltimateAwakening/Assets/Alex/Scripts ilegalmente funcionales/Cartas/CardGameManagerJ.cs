using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CardGameManagerJ : MonoBehaviour
{
    public GameObject continueButton; 
    public Text progressText; 
    private int totalCards = 4; 
    private int cardsFound = 0; 

    void Start()
    {
        if (continueButton != null)
            continueButton.SetActive(false); 
        
        UpdateProgressText(); 
    }

    public void CardFound()
    {
        cardsFound++; 
        UpdateProgressText(); 

        if (cardsFound >= totalCards && continueButton != null)
        {
            progressText.text = "Cartas encontradas"; 
            continueButton.SetActive(true); 
        }
    }

    private void UpdateProgressText()
    {
        if (progressText != null)
        {
            progressText.text = $"Cartas encontradas: {cardsFound}/{totalCards}"; 
        }
    }

    public void ContinueGame()
    {
        StartCoroutine(CargarEscenaConDelay()); 
    }

    

    public IEnumerator CargarEscenaConDelay()
    {
        yield return new WaitForSeconds(1.2f);
        SceneManager.LoadScene("1.5JeremyPov");
    }
}
