using UnityEngine;

public class MenuController : MonoBehaviour
{ 
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject levelsPanel;

    public void OpenLevels()
    {
        mainMenuPanel.SetActive(false);
        levelsPanel.SetActive(true);
    }
    public void BackToMenu()
{

    levelsPanel.SetActive(false);
    mainMenuPanel.SetActive(true);
}
}