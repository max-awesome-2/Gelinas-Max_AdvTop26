using UnityEngine;

public class DynamicParamContext
{

    public Vector2 myPos = Vector2.zero;
    public float myX
    {
        get
        {
            return myPos.x;
        }
        set
        {
            myPos.x = value;
        }
    }
    public float myY
    {
        get
        {
            return myPos.y;
        }
        set
        {
            myPos.y = value;
        }
    }

    public Vector2 playerPos
    {
        get
        {
            return PlayerController.instance.transform.position;
        }
    }

    public float playerX {
        get
        {
            return PlayerController.instance.transform.position.x;
        }
    }

    public float playerY
    {
        get
        {
            return PlayerController.instance.transform.position.y;
        }
    }

    public Vector2 playAreaSize = Vector2.zero;
    public float playAreaWidth {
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

    public HCEntityInstance entity;

    public DynamicParamContext(HCEntityInstance inst)
    {
        this.entity = inst;

        if (inst != null)
        {
            myX = inst.transform.position.x;
            myY = inst.transform.position.y;

            currentLoopIteration = inst.GetCurrentLoopIteration();
        }


        playAreaWidth = PlayAreaManager.width;
        playAreaHeight = PlayAreaManager.height;

    }

    public static DynamicParamContext GenerateContext(HCEntityInstance inst)
    {
        return new DynamicParamContext(inst);
    }
}
