using UnityEngine;

[System.AttributeUsage(System.AttributeTargets.Method)]
public class HcConstructionAttribute : System.Attribute
{

    public HcNodeOutputType outputType;

    public HcConstructionAttribute(HcNodeOutputType outputType = HcNodeOutputType.Flow)
    {
        this.outputType = outputType;
    }
}

public enum HcNodeOutputType
{
    /// <summary>
    /// This node has a single flow output.
    /// </summary>
    Flow, 

    /// <summary>
    /// This node has two flow outputs.
    /// </summary>
    FlowSplit,

    /// <summary>
    /// This node has no flow output. Instead, its output can be slotted into the Modifiers input port on a CreateNewSpawn node.
    /// </summary>
    SpawnModifier
}


