using GraphProcessor;
using GraphProcessor.EdgeProcessing;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.Experimental.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// This is syntax provided by the package for creating port type conversions.
/// Here I've defined int -> float and float -> int conversions so that the user can 
/// connect int ports to float ports and vice versa, rather than having to run them
/// through some kind of extra int -> float conversion node.
/// 
/// I'd really rather have only permitted int -> float conversions (since float -> int 
/// could lead to data loss I'd rather make the player perform that conversion
/// deliberately), but there's a bug in the package where everything crashes if
/// you define a conversion one way but not the other way.
/// </summary>
public class CustomConvertions : ITypeAdapter
{
    public static float ConvertIntToFloat(int from) => from;
    public static int ConvertFloatToInt(float from) => Mathf.RoundToInt(from);
}

/// <summary>
/// Base class to define nodes that have one flow input and one flow output
/// </summary>
public class FlowNode : BaseNode
{
    /// <summary>
    /// The next node in the execution flow. Allow multiple is false because flow is one-way - only one node can be executing at a time.
    /// </summary>
    [Output(name = " ")]
    public FlowNode next;

    /// <summary>
    /// The previous node in the execution flow.
    /// </summary>
    [Input(name = " ")]
    public FlowNode prev;

    /// <summary>
    /// Temporary variable for testing - gonna use it to ensure that I'm able to order the nodes in the order I want.
    /// </summary>
    [Input(name = "ID"), ShowAsDrawer]
    public int id;
}






/// <summary>
/// A test node that additionally contains an int input port. It doesn't actually do anything though.
/// </summary>
[System.Serializable, NodeMenuItem("Custom/Test Node")]
public class TestNode : FlowNode
{
   
    [Input(name = "Test Int")]
    public int testInt;

    public override string name => "Test Node";


}

/// <summary>
/// A node type that creates a second flow chain. In practice, this will apply for functions like Parallel,
/// or CreateEntity where a the new flow chain will define the new behaviour, and the old flow chain
/// will continue to describe the old behaviour.
/// </summary>
[System.Serializable, NodeMenuItem("Custom/FlowSplitNode")]
public class FlowSplitNode : FlowNode
{
    public override string name => "Flow Split";

    [Output(name = "Flow Offshoot")]
    public FlowNode offshoot;
}

