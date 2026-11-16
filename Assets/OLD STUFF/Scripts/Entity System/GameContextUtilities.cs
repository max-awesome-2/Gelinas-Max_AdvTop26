using System.Collections;
using UnityEngine;

/// <summary>
/// Contains shortcuts to commonly used runtime data such as play area size / bounds & player position.
/// </summary>
public static class GameContextUtilities
{

    public static Vector2 myPos
    {
        get
        {
            return HCCommandHost.activeCommandHost.activeEntityInstance.transform.position;
        }
    }


    public static Vector2 playerPos
    {
        get
        {
            return HCCommandHost.activeCommandHost.hcManager.player.transform.position;
        }
    }


    /// <summary>
    /// Current iteration of the innermost running loop.
    /// </summary>
    public static int currentLoopIteration
    {
        get
        {
            return HCCommandHost.activeCommandHost.activeEntityInstance.GetCurrentLoopIteration();
        }
    }
}
