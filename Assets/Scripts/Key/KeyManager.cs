using System;
using UnityEngine;

public class KeyManager : MonoBehaviour
{
    public static KeyManager Instance { get; private set; }

    public int TotalKeys { get; private set; } = 0;
    public int CollectedKeys { get; private set; } = 0;

    public event Action<int, int> OnKeyCountsChanged; // (collected, total)
    public event Action OnAllKeysCollected;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        // Notify UI immediately (safe invoke)
        OnKeyCountsChanged?.Invoke(CollectedKeys, TotalKeys);
    }

    public void RegisterKey()
    {
        TotalKeys++;
        OnKeyCountsChanged?.Invoke(CollectedKeys, TotalKeys);
    }

    public void UnregisterKey()
    {
        TotalKeys = Mathf.Max(0, TotalKeys - 1);
        CollectedKeys = Mathf.Min(CollectedKeys, TotalKeys);
        OnKeyCountsChanged?.Invoke(CollectedKeys, TotalKeys);
    }

    public void CollectKey()
    {
        CollectedKeys = Mathf.Clamp(CollectedKeys + 1, 0, TotalKeys);
        OnKeyCountsChanged?.Invoke(CollectedKeys, TotalKeys);

        // TODO: play key pickup sound / spawn VFX here
        AudioManager.Instance.PlaySound(AudioManager.Sound.CollectKey);

        if (CollectedKeys >= TotalKeys)
            OnAllKeysCollected?.Invoke();
    }

    public bool HasAllKeys => TotalKeys > 0 && CollectedKeys >= TotalKeys;
}
