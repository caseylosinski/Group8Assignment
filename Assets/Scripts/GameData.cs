using UnityEngine;

public static class GameData
{
    public static GameObject SelectedCharacterPrefab;
    public static int        SelectedCharacterIndex = -1;

    // Runtime preview instance + animator (for the select/dance screen)
    public static GameObject CurrentCharacterGO;
    public static Animator   CurrentAnimator;

    public static void SetCharacter(GameObject prefab, int index)
    {
        SelectedCharacterPrefab = prefab;
        SelectedCharacterIndex  = index;
    }

    public static void ClearRuntime()
    {
        if (CurrentCharacterGO != null) Object.Destroy(CurrentCharacterGO);
        CurrentCharacterGO = null;
        CurrentAnimator    = null;
    }
}
