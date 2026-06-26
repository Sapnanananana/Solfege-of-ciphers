using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Events;

public class Spellbook : MonoBehaviour
{
    [Serializable]
    public class SpellEntry
    {
        public string displayName;
        public SongDefinition song;
        public UnityEvent onCast;           // designer can wire effects, VFX, etc.

        [Header("Cast / Targeting")]
        public bool autoTargetNearest = false;
        public LayerMask targetLayer;
        public float targetRadius = 3f;
        public Transform effectOrigin;      // fallback: will use the Spellbook transform

        [Header("Gameplay")]
        public float cooldown = 0f;         // seconds
        [HideInInspector] public float lastCastTime = -999f;

        //[Header("Optional: parameters for common use")]
        //public int damage = 10;
    }

    public List<SpellEntry> spells = new List<SpellEntry>();

    // Option: whether spellbook should only accept submissions when player is in control
    public bool acceptAllSubmissions = true;

    private void OnEnable()
    {
        if (SongInputManager.Instance != null)
            SongInputManager.Instance.OnSequenceSubmitted += HandleSequenceSubmitted;
    }

    private void OnDisable()
    {
        if (SongInputManager.Instance != null)
            SongInputManager.Instance.OnSequenceSubmitted -= HandleSequenceSubmitted;
    }

    private void HandleSequenceSubmitted(List<Note> seq)
    {
        if (!acceptAllSubmissions) return;
        if (seq == null || seq.Count == 0) return;

        // Find all matching spells (exact ordered match)
        List<SpellEntry> matches = new List<SpellEntry>();
        foreach (var s in spells)
        {
            if (s.song == null) continue;
            if (SequenceMatchesRequired(seq, s.song)) matches.Add(s);
        }

        if (matches.Count == 0)
        {
            // no match — optionally provide feedback
            return;
        }

        // Choose best match: prefer longest song (more specific). If equal length, use first one.
        matches.Sort((a, b) => b.song.notes.Count.CompareTo(a.song.notes.Count));
        SpellEntry chosen = matches[0];

        // Check cooldown
        if (Time.time < chosen.lastCastTime + chosen.cooldown)
        {
            // on cooldown -> optionally play error sound / UI
            Debug.Log($"{chosen.displayName} is on cooldown.");
            return;
        }

        // perform casting: do auto-targeting if requested, then invoke UnityEvent
        if (chosen.autoTargetNearest)
        {
            Transform origin = chosen.effectOrigin != null ? chosen.effectOrigin : transform;
            var tgt = TargetingUtility.GetNearestTarget(origin.position, chosen.targetRadius, chosen.targetLayer);
            if (tgt != null)
            {
                // Optionally pass target info via a script on the target or via event parameters (UnityEvent with args).
                Debug.Log($"Spellbook: {chosen.displayName} targeted {tgt.name}");
            }
        }

        // invoke the designer-wired action
        chosen.onCast?.Invoke();

        // store cast time for cooldown
        chosen.lastCastTime = Time.time;
    }

    private bool SequenceMatchesRequired(List<Note> seq, SongDefinition def)
    {
        if (def == null || def.notes == null) return false;
        if (seq == null) return false;
        if (seq.Count != def.notes.Count) return false;
        for (int i = 0; i < def.notes.Count; i++)
            if (seq[i] != def.notes[i]) return false;
        return true;
    }
}