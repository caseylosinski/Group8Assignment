using UnityEngine;

public class CharacterSelectManager : MonoBehaviour
{
    [Header("Characters (order must match your buttons)")]
    public GameObject[] characterPrefabs;

    [Header("Panels")]
    public GameObject panelCharacterSelect; // panel1
    public GameObject panelGame;            // panel2 (the screen with preview + dance UI)

    [Header("Scene refs")]
    public PreviewLoader preview;           // your preview loader

    private int selectedIndex = -1;

    // Hook this from each character button with its index (0..N-1)
    public void SelectCharacter(int index)
    {
        if (index < 0 || index >= characterPrefabs.Length) return;

        selectedIndex = index;
        GameData.SelectedCharacterPrefab = characterPrefabs[index];
        GameData.SelectedCharacterIndex  = index;

        if (preview != null)
            preview.ShowPreview(GameData.SelectedCharacterPrefab, index);
    }

    // Hook this to the "Next" button on the character screen
    public void NextScreen()
    {
        if (selectedIndex < 0)
        {
            Debug.LogWarning("Pick a character first.");
            return;
        }

        ShowGameScreen();
    }

    // Called by the Characters button on the game screen
    public void ShowCharacterScreen()
    {
        if (panelGame)            panelGame.SetActive(false);
        if (panelCharacterSelect) panelCharacterSelect.SetActive(true);
    }

    // Helper from Next or anywhere else
    public void ShowGameScreen()
    {
        if (panelCharacterSelect) panelCharacterSelect.SetActive(false);
        if (panelGame)            panelGame.SetActive(true);

        // Ensure a preview exists (e.g., if coming back)
        if (preview != null && GameData.SelectedCharacterPrefab != null)
            preview.ShowPreview(GameData.SelectedCharacterPrefab, GameData.SelectedCharacterIndex);
    }
}
