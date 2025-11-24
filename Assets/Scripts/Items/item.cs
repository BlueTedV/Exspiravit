using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class Item : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public string description;
    public int maxStack = 1;
    public ItemType itemType;

    public enum ItemType
    {
        Consumable,
        Equipment,
        Quest,
        Resource
    }

    // Updated to use PlayerMovement instead of PlayerStats
    public virtual void Use(PlayerMovement player)
    {
        Debug.Log($"Using {itemName}");
    }
}