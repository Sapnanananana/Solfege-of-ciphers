using TMPro;
using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("Sprites")]
    [Tooltip("Sprite to show after the door is opened")]
    public Sprite openSprite1;
    public Sprite openSprite2;
    public SpriteRenderer spriteRenderer1;
    public SpriteRenderer spriteRenderer2;

    [Header("Interaction")]
    public string messageText = "Play DO";
    public TextMeshProUGUI uiMessageText;
    public GameObject uiMessagePanel;

    public Collider2D doorCollider1;
    public Collider2D doorCollider2;
    public GameObject sign;
    private bool opened = false;

    private void Start()
    {
        if (uiMessageText != null)
        {
            uiMessageText.text = "";
            uiMessagePanel.SetActive(false);
        }
    }

    // Called by InteractableSongReceiver.onSongMatched
    public void OpenDoor()
    {
        if (opened) return;
        opened = true;

        // TODO: play door-open sound / spawn VFX here

        if (openSprite1 != null)
        {
            spriteRenderer1.sprite = openSprite1;
            spriteRenderer2.sprite = openSprite2;
        }

        if (doorCollider1 != null)
        {
            doorCollider1.enabled = false;
            doorCollider2.enabled = false;
            sign.SetActive(false);
        }

        // Clear the message when door opens
        if (uiMessageText != null)
            uiMessageText.text = "";
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (uiMessageText != null)
            {
                uiMessageText.text = messageText;
                uiMessagePanel.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (uiMessageText != null)
            {
                uiMessageText.text = "";
                uiMessagePanel.SetActive(false);
            }
        }
    }
}