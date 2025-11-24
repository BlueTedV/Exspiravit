using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;


public class InventoryManager : MonoBehaviour
{
     public static InventoryManager Instance { get; private set; }

    [System.Serializable]
    public class InventorySlot
    {
        public Item item;
        public int amount;
        public Image iconImage;
        public GameObject highlight;
        public TMP_Text stackText; // For showing stack count
    }

  public InventorySlot[] slots = new InventorySlot[4];
    public int selectedSlot = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) slots[i] = new InventorySlot();
            UpdateSlotUI(i);
        }
        UpdateSelection();
    }

    private void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        // Keyboard shortcuts
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectSlot(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectSlot(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SelectSlot(3);
    }

    public void SelectSlot(int index)
    {
        selectedSlot = index;
        UpdateSelection();
    }

    void UpdateSelection()
    {
        // Disable all highlights
        foreach (var slot in slots)
        {
            if (slot.highlight != null) slot.highlight.SetActive(false);
        }
        
        // Enable selected highlight
        if (slots[selectedSlot].highlight != null)
            slots[selectedSlot].highlight.SetActive(true);
    }

      public bool AddItem(Item item, int amount = 1)
    {
        if (item == null) return false;

        // Try to stack with existing items
        if (item.maxStack > 1)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].item == item && slots[i].amount < item.maxStack)
                {
                    int spaceLeft = item.maxStack - slots[i].amount;
                    int addAmount = Mathf.Min(amount, spaceLeft);
                    
                    slots[i].amount += addAmount;
                    UpdateSlotUI(i);
                    
                    amount -= addAmount;
                    if (amount <= 0) return true;
                }
            }
        }

        // Find empty slots
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].item == null && amount > 0)
            {
                slots[i].item = item;
                slots[i].amount = Mathf.Min(amount, item.maxStack);
                UpdateSlotUI(i);
                
                amount -= slots[i].amount;
                if (amount <= 0) return true;
            }
        }

        return amount <= 0; // Return true if all items were added
    }

    // Replace your UseSelectedItem method with this:
    // Update the UseSelectedItem method signature:
    public void UseSelectedItem(PlayerMovement player = null)
{
    // Debug logging to identify the issue
    Debug.Log($"UseSelectedItem called. Player reference: {(player != null ? "SET" : "NULL")}");
    
    // Get player if not provided
    if (player == null)
    {
        player = FindObjectOfType<PlayerMovement>();
        Debug.Log($"Player found through FindObjectOfType: {(player != null ? "YES" : "NO")}");
        
        if (player == null)
        {
            Debug.LogError("ERROR: PlayerMovement not found in scene!");
            
            // Try to find player by tag as fallback
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.GetComponent<PlayerMovement>();
                Debug.Log($"Found player by tag: {(player != null ? "YES" : "NO")}");
            }
            
            if (player == null)
            {
                Debug.LogError("ERROR: Could not find PlayerMovement component anywhere!");
                return;
            }
        }
    }

    // Validate slot selection
    if (selectedSlot < 0 || selectedSlot >= slots.Length)
    {
        Debug.LogError($"ERROR: Invalid slot selected: {selectedSlot}. Valid range: 0-{slots.Length-1}");
        
        // Show error message with null safety
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowTemporaryMessage("Invalid slot selected!", 1f, Color.red);
        }
        return;
    }

    InventorySlot slot = slots[selectedSlot];
    Debug.Log($"Selected slot {selectedSlot}. Item: {(slot.item != null ? slot.item.itemName : "NULL")}, Amount: {slot.amount}");

    // Validate item exists
    if (slot.item == null || slot.amount <= 0)
    {
        Debug.LogWarning($"WARNING: No valid item in slot {selectedSlot}. Item: {(slot.item != null ? slot.item.itemName : "NULL")}, Amount: {slot.amount}");
        
        // Show UI feedback that no item can be used - WITH NULL CHECK
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowTemporaryMessage("No item to use!", 1f, Color.red);
        }
        else
        {
            Debug.LogWarning("UIManager not available for error message");
        }
        
        return;
    }

    try
    {
        Debug.Log($"Attempting to use item: {slot.item.itemName}");
        
        // Use the item - WITH NULL CHECK
        if (slot.item != null)
        {
            slot.item.Use(player);
            Debug.Log($"Item used successfully: {slot.item.itemName}");
        }
        else
        {
            Debug.LogError("ERROR: Item in slot is null!");
            return;
        }

        // Consume the item if it's consumable
        if (slot.item.itemType == Item.ItemType.Consumable)
        {
            slot.amount--;
            Debug.Log($"Item consumed. Remaining amount: {slot.amount}");
            
            if (slot.amount <= 0)
            {
                Debug.Log($"Item slot cleared: {slot.item.itemName}");
                slot.item = null;
            }
            
            UpdateSlotUI(selectedSlot);
            
            // Show success message - WITH NULL CHECK
            if (UIManager.Instance != null)
            {
                string message = slot.item != null ? $"Used {slot.item.itemName}" : "Item consumed";
                UIManager.Instance.ShowTemporaryMessage(message, 1f, Color.green);
            }
        }
    }
    catch (System.Exception e)
    {
        Debug.LogError($"ERROR using item: {e.Message}\n{e.StackTrace}");
        
        // Show error message - WITH NULL CHECK
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowTemporaryMessage("Error using item!", 1f, Color.red);
        }
    }
}

    private void UpdateSlotUI(int slotIndex)
    {
        var slot = slots[slotIndex];
        if (slot.iconImage == null) return;
        
        if (slot.item != null)
        {
            slot.iconImage.sprite = slot.item.icon;
            slot.iconImage.color = Color.white;
            
            if (slot.stackText != null)
            {
                slot.stackText.text = slot.amount > 1 ? slot.amount.ToString() : "";
                slot.stackText.gameObject.SetActive(slot.amount > 1);
            }
        }
        else
        {
            slot.iconImage.sprite = null;
            slot.iconImage.color = Color.clear;
            
            if (slot.stackText != null)
            {
                slot.stackText.text = "";
                slot.stackText.gameObject.SetActive(false);
            }
        }
    }

    public void DebugUseSelectedItem(PlayerMovement player)
{
    Debug.Log("=== DEBUG UseSelectedItem ===");
    Debug.Log("Line 1: Checking player reference");
    if (player == null) { Debug.Log("Player is null"); }
    
    Debug.Log("Line 2: Checking selected slot bounds");
    if (selectedSlot < 0 || selectedSlot >= slots.Length) { Debug.Log("Slot bounds error"); }
    
    Debug.Log("Line 3: Checking slot exists");
    if (slots == null) { Debug.Log("Slots array is null"); }
    else if (selectedSlot < slots.Length && slots[selectedSlot] != null) { Debug.Log("Slot exists"); }
    
    Debug.Log("Line 4: Checking item in slot");
    if (slots != null && selectedSlot < slots.Length && slots[selectedSlot] != null)
    {
        var slot = slots[selectedSlot];
        if (slot.item == null) { Debug.Log("Item in slot is null"); }
        if (slot.amount <= 0) { Debug.Log("Amount is 0 or less"); }
    }
    
    Debug.Log("Line 5: Checking UIManager instance");
    if (UIManager.Instance == null) { Debug.Log("UIManager.Instance is null"); }
}
}