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
            return PlayerController.instance.transform.position;
        }
    }

    public static float myX
    {
        get
        {
            return myPos.x;
        }
    }
    public static float myY
    {
        get
        {
            return myPos.y;
        }
    }

    public static Vector2 playerPos
    {
        get
        {
            return PlayerController.instance.transform.position;
        }
    }

    public static float playerX
    {
        get
        {
            return PlayerController.instance.transform.position.x;
        }
    }

    public float static playerY
    {
        get
        {
            return PlayerController.instance.transform.position.y;
        }
    }

    public Vector2 playAreaSize = Vector2.zero;
    public float playAreaWidth
    {
        get
        {
            return playAreaSize.x;
        }
        set
        {
            playAreaSize.x = value;
        }
    }

    public float playAreaHeight
    {
        get
        {
            return playAreaSize.y;
        }
        set
        {
            playAreaSize.y = value;
        }
    }

    /// <summary>
    /// Current iteration of the innermost running loop.
    /// </summary>
    public int currentLoopIteration;
}
