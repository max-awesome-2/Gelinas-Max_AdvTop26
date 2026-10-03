using UnityEngine;

[System.AttributeUsage(System.AttributeTargets.Method)]
public class HcConstructionAttribute : System.Attribute
{

    public HcNodeOutputType outputType;
    public HcNodeType nodeType;

    public HcConstructionAttribute(HcNodeOutputType outputType = HcNodeOutputType.Flow, HcNodeType nodeType = HcNodeType.Construction)
    {
        this.outputType = outputType;
        this.nodeType = nodeType;
    }
}

public enum HcNodeOutputType
{
    Flow, FlowAndNewFlow, Creation
}

public enum HcNodeType
{
    Construction, SpawnModifier
}
