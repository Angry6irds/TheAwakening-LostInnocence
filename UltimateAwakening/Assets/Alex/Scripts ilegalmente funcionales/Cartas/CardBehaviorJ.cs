using UnityEngine;
using UnityEngine.UI;

public class CardBehaviorJ : MonoBehaviour
{
    public GameObject cardPanel; 
    public Image cardImage; 
    public Text cardText; 
    public Sprite cardSprite; 
    [TextArea] public string description; 
    private bool isFound = false;
    public CanvasGroup backgroundCanvasGroup;
    private bool wasPanelOpen;

    public void OpenCard()
    {
        if (!isFound)
        {
            isFound = true;

            if (cardPanel != null)
            {
                cardPanel.SetActive(true);
                cardImage.sprite = cardSprite;
                cardText.text = description;
            }
            FindAnyObjectByType<CardGameManagerJ>().CardFound();
        }
    }

    void Update()
    {
        if (cardPanel == null)
            return;

        if (Input.GetKeyDown(KeyCode.E) && cardPanel.activeSelf)
        {
            cardPanel.SetActive(false);
        }
        bool isPanelOpen = cardPanel.activeSelf;
        if (isPanelOpen == wasPanelOpen)
            return;
        wasPanelOpen = isPanelOpen;
        SetBackgroundInteractable(!isPanelOpen);
    }

    private void SetBackgroundInteractable(bool interactable)
    {
        if (backgroundCanvasGroup == null)
            return;
        backgroundCanvasGroup.interactable = interactable;
        backgroundCanvasGroup.blocksRaycasts = interactable;
    }
}