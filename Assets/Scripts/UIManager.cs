using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Temporary Messages")]
    public TMP_Text temporaryMessageText;
    public Image messageBackground;
    public float messageDuration = 2f;
    public float fadeDuration = 0.3f;
    public Vector2 messageOffset = new Vector2(0, 100f); // Offset from center

    [Header("Floating Text")]
    public GameObject floatingTextPrefab; // Create this later
    public Transform canvasTransform;

    [Header("Stamina UI")]
    public Slider staminaSlider;
    public TMP_Text staminaText;

    private Coroutine messageCoroutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Hide message UI initially
        if (temporaryMessageText != null) temporaryMessageText.gameObject.SetActive(false);
        if (messageBackground != null) messageBackground.gameObject.SetActive(false);
        
        // Safety check - make sure canvas is set
        if (canvasTransform == null)
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
            {
                canvasTransform = canvas.transform;
                Debug.Log("Found Canvas automatically");
            }
            else
            {
                Debug.LogWarning("Canvas not found! Assign it manually in Inspector.");
            }
        }
        
        // Set up stamina UI if available
        if (staminaSlider != null)
        {
            staminaSlider.gameObject.SetActive(false);
        }
    }

    
    /// <summary>
/// Shows a temporary message at the center of the screen
/// </summary>
public void ShowTemporaryMessage(string message, float duration, Color color)
{
    if (temporaryMessageText == null || messageBackground == null)
    {
        Debug.LogWarning("Temporary message UI not set up properly!");
        Debug.Log(message); // Fallback to console log
        return;
    }

    // Cancel any existing message
    if (messageCoroutine != null)
    {
        StopCoroutine(messageCoroutine);
        messageCoroutine = null;
    }

    // Set up the message
    temporaryMessageText.text = message;
    temporaryMessageText.color = color;
    temporaryMessageText.gameObject.SetActive(true);
    messageBackground.gameObject.SetActive(true);

    // POSITIONING FIX - CENTER ON SCREEN PROPERLY
    // Get canvas rect transform
    RectTransform canvasRect = canvasTransform.GetComponent<RectTransform>();
    
    // Reset anchors and position
    if (canvasRect != null)
    {
        // Set background panel to center
        RectTransform bgRect = messageBackground.GetComponent<RectTransform>();
        if (bgRect != null)
        {
            bgRect.anchorMin = new Vector2(0.5f, 0.5f);
            bgRect.anchorMax = new Vector2(0.5f, 0.5f);
            bgRect.pivot = new Vector2(0.5f, 0.5f);
            bgRect.anchoredPosition = Vector2.zero; // Center of canvas
            
            // Set size (optional, adjust as needed)
            bgRect.sizeDelta = new Vector2(300, 80); // Width x Height
        }
        
        // Set text to center within background
        RectTransform textRect = temporaryMessageText.GetComponent<RectTransform>();
        if (textRect != null)
        {
            textRect.anchorMin = new Vector2(0, 0);
            textRect.anchorMax = new Vector2(1, 1);
            textRect.pivot = new Vector2(0.5f, 0.5f);
            textRect.anchoredPosition = Vector2.zero;
            
            // Add padding
            textRect.offsetMin = new Vector2(20, 20);
            textRect.offsetMax = new Vector2(-20, -20);
        }
    }

    // Start show/hide coroutine
    messageCoroutine = StartCoroutine(ShowMessageCoroutine(duration));
}

    private IEnumerator ShowMessageCoroutine(float duration)
    {
        // Fade in
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            float alpha = elapsed / fadeDuration;
            SetMessageAlpha(alpha);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Wait at full opacity
        yield return new WaitForSeconds(duration);

        // Fade out
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            float alpha = 1f - (elapsed / fadeDuration);
            SetMessageAlpha(alpha);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Hide completely
        SetMessageAlpha(0f);
        temporaryMessageText.gameObject.SetActive(false);
        messageBackground.gameObject.SetActive(false);
    }

    private void SetMessageAlpha(float alpha)
    {
        if (temporaryMessageText != null)
        {
            Color textColor = temporaryMessageText.color;
            textColor.a = alpha;
            temporaryMessageText.color = textColor;
        }

        if (messageBackground != null)
        {
            Color bgColor = messageBackground.color;
            bgColor.a = alpha * 0.7f; // Background slightly more transparent
            messageBackground.color = bgColor;
        }
    }

    /// <summary>
    /// Shows floating text at a world position
    /// </summary>
    /// <summary>
