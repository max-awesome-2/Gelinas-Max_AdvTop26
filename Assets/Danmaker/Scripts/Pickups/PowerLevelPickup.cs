using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class PowerLevelPickup : Pickup
{

    public override void OnPickup()
    {
        base.OnPickup();

        PlayerResourcesManager.instance.OnPowerLevelPickupCollected();
    }
}
