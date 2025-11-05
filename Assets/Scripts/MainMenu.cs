using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject PlataformaPSDF;
    public GameObject PlataformaCP;
    public GameObject mainMenu;

    public void openPlataformaPSDF()
    {
        
        mainMenu.SetActive(false);
        PlataformaPSDF.SetActive(true);
    }

    public void openPlataformaCP()
    {
        
        mainMenu.SetActive(false);
        PlataformaCP.SetActive(true);
    }

    public void openMainMenu()
    {

        mainMenu.SetActive(true);
        PlataformaPSDF.SetActive(false);
        PlataformaCP.SetActive(false);
    }


    public void QuitGame()
    {
        Application.Quit();
    }


    
}
