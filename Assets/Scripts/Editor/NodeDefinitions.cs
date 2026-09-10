using UnityEngine;
using Unity.GraphToolkit.Editor;
using System;

[Serializable]
public class StartNode : Node
{
    protected override void OnDefinePorts(IPortDefinitionContext context)
    {
        context.AddOutputPort("Flow").Build();
    }
}

[Serializable]
public class TestNode : Node
{
    // referenced: https://docs.unity3d.com/Packages/com.unity.graphtoolkit@0.1/api/Unity.GraphToolkit.Editor.Node.IPortDefinitionContext.html
    protected override void OnDefinePorts(IPortDefinitionContext context)
    {
        // flow output port
        context.AddOutputPort("flowOut")
            .WithDisplayName("Flow")
            .WithConnectorUI(PortConnectorUI.Arrowhead)
            .Build();

        // flow input port
        context.AddInputPort("flowIn")
            .WithDisplayName("Flow")
            .WithConnectorUI(PortConnectorUI.Circle)
            .Build();

        // test int input
        context.AddInputPort<int>("testInt").Build();
    }
}