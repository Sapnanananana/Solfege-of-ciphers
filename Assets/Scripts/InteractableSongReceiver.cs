using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Component to attach to doors, spell-casting objects, riddles, etc.
/// Supports either a required SongDefinition (ScriptableObject) OR an inline sequence (List<Note>)
/// Choose one mode in the Inspector using `useInlineSequence`.
/// </summary>
public class InteractableSongReceiver : MonoBehaviour
{
    [Header("Song Source")]
    [Tooltip("If true, use the Inline Sequence below. If false, use requiredSong (ScriptableObject).")]
    public bool useInlineSequence = false;

    [Tooltip("Optional: assign a SongDefinition asset. Ignored if useInlineSequence == true.")]
    public SongDefinition requiredSong;

    [Tooltip("Inline sequence you can edit directly on this component (ordered). Used when useInlineSequence == true.")]
    public List<Note> inlineSequence = new List<Note>();

    [Header("Proximity / Accept")]
    public Transform playerTransform;
    public float acceptDistance = 3f; // max distance allowed to accept submissions

    [Header("Events")]
    public UnityEvent onSongMatched; // invoked when sequence matches
    public UnityEvent onSongFailed;  // invoked when sequence does not match

    [Header("Targeting (optional)")]
    public bool autoTargetNearest = false;
    public LayerMask targetLayer;
    public float targetRadius = 5f;

    #region Unity lifecycle (safe subscribe)
    private void OnEnable()
    {
        StartCoroutine(WaitForManagerAndSubscribe());
    }

    private System.Collections.IEnumerator WaitForManagerAndSubscribe()
    {
        while (SongInputManager.Instance == null)
            yield return null;

        SongInputManager.Instance.OnSequenceSubmitted += HandleSequenceSubmitted;
        SongInputManager.Instance.OnCancelled += HandleCancelled;
    }

    private void OnDisable()
    {
        if (SongInputManager.Instance == null) return;
        SongInputManager.Instance.OnSequenceSubmitted -= HandleSequenceSubmitted;
        SongInputManager.Instance.OnCancelled -= HandleCancelled;
    }
    #endregion

    private void HandleCancelled()
    {
        // Designers may want feedback when player cancels near this interactable.
    }

    private void HandleSequenceSubmitted(List<Note> sequence)
    {
        // determine which "required" sequence to use
        List<Note> required = null;
        if (useInlineSequence)
        {
            required = inlineSequence;
            if (required == null || required.Count == 0)
            {
                Debug.LogWarning($"Interactable '{name}' set to use inline sequence but the list is empty.");
                return;
            }
        }
        else
        {
            if (requiredSong == null)
            {
                Debug.LogWarning($"Interactable '{name}' has no SongDefinition assigned and is not using inline sequence.");
                return;
            }
            required = requiredSong.notes;
        }

        // proximity check
        if (playerTransform != null)
        {
            float d = Vector3.Distance(playerTransform.position, transform.position);
            if (d > acceptDistance) return; // ignore submissions from far away
        }

        bool isMatch = SequenceMatchesRequired(sequence, required);
        if (isMatch)
        {
            // TODO: play success sound here

            if (autoTargetNearest)
            {
                var tgt = TargetingUtility.GetNearestTarget(transform.position, targetRadius, targetLayer);
                if (tgt != null)
                    Debug.Log($"{name} matched sequence and targeted {tgt.name}");
            }

            onSongMatched?.Invoke();
        }
        else
        {
            // TODO: play error sound here
            onSongFailed?.Invoke();
        }
    }

    // helper: compare submitted sequence to required sequence (ordered, exact length)
    private bool SequenceMatchesRequired(List<Note> seq, List<Note> required)
    {
        if (required == null || seq == null) return false;
        if (seq.Count != required.Count) return false;
        for (int i = 0; i < required.Count; i++)
            if (seq[i] != required[i]) return false;
        return true;
    }

    // keep the inlineSequence length sensible in the editor (max 7)
    private void OnValidate()
    {
        if (inlineSequence == null) inlineSequence = new List<Note>();
        if (inlineSequence.Count > 7) inlineSequence.RemoveRange(7, inlineSequence.Count - 7);
    }
}
