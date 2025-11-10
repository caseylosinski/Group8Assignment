using UnityEngine;

public class QuitGame : MonoBehaviour
{
    // Hook this to your Quit button's OnClick
    public void Quit()
    {
        Debug.Log("QUIT GAME pressed");

        // Quit when running a built game
        Application.Quit();

        // Quit play mode in the Unity editor (optional)
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
