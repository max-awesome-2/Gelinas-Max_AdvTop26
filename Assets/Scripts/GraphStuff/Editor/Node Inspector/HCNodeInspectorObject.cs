using GraphProcessor;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class HCNodeInspectorObject : NodeInspectorObject
{
 
}

[CustomEditor(typeof(HCNodeInspectorObject))]
public class HCNodeInspectorObjectEditor : NodeInspectorObjectEditor
{
    protected override VisualElement CreateNodeBlock(BaseNodeView nodeView)
    {
        var view = new VisualElement();

        if (nodeView.nodeTarget is HCBaseNode hcNode)
        {
            var headerLabel = new Label(hcNode.name);
            headerLabel.AddToClassList("HeaderLabel");

            view.Add(headerLabel);

            view.AddToClassList("NodeControls");

            hcNode.DrawInspectorContainer(view);

        }

        return view;
    }
}
