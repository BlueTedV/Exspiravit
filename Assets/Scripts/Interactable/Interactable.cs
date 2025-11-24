using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [Header("Interaction Settings")]
    public string interactionPrompt = "Interact";
    public float interactionRange = 2f;
    public bool canInteract = true;

    [Header("Visual Feedback")]
    public Sprite openedSprite;
    public Sprite closedSprite;
    public SpriteRenderer spriteRenderer;

    protected virtual void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>() ?? GetComponentInChildren<SpriteRenderer>();
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }

    // Called when player is near and presses interact key
    public virtual bool CanInteract()
    {
        return canInteract;
    }

    // Called when player interacts
    public abstract void Interact();

    // Visual state change
    protected virtual void SetOpenedState()
    {
        if (spriteRenderer != null && openedSprite != null)
        {
            spriteRenderer.sprite = openedSprite;
        }
        canInteract = false;
    }

    protected virtual void SetClosedState()
    {
        if (spriteRenderer != null && closedSprite != null)
        {
            spriteRenderer.sprite = closedSprite;
        }
        canInteract = true;
    }
}