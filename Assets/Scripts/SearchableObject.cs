using UnityEngine;

public class SearchableObject : MonoBehaviour
{
    [Header("Search Settings")]
    public float searchDuration = 3f;
    public float searchRadius = 2f;
    public string objectName = "Unknown Object";
    public bool isSearched = false;
    
    [Header("Rewards")]
    public bool hasReward = true;
    [Range(0, 100)]
    public float coinChance = 50f; // 50% chance for coins
    
    [Header("Coin Rewards")]
    public int minCoins = 1;
    public int maxCoins = 5;
    
    [Header("Item Rewards")]
    public Item[] possibleItems; // Array of possible items to drop
    public int minItems = 1;
    public int maxItems = 1;

    [Header("Visual Feedback")]
    public Sprite searchedSprite;
    public SpriteRenderer spriteRenderer;
    public ParticleSystem searchEffect; // Optional: add particles when searched

    private void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>() ?? GetComponentInChildren<SpriteRenderer>();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, searchRadius);
    }

    public bool CanBeSearched()
    {
        return !isSearched && hasReward;
    }

    public void CompleteSearch()
    {
        isSearched = true;
        
        // Play search effect if available
        if (searchEffect != null)
        {
            searchEffect.Play();
        }

        // Change visual state
        if (searchedSprite != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = searchedSprite;
            spriteRenderer.color = new Color(0.7f, 0.7f, 0.7f, 1f); // Gray out
        }

        // Determine and give reward
        GiveReward();
    }

    private void GiveReward()
{
    if (!hasReward) return;

    float randomValue = Random.Range(0f, 100f);
    
    if (randomValue <= coinChance)
    {
        // Give coins through SearchManager
        int coinAmount = Random.Range(minCoins, maxCoins + 1);
        SearchManager.Instance.GiveCoins(coinAmount); // This now uses GameManager
    }
    else if (possibleItems.Length > 0)
    {
        // Give item logic remains the same
        int randomIndex = Random.Range(0, possibleItems.Length);
        Item randomItem = possibleItems[randomIndex];
        int itemCount = Random.Range(minItems, maxItems + 1);
        SearchManager.Instance.GiveItem(randomItem, itemCount);
    }
    else
    {
        // Fallback to coins
        int coinAmount = Random.Range(minCoins, maxCoins + 1);
        SearchManager.Instance.GiveCoins(coinAmount);
    }
}
}