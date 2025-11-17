using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float baseSpeed = 5f; // Renamed from 'speed'
    [SerializeField] private float jumpHeight = 10f;

    [Header("Sprinting")]
    [SerializeField] private float sprintMultiplier = 1.8f;
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrainRate = 30f; // Units per second
    [SerializeField] private float staminaRechargeRate = 40f;
    [SerializeField] private float rechargeDelay = 1f; // Delay before recharging

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private string groundTag = "Ground";

    // UI Reference
    [SerializeField] private Slider staminaSlider; // Assign in Inspector

    private Rigidbody2D body;
    private bool isGrounded;
    private float lastGroundedTime;
    private float coyoteTime = 0.1f;
    private Vector3 baseScale;

    // Stamina System
    private float currentStamina;
    private float lastSprintTime;
    private bool isSprinting;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        baseScale = new Vector3(
            Mathf.Abs(transform.localScale.x),
            Mathf.Abs(transform.localScale.y),
            transform.localScale.z
        );

        // Setup ground check if missing
        if (groundCheck == null)
        {
            GameObject gc = new GameObject("GroundCheck");
            gc.transform.SetParent(transform);
            gc.transform.localPosition = Vector3.down * 0.5f;
            groundCheck = gc.transform;
        }

        // Initialize stamina
        currentStamina = maxStamina;
        UpdateStaminaUI();
    }

    private void Update()
    {
        CheckGroundStatus();

        // Jump input
        if (Input.GetKeyDown(KeyCode.Space) &&
            (isGrounded || Time.time - lastGroundedTime < coyoteTime))
        {
            Jump();
        }

        // Sprint input handling (for UI and audio feedback)
        isSprinting = Input.GetKey(KeyCode.LeftShift) && Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f;
    }
    private void FixedUpdate()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float currentSpeed = baseSpeed;

        // Handle sprinting
        if (isSprinting && currentStamina > 0)
        {
            currentSpeed *= sprintMultiplier;
            currentStamina -= staminaDrainRate * Time.fixedDeltaTime;
            lastSprintTime = Time.time;
        }
        else if (Time.time - lastSprintTime > rechargeDelay && currentStamina < maxStamina)
        {
            currentStamina += staminaRechargeRate * Time.fixedDeltaTime;
        }

        // Clamp stamina values
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);

        // Apply movement
        body.velocity = new Vector2(horizontalInput * currentSpeed, body.velocity.y);

        // Sprite flipping
        if (horizontalInput < -0.01f)
        {
            transform.localScale = new Vector3(-baseScale.x, baseScale.y, baseScale.z);
        }
        else if (horizontalInput > 0.01f)
        {
            transform.localScale = new Vector3(baseScale.x, baseScale.y, baseScale.z);
        }

        UpdateStaminaUI();
    }
    private void CheckGroundStatus()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(
            groundCheck.position,
            groundCheckRadius
        );

        isGrounded = false;
        foreach (Collider2D col in hitColliders)
        {
            if (col.CompareTag(groundTag))
            {
                isGrounded = true;
                break;
            }
        }

        if (isGrounded) lastGroundedTime = Time.time;
    }

    private void Jump()
    {
        lastGroundedTime = 0;
        body.velocity = new Vector2(body.velocity.x, jumpHeight);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    private void UpdateStaminaUI()
    {
        if (staminaSlider == null) return; // Safety check
        
        // Update the slider value (0-1 range)
        staminaSlider.value = currentStamina / maxStamina;
        
        // Optional: Change color when low stamina
        Image fillImage = staminaSlider.fillRect.GetComponent<Image>();
        fillImage.color = currentStamina < 30f ? Color.red : new Color(0.3f, 0.7f, 0.3f); // Green to red
        
        // Toggle visibility (hide when full and not sprinting)
        staminaSlider.gameObject.SetActive(
            isSprinting || currentStamina < maxStamina
        );
    }

}