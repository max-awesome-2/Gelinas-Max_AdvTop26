using GraphProcessor;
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
    [Output(name = " ", allowMultiple = false)]
    public FlowNode next;

    /// <summary>
    /// The previous node in the execution flow.
    /// </summary>
    [Input(name = " ", allowMultiple = false)]
    public FlowNode prev;

    /// <summary>
    /// Temporary variable for testing - gonna use it to ensure that I'm able to order the nodes in the order I want.
    /// </summary>
    [Input(name = "ID"), ShowAsDrawer]
    public int id;
}



#region Constants

/// <summary>
/// A node that simply outputs a specified int.
/// </summary>
[System.Serializable, NodeMenuItem("Custom/Int Constant")]
public class IntNode : BaseNode
{
    [Output(name = " ", allowMultiple = true)]
    public int value;

    
    [Input(name = " ", allowMultiple = false), ShowAsDrawer]
    public int inValue;
    

    public override string name => "Int Constant";

    // makes sense to have constants be renameable
    // (this doesn't work lol)
    public override bool isRenamable => true;

    protected override void Process()
    {
        value = inValue;
    }

}

/*
// I'm keeping this code commented because it didn't quite work,
// but I want to keep it around because I think the syntax may 
// come in handy at some point.

[NodeCustomEditor(typeof(IntNode))]
public class IntNodeView : BaseNodeView
{
    public override void Enable()
    {
        var node = nodeTarget as IntNode;

        // have to use uitoolkit objects / functions to add fields to the node view 
        IntegerField i = new IntegerField();

        i.RegisterValueChangedCallback((v) => {

            owner.RegisterCompleteObjectUndo("Updated Integer Constant node output");
            node.value = v.newValue;

        });

        controlsContainer.Add(i);
    }
}
*/

/// <summary>
/// A node that outputs a specified float value.
/// </summary>
[System.Serializable, NodeMenuItem("Custom/Float Constant")]
public class FloatNode : BaseNode
{
    [Output(name = " ", allowMultiple = true)]
    public float value;

    [Input(name = " ", allowMultiple = false), ShowAsDrawer]
    public float inValue;


    public override string name => "Float Constant";

    public override bool isRenamable => true;

    protected override void Process()
    {
        value = inValue;
    }

}

#endregion

/// <summary>
/// The node that indicates the start of the graph.
/// </summary>
[System.Serializable, NodeMenuItem("Custom/Start")]
public class StartNode : BaseNode
{
    [Output(name = " ")]
    public FlowNode next;

    public override string name => "Start";

}

/// <summary>
/// A test node that additionally contains an int input port. It doesn't actually do anything though.
/// </summary>
[System.Serializable, NodeMenuItem("Custom/Test Node")]
public class TestNode : FlowNode
{
   
    [Input(name = "Test Int", allowMultiple = false)]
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

    [Output(name = "Flow Offshoot", allowMultiple = false)]
    public FlowNode offshoot;
}

#region Math Nodes

/// <summary>
/// Base class for math nodes.
/// </summary>
public class MathNode : BaseNode
{
    public override Color color => Color.darkBlue;
}

/// <summary>
/// Adds the two input floats and outputs the sum.
/// </summary>
[System.Serializable, NodeMenuItem("Custom/Add")]
public class AddNode : MathNode
{

    [Input(name = "A", allowMultiple = false), ShowAsDrawer]
    public float a;

    [Input(name = "B", allowMultiple = false), ShowAsDrawer]
    public float b;

    [Output(name = "Sum", allowMultiple = true)]
    public float sum;

    public override string name => "Add";

    protected override void Process()
    {
        sum = a + b;
    }
}

/// <summary>
/// Multiplies the two input floats and outputs the product.
/// </summary>
[System.Serializable, NodeMenuItem("Custom/Multiply")]
public class MultiplyNode : MathNode
{

    [Input(name = "A", allowMultiple = false), ShowAsDrawer]
    public float a;

    [Input(name = "B", allowMultiple = false), ShowAsDrawer]
    public float b;

    [Output(name = "Product", allowMultiple = true)]
    public float product;

    public override string name => "Multiply";

    protected override void Process()
    {
        product = a * b;
    }
}

#endregion




