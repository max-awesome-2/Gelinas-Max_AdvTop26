using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GraphProcessor;
using System.Linq;

[System.Serializable, NodeMenuItem("Custom/Start")]
public class StartNode : BaseNode
{
    [Output(name = "Flow Start")]
    public float output;

    public override string name => "Start";

    protected override void Process()
    {
        
    }
}