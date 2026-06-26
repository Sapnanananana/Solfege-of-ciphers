using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public enum Note : byte
{
    Do = 1, // Key 1
    Re = 2, // Key 2
    Mi = 3, // Key 3
    Fa = 4, // Key 4
    So = 5, // Key 5
    La = 6, // Key 6
    Ti = 7  // Key 7
}

[CreateAssetMenu(menuName = "SongDefinition")]
public class SongDefinition : ScriptableObject
{
    public string songName;
    public List<Note> notes = new List<Note>(); //Ordered list of notes that compose the song (min 1, max 7)

    private void OnValidate()
    {
        if (notes == null) notes = new List<Note>();
        if (notes.Count > 7) notes.RemoveRange(7, notes.Count - 7);
    }
}

public class SongInputManager : MonoBehaviour
{
    public static SongInputManager Instance { get; private set; }

    public float autoSubmitTimeout = 2f;

    public Key confirmKey = Key.Enter; 
    public Key cancelKey = Key.Backspace;

    // Runtime
    public List<Note> currentSequence { get; private set; } = new List<Note>();
    public float timeSinceLastInput { get; private set; }

    public event Action<Note> OnNoteAdded;
    public event Action OnCancelled;
    public event Action<List<Note>> OnSequenceSubmitted;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        // Make sure Input System is active in player settings.
        timeSinceLastInput = 0f;
    }

    private void Update()
    {
        if (Keyboard.current == null) return; // safety

        // Check note keys 1..7 (top row and numpad)
        // We'll map both Digit1..Digit7 and Numpad1..Numpad7 to notes
        for (int i = 1; i <= 7; i++)
        {
            Key topRowKey = Key.Digit1 + (i - 1); // Key.Digit1..Digit7
            Key numpadKey = Key.Numpad1 + (i - 1); // Key.Numpad1..Numpad7

            if (Keyboard.current[topRowKey].wasPressedThisFrame || Keyboard.current[numpadKey].wasPressedThisFrame)
            {
                AddNote((Note)i);
            }
        }

        // Confirm via Enter or NumpadEnter
        if (Keyboard.current[Key.Enter].wasPressedThisFrame || Keyboard.current[Key.NumpadEnter].wasPressedThisFrame)
        {
            SubmitSequence();
        }

        // Cancel
        if (Keyboard.current[cancelKey].wasPressedThisFrame)
        {
            CancelSequence();
        }

        // Auto-timeout submit
        if (currentSequence.Count > 0)
        {
            timeSinceLastInput += Time.deltaTime;
            if (autoSubmitTimeout > 0f && timeSinceLastInput >= autoSubmitTimeout)
            {
                SubmitSequence();
            }
        }
    }

    public Transform player;
    public void AddNote(Note n)
    {
        //if (currentSequence.Count >= 7) return; // max length

        currentSequence.Add(n);
        timeSinceLastInput = 0f;
        OnNoteAdded?.Invoke(n);

        AudioManager.Instance.PlayNote((int)n);

        var t = PoolManager.Instance.GetFloatingText(); 
        t.Init(player.transform.position, n.ToString(), (int)n);
    }

    public void SubmitSequence()
    {
        if (currentSequence.Count == 0) return;

        // Copy to avoid mutation after event
        var seqCopy = new List<Note>(currentSequence);
        OnSequenceSubmitted?.Invoke(seqCopy);

        // Reset after submit
        currentSequence.Clear();
        timeSinceLastInput = 0f;
    }

    public void CancelSequence()
    {
        if (currentSequence.Count == 0) return;
        currentSequence.Clear();
        timeSinceLastInput = 0f;
        OnCancelled?.Invoke();

        // TODO: play cancel sound here
    }

    public void ForceSubmit(List<Note> sequence)
    {
        OnSequenceSubmitted?.Invoke(sequence != null ? new List<Note>(sequence) : new List<Note>());
    }
}


/// <summary>
/// Small utility to find the nearest GameObject matching a LayerMask within a radius.
/// Designers can extend this to find components instead of GameObjects.
/// </summary>
public static class TargetingUtility
{
    public static GameObject GetNearestTarget(Vector3 origin, float radius, LayerMask layerMask)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, radius, layerMask);
        if (hits == null || hits.Length == 0) return null;

        GameObject best = null;
        float bestDist = float.MaxValue;
        foreach (var c in hits)
        {
            float d = Vector2.SqrMagnitude((Vector2)c.transform.position - (Vector2)origin);
            if (d < bestDist)
            {
                bestDist = d;
                best = c.gameObject;
            }
        }
        return best;
    }
}