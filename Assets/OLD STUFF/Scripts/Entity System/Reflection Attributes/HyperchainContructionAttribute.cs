using UnityEngine;

[System.AttributeUsage(System.AttributeTargets.Method)]
public class HcConstructionAttribute : System.Attribute
{
    /// <summary>
    /// Defines the type of block this function can chain off of.
    /// This is straightforward to the compiler when writing HC code manually, 
    /// but needs to be specified so that the block editor knows which functions to
    /// display in the Create Block window.
    /// </summary>
    public ChainType chainType;

    public HcConstructionAttribute(ChainType chainType)
    {
        this.chainType = chainType;
    }
}

public enum ChainType
{
    Entity, EntitySpawn
}
