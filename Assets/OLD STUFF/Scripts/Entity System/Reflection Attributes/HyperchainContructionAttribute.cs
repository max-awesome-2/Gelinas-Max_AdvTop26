using UnityEngine;

[System.AttributeUsage(System.AttributeTargets.Method)]
public class HcConstructionAttribute : System.Attribute
{

    public HcNodeFlowOutputType outputType;
    public HcNodeType nodeType;

    public HcConstructionAttribute(HcNodeFlowOutputType outputType = HcNodeFlowOutputType.Flow, HcNodeType nodeType = HcNodeType.Construction)
    {
        this.outputType = outputType;
        this.nodeType = nodeType;
    }
}

public enum HcNodeFlowOutputType
{
    /// <summary>
    /// This node has a single flow output.
    /// </summary>
    Flow, 

    /// <summary>
    /// This node has two flow outputs.
    /// </summary>
    FlowSplit
}

public enum HcNodeType
{
    Construction, SpawnModifier
}
