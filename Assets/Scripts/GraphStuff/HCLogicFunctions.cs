using UnityEngine;

/// <summary>
/// A collection for all HC logic functions (which should be static).
/// </summary>
public static class HCLogicFunctions
{
    [HcConstruction(outputType = HCNodeType.Logic, realtime = true)]
    public static float GameTime()
    {
        return Time.time;
    }
}
