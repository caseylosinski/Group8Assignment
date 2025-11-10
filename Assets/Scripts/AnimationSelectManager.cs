using UnityEngine;

public class AnimationSelectManager : MonoBehaviour
{
    // Call these from the buttons on your "Choose Your Dance" panel.

    public void PlayWaveHipHop() => Play("WaveHipHop");
    public void PlaySwingDance() => Play("SwingDance");
    public void PlayBellyDance() => Play("BellyDance");
    public void PlayChicken()    => Play("ChickenDance");
    public void PlayTut()        => Play("TutDance");
    public void PlayYMCA()       => Play("YMCA");
    public void BackToIdle()     => Play("Idle");

    private void Play(string stateName)
    {
        if (PreviewLoader.Instance != null)
            PreviewLoader.Instance.PlayState(stateName);
    }
}
