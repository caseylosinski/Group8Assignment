using System.Collections;
using UnityEngine;

public class PreviewLoader : MonoBehaviour
{
    // Singleton-like access from UI scripts
    public static PreviewLoader Instance { get; private set; }

    [Header("Spawn / Facing")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Vector3 spawnLocalOffset = Vector3.zero;
    [SerializeField] private bool faceCamera = true;
    [Tooltip("Flip 180° after LookAt(Camera) if your models face backward.")]
    [SerializeField] private bool flip180 = false;

    [Header("Animator")]
    [SerializeField] private RuntimeAnimatorController baseController; // contains states: Jump, Idle + all dances

    [Header("Optional per-character preview clips (only used for Jump/Idle)")]
    [SerializeField] private AnimationClip[] jumpClips; // index = character index
    [SerializeField] private AnimationClip[] idleClips; // index = character index

    [Header("Timings")]
    [Tooltip("Extra time added after Jump before going back to Idle")]
    [SerializeField] private float jumpExitDelay = 0.08f;

    // Runtime
    private GameObject currentCharacter;
    private Animator currentAnimator;
    private AnimatorOverrideController aoc; // used only to swap Jump/Idle if you provide arrays
    private int currentIndex = -1;

    // Common state names (must match Animator)
    private const string STATE_JUMP  = "Jump";
    private const string STATE_IDLE  = "Idle";

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// Instantiates the selected prefab, applies the base controller,
    /// optionally overrides Jump/Idle for this character, plays Jump → Idle.
    /// </summary>
    public void ShowPreview(GameObject prefab, int index)
    {
        ClearCurrent();

        // Spawn
        Vector3 pos = spawnPoint ? spawnPoint.TransformPoint(spawnLocalOffset) : Vector3.zero;
        Quaternion rot = spawnPoint ? spawnPoint.rotation : Quaternion.identity;

        currentCharacter = Instantiate(prefab, pos, rot);
        currentIndex     = index;

        // Animator
        currentAnimator = currentCharacter.GetComponentInChildren<Animator>();
        if (currentAnimator == null)
        {
            Debug.LogError("No Animator found on the character (or its children).");
            return;
        }

        // Never let preview root motion move the model
        currentAnimator.applyRootMotion = false;

        // Use base controller
        currentAnimator.runtimeAnimatorController = baseController;

        // If you supplied per-character Jump/Idle, override just those two states
        var jump = GetSafe(jumpClips, index);
        var idle = GetSafe(idleClips, index);
        if (jump != null || idle != null)
        {
            aoc = new AnimatorOverrideController(baseController);
            if (jump != null) aoc[STATE_JUMP] = jump;
            if (idle != null) aoc[STATE_IDLE] = idle;
            currentAnimator.runtimeAnimatorController = aoc;
        }
        else
        {
            aoc = null; // Not using overrides
        }

        FaceCamera();

        // Play Jump → Idle
        StopAllCoroutines();
        StartCoroutine(JumpThenIdle(jump));
    }

    /// <summary>Cross-fade to a named state (one of the dance states or Idle).</summary>
    public void PlayState(string stateName)
    {
        if (currentAnimator == null || string.IsNullOrEmpty(stateName)) return;

        currentAnimator.applyRootMotion = false;
        currentAnimator.CrossFadeInFixedTime(stateName, 0.08f, 0, 0f);
    }

    /// <summary>Convenience for back-to-idle button.</summary>
    public void BackToIdle() => PlayState(STATE_IDLE);

    /// <summary>Rotate character to face the main camera (no 180° flip unless wanted).</summary>
    public void FaceCamera()
    {
        if (!faceCamera || currentCharacter == null || Camera.main == null) return;

        var t = currentCharacter.transform;
        var camPos = Camera.main.transform.position;
        camPos.y = t.position.y;
        t.LookAt(camPos);
        if (flip180) t.Rotate(0f, 180f, 0f, Space.Self);
    }

    private IEnumerator JumpThenIdle(AnimationClip jumpClipForThisCharacter)
    {
        if (currentAnimator == null) yield break;

        // Play Jump from time 0
        currentAnimator.Play(STATE_JUMP, 0, 0f);

        // Determine how long to wait: prefer the override clip length if present; otherwise read the state length
        float wait = 0.5f; // sensible fallback
        if (jumpClipForThisCharacter != null)
        {
            wait = jumpClipForThisCharacter.length;
        }
        else
        {
            // Try to read current state length if possible
            yield return null; // let Animator update one frame
            var info = currentAnimator.GetCurrentAnimatorStateInfo(0);
            if (info.IsName(STATE_JUMP) && info.length > 0f) wait = info.length;
        }

        yield return new WaitForSeconds(wait + jumpExitDelay);
        PlayState(STATE_IDLE);
    }

    private static AnimationClip GetSafe(AnimationClip[] arr, int i)
    {
        return (arr != null && i >= 0 && i < arr.Length) ? arr[i] : null;
    }

    private void ClearCurrent()
    {
        if (currentCharacter != null) Destroy(currentCharacter);
        currentCharacter = null;
        currentAnimator  = null;
        aoc              = null;
        currentIndex     = -1;
    }
}
