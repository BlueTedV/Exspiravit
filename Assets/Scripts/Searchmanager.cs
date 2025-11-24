using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class SearchManager : MonoBehaviour
{
    public static SearchManager Instance { get; private set; }

    [Header("Search Settings")]
    public LayerMask searchableObjectLayer;
    public float searchCheckInterval = 0.1f; // Faster checks for better responsiveness
    public KeyCode searchKey = KeyCode.Q;
    public float maxMovementDistance = 0.5f;
    public float promptDisplayDistance = 3f;
    public float promptFadeDuration = 0.3f;

    [Header("UI Elements")]
    public Slider searchProgressBar;
    public TMP_Text searchProgressText;
    public GameObject searchUIPanel;
    public float uiHideDelay = 0.5f;

    [Header("Prompt UI")]
    public TMP_Text interactionPromptText;
    public CanvasGroup promptCanvasGroup;
    public Vector2 promptOffset = new Vector2(0, 1.5f);

    [Header("Player Reference")]
    public Transform playerTransform;

    private SearchableObject currentTarget;
    private Coroutine searchCoroutine;
    private bool isSearching;
    private float searchStartTime;
    private float searchDuration;
    private Vector2 startPosition;
    private Coroutine fadeCoroutine;
    private bool promptShouldBeVisible = false;
    private float lastValidTargetTime = 0f;
    private const float targetTimeout = 0.5f; // Time before considering target invalid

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
        HideAllUI();
        StartCoroutine(CheckSearchableObjects());
    }

    private void HideAllUI()
    {
        if (searchUIPanel != null) searchUIPanel.SetActive(false);
        if (searchProgressBar != null) searchProgressBar.gameObject.SetActive(false);
        if (searchProgressText != null) searchProgressText.gameObject.SetActive(false);
        
        // Initialize prompt UI properly
        if (interactionPromptText != null)
        {
            interactionPromptText.gameObject.SetActive(false);
        }
        if (promptCanvasGroup != null)
        {
            promptCanvasGroup.alpha = 0f;
        }
    }

    private IEnumerator CheckSearchableObjects()
    {
        while (true)
        {
            UpdateSearchableTarget();
            yield return new WaitForSeconds(searchCheckInterval);
        }
    }

    private void UpdateSearchableTarget()
    {
        if (isSearching || playerTransform == null)
        {
            SetPromptVisibility(false);
            return;
        }

        SearchableObject newTarget = FindClosestValidTarget();
        
        // Only update target if it's different or if we need to hide the prompt
        if (newTarget != currentTarget)
        {
            currentTarget = newTarget;
            UpdatePromptVisibility();
        }
    }

    private SearchableObject FindClosestValidTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(playerTransform.position, promptDisplayDistance, searchableObjectLayer);
        
        SearchableObject closestValid = null;
        float closestDistance = float.MaxValue;

        foreach (var hit in hits)
        {
            SearchableObject obj = hit.GetComponent<SearchableObject>();
            if (obj != null && obj.CanBeSearched())
            {
                float distance = Vector2.Distance(playerTransform.position, hit.transform.position);
                if (distance < closestDistance && distance <= obj.searchRadius)
                {
                    closestDistance = distance;
                    closestValid = obj;
                    lastValidTargetTime = Time.time; // Update timeout
                }
            }
        }

        // If no valid target found, check if we should time out the current target
        if (closestValid == null && currentTarget != null)
        {
            if (Time.time - lastValidTargetTime > targetTimeout)
            {
                currentTarget = null;
            }
        }

        return closestValid;
    }

    private void UpdatePromptVisibility()
    {
        bool shouldBeVisible = (currentTarget != null && !isSearching);
        SetPromptVisibility(shouldBeVisible);
    }

    private void SetPromptVisibility(bool visible)
    {
        if (promptShouldBeVisible == visible) return; // No change needed
        
        promptShouldBeVisible = visible;
        
        if (visible && currentTarget != null)
        {
            ShowInteractionPrompt(currentTarget.objectName);
        }
        else
        {
            HideInteractionPrompt();
        }
    }

    private void Update()
    {
        HandleSearchInput();
        
        // Continuous check during search
        if (isSearching && playerTransform != null)
        {
            float distanceMoved = Vector2.Distance(playerTransform.position, startPosition);
            if (distanceMoved > maxMovementDistance)
            {
                CancelSearch();
            }
        }

        // Update prompt position if visible
        UpdatePromptPosition();
    }

    private void UpdatePromptPosition()
    {
        if (!promptShouldBeVisible || currentTarget == null || interactionPromptText == null || promptCanvasGroup == null) 
            return;

        if (promptCanvasGroup.alpha <= 0f) return; // Don't update position if invisible

        Vector3 targetPosition = currentTarget.transform.position + (Vector3)(Vector2)promptOffset;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(targetPosition);
        
        // Keep prompt on screen
        screenPos.x = Mathf.Clamp(screenPos.x, 100f, Screen.width - 100f);
        screenPos.y = Mathf.Clamp(screenPos.y, 100f, Screen.height - 100f);
        
        interactionPromptText.transform.position = screenPos;
    }

    private void HandleSearchInput()
    {
        if (currentTarget == null || isSearching) return;

        if (Input.GetKeyDown(searchKey))
        {
            StartSearch(currentTarget);
        }
    }

    public void StartSearch(SearchableObject target)
    {
        if (target == null || !target.CanBeSearched() || isSearching) return;

        float distance = Vector2.Distance(playerTransform.position, target.transform.position);
        if (distance > target.searchRadius) return;

        isSearching = true;
        startPosition = playerTransform.position;

        // Hide prompt immediately when searching starts
        SetPromptVisibility(false);

        ShowSearchUI(target);
        searchStartTime = Time.time;
        searchDuration = target.searchDuration;
        searchCoroutine = StartCoroutine(PerformSearch(target));
    }

    private IEnumerator PerformSearch(SearchableObject target)
    {
        while (isSearching)
        {
            float progress = (Time.time - searchStartTime) / searchDuration;
            UpdateSearchProgress(progress, target.objectName);

            if (progress >= 1f)
            {
                target.CompleteSearch();
                EndSearch();
                yield break;
            }

            yield return null;
        }
    }

    private void UpdateSearchProgress(float progress, string objectName)
    {
        if (searchProgressBar != null)
        {
            searchProgressBar.value = progress;
            searchProgressBar.gameObject.SetActive(true);
        }

        if (searchProgressText != null)
        {
            searchProgressText.text = $"Searching {objectName}: {Mathf.Round(progress * 100)}%";
            searchProgressText.gameObject.SetActive(true);
        }
    }

    public void CancelSearch()
    {
        if (searchCoroutine != null)
        {
            StopCoroutine(searchCoroutine);
            searchCoroutine = null;
        }

        isSearching = false;

        if (searchProgressText != null)
        {
            searchProgressText.text = "Search Canceled!";
            searchProgressText.color = Color.red;
        }

        StartCoroutine(HideSearchUIAfterDelay(true));
    }

    private void EndSearch()
    {
        isSearching = false;
        StartCoroutine(HideSearchUIAfterDelay(false));
    }

    private IEnumerator HideSearchUIAfterDelay(bool checkForPrompt)
    {
        yield return new WaitForSeconds(uiHideDelay);
        
        HideSearchUI();
        
        if (checkForPrompt)
        {
            UpdatePromptVisibility();
        }
    }

    private void HideSearchUI()
    {
        if (searchProgressBar != null) searchProgressBar.gameObject.SetActive(false);
        if (searchProgressText != null) 
        {
            searchProgressText.gameObject.SetActive(false);
            searchProgressText.color = Color.white;
        }
        if (searchUIPanel != null) searchUIPanel.SetActive(false);
    }

    private void ShowSearchUI(SearchableObject target)
    {
        if (searchUIPanel != null) searchUIPanel.SetActive(true);
        if (searchProgressBar != null)
        {
            searchProgressBar.gameObject.SetActive(true);
            searchProgressBar.maxValue = 1f;
            searchProgressBar.value = 0f;
        }
        if (searchProgressText != null)
        {
            searchProgressText.gameObject.SetActive(true);
            searchProgressText.text = $"Searching {target.objectName}...";
            searchProgressText.color = Color.white;
        }
    }

    public void OnObjectSearched(SearchableObject obj)
    {
        Debug.Log($"Searched: {obj.objectName}");
        // Add your game logic here
    }

    #region Stable Prompt System
    private void ShowInteractionPrompt(string objectName)
    {
        if (interactionPromptText == null || promptCanvasGroup == null) return;
        if (promptCanvasGroup.alpha >= 0.99f) return; // Already visible

        // Cancel any existing fade
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        interactionPromptText.text = $"[Q] Search {objectName}";
        interactionPromptText.gameObject.SetActive(true);

        // Fade in
        fadeCoroutine = StartCoroutine(FadeCanvasGroup(promptCanvasGroup, promptCanvasGroup.alpha, 1f, promptFadeDuration));
    }

    private void HideInteractionPrompt()
    {
        if (interactionPromptText == null || promptCanvasGroup == null) return;
        if (promptCanvasGroup.alpha <= 0.01f) return; // Already invisible

        // Cancel any existing fade
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        // Fade out completely
        fadeCoroutine = StartCoroutine(FadeCanvasGroup(promptCanvasGroup, promptCanvasGroup.alpha, 0f, promptFadeDuration, () => 
        {
            interactionPromptText.gameObject.SetActive(false);
        }));
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup canvasGroup, float startAlpha, float endAlpha, float duration, System.Action onComplete = null)
    {
        float elapsedTime = 0f;
        canvasGroup.alpha = startAlpha;

        while (elapsedTime < duration)
        {
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = endAlpha;
        
        if (onComplete != null) onComplete();
        
        fadeCoroutine = null; // Clear the coroutine reference
    }

    public void GiveItem(Item item, int amount = 1)
{
    if (item == null) return;
    
    // Try to add to inventory
    bool itemAdded = InventoryManager.Instance.AddItem(item, amount);
    
    if (itemAdded)
    {
        Debug.Log($"Received {amount}x {item.itemName}");
        
        // ADD THIS: Show floating text
        if (UIManager.Instance != null && currentTarget != null)
        {
            string displayText = amount > 1 ? $"{amount}x {item.itemName}" : item.itemName;
            UIManager.Instance.ShowItemReward(displayText, currentTarget.transform.position);
        }
    }
    else
    {
        Debug.Log("Inventory full! Could not add item.");
    }
}

public void GiveCoins(int amount)
{
    if (amount <= 0) return;
    
    // Use the existing GameManager system
    if (GameManager.Instance != null)
    {
        for (int i = 0; i < amount; i++)
        {
            GameManager.Instance.CollectCoin();
        }
        Debug.Log($"Gave {amount} coins through GameManager. Total: {GameManager.Instance.coinCount}");
    }
    else
    {
        Debug.LogError("GameManager not found! Coins not given.");
    }
    
    // ADD THIS: Show floating text
    if (UIManager.Instance != null && currentTarget != null)
    {
        UIManager.Instance.ShowCoinReward(amount, currentTarget.transform.position);
    }
}
    #endregion
}