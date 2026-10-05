using GraphProcessor;

/// <summary>
/// A node class representing a Hyperchain command.
/// Subclasses of this class will be written automatically using Reflection (see HCNodeClassGeneration.cs)
/// based on each function tagged with the HcConstruction attribute.
/// </summary>
public class HCNode : FlowNode
{
    /// <summary>
    /// Holds the name of the command, which will be the same as the name of the function
    /// this node was constructed from. This will be retrieved automatically via Reflection.
    /// </summary>
    public virtual string commandName => "DEFAULT";
}

/// <summary>
/// A node class representing an HC node that creates a new flow. 
/// </summary>
public class HCFlowSplitNode : HCNode
{
    public override string name => "Flow Split";

    [Output(name = "New Flow", allowMultiple = false)]
    public FlowNode newFlow;
}



