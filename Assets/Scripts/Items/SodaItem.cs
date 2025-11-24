using UnityEngine;

[CreateAssetMenu(fileName = "New Soda", menuName = "Inventory/Items/Soda")]
public class SodaItem : Item
{
    public float staminaDuration = 20f;
    public bool displayEffectText = true;

    public override void Use(PlayerMovement player)
    {
        Debug.Log($"SodaItem.Use() called. Player: {(player != null ? "FOUND" : "NULL")}");
        
        base.Use(null); // No need for PlayerStats anymore
        
        if (player != null)
        {
            Debug.Log($"Activating infinite stamina for {staminaDuration} seconds");
            player.ActivateInfiniteStamina(staminaDuration);
            
            if (displayEffectText)
            {
                Debug.Log("Showing 'Infinite Stamina!' message");
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowTemporaryMessage("Infinite Stamina!", 2f, Color.cyan);
                }
                else
                {
                    Debug.Log("UIManager not available, but stamina activated");
                }
            }
        }
        else
        {
            Debug.LogError("PlayerMovement reference is null in SodaItem.Use()");
        }
    }
}