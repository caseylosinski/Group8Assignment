using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMainMenu : MonoBehaviour
{
    [Header("Name of the Main Menu Scene")]
    public string mainMenuSceneName = "Main Screen";   // <-- change to your actual main menu scene name

    // Hook this to your button's OnClick
    public void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
