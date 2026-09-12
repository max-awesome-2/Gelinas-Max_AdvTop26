using GraphProcessor;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.Experimental.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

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
    [Output(name = " ", allowMultiple = false)]
    public FlowNode next;

    [Input(name = " ", allowMultiple = false)]
    public FlowNode prev;

    /// <summary>
    /// Temporary variable for testing - gonna use it to ensure that I'm able to order the nodes in the order I want
    /// </summary>
    [Input(name = "ID"), ShowAsDrawer]
    public int id;
}



#region Constants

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

/*
[NodeCustomEditor(typeof(FloatNode))]
public class FloatNodeView : BaseNodeView
{
    public override void Enable()
    {
        var node = nodeTarget as FloatNode;

        // have to use uitoolkit objects / functions to add fields to the node view 
        FloatField i = new FloatField();

        i.RegisterValueChangedCallback((v) => {

            owner.RegisterCompleteObjectUndo("Updated Integer Constant node output");
            node.value = v.newValue;

        });

        controlsContainer.Add(i);
    }
}
*/
#endregion

[System.Serializable, NodeMenuItem("Custom/Start")]
public class StartNode : BaseNode
{
    [Output(name = " ")]
    public FlowNode next;

    public override string name => "Start";

}

[System.Serializable, NodeMenuItem("Custom/Test Node")]
public class TestNode : FlowNode
{
   
    [Input(name = "Test Int", allowMultiple = false)]
    public int testInt;

    public override string name => "Test Node";


}

[System.Serializable, NodeMenuItem("Custom/FlowSplitNode")]
public class FlowSplitNode : FlowNode
{
    public override string name => "Flow Split";

    [Output(name = "Flow Offshoot", allowMultiple = false)]
    public FlowNode offshoot;
}

#region Math
[System.Serializable, NodeMenuItem("Custom/Add")]
public class AddNode : BaseNode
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

[System.Serializable, NodeMenuItem("Custom/Multiply")]
public class MultiplyNode : BaseNode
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

[System.Serializable, NodeMenuItem("Custom/Float To Int")]
public class FloatToIntNode : BaseNode
{

    [Input(name = "Float", allowMultiple = false), ShowAsDrawer]
    public float floatInput;

    [Output(name = "Int", allowMultiple = true)]
    public int intOutput;

    public override string name => "Float To Int";

    protected override void Process()
    {
        intOutput = (int)floatInput;
    }
}

#endregion




