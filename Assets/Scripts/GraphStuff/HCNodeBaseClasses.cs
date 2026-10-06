using GraphProcessor;
using UnityEngine;
/*
 * This file contains definitions for the base classes that graph nodes should inherit from.
 */


/// <summary>
/// A node class representing a Hyperchain command.
/// Subclasses of this class will be written automatically using Reflection (see HCNodeClassGeneration.cs)
/// based on each function tagged with the HcConstruction attribute.
/// </summary>
public class HCNode : BaseNode
{
    /// <summary>
    /// Holds the name of the command, which will be the same as the name of the function
    /// this node was constructed from. This will be retrieved automatically via Reflection.
    /// </summary>
    public virtual string commandName => "DEFAULT";
}

/// <summary>
/// A node class representing spawn modifier functions.
/// </summary>
public class HCSpawnModifierNode : HCNode
{
    public override Color color => Color.forestGreen;

    /// <summary>
    /// This connection doesn't actually carry any information.
    /// It just makes it possible to hook up these nodes ONLY to CreateNewSpawn nodes' Spawn Modifiers input port.
    /// </summary>
    [Output(name = " ", allowMultiple = true)]
    public HCSpawnModifierNode modifier;
}

/// <summary>
/// Base class to define nodes that have one flow input and one flow output.
/// </summary>
public class HCFlowNode : HCNode
{

    public override Color color => Color.lightGoldenRodYellow;

    /// <summary>
    /// The next node in the execution flow. Allow multiple is false because flow is one-way - only one node can be executing at a time.
    /// </summary>
    [Output(name = " ", allowMultiple = false)]
    public FlowNode next;

    /// <summary>
    /// The previous node in the execution flow.
    /// </summary>
    [Input(name = " ", allowMultiple = false)]
    public FlowNode prev;

    /// <summary>
    /// Temporary variable for testing - gonna use it to ensure that I'm able to parse the nodes in the correct order.
    /// </summary>
    [Input(name = "parseID"), ShowAsDrawer]
    public int parseID;
}

/// <summary>
/// A node class representing an HC node that creates a new flow alongside continuing the old flow. 
/// </summary>
public class HCFlowSplitNode : HCFlowNode
{
    public override Color color => Color.goldenRod;

    public override string name => "Flow Split";

    [Output(name = "New Flow", allowMultiple = false)]
    public FlowNode newFlow;
}

/// <summary>
/// This node class is special because it contains an additional input port type that can accept any number of HCSpawnModifierNode connections.
/// It corresponds to the HC function of the same name ("CreateNewSpawn") but I chose to give it a custom definition here because of that 
/// one main quirk that makes it unique from the rest of the HC functions.
/// </summary>
[System.Serializable, NodeMenuItem("Hyperchain/Spawn Entities")]
public class CreateNewSpawnNode : HCFlowSplitNode
{
    public override Color color => Color.lawnGreen;

    public override string name => "Spawn Entities";

    public override string commandName => "CreateNewSpawn";

    /// <summary>
    /// This port can accept any number of connections from HCSpawnModifierNodes.
    /// </summary>
    [Input(name = "Spawn Modifiers", allowMultiple = true)]
    public HCSpawnModifierNode Modifiers;


    [Input(name = "Entity Type", allowMultiple = false)]
    public EntityType entityType;

    [Input(name = "Identifier", allowMultiple = false)]
    public string identifier;

    [Input(name = "Count", allowMultiple = false)]
    public int count;

    [Input(name = "Direction Offset", allowMultiple = false)]
    public float directionOffset;
}



