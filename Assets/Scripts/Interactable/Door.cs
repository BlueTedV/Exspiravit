using UnityEngine;

public class Door : Interactable
{
    [Header("Door Settings")]
    public bool isOpen = false;
    public AudioClip doorOpenSound;
    public float openDuration = 5f; // 0 = permanent open

    [Header("Collision Settings")]
    public Collider2D doorCollider; // Can be any type of collider
    public Collider2D[] additionalColliders; // Any other colliders to toggle

    private bool isOpening = false;

    protected override void Start()
    {
        base.Start();
        
        // Auto-find door collider if not assigned
        if (doorCollider == null)
        {
            // Look for any collider component on this object
            doorCollider = GetComponent<Collider2D>();
            
            // If multiple colliders exist, prefer BoxCollider2D
            BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
            if (boxCollider != null)
            {
                doorCollider = boxCollider;
            }
            else
            {
                CircleCollider2D circleCollider = GetComponent<CircleCollider2D>();
                if (circleCollider != null)
                {
                    doorCollider = circleCollider;
                }
                else
                {
                    PolygonCollider2D polyCollider = GetComponent<PolygonCollider2D>();
                    if (polyCollider != null)
                    {
                        doorCollider = polyCollider;
                    }
                }
            }
        }

        // Initialize door state
        UpdateDoorState();
    }

    public override void Interact()
    {
        if (isOpening) return;

        if (!isOpen)
        {
            OpenDoor();
        }
        else if (openDuration > 0)
        {
            CloseDoor();
        }
    }

    private void OpenDoor()
    {
        isOpening = true;
        isOpen = true;
        
        SetOpenedState();
        UpdateDoorState();
        
        // Optional: Play sound
        if (doorOpenSound != null)
        {
            AudioSource.PlayClipAtPoint(doorOpenSound, transform.position);
        }

        // Show floating text
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowFloatingText("Door Opened!", transform.position + Vector3.up * 0.5f, Color.green);
        }

        // Close door after duration if specified
        if (openDuration > 0)
        {
            Invoke("CloseDoor", openDuration);
        }

        isOpening = false;
    }

    private void CloseDoor()
    {
        isOpening = true;
        isOpen = false;
        
        SetClosedState();
        UpdateDoorState();
        
        // Optional: Play sound
        if (doorOpenSound != null)
        {
            AudioSource.PlayClipAtPoint(doorOpenSound, transform.position);
        }

        // Show floating text
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowFloatingText("Door Closed!", transform.position + Vector3.up * 0.5f, Color.red);
        }

        isOpening = false;
    }

    private void UpdateDoorState()
    {
        if (doorCollider != null)
        {
            doorCollider.enabled = !isOpen; // Enable when closed, disable when open
        }

        // Update additional colliders
        if (additionalColliders != null)
        {
            foreach (var collider in additionalColliders)
            {
                if (collider != null)
                {
                    collider.enabled = !isOpen;
                }
            }
        }
    }

    public override bool CanInteract()
    {
        interactionPrompt = isOpen ? "Close Door" : "Open Door";
        return canInteract && !isOpening;
    }

    // Visual feedback for editor
    private void OnValidate()
    {
        if (doorCollider != null)
        {
            doorCollider.enabled = !isOpen;
        }
    }
}