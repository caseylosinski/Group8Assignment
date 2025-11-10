using UnityEngine;

public class UIFlow : MonoBehaviour
{
    [Header("Panels (children of Canvas)")]
    [SerializeField] private GameObject characterPanel;   // Panel1
    [SerializeField] private GameObject dancePanel;       // Panel2

    [Header("HUD buttons (NOT children of the panels)")]
    [SerializeField] private GameObject hudDanceButton;       // small “Dances”
    [SerializeField] private GameObject hudCharactersButton;  // small “Characters”

    [Header("Start Options")]
    [SerializeField] private bool showHudButtonsAtStart = false;  // usually false

    void Awake()
    {
        // Start on character selection.
        ShowCharacterPanel();

        // Optional: show/hide HUD buttons at start (default off so nothing covers Next).
        if (!showHudButtonsAtStart)
        {
            if (hudDanceButton)       hudDanceButton.SetActive(false);
            if (hudCharactersButton)  hudCharactersButton.SetActive(false);
        }
    }

    // -------- Hook these up in OnClick() --------

    // NEXT on the character panel
    public void OnNextFromCharacter()
    {
        ShowDancePanel();
    }

    // X on the dance panel
    public void OnCloseDancePanel()
    {
        // Close the panel and reveal both HUD buttons so player can re-open Dance
        // or jump back to Characters.
        if (dancePanel) dancePanel.SetActive(false);
        if (hudDanceButton)       hudDanceButton.SetActive(true);
        if (hudCharactersButton)  hudCharactersButton.SetActive(true);
    }

    // Small floating “Dances” button
    public void OnOpenDanceFromHud()
    {
        ShowDancePanel();
    }

    // Small floating “Characters” button
    public void OnOpenCharactersFromHud()
    {
        ShowCharacterPanel();
    }

    // -------- Internals --------

    private void ShowDancePanel()
    {
        if (characterPanel) characterPanel.SetActive(false);
        if (dancePanel)     dancePanel.SetActive(true);

        // While the dance panel is open, hide the “Dances” HUD (it’s redundant).
        if (hudDanceButton)       hudDanceButton.SetActive(false);
        // Keep the “Characters” HUD visible so you can go back any time.
        if (hudCharactersButton)  hudCharactersButton.SetActive(true);
    }

    private void ShowCharacterPanel()
    {
        if (dancePanel)     dancePanel.SetActive(false);
        if (characterPanel) characterPanel.SetActive(true);

        // On the character panel we hide the floating “Dances” button so it
        // cannot cover the Next button. “Characters” HUD isn’t needed here.
        if (hudDanceButton)       hudDanceButton.SetActive(false);
        if (hudCharactersButton)  hudCharactersButton.SetActive(false);
    }
}
