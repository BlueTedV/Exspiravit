using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Player Reference")]
    [SerializeField] private Transform player; // Drag player here in Inspector
    
    [Header("Follow Settings")]
    [SerializeField] private float followSpeed = 5f; // Smoothness of camera movement
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f); // Default for 2D: (0,1,-10)
    
    [Header("Boundary Constraints")]
    [SerializeField] private bool useLevelBounds = true;
    [SerializeField] private Vector2 minBounds = new Vector2(-50f, -10f); // Left/Bottom edge
    [SerializeField] private Vector2 maxBounds = new Vector2(50f, 30f);   // Right/Top edge
    
    [Header("Dead Zone (Optional)")]
    [Tooltip("Fraction of screen where camera won't move (0.2 = 20% from edges)")]
    [SerializeField] private Vector2 deadZone = new Vector2(0.15f, 0.1f); // X=horizontal, Y=vertical

    private Vector3 velocity = Vector3.zero;
    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
        // Auto-find player if not assigned
        if (player == null && FindObjectOfType<PlayerMovement>() != null)
        {
            player = FindObjectOfType<PlayerMovement>().transform;
        }
    }

    private void LateUpdate() // Runs AFTER player movement
    {
        if (player == null) return;
        
        Vector3 targetPosition = CalculateTargetPosition();
        ApplyBoundaryConstraints(ref targetPosition);
        SmoothFollow(targetPosition);
    }

    private Vector3 CalculateTargetPosition()
    {
        Vector3 target = player.position + offset;
        
        // Apply dead zone (only move camera when player nears screen edges)
        if (deadZone != Vector2.zero && cam != null)
        {
            float halfWidth = cam.orthographicSize * cam.aspect;
            float halfHeight = cam.orthographicSize;
            
            float deadZoneWidth = halfWidth * deadZone.x * 2;
            float deadZoneHeight = halfHeight * deadZone.y * 2;
            
            Vector3 cameraCenter = transform.position;
            float leftLimit = cameraCenter.x - halfWidth + deadZoneWidth;
            float rightLimit = cameraCenter.x + halfWidth - deadZoneWidth;
            float bottomLimit = cameraCenter.y - halfHeight + deadZoneHeight;
            float topLimit = cameraCenter.y + halfHeight - deadZoneHeight;
            
            // Only move camera if player leaves dead zone
            if (player.position.x < leftLimit || player.position.x > rightLimit ||
                player.position.y < bottomLimit || player.position.y > topLimit)
            {
                return target;
            }
            return transform.position; // Stay still within dead zone
        }
        
        return target;
    }

    private void ApplyBoundaryConstraints(ref Vector3 position)
    {
        if (!useLevelBounds) return;
        
        position.x = Mathf.Clamp(position.x, minBounds.x, maxBounds.x);
        position.y = Mathf.Clamp(position.y, minBounds.y, maxBounds.y);
    }

    private void SmoothFollow(Vector3 targetPosition)
    {
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            1f / followSpeed
        );
    }

    // Visualize boundaries in editor (optional)
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying && useLevelBounds)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(new Vector3(minBounds.x, minBounds.y), new Vector3(maxBounds.x, minBounds.y));
            Gizmos.DrawLine(new Vector3(maxBounds.x, minBounds.y), new Vector3(maxBounds.x, maxBounds.y));
            Gizmos.DrawLine(new Vector3(maxBounds.x, maxBounds.y), new Vector3(minBounds.x, maxBounds.y));
            Gizmos.DrawLine(new Vector3(minBounds.x, maxBounds.y), new Vector3(minBounds.x, minBounds.y));
        }
    }
}   