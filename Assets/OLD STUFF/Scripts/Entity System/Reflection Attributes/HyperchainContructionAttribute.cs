using UnityEngine;

[System.AttributeUsage(System.AttributeTargets.Method)]
public class HcConstructionAttribute : System.Attribute
{

    /// <summary>
    /// The node type.
    /// </summary>
    public HCNodeType outputType;

    public HcConstructionAttribute(HCNodeType outputType = HCNodeType.Flow)
    {
        this.outputType = outputType;
    }
}

public enum HCNodeType
{
    /// <summary>
    /// This type of node has a single flow input and output.
    /// </summary>
    Flow,

    /// <summary>
    /// This type of node has a single flow input and two flow outputs.
    /// </summary>
    FlowSplit,

    /// <summary>
    /// This type of node node has no flow input or output. Instead, its output can be slotted into the Modifiers input port on a CreateNewSpawn node.
    /// </summary>
    SpawnModifier,
}


