using GraphProcessor;
using GraphProcessor.EdgeProcessing;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System;
/*
* This file contains definitions for the base classes that graph nodes should inherit from.
*/


public class HCBaseNode : BaseNode
{
    public bool processed = false;
}

/// <summary>
/// A node class representing a Hyperchain command.
/// Subclasses of this class will be written automatically using Reflection (see HCNodeClassGeneration.cs)
/// based on each function tagged with the HcConstruction attribute.
/// </summary>
public class HCNode : HCBaseNode
{
    /// <summary>
    /// Holds the name of the command, which will be the same as the name of the function
    /// this node was constructed from. This will be retrieved automatically via Reflection.
    /// </summary>
    public virtual string commandName => "DEFAULT";

    public virtual void AddCommand(EntityManager manager)
    {
        List<object> parameters = new List<object>();

        Debug.Log($"adding command: {commandName}");

        NodePort[] ports = GetAllPorts().ToArray();

        // it should be safe to loop to the second last port since the last one will always be the flow output
        for (int i = 0; i < ports.Length - 1; i++)
        {
            var p = ports[i];
            var nextPort = ports[i + 1];

            // assuming one connected node - TODO, handle the SpawnModifiers port (which can take multiple inputs)
            if (p.IsInput && nextPort.IsInput)
            {
                string fieldName = p.fieldName;
                object value = p.fieldInfo.GetValue(p.fieldOwner);
                parameters.Add(value);
                Debug.Log($"\tAdding value {value} for param {fieldName}");
            } else
            {
                // if the next port is the output, then break, because that must mean this port is our prev flow node and we don't want to add that as an argument
                break;
            }
        }

        // This code is duplicated from StackTraversal in EntityManager.
        // TODO: make a function for this so it's not duplicated
        if (manager != null)
        {
            MethodInfo m = typeof(EntityManager).GetMethod(commandName);

            object[] executionParams = new object[parameters.Count];

            var expectedParams = m.GetParameters();

            for (int i = 0; i < parameters.Count; i++)
            {

                // perform implicit conversions first
                // TODO: get rid of this ugly block once we get rid of DynamicParam once and for all
                object inParam = parameters[i];

                if (inParam == null) continue;

                Type inParamType = inParam.GetType();
                Type expectedParamType = expectedParams[i].ParameterType;

                object convertedParam = inParam;

                if (inParamType != expectedParamType && RuntimeReflectionUtils.TargetTypeHasImplicitConversion(inParamType, expectedParamType))
                {
                    var converter = expectedParamType.GetMethod("op_Implicit", new[] { inParam.GetType() });
                    convertedParam = converter.Invoke(null, new[] { inParam } );
                }

                executionParams[i] = convertedParam;
            }

            // TODO: revisit this when we revisit SetVariable
            /*
            if (m.IsGenericMethod)
            {
                m = m.MakeGenericMethod(bc.type);
            }
            */

            if (m.GetParameters().Length > executionParams.Length)
            {
                // add an extra null at the end for the EntityInstance parameter
                var paramsList = executionParams.ToList();
                paramsList.Add(null);
                executionParams = paramsList.ToArray();
            }

            m.Invoke(manager, executionParams);


        }
    }
}

// TODO: find a better place to put this class!
public static class RuntimeReflectionUtils
{
    public static bool TargetTypeHasImplicitConversion(System.Type baseType, System.Type targetType)
    {
        // I altered this bit to use targetType since that fits our use case
        return targetType.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(mi => mi.Name == "op_Implicit" && mi.ReturnType == targetType)
            .Any(mi => {
                ParameterInfo pi = mi.GetParameters().FirstOrDefault();
                return pi != null && pi.ParameterType == baseType;
            });
    }

}

/// <summary>
/// The node that indicates the start of the graph.
/// </summary>
[System.Serializable, NodeMenuItem("Hyperchain/Start")]
public class StartNode : HCBaseNode
{
    [Output(name = " ", allowMultiple = false)]
    public HCFlowNode next;

    public override string name => "Start";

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
    public HCFlowNode next;

    /// <summary>
    /// The previous node in the execution flow.
    /// </summary>
    [Input(name = " ")]
    public HCFlowNode prev;

    /// <summary>
    /// Temporary variable for testing - gonna use it to ensure that I'm able to parse the nodes in the correct order.
    /// </summary>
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
    public HCFlowNode newFlow;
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
    [MultiEdgeInput("Spawn Modifiers", EdgeProcessOrder.TOP_TO_BOTTOM)]
    public HCSpawnModifierNode Modifiers;


    [Input(name = "Entity Type")]
    public EntityType entityType;

    [Input(name = "Identifier")]
    public string identifier;

    [Input(name = "Count")]
    public int count;

    [Input(name = "Direction Offset")]
    public float directionOffset;
}

#region Math Nodes

/// <summary>
/// Base class for math nodes.
/// </summary>
public class HCMathNode : HCBaseNode
{
    public override Color color => Color.darkBlue;
}

/// <summary>
/// Adds the two input floats and outputs the sum.
/// </summary>
[System.Serializable, NodeMenuItem("Math/Add")]
public class AddNode : HCMathNode
{

    [Input(name = "A"), ShowAsDrawer]
    public float a;

    [Input(name = "B"), ShowAsDrawer]
    public float b;

    [Output(name = "Sum", allowMultiple = true)]
    public float sum;

    public override string name => "Add";

    protected override void Process()
    {
        Debug.Log($"Processing add: {a} + {b} = {a + b}");
        sum = a + b;
    }
}

/// <summary>
/// Multiplies the two input floats and outputs the product.
/// </summary>
[System.Serializable, NodeMenuItem("Math/Multiply")]
public class MultiplyNode : HCMathNode
{

    [Input(name = "A"), ShowAsDrawer]
    public float a;

    [Input(name = "B"), ShowAsDrawer]
    public float b;

    [Output(name = "Product", allowMultiple = true)]
    public float product;

    public override string name => "Multiply";

    protected override void Process()
    {
        Debug.Log($"Processing mult: {a} + {b} = {a * b}");

        product = a * b;
    }
}

#endregion

#region Constants

/// <summary>
/// A node that simply outputs a specified int.
/// </summary>
[System.Serializable, NodeMenuItem("Constants/Int")]
public class IntNode : HCBaseNode
{
    [Output(name = " ", allowMultiple = true)]
    public int value;


    [Input(name = " "), ShowAsDrawer]
    public int inValue;


    public override string name => "Int Constant";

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
[System.Serializable, NodeMenuItem("Constants/Float")]
public class FloatNode : HCBaseNode
{
    [Output(name = " ", allowMultiple = true)]
    public float value;

    [Input(name = " "), ShowAsDrawer]
    public float inValue;


    public override string name => "Float Constant";
    protected override void Process()
    {
        Debug.Log("float constant: " + inValue);
        value = inValue;
    }

}

#endregion