/// Shows floating text at a world position
/// </summary>
public void ShowFloatingText(string text, Vector3 worldPosition, Color color, float duration = 1.5f)
{
    if (floatingTextPrefab == null)
    {
        Debug.LogError("FloatingTextPrefab not assigned in UIManager!");
        return;
    }

    if (canvasTransform == null)
    {
        Debug.LogError("CanvasTransform not assigned in UIManager!");
        return;
    }

    // Instantiate WITHOUT parent first
    GameObject textObj = Instantiate(floatingTextPrefab);
    
    // Get the TMP Text component
    TMP_Text tmpText = textObj.GetComponent<TMP_Text>();
    if (tmpText == null)
    {
        Debug.LogError("FloatingTextPrefab missing TMP_Text component!");
        Destroy(textObj);
        return;
    }

    // Configure the text
    tmpText.text = text;
    tmpText.color = color;

    // Set parent AFTER instantiation
    textObj.transform.SetParent(canvasTransform, false);

    // Position the text - FIXED VERSION
    // Convert world position to screen position
    Vector3 screenPosition = Camera.main.WorldToScreenPoint(worldPosition);
    
    // Add offset to position text above the object (adjust Y value as needed)
    screenPosition.y += 80f; // This puts text 80 pixels above the object
    
    // Ensure text stays on screen
    screenPosition.x = Mathf.Clamp(screenPosition.x, 20f, Screen.width - 20f);
    screenPosition.y = Mathf.Clamp(screenPosition.y, 20f, Screen.height - 20f);
    
    textObj.transform.position = screenPosition;

    // Start the animation coroutine
    StartCoroutine(FloatingTextAnimation(textObj.transform, tmpText, duration));
}
    
    private IEnumerator FloatingTextAnimation(Transform textTransform, TMP_Text textComponent, float duration)
{
    float elapsedTime = 0f;
    Vector3 startPosition = textTransform.position;
    Vector3 endPosition = startPosition + Vector3.up * 30f; // Move up 30 pixels (less than before)

    // Animation loop
    while (elapsedTime < duration)
    {
        // Move up slightly
        textTransform.position = Vector3.Lerp(startPosition, endPosition, elapsedTime / duration);
        
        // Fade out (start fading after half the duration)
        if (elapsedTime > duration * 0.5f)
        {
            float fadeProgress = (elapsedTime - duration * 0.5f) / (duration * 0.5f);
            Color color = textComponent.color;
            color.a = Mathf.Lerp(1f, 0f, fadeProgress);
            textComponent.color = color;
        }

        elapsedTime += Time.deltaTime;
        yield return null;
    }

    // Clean up
    Destroy(textTransform.gameObject);
}

    /// <summary>
    /// Convenience method for showing coin rewards
    /// </summary>
    public void ShowCoinReward(int amount, Vector3 position)
    {
        string text = $"+{amount} Coin{(amount == 1 ? "" : "s")}!";
        ShowFloatingText(text, position, new Color(1f, 0.8f, 0f), 1.5f); // Gold color
    }

    /// <summary>
    /// Convenience method for showing item rewards
    /// </summary>
    public void ShowItemReward(string itemName, Vector3 position)
    {
        string text = $"{itemName}!";
        ShowFloatingText(text, position, new Color(0.2f, 0.8f, 1f), 1.5f); // Blue color
    }

    /// <summary>
    /// Updates the stamina UI display
    /// </summary>
    public void UpdateStaminaUI(float staminaPercentage)
    {
        if (staminaSlider != null)
        {
            staminaSlider.value = staminaPercentage;
            staminaSlider.gameObject.SetActive(true);
        }

        if (staminaText != null)
        {
            staminaText.text = Mathf.Round(staminaPercentage * 100f).ToString() + "%";
            staminaText.gameObject.SetActive(true);
        }
    }
}