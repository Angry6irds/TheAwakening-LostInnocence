using UnityEngine;

public class OptionsManager : MonoBehaviour
{
    public GameObject panelOpt;
    public static OptionsManager Instance { get; private set; }

     private void Awake()
      {
          if (Instance == null)
          {
              Instance = this;
             
          }
          else 
          {
              Destroy(gameObject);            
          }
      }
    void Start()
    {
        panelOpt.SetActive(false);
    }

    public void ActivarPanel()
    {
            panelOpt.SetActive(true);
    }
}
