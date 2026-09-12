using GraphProcessor;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Base class to define nodes that have one flow input and one flow output
/// </summary>
public class FlowNode : BaseNode
{
    [Output(name = " ", allowMultiple = false)]
    public BaseNode next;

    [Input(name = " ", allowMultiple = false)]
    public BaseNode prev;

    /// <summary>
    /// Temporary variable for testing - gonna use it to ensure that I'm able to order the nodes in the order I want
    /// </summary>
    [Input(name = "ID"), ShowAsDrawer]
    public int id;
}

[System.Serializable, NodeMenuItem("Custom/Int Constant")]
public class IntNode : BaseNode
{
    [Output(name = " ", allowMultiple = true)]
    public int value;

    [Input(name = " ", allowMultiple = true), ShowAsDrawer]
    public int inValue;

    public override string name => "Int Constant";

    // makes sense to have constants be renameable
    // (this doesn't work lol)
    public override bool isRenamable => true;

    protected override void Process()
    {
        base.Process();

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

[System.Serializable, NodeMenuItem("Custom/Start")]
public class StartNode : BaseNode
{
    [Output(name = " ")]
    public BaseNode next;

    public override string name => "Start";

    protected override void Process()
    {
        next = this;
    }
}

[System.Serializable, NodeMenuItem("Custom/Test Node")]
public class TestNode : FlowNode
{
   
    [Input(name = "Test Int", allowMultiple = false)]
    public int testInt;

    public override string name => "Test Node";

    protected override void Process()
    {
        next = this;
    }
}

[System.Serializable, NodeMenuItem("Custom/Create New Shot")]
public class CreateNewShot : FlowNode
{

    [Output(name = "New Shot Flow", allowMultiple = false)]
    public BaseNode newShotFlow;
}