using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GraphProcessor;
using System.Linq;

/// <summary>
/// Base class to define nodes that have one flow input and one flow output
/// </summary>
public class FlowNode : BaseNode
{
    [Output(name = " ", allowMultiple = false)]
    public BaseNode next;

    [Input(name = " ", allowMultiple = false)]
    public BaseNode prev;
}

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