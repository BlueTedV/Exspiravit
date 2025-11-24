using UnityEngine;
using TMPro; // Use this if using TextMeshPro (recommended)
// using UnityEngine.UI; // Use this for standard Text (delete TMP lines below)

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    public int coinCount = 0;
    public TMP_Text coinText; // For TextMeshPro
    // public Text coinText; // For standard UI Text
    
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

    public void CollectCoins(int amount)
{
    if (amount <= 0) return;
    
    coinCount += amount;
    UpdateCoinDisplay();
    Debug.Log($"Collected {amount} coins. Total: {coinCount}");
}


    public void CollectCoin()
    {
        CollectCoins(1);
    }

    private void UpdateCoinDisplay()
    {
        if (coinText != null) 
        {
            coinText.text = $"Coins: {coinCount}";
            coinText.gameObject.SetActive(coinCount > 0); // Hide when 0
        }
    }
}