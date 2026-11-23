using UnityEngine;

public class PowerPickup : Pickup
{
    [Tooltip("The number of power points the player gains when collecting this pickup.")]
    public int value = 1;
    
    public override void OnPickup()
    {
        base.OnPickup();

        PlayerResourcesManager.instance.OnPowerPickupCollected(value);
    }
}
