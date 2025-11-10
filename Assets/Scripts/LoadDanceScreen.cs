using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadDanceScreen : MonoBehaviour
{
    [Header("Name of the Dance Screen Scene")]
    public string danceSceneName = "DanceScreen";  // <-- change to your actual scene name

    // Hook this to the Play button's OnClick
    public void LoadDanceScene()
    {
        SceneManager.LoadScene(danceSceneName);
    }
}
