using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelection : MonoBehaviour
{
    public Animator characterAnimator;  
    public Animator buttonAnimator; 
    public Animator fadeAnimator;
    private bool isBoySelected = false;
    private bool isGirlSelected = false;

    void Start()
    {
        if (buttonAnimator == null)
        {
            buttonAnimator = GetComponent<Animator>();
        }
      
    }

    public void SelectBoy()
    {
        isBoySelected = true;
        StartCoroutine(PlayCharacterAnimationAndTransition("Jeremy"));
    }

    public void SelectGirl()
    {
        isGirlSelected = true;
        StartCoroutine(PlayCharacterAnimationAndTransition("Lily"));
    }
    

    private IEnumerator PlayCharacterAnimationAndTransition(string selectedCharacter)
    {
        if (isBoySelected) 
        {
            buttonAnimator.SetTrigger("PlayButtonAnimation");
            fadeAnimator.SetTrigger("StartFade");
            yield return new WaitForSeconds(3f);
            SceneManager.LoadScene("1.1JeremyPov");

        }
        else if (isGirlSelected)
        {
            characterAnimator.SetTrigger("PlayCharacterAnimation");
            fadeAnimator.SetTrigger("StartFade");
            yield return new WaitForSeconds(3f);
            SceneManager.LoadScene("LillyPOV1");

        }
        PlayerPrefs.SetString("SelectedCharacter", selectedCharacter);
    }
}
