using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void SwitchToCombat()
    {
        SceneManager.LoadScene("BigFight");
    }

    public void SwitchToBeatEmUp()
    {
        SceneManager.LoadScene("BeatEmUp");
    }

    public void Quitgame()
    {
        Application.Quit();
        Debug.Log("This button would quit the game but it doesn't work in the editor!");
    }
}
