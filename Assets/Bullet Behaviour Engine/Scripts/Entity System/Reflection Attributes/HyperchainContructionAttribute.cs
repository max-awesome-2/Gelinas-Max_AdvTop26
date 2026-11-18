using UnityEngine;

[System.AttributeUsage(System.AttributeTargets.Method)]
public class HcConstructionAttribute : System.Attribute
{

    /// <summary>
    /// The node type.
    /// </summary>
    public HCNodeType outputType;

    /// <summary>
    /// Pertains only to logic nodes.
    /// If this is true, this logic node's output value will be recalculated every time it or a logic node further up the chain is called.
    /// If not, this logic node's output value will only be calculated once, at parse time, and never again.
    /// </summary>
    public bool realtime = false;

    public HcConstructionAttribute(HCNodeType outputType = HCNodeType.Flow, bool realtime = false)
    {
        this.outputType = outputType;
        this.realtime = realtime;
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

    /// <summary>
    /// This type has no flow input or output - it covers all other logic nodes (math, realtime value retrieval, etc.)
    /// </summary>
    Logic
}


