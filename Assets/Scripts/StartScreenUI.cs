using UnityEngine;

public class StartScreenUI : MonoBehaviour
{
    
    public GameObject startPanel;

    void Update()
    {
        
        if (GameManager.isGameStarted && startPanel.activeSelf)
        {
            startPanel.SetActive(false);
        }
    }

    
    public void OnStartButton()
    {
        GameManager.isGameStarted = true;
    }
}