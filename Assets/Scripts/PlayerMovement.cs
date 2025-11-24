using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float baseSpeed = 5f;
    [SerializeField] private float jumpHeight = 10f;

    [Header("Sprinting & Stamina")]
    [SerializeField] private float sprintMultiplier = 1.8f;
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrainRate = 30f;
    [SerializeField] private float staminaRechargeRate = 40f;
    [SerializeField] private float rechargeDelay = 1f;
    [SerializeField] private Slider staminaSlider;

    [Header("Infinite Stamina (Soda Effect)")]
    public bool hasInfiniteStamina = false;
    public float infiniteStaminaDuration = 0f;
    private Coroutine infiniteStaminaCoroutine;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private string groundTag = "Ground";

    [Header("Inventory")]
    public InventoryManager inventoryManager;

    private Rigidbody2D body;
    private bool isGrounded;
    private float lastGroundedTime;
    private float coyoteTime = 0.1f;
    private Vector3 baseScale;
    private float currentStamina;
    private float lastSprintTime;
    private bool isSprinting;
    private bool canMove = true;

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
        if (!canMove) return;

        CheckGroundStatus();

        // Jump input
        if (Input.GetKeyDown(KeyCode.Space) &&
            (isGrounded || Time.time - lastGroundedTime < coyoteTime))
        {
            Jump();
        }

        // Item usage
        if (Input.GetKeyDown(KeyCode.E))
        {
            UseSelectedItem();
        }

        // Sprint input (for UI feedback only)
        bool horizontalInput = Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f;
        isSprinting = Input.GetKey(KeyCode.LeftShift) && horizontalInput;

              if (Input.GetKeyDown(KeyCode.F2))
        {
            Debug.Log($"=== PLAYER DEBUG ===");
            Debug.Log($"PlayerMovement script: {(this != null ? "EXISTS" : "NULL")}");
            Debug.Log($"InventoryManager reference: {(inventoryManager != null ? "SET" : "NULL")}");
            Debug.Log($"UIManager.Instance: {(UIManager.Instance != null ? "EXISTS" : "NULL")}");

            if (inventoryManager != null)
            {
                Debug.Log($"Inventory slots: {(inventoryManager.slots != null ? inventoryManager.slots.Length : "NULL")}");
                Debug.Log($"Selected slot: {inventoryManager.selectedSlot}");
            }
        }
    }

    private void FixedUpdate()
    {
        if (!canMove) return;

        float horizontalInput = Input.GetAxis("Horizontal");
        float currentSpeed = baseSpeed;

        // Handle stamina and sprinting
        if (isSprinting)
        {
            if (hasInfiniteStamina || currentStamina > 0)
            {
                currentSpeed *= sprintMultiplier;
                
                if (!hasInfiniteStamina)
                {
                    currentStamina -= staminaDrainRate * Time.fixedDeltaTime;
                    lastSprintTime = Time.time;
                }
            }
        }
        else if (Time.time - lastSprintTime > rechargeDelay && currentStamina < maxStamina)
        {
            if (!hasInfiniteStamina) // Only recharge if not in infinite stamina mode
            {
                currentStamina += staminaRechargeRate * Time.fixedDeltaTime;
            }
        }

        // Apply infinite stamina duration timer
        if (hasInfiniteStamina)
        {
            infiniteStaminaDuration -= Time.fixedDeltaTime;
            if (infiniteStaminaDuration <= 0)
            {
                EndInfiniteStamina();
            }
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

    private void UseSelectedItem()
    { 
        if (inventoryManager != null)
        {
            inventoryManager.UseSelectedItem(this); // Pass player reference
        }
        else
        {
            Debug.LogWarning("InventoryManager reference not set on player!");
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    private void UpdateStaminaUI()
    {
        if (staminaSlider == null) return;
        
        // Update slider value
        staminaSlider.value = currentStamina / maxStamina;
        
        // Change color based on stamina level
        Image fillImage = staminaSlider.fillRect.GetComponent<Image>();
        if (hasInfiniteStamina)
        {
            fillImage.color = new Color(0.2f, 0.8f, 1f); // Blue for infinite stamina
        }
        else
        {
            fillImage.color = currentStamina < 30f ? Color.red : new Color(0.3f, 0.7f, 0.3f);
        }
        
        // Show UI when relevant
        staminaSlider.gameObject.SetActive(
            isSprinting || currentStamina < maxStamina || hasInfiniteStamina
        );
    }

    // ===== INFINITE STAMINA SYSTEM =====
    public void ActivateInfiniteStamina(float duration)
    {
        Debug.Log($"Activating infinite stamina for {duration} seconds");
        
        hasInfiniteStamina = true;
        infiniteStaminaDuration = duration;
        currentStamina = maxStamina; // Reset stamina
        
        // Cancel any existing coroutine
        if (infiniteStaminaCoroutine != null)
        {
            StopCoroutine(infiniteStaminaCoroutine);
        }
        
        infiniteStaminaCoroutine = StartCoroutine(InfiniteStaminaRoutine());
        
        // Visual feedback
        ShowTemporaryMessage("Infinite Stamina!", 2f, Color.cyan);
    }

    private IEnumerator InfiniteStaminaRoutine()
    {
        while (infiniteStaminaDuration > 0)
        {
            yield return null;
        }
        
        EndInfiniteStamina();
    }

    private void EndInfiniteStamina()
    {
        hasInfiniteStamina = false;
        Debug.Log("Infinite stamina ended");
        
        // Visual feedback
        ShowTemporaryMessage("Stamina Normal", 1f, Color.yellow);
    }

    private void ShowTemporaryMessage(string message, float duration, Color color)
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowTemporaryMessage(message, duration, color);
        }
        else
        {
            Debug.Log(message);
        }
    }

    public float GetStaminaPercentage()
    {
        return currentStamina / maxStamina;
    }

    public void SetCanMove(bool canMove)
    {
        this.canMove = canMove;
    }
}