
using UnityEngine.UIElements;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using GraphProcessor;
using System;
using UnityEditor;

public class HCGraphToolbarGraphView : BaseGraphView
{
    public HCGraphToolbarGraphView(EditorWindow window) : base(window) { }

    protected override NodeInspectorObject CreateNodeInspectorObject()
    {
        Debug.Log("creating hc inspector");
        var inspector = ScriptableObject.CreateInstance<HCNodeInspectorObject>();
        inspector.name = "HC Node Inspector";
        inspector.hideFlags = HideFlags.HideAndDontSave ^ HideFlags.NotEditable;

        return inspector;
    }

}