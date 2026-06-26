using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class KeyCollectible : MonoBehaviour
{
    private bool collected = false;

    private void Start()
    {
        // Register presence of one more key in the level
        if (KeyManager.Instance != null)
            KeyManager.Instance.RegisterKey();
    }

    private void OnDisable()
    {
        // If collectible is removed before player collects, unregister
        if (!collected && KeyManager.Instance != null)
            KeyManager.Instance.UnregisterKey();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;
        if (!collision.CompareTag("Player")) return;

        collected = true;

        // Register collection
        if (KeyManager.Instance != null)
            KeyManager.Instance.CollectKey();

        // TODO: play pickup sound and spawn floating text at transform.position
        // Example: FloatingText.Spawn("Key!", transform.position);

        // Remove object (or disable renderer/collider and play pickup animation)
        Destroy(gameObject);
    }
}