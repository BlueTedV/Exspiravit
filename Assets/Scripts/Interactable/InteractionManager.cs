using UnityEngine;
using System.Collections;
using TMPro;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance { get; private set; }

    [Header("Interaction Settings")]
    public LayerMask interactableLayer;
    public float interactionCheckInterval = 0.2f;
    public KeyCode interactionKey = KeyCode.Q;

    [Header("UI")]
    public TMP_Text interactionPromptText;
    public CanvasGroup promptCanvasGroup;
    public Vector2 promptOffset = new Vector2(0, 1.5f);
    public float promptFadeDuration = 0.3f;

    [Header("Player Reference")]
    public Transform playerTransform;

    private Interactable currentInteractable;
    private Coroutine fadeCoroutine;
    private bool promptShouldBeVisible = false;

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
        HideInteractionPrompt();
        StartCoroutine(CheckInteractables());
    }

    private IEnumerator CheckInteractables()
    {
        while (true)
        {
            CheckForInteractables();
            yield return new WaitForSeconds(interactionCheckInterval);
        }
    }

    private void CheckForInteractables()
    {
        if (playerTransform == null) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(playerTransform.position, 5f, interactableLayer);

        Interactable closestValid = null;
        float closestDistance = float.MaxValue;

        foreach (var hit in hits)
        {
            Interactable interactable = hit.GetComponent<Interactable>();
            if (interactable != null && interactable.CanInteract())
            {
                float distance = Vector2.Distance(playerTransform.position, hit.transform.position);
                if (distance < closestDistance && distance <= interactable.interactionRange)
                {
                    closestDistance = distance;
                    closestValid = interactable;
                }
            }
        }

        if (closestValid != currentInteractable)
        {
            currentInteractable = closestValid;
            UpdatePromptVisibility();
        }
    }

    private void Update()
    {
        HandleInteractionInput();
        
        // Update prompt position if visible
        if (currentInteractable != null && promptShouldBeVisible && interactionPromptText != null && promptCanvasGroup != null)
        {
            if (promptCanvasGroup.alpha > 0f) // Only update if visible
            {
                Vector3 targetPosition = currentInteractable.transform.position + (Vector3)(Vector2)promptOffset;
                Vector3 screenPos = Camera.main.WorldToScreenPoint(targetPosition);
                
                // Keep prompt on screen
                screenPos.x = Mathf.Clamp(screenPos.x, 100f, Screen.width - 100f);
                screenPos.y = Mathf.Clamp(screenPos.y, 100f, Screen.height - 100f);
                
                interactionPromptText.transform.position = screenPos;
            }
        }
    }

    private void HandleInteractionInput()
    {
        if (currentInteractable == null) return;

        if (Input.GetKeyDown(interactionKey))
        {
            currentInteractable.Interact();
        }
    }

    private void UpdatePromptVisibility()
    {
        bool shouldBeVisible = (currentInteractable != null);
        if (promptShouldBeVisible == shouldBeVisible) return; // No change needed
        
        promptShouldBeVisible = shouldBeVisible;
        
        if (shouldBeVisible && currentInteractable != null)
        {
            ShowInteractionPrompt(currentInteractable.interactionPrompt);
        }
        else
        {
            HideInteractionPrompt();
        }
    }

    private void ShowInteractionPrompt(string promptText)
    {
        if (interactionPromptText == null || promptCanvasGroup == null) return;
        if (promptCanvasGroup.alpha >= 0.99f) return; // Already visible

        // Cancel any existing fade
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        interactionPromptText.text = $"[{interactionKey}] {promptText}";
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

        // Fade out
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
        
        fadeCoroutine = null;
    }
}