using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if TMP_PRESENT
using TMPro;
#endif

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI keysText;
    public string format = "{0}/{1}";           // {0} = collected, {1} = total

    private void Start()
    {
        if (KeyManager.Instance != null)
        {
            KeyManager.Instance.OnKeyCountsChanged += UpdateKeys;
            UpdateKeys(KeyManager.Instance.CollectedKeys, KeyManager.Instance.TotalKeys);
        }
    }

    private void OnDisable()
    {
        if (KeyManager.Instance != null)
            KeyManager.Instance.OnKeyCountsChanged -= UpdateKeys;
    }

    private void UpdateKeys(int collected, int total)
    {
        string text = string.Format(format, collected, total);

        if (keysText != null) keysText.text = text;
    }
}