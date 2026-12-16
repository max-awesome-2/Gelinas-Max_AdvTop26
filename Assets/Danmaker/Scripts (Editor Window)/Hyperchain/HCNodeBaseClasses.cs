using GraphProcessor;
using GraphProcessor.EdgeProcessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
/*
* This file contains definitions for the base classes that graph nodes should inherit from.
*/

#region TypeConversions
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
    //public static float ConvertIntToFloat(int from) => from;
    public static int ConvertFloatToInt(float from) => Mathf.RoundToInt(from);
}

#endregion

public class HCBaseNode : BaseNode
{
    public override bool needsInspector => true;

    [HideInInspector]
    public bool processed = false;

    public void DrawInspectorContainer(VisualElement root)
    {
        base.DrawControlsContainer(root);

        var ports = GetAllPorts().ToArray();

        // get description attribute, if it exists
        var descriptionAttr = GetType().GetCustomAttribute<HCNodeDescriptionAttribute>();

        string descriptionText = descriptionAttr == null ? "This node has no description." : descriptionAttr.description;

        var description = new Label(descriptionText);
        description.AddToClassList("DescriptionLabel");

        root.Add(description);

        // get all attributes of type HCPortTooltip attached to this class
        var portTooltips = GetType().GetCustomAttributes<HCPortTooltipAttribute>();

        foreach (var port in ports)
        {
            var portDescriptionBox = new VisualElement();
            portDescriptionBox.AddToClassList("PortBox");
            portDescriptionBox.AddToClassList("Indented");

            portDescriptionBox.AddToClassList(port.IsInput ? "InputPortBox" : "OutputPortBox");

            var headerLabel = new Label($"{(port.IsInput ? "Input" : "Output")} Port: {port.portData.displayName} ({port.portData.displayType})");
            headerLabel.AddToClassList("HeaderLabel");

            portDescriptionBox.Add(headerLabel);

            HCPortTooltipAttribute tooltip = portTooltips.FirstOrDefault(tooltipAttribute => tooltipAttribute.portName == port.fieldName);

            if (tooltip != null)
            {
                var tooltipText = new Label(tooltip.portTooltip);
                tooltipText.AddToClassList("DescriptionLabel");

                portDescriptionBox.Add(tooltipText);
            }

            root.Add(portDescriptionBox);

        }
    }
}

/// <summary>
/// Parent class for any node that can contain a command.
/// </summary>
public class HCCommandNode : HCBaseNode
{
    /// <summary>
    /// Holds the name of the command, which will be the same as the name of the function
    /// this node was constructed from. This will be retrieved automatically via Reflection.
    /// </summary>
    public virtual string commandName => "DEFAULT";
}

/// <summary>
/// A node class representing a Hyperchain command.
/// Subclasses of this class will be written automatically using Reflection (see HCNodeClassGeneration.cs)
/// based on each function tagged with the HcConstruction attribute.
/// </summary>
public class HCNode : HCCommandNode
{

    /// <summary>
    /// Retrieves all the raw parameters from this node's input ports.
    /// </summary>
    public virtual List<object> GetParameters()
    {
        List<object> parameters = new List<object>();

        NodePort[] ports = GetAllPorts().ToArray();

        for (int i = 0; i < ports.Length; i++)
        {
            NodePort p = ports[i];
            NodePort nextPort = ports[i + 1];

            if (p.IsInput && nextPort.IsInput)
            {
                // if the connecting node is a realtime node, that means we need to recalculate it every time this node's command is called at runtime
                // so, add a dynamicparam lambda here instead of the value itself
                var edges = p.GetEdges();


                if (edges.Count > 0 && edges[0].outputNode is HCLogicNode logicNode && (logicNode.calculatedRealtime))
                {
                    // we actually don't need to get / use any types here! the implicit TypelessDynamicParam => DynamicParam<T> operator declared in DynamicParam
                    // takes care of the conversion automatically with the implicit operator detection code we have in GetComandInfo
                    TypelessDynamicParam typelessDynamicParam = new TypelessDynamicParam(() =>
                    {
                        // make sure to update all realtime branches of input's logic tree
                        // TODO: come up with a way to make sure this only gets called once per frame per node per entity (??!!?!)
                        logicNode.UpdateRealtimeOutputs();
                        object val = p.fieldInfo.GetValue(p.fieldOwner);

                        //Debug.Log("retrieving realtime value: " + val);

                        return p.fieldInfo.GetValue(p.fieldOwner);
                    });

                    //Debug.Log($"\tAdding typeless dynamic parameter for param {p.fieldName}");

                    parameters.Add(typelessDynamicParam);

                }
                else
                {
                    string fieldName = p.fieldName;
                    object value = p.fieldInfo.GetValue(p.fieldOwner);

                    parameters.Add(value);

                    //Debug.Log($"\tAdding value {value} for param {fieldName}");
                }

            }
            else
            {
                // if the next port is the output, then break, because that must mean this port is our prev flow node and we don't want to add that as an argument
                break;
            }
        }

        return parameters;
    }

    /// <summary>
    /// Constructs the MethodInfo and parameter list that will be used to invoke the function on HCCommandHost that this node corresponds to.
    /// </summary>
    protected virtual MethodInfo GetInstructionInfo(out object[] executionParams)
    {
        List<object> parameters = GetParameters();

        MethodInfo m = typeof(HCCommandHost).GetMethod(commandName);

        executionParams = new object[parameters.Count];

        var expectedParams = m.GetParameters();

        for (int i = 0; i < parameters.Count; i++)
        {
            object inParam = parameters[i];

            if (inParam == null) continue;

            // check if the type of the parameter matches the type expected in the signature of the function we're going to invoke
            Type inParamType = inParam.GetType();
            Type expectedParamType = expectedParams[i].ParameterType;

            object convertedParam = inParam;

            if (inParamType != expectedParamType)
            {
                // if the type of the parameter that we got doesn't match the expected type, search for any
                // defined implicit conversion operators and use them to convert it to the expected type
                // (this is especially important because an object of any type T can be converted to DynamicParam<T>
                // through the implicit conversion operator)
                if (RuntimeReflectionUtils.TargetTypeHasImplicitConversion(inParamType, expectedParamType))
                {
                    var converter = expectedParamType.GetMethod("op_Implicit", new[] { inParam.GetType() });
                    convertedParam = converter.Invoke(null, new[] { inParam });
                }
                else
                {
                    // otherwise just try to forcefully convert it
                    var converted = inParam.ConvertTo(expectedParamType);

                    if (converted != null) convertedParam = converted;
                }
            }

            executionParams[i] = convertedParam;
        }

        // TODO: revisit this if we ever try to make SetVariable generic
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

        return m;
    }


    public virtual void AddCommand(HCCommandHost manager)
    {
        MethodInfo m = GetInstructionInfo(out object[] executionParams);

        if (manager == null) return;

        m.Invoke(manager, executionParams);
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
            .Any(mi =>
            {
                ParameterInfo pi = mi.GetParameters().FirstOrDefault();
                return pi != null && pi.ParameterType == baseType;
            });
    }

}

/// <summary>
/// The node that indicates the start of the graph.
/// </summary>
//[System.Serializable, NodeMenuItem("Hyperchain/Start")]
[System.Serializable]
[HCNodeDescription("This node marks the start of the behaviour.")]
[HCPortTooltipAttribute("flowStart", "Execution flow starts from this port.")]
public class HCStartNode : HCFlowOutputOnly
{

    protected override NodeRenamePolicy DefaultRenamePolicy => NodeRenamePolicy.DISABLED;
    public override bool deletable => false;

    public override bool copyable => false;

    public override string name => "Start";

}

public class HCFlowOutputOnly : HCBaseNode
{
    [Output(name = "Flow Start", allowMultiple = false)]
    public HCFlowNode flowStart;
}

/// <summary>
/// Lets you define a reusable flow function branch.
/// </summary>
[System.Serializable, NodeMenuItem("Flow Functions/Define Flow Function")]
[HCNodeDescription("This node represents a reusable flow function. Enter this flow branch from anywhere with the 'Execute Flow Function' node.")]
[HCPortTooltip("flowStart", "The flow function begins from this port.")]
[HCPortTooltip("functionName", "This is the name of your function. It should be unique.")]
public class HCDefineFlowFunctionNode : HCFlowOutputOnly
{
    public override string name => "Define Flow Function";

    public override Color color => Color.green;

    [Input(name = "Function Name", showAsDrawer = true)]
    public string functionName;

}

[System.Serializable, NodeMenuItem("Flow Functions/Execute Flow Function")]
[HCNodeDescription("This node executes the flow function specified by the given function name (this function must be defined in the same graph with a Define Flow Function node).")]
[HCPortTooltip("functionName", "The name of the flow function to execute. This should correspond to an existing Define Flow Function node's Function Name.")]

public class HCExecuteFlowFunction : HCFlowNode
{
    public override string name => "Execute Flow Function";
    public override Color color => Color.green;

    [Input(name = "Function Name", showAsDrawer = true)]
    public string functionName;

    public override string commandName => "ExecuteFlowFunction";

}

[System.Serializable, NodeMenuItem("Flow Functions/Add Graph As Dependency")]
[HCNodeDescription("This function allows you to access flow functions defined in another HCGraph.")]
public class HCGraphDependencyNode : HCNode
{
    public override string name => "Add Graph As Dependency";
    public override Color color => Color.green;

    [Input(name = "Graph", showAsDrawer = true)]
    public HCGraph dependencyGraph;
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

    public override List<object> GetParameters()
    {

        // update realtiminess?
        HCNodeHelperFunctions.ProcessRecursiveRealtime(this);

        List<object> parameters = new List<object>();

        NodePort[] ports = GetAllPorts().ToArray();

        // it should be safe to loop to the second last port since the last one will always be the flow output
        for (int i = 0; i < ports.Length - 1; i++)
        {
            var p = ports[i];
            var nextPort = ports[i + 1];

            // don't worry about the flow input - spawnmodifiernodes don't need to exclude any of their inputs
            if (p.IsInput)
            {
                string fieldName = p.fieldName;
                object value = p.fieldInfo.GetValue(p.fieldOwner);
                parameters.Add(value);
            }
            else
            {
                break;
            }
        }

        return parameters;
    }

    protected override void Process()
    {
        modifier = this;
    }
}

[HCPortTooltip("prev", "The previous node in the execution flow.")]
/// <summary>
/// Base class to define nodes that have one flow input and one flow output.
/// </summary>
public class HCFlowTerminationNode : HCNode
{

    public override Color color => Color.lightGoldenRodYellow;

    /// <summary>
    /// The previous node in the execution flow.
    /// </summary>
    [Input(name = "Prev")]
    public HCFlowNode prev;
}

[HCPortTooltip("next", "The next node in the execution flow.")]
/// <summary>
/// Base class to define nodes that have one flow input and one flow output.
/// </summary>
public class HCFlowNode : HCFlowTerminationNode
{

    /// <summary>
    /// The next node in the execution flow. Allow multiple is false because flow is one-way - only one node can be executing at a time.
    /// </summary>
    [Output(name = "Next", allowMultiple = false)]
    public HCFlowNode next;

}


[HCPortTooltip("newFlow", "A new execution flow branch. The exact usage depends on the node type.")]
/// <summary>
/// A node class representing an HC node that creates a new flow alongside continuing the old flow. 
/// </summary>
public class HCFlowSplitNode : HCFlowNode
{
    public override Color color => Color.goldenRod;

    public override string name => "Flow Split";

    [Vertical]
    [Output(name = "New Flow Branch", allowMultiple = false)]
    public HCFlowNode newFlow;
}



#region Special Hyperchain Nodes
/// <summary>
/// This node class is special because it contains an additional input port type that can accept any number of HCSpawnModifierNode connections.
/// It corresponds to the HC function "CreateNewSpawn" but I chose to give it a custom definition here because of that 
/// one main quirk that makes it unique from the rest of the HC functions.
/// </summary>
[System.Serializable, NodeMenuItem("Hyperchain/Define Entity Spawn")]
public class DefineEntitySpawn : HCFlowSplitNode
{
    public override Color color => Color.lawnGreen;

    public override string name => "Define Entity Spawn";

    public override string commandName => "CreateNewSpawn";

    /// <summary>
    /// This port can accept any number of connections from HCSpawnModifierNodes.
    /// </summary>
    [MultiEdgeInput("Spawn Modifiers")]
    public HCSpawnModifierNode[] modifiers;

    [Input(name = "Direction Offset"), ShowAsDrawer]
    public float directionOffset;

    [Input(name = "Count"), ShowAsDrawer]
    public int count = 1;

    [Input(name = "Identifier"), ShowAsDrawer]
    public string identifier;

    [Input(name = "Entity Type"), ShowAsDrawer]
    public EntityType entityType;


    public override List<object> GetParameters()
    {
        List<object> parameters = new List<object>();

        NodePort[] ports = GetAllPorts().ToArray();

        #region Construct Spawn Modifier Action
        // call all our spawn modifiers on the returned spawn descriptor object
        var modifierPort = GetPort("modifiers", null);

        var edges = modifierPort.GetEdges();

        // this action will be saved and used to modify the entitySpawn created in CreateNewSpawn
        Action<HCEntitySpawn> spawnModificationAction = entitySpawn =>
        {
            foreach (var edge in edges)
            {
                // only HCSpawnModifierNodes can connect to that port, so we can safely cast
                HCSpawnModifierNode modifierNode = (HCSpawnModifierNode)edge.outputNode;

                // get the method represented by the node
                MethodInfo modifierMethod = typeof(HCEntitySpawn).GetMethod(modifierNode.commandName);
                List<object> modifierParemeters = modifierNode.GetParameters();
                modifierMethod.Invoke(entitySpawn, modifierParemeters.ToArray());
            }
        };
        #endregion

        // it should be safe to loop to the second last port since the last one will always be the flow output
        for (int i = 0; i < ports.Length - 1; i++)
        {
            var p = ports[i];
            var nextPort = ports[i + 1];

            // assuming one connected node - TODO, handle the SpawnModifiers port (which can take multiple inputs)
            if (p.IsInput && nextPort.IsInput)
            {
                string fieldName = p.fieldName;
                if (fieldName == "modifiers") continue; // skip the modifiers input here
                object value = p.fieldInfo.GetValue(p.fieldOwner);
                parameters.Add(value);
                //Debug.Log($"\tAdding value {value} for param {fieldName}");
            }
            else
            {
                // if the next port is the output, then break, because that must mean this port is our prev flow node and we don't want to add that as an argument
                break;
            }
        }

        // INSERT the modification action at index 1
        parameters.Insert(1, spawnModificationAction);

        return parameters;
    }

}

[System.Serializable, NodeMenuItem("Hyperchain/Modify Loaded Spawn")]
public class ModifyLoadedSpawnNode : HCFlowNode
{
    public override Color color => Color.lawnGreen;

    public override string name => "Modify Loaded Spawn";

    public override string commandName => "ModifyLoadedSpawn";

    /// <summary>
    /// This port can accept any number of connections from HCSpawnModifierNodes.
    /// </summary>
    [MultiEdgeInput("Spawn Modifiers")]
    public HCSpawnModifierNode[] modifiers;

    public override List<object> GetParameters()
    {
        List<object> parameters = new List<object>();

        NodePort[] ports = GetAllPorts().ToArray();

        #region Construct Spawn Modifier Action
        // call all our spawn modifiers on the returned spawn descriptor object
        var modifierPort = GetPort("modifiers", null);

        var edges = modifierPort.GetEdges();

        // this action will be saved and used to modify the entitySpawn created in CreateNewSpawn
        Action<HCEntitySpawn> spawnModificationAction = entitySpawn =>
        {
            foreach (var edge in edges)
            {
                // only HCSpawnModifierNodes can connect to that port, so we can safely cast
                HCSpawnModifierNode modifierNode = (HCSpawnModifierNode)edge.outputNode;

                // get the method represented by the node
                MethodInfo modifierMethod = typeof(HCEntitySpawn).GetMethod(modifierNode.commandName);
                List<object> modifierParemeters = modifierNode.GetParameters();
                modifierMethod.Invoke(entitySpawn, modifierParemeters.ToArray());
            }
        };
        #endregion

        
        // it should be safe to loop to the second last port since the last one will always be the flow output
        for (int i = 0; i < ports.Length - 1; i++)
        {
            var p = ports[i];
            var nextPort = ports[i + 1];

            // assuming one connected node - TODO, handle the SpawnModifiers port (which can take multiple inputs)
            if (p.IsInput && nextPort.IsInput)
            {
                string fieldName = p.fieldName;
                if (fieldName == "modifiers") continue; // skip the modifiers input here
                object value = p.fieldInfo.GetValue(p.fieldOwner);
                parameters.Add(value);
                //Debug.Log($"\tAdding value {value} for param {fieldName}");
            }
            else
            {
                // if the next port is the output, then break, because that must mean this port is our prev flow node and we don't want to add that as an argument
                break;
            }
        }
        

        parameters.Add(spawnModificationAction);

        return parameters;
    }

}

[System.Serializable, NodeMenuItem("Hyperchain/Branch")]
[HCNodeDescription("This node branches into a separate execution flow (bottom port) if the given condition is true. If it is false, it continues along the current execution flow.")]
[HCPortTooltip("condition", "The branching condition.")]
public class BranchNode : HCFlowSplitNode
{
    public override Color color => Color.gray;

    public override string commandName => "Branch";

    public override string name => "Branch";

    [Input(name = "Condition", showAsDrawer = true)]
    public System.Boolean condition;

}

[System.Serializable, NodeMenuItem("Hyperchain/Loop")]
[HCNodeDescription("This node repeats the behaviour defined in the offshoot flow branch <Iterations>times before continuing along the root flow branch.")]
[HCPortTooltip("Iterations", "The number of times this loop should run before continuing along the root flow branch. Leave as 0 for an infinite loop.")]
public class LoopNode : HCFlowSplitNode
{
    public override Color color => Color.gray;

    public override string commandName => "Loop";

    public override string name => "Loop";

    [Input(name = "Iterations", showAsDrawer = true)]
    public int loopTo;

}

[System.Serializable, NodeMenuItem("Hyperchain/Await Signal")]
public class AwaitSignalNode : HCFlowNode
{
    public override string commandName => "AwaitSignal";

    public override void AddCommand(HCCommandHost manager)
    {
        MethodInfo m = GetInstructionInfo(out object[] executionParams);

        if (manager == null) return;

        // also pass the node itself as an argument
        var finalParams = executionParams.ToList();
        finalParams.Insert(executionParams.Length - 1, this);

        m.Invoke(manager, finalParams.ToArray());
    }

    [Input(name = "Signal Name", showAsDrawer = true)]
    public string signalName;

    /// <summary>
    /// The value of this port is set in HCEntityInstance when the signal is received.
    /// </summary>
    [Output(name = "Signal Data", allowMultiple = true)]
    public object signalData;
}

#endregion

#region Logic Nodes


/// <summary>
/// Base class for math nodes.
/// </summary>
public class HCLogicNode : HCCommandNode
{
    public override Color color => Color.darkBlue;

    /// <summary>
    /// This should be set to true if this node's value changes throughout the run (e.g. the player's position, Time.time).
    /// If this is false, it indicates that this node's output value will be static (e.g. will not ever change).
    /// </summary>
    public virtual bool realtime => false;

    /// <summary>
    /// This is used during parsing to indicate where a realtime node exists further back in a chain of logic nodes.
    /// This is necessary to know because it tells us whether calculating this node's input at runtime will require
    /// an earlier realtime node's output to be recalculated.
    /// </summary>
    [HideInInspector]
    public bool calculatedRealtime = false;

    /// <summary>
    /// To be used in DynamicParam input lambdas.
    /// </summary>
    public void UpdateRealtimeOutputs()
    {
        HCNodeHelperFunctions.ProcessRecursiveRealtime(this);
    }
}

#region Math Nodes

/// <summary>
/// Adds the two input floats and outputs the sum.
/// </summary>
[System.Serializable, NodeMenuItem("Logic/Math/Add")]
public class AddNode : HCLogicNode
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
        //Debug.Log($"Processing add: {a} + {b} = {a + b}");
        sum = a + b;
    }
}

[System.Serializable, NodeMenuItem("Logic/Math/Subtract")]
public class SubtractNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public float a;

    [Input(name = "B"), ShowAsDrawer]
    public float b;

    [Output(name = "Result", allowMultiple = true)]
    public float result;

    public override string name => "Subtract";

    protected override void Process()
    {
        result = a - b;
    }
}

/// <summary>
/// Multiplies the two input floats and outputs the product.
/// </summary>
[System.Serializable, NodeMenuItem("Logic/Math/Multiply")]
public class MultiplyNode : HCLogicNode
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
        //Debug.Log($"Processing mult: {a} + {b} = {a * b}");

        product = a * b;
    }
}

[System.Serializable, NodeMenuItem("Logic/Math/Divide")]
public class DivideNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public float a;

    [Input(name = "B"), ShowAsDrawer]
    public float b;

    [Output(name = "Result", allowMultiple = true)]
    public float result;

    public override string name => "Divide";

    protected override void Process()
    {
        result = a / b;
    }
}

[System.Serializable, NodeMenuItem("Logic/Math/Modulus")]
public class ModulusNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public float a;

    [Input(name = "B"), ShowAsDrawer]
    public float b;

    [Output(name = "Result", allowMultiple = true)]
    public float result;

    public override string name => "Mod";

    protected override void Process()
    {
        result = a % b;
    }
}

[System.Serializable, NodeMenuItem("Logic/Math/Sin")]
public class SinNode : HCLogicNode
{

    [Input(name = "t"), ShowAsDrawer]
    public float t;

    [Input(name = "frequency"), ShowAsDrawer]
    public float frequency = 1;

    [Input(name = "amplitude"), ShowAsDrawer]
    public float amplitude = 1;

    [Output(name = "result", allowMultiple = true)]
    public float result;

    public override string name => "Sin";

    protected override void Process()
    {
        result = Mathf.Sin(t * frequency) * amplitude;
    }
}

[System.Serializable, NodeMenuItem("Logic/Math/Max")]
public class MaxNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public float a;

    [Input(name = "B"), ShowAsDrawer]
    public float b;

    [Output(name = "Max", allowMultiple = true)]
    public float max;

    public override string name => "Max";

    protected override void Process()
    {
        max = Mathf.Max(a, b);
    }
}

[System.Serializable, NodeMenuItem("Logic/Math/Min")]
public class MinNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public float a;

    [Input(name = "B"), ShowAsDrawer]
    public float b;

    [Output(name = "Min", allowMultiple = true)]
    public float min;

    public override string name => "Min";

    protected override void Process()
    {
        min = Mathf.Min(a, b);
    }
}


[System.Serializable, NodeMenuItem("Logic/Math/Round")]
public class RoundNode : HCLogicNode
{

    [Input(name = "Value"), ShowAsDrawer]
    public float value;

    [Output(name = "Rounded", allowMultiple = true)]
    public float rounded;

    public override string name => "Round";

    protected override void Process()
    {
        rounded = Mathf.Round(value);
    }
}

[System.Serializable, NodeMenuItem("Logic/Math/Clamp")]
public class ClampNode : HCLogicNode
{

    [Input(name = "Value"), ShowAsDrawer]
    public float value;

    [Input(name = "Min"), ShowAsDrawer]
    public float min = 0;

    [Input(name = "Max"), ShowAsDrawer]
    public float max = 1;

    [Output(name = "Result", allowMultiple = true)]
    public float result;

    public override string name => "Round";

    protected override void Process()
    {
        result = Mathf.Clamp(value, min, max);
    }
}


[System.Serializable, NodeMenuItem("Logic/Math/Distance")]
public class DistanceNode : HCLogicNode
{

    [Input(name = "Origin"), ShowAsDrawer]
    public Vector2 origin;

    [Input(name = "Destination"), ShowAsDrawer]
    public Vector2 destination;

    [Output(name = "Distance", allowMultiple = true)]
    public float distance;

    public override string name => "Distance";

    protected override void Process()
    {
        distance = Vector2.Distance(origin, destination);
    }
}

/// <summary>
/// Adds the two input floats and outputs the sum.
/// </summary>
[System.Serializable, NodeMenuItem("Logic/Math/Add Vectors")]
public class VectorAddNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public Vector2 a;

    [Input(name = "B"), ShowAsDrawer]
    public Vector2 b;

    [Output(name = "Sum", allowMultiple = true)]
    public Vector2 sum;

    public override string name => "Add Vectors";

    protected override void Process()
    {
        sum = a + b;
    }
}

[System.Serializable, NodeMenuItem("Logic/Math/Subtract Vectors")]
public class VectorSubtractNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public Vector2 a;

    [Input(name = "B"), ShowAsDrawer]
    public Vector2 b;

    [Output(name = "Result", allowMultiple = true)]
    public Vector2 result;

    public override string name => "Subtract Vectors";

    protected override void Process()
    {
        result = a - b;
    }
}

[HCNodeDescription("Given the central angle, total count of divisions, and desired index, this node outputs the target angle.")]
[HCPortTooltip("Central Angle", "The central angle of the arc, in degrees. Put 360 for a full circle.")]
[System.Serializable, NodeMenuItem("Logic/Math/Arc Angle")]
public class ArcAngleNode : HCLogicNode
{

    [Input(name = "Central Angle"), ShowAsDrawer]
    public float centralAngle;

    [Input(name = "Index"), ShowAsDrawer]
    public int index;

    [Input(name = "Count"), ShowAsDrawer]
    public int count;

    [Output(name = "Angle", allowMultiple = true)]
    public float angle;

    public override string name => "Arc Angle";

    protected override void Process()
    {

        bool fullCircle = Mathf.Abs(centralAngle - 360f) < 0.01f;
        int copyCount = fullCircle ? count : count - 1;
        copyCount = Mathf.Max(copyCount, 1);
        float radialOffsetIncrement = centralAngle / copyCount;

        float arcStartOffset = fullCircle ? 0 : -centralAngle / 2;
        if (count == 1) arcStartOffset = 0;

        angle = arcStartOffset + radialOffsetIncrement * index;
    }
}

#endregion

#region Type Construction
[System.Serializable, NodeMenuItem("Constants/Vector2")]
public class Vector2Node : HCLogicNode
{

    [Input(name = "X"), ShowAsDrawer]
    public float x;

    [Input(name = "Y"), ShowAsDrawer]
    public float y;

    [Output(name = "Vector", allowMultiple = true)]
    public Vector2 vector;

    public override string name => "Vector";

    protected override void Process()
    {
        vector = new Vector2(x, y);
    }
}

[System.Serializable, NodeMenuItem("Constants/Split Vector2")]
public class SplitVector2Node : HCLogicNode
{

    [Output(name = "X", allowMultiple = true)]
    public float x;

    [Output(name = "Y", allowMultiple = true)]
    public float y;

    [Input(name = "Vector"), ShowAsDrawer]
    public Vector2 vector;

    public override string name => "Vector";

    protected override void Process()
    {
        x = vector.x;
        y = vector.y;
    }
}

[System.Serializable, NodeMenuItem("Constants/Color (RGB)")]
public class ColorRGBNode : HCLogicNode
{

    [Input(name = "R"), ShowAsDrawer]
    public float r;

    [Input(name = "G"), ShowAsDrawer]
    public float g;

    [Input(name = "B"), ShowAsDrawer]
    public float b;

    [Input(name = "A"), ShowAsDrawer]
    public float a;

    [Output(name = "Color", allowMultiple = true)]
    public Color outputColor;

    public override string name => "Color (RGB)";

    protected override void Process()
    {
        outputColor = new Color(r, g, b, a);
    }
}

[System.Serializable, NodeMenuItem("Constants/Color (HSV)")]
public class ColorHSVNode : HCLogicNode
{

    [Input(name = "H"), ShowAsDrawer]
    public float h;

    [Input(name = "S"), ShowAsDrawer]
    public float s;

    [Input(name = "V"), ShowAsDrawer]
    public float v;

    [Input(name = "A"), ShowAsDrawer]
    public float a;

    [Output(name = "Color", allowMultiple = true)]
    public Color outputColor;

    public override string name => "Color (HSV)";

    protected override void Process()
    {
        outputColor = Color.HSVToRGB(h, s, v);
        outputColor.a = a;
        Debug.Log("COLOR: " + outputColor);
    }
}

#endregion

#region Boolean Operators
[System.Serializable, NodeMenuItem("Logic/Boolean/Equals")]
public class EqualsNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public object a;

    [Input(name = "B"), ShowAsDrawer]
    public object b;

    [Output(name = "Result", allowMultiple = true)]
    public bool result;

    public override string name => "EQUALS";

    protected override void Process()
    {
        result = a.Equals(b);
    }
}

[System.Serializable, NodeMenuItem("Logic/Boolean/Greater Than")]
public class GreaterThanNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public float a;

    [Input(name = "B"), ShowAsDrawer]
    public float b;

    [Output(name = "Result", allowMultiple = true)]
    public bool result;

    public override string name => "Greater Than";

    protected override void Process()
    {
        result = a > b;
    }
}

[System.Serializable, NodeMenuItem("Logic/Boolean/Less Than")]
public class LessThanNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public float a;

    [Input(name = "B"), ShowAsDrawer]
    public float b;

    [Output(name = "Result", allowMultiple = true)]
    public bool result;

    public override string name => "Less Than";

    protected override void Process()
    {
        result = a < b;
    }
}

[System.Serializable, NodeMenuItem("Logic/Boolean/Boolean AND")]
public class AndNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public bool a;

    [Input(name = "B"), ShowAsDrawer]
    public bool b;

    [Output(name = "Result", allowMultiple = true)]
    public bool result;

    public override string name => "AND";

    protected override void Process()
    {
        result = a && b;
    }
}

[System.Serializable, NodeMenuItem("Logic/Boolean/Boolean OR")]
public class OrNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public bool a;

    [Input(name = "B"), ShowAsDrawer]
    public bool b;

    [Output(name = "Result", allowMultiple = true)]
    public bool result;

    public override string name => "OR";

    protected override void Process()
    {
        result = a || b;
    }
}

[System.Serializable, NodeMenuItem("Logic/Boolean/Boolean XOR")]
public class XorNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public bool a;

    [Input(name = "B"), ShowAsDrawer]
    public bool b;

    [Output(name = "Result", allowMultiple = true)]
    public bool result;

    public override string name => "XOR";

    protected override void Process()
    {
        result = a || b && !(a && b);
    }
}

[System.Serializable, NodeMenuItem("Logic/Boolean/Boolean NOT")]
public class NegationNode : HCLogicNode
{

    [Input(name = "A"), ShowAsDrawer]
    public bool a;

    [Output(name = "Result", allowMultiple = true)]
    public bool result;

    public override string name => "NOT";

    protected override void Process()
    {
        result = !a;
    }
}
#endregion

#region Random
[System.Serializable, NodeMenuItem("Logic/Random/Random Range")]
public class RandomValueNode : HCLogicNode
{

    [Input(name = "Min"), ShowAsDrawer]
    public float min = 0;

    [Input(name = "Max"), ShowAsDrawer]
    public float max = 1;

    [Output(name = "Value", allowMultiple = true)]
    public float value;

    public override string name => "Random Range";

    public override bool realtime =>  true;

    protected override void Process()
    {
        value = UnityEngine.Random.Range(min, max);
    }
}
#endregion

#region Casting

[System.Serializable, NodeMenuItem("Logic/Casting/Cast as String")]
public class CastStringNode : HCLogicNode
{

    [Input(name = "Value"), ShowAsDrawer]
    public object value;

    [Output(name = "Casted", allowMultiple = true)]
    public string converted;

    public override string name => "Cast as String";

    protected override void Process()
    {
        converted = (string)value;
    }
}

[System.Serializable, NodeMenuItem("Logic/Casting/Cast as Int")]
public class CastIntNode : HCLogicNode
{

    [Input(name = "Value"), ShowAsDrawer]
    public object value;

    [Output(name = "Casted", allowMultiple = true)]
    public int converted;

    public override string name => "Cast as Int";

    protected override void Process()
    {
        converted = (int)value;
    }
}

[System.Serializable, NodeMenuItem("Logic/Casting/Cast as Float")]
public class CastFloatNode : HCLogicNode
{

    [Input(name = "Value"), ShowAsDrawer]
    public object value;

    [Output(name = "Casted", allowMultiple = true)]
    public float converted;

    public override string name => "Cast as Float";

    protected override void Process()
    {
        converted = (float)value;
    }
}

[System.Serializable, NodeMenuItem("Logic/Casting/Cast as Bool")]
public class CastBoolNode : HCLogicNode
{

    [Input(name = "Value"), ShowAsDrawer]
    public object value;

    [Output(name = "Casted", allowMultiple = true)]
    public bool converted;

    public override string name => "Cast as Bool";

    protected override void Process()
    {
        converted = (bool)value;
    }
}
#endregion

#endregion

#region Getter Nodes

[System.Serializable, NodeMenuItem("Logic/Getters/Get Spawn Index")]
public class GetSpawnIndexNode : HCLogicNode
{
    [Output(name = "Spawn Index", allowMultiple = true)]
    public float spawnIndex;

    public override string name => "Get Spawn Index";

    public override bool realtime => true;

    protected override void Process()
    {
        if (HCCommandHost.activeCommandHost != null)
        {
            spawnIndex = HCCommandHost.activeCommandHost.activeEntityInstance.spawnIndex;
        }

    }

}

[System.Serializable, NodeMenuItem("Logic/Getters/Get Position")]
[HCNodeDescription("Gets the position of the active entity.")]
public class GetPositionNode : HCLogicNode
{
    [Output(name = "Position", allowMultiple = true)]
    public Vector2 entityPosition;

    public override string name => "Get Position";

    public override bool realtime => true;

    protected override void Process()
    {
        if (HCCommandHost.activeCommandHost != null)
        {
            entityPosition = HCCommandHost.activeCommandHost.activeEntityInstance.transform.position;
        }
    }
}

[System.Serializable, NodeMenuItem("Logic/Getters/Get Player Position")]
[HCNodeDescription("Gets the position of the active player object.")]
public class GetPlayerPositionNode : HCLogicNode
{
    [Output(name = "Position", allowMultiple = true)]
    public Vector2 playerPosition;

    public override string name => "Get Player Position";

    public override bool realtime => true;

    protected override void Process()
    {
        if (HCCommandHost.activeCommandHost != null)
        {
            playerPosition = HCCommandHost.activeCommandHost.hcManager.player.transform.position;
        }
    }
}

[System.Serializable, NodeMenuItem("Logic/Getters/Get Float Attribute Value")]
[HCNodeDescription("Gets the value of the specified float attribute on the active entity.")]
[HCPortTooltip("attribute", "The attribute whose value to retrieve.")]
[HCPortTooltip("getBaseValue", "If true, this node will return the value unmodified by bindings & symmetry.")]

public class GetFloatAttributeNode : HCLogicNode
{
    [Input(name = "Attribute", showAsDrawer = true)]
    public EntityFloatAttribute attribute;

    [Input(name = "Get Base Value", showAsDrawer = true)]
    public bool getBaseValue = false;

    [Output(name = "Value", allowMultiple = true)]
    public float value;

    public override string name => "Get Float Attribute Value";

    public override bool realtime => true;

    protected override void Process()
    {
        if (HCCommandHost.activeCommandHost != null)
        {
            value = HCCommandHost.activeCommandHost.activeEntityInstance.GetFloat(attribute, getBaseValue);
        }
    }
}

[System.Serializable, NodeMenuItem("Logic/Getters/Get Loop Iteration")]
[HCNodeDescription("Returns the current iteration number of the innermost active loop (first iteration is 0).")]
public class GetLoopIterationNode : HCLogicNode
{
    [Output(name = "Loop Iteration", allowMultiple = true)]
    public int spawnIndex;

    public override string name => "Get Loop Iteration";

    public override bool realtime => true;

    protected override void Process()
    {
        if (HCCommandHost.activeCommandHost != null)
        {
            spawnIndex = HCCommandHost.activeCommandHost.activeEntityInstance.GetCurrentLoopIteration();
        }

    }

}

[System.Serializable, NodeMenuItem("Logic/Getters/Get Float Variable")]
public class GetFloatVariableNode : HCLogicNode
{
    [Input(name = "Variable Name", showAsDrawer = true)]
    public string variableName;

    [Output(name = "Value", allowMultiple = true)]
    public float value;

    public override string name => "Get Float Variable";

    public override bool realtime => true;

    protected override void Process()
    {
        if (HCCommandHost.activeCommandHost != null)
        {
            value = HCCommandHost.activeCommandHost.activeEntityInstance.GetVariable<float>(variableName);
        }
    }
}

[System.Serializable, NodeMenuItem("Logic/Getters/Get Int Variable")]
public class GetIntVariableNode : HCLogicNode
{
    [Input(name = "Variable Name", showAsDrawer = true)]
    public string variableName;

    [Output(name = "Value", allowMultiple = true)]
    public int value;

    public override string name => "Get Int Variable";

    public override bool realtime => true;

    protected override void Process()
    {
        if (HCCommandHost.activeCommandHost != null)
        {
            if (HCCommandHost.activeCommandHost.activeEntityInstance == null)
            {
                return;
            }
            value = HCCommandHost.activeCommandHost.activeEntityInstance.GetVariable<int>(variableName);
        }
    }
}

[System.Serializable, NodeMenuItem("Logic/Getters/Get String Variable")]
public class GetStringVariableNode : HCLogicNode
{
    [Input(name = "Variable Name", showAsDrawer = true)]
    public string variableName;

    [Output(name = "Value", allowMultiple = true)]
    public string value;

    public override string name => "Get String Variable";

    public override bool realtime => true;

    protected override void Process()
    {
        if (HCCommandHost.activeCommandHost != null)
        {
            value = HCCommandHost.activeCommandHost.activeEntityInstance.GetVariable<string>(variableName);
        }
    }
}

[System.Serializable, NodeMenuItem("Logic/Getters/Get Bool Variable")]
public class GetBoolVariableNode : HCLogicNode
{
    [Input(name = "Variable Name", showAsDrawer = true)]
    public string variableName;

    [Output(name = "Value", allowMultiple = true)]
    public bool value;

    public override string name => "Get Bool Variable";

    public override bool realtime => true;

    protected override void Process()
    {
        if (HCCommandHost.activeCommandHost != null)
        {
            value = HCCommandHost.activeCommandHost.activeEntityInstance.GetVariable<bool>(variableName);
        }
    }
}

[System.Serializable, NodeMenuItem("Logic/Getters/Get Time Since Spawn")]
public class GetTimeSinceSpawnNode : HCLogicNode
{
    [Output(name = "Time Since Spawn", allowMultiple = true)]
    public float timeSinceSpawn;

    public override string name => "Get Time Since Spawn";

    public override bool realtime => true;

    protected override void Process()
    {
        if (HCCommandHost.activeCommandHost != null)
        {
            timeSinceSpawn = HCCommandHost.activeCommandHost.activeEntityInstance.timeSinceSpawn;
        }

    }

}

#endregion

#region Constants

/// <summary>
/// A node that simply outputs a specified int.
/// </summary>
[System.Serializable, NodeMenuItem("Logic/Constants/Int")]
public class IntNode : HCLogicNode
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
[System.Serializable, NodeMenuItem("Logic/Constants/Float")]
public class FloatNode : HCLogicNode
{
    [Output(name = " ", allowMultiple = true)]
    public float value;

    [Input(name = " "), ShowAsDrawer]
    public float inValue;


    public override string name => "Float Constant";
    protected override void Process()
    {
        value = inValue;
    }
}


[System.Serializable, NodeMenuItem("Logic/Constants/String")]
public class StringNode : HCLogicNode
{
    [Output(name = " ", allowMultiple = true)]
    public string value;

    [Input(name = " "), ShowAsDrawer]
    public string inValue;


    public override string name => "String Constant";
    protected override void Process()
    {
        value = inValue;
    }
}

[System.Serializable, NodeMenuItem("Logic/Constants/Bool")]
public class BoolNode : HCLogicNode
{
    [Output(name = " ", allowMultiple = true)]
    public bool value;

    [Input(name = " "), ShowAsDrawer]
    public bool inValue;


    public override string name => "Bool Constant";
    protected override void Process()
    {
        value = inValue;
    }
}

#endregion

#region Helper Functions 
public static class HCNodeHelperFunctions
{
    /// <summary>
    /// Recursive processing that ONLY re-computes realtime branches.
    /// </summary>
    /// <param name="node"></param>
    public static void ProcessRecursiveRealtime(HCLogicNode node)
    {

        if (!node.calculatedRealtime)
        {
            return;
        }

        // recursively process all nodes leading up, so that math nodes and such can get their correct values
        var prevNodes = node.GetInputNodes().ToList();

        foreach (BaseNode n in prevNodes)
        {
            if (n is HCLogicNode logicNode)
            {
                ProcessRecursiveRealtime(logicNode);
            }
        }

        // once all previous nodes are processed, process this node
        node.OnProcess();

    }

    public static void ProcessRecursiveRealtime(HCNode node)
    {

        // recursively process all nodes leading up, so that math nodes and such can get their correct values
        var prevNodes = node.GetInputNodes().ToList();

        foreach (BaseNode n in prevNodes)
        {
            if (n is HCLogicNode logicNode)
            {
                ProcessRecursiveRealtime(logicNode);
            }
        }

        // once all previous nodes are processed, process this node
        node.OnProcess();

    }

    private static void ProcessNodeRecursive(HCBaseNode node)
    {
        // recursively process all nodes leading up, so that math nodes and such can get their correct values
        var prevNodes = node.GetInputNodes().ToList();

        foreach (BaseNode n in prevNodes)
        {
            if (n is HCBaseNode hcNode)
            {
                // if it's not already processed, process it
                if (!hcNode.processed)
                {
                    ProcessNodeRecursive(hcNode);
                }
            }
        }

        // once all previous nodes are processed, process this node
        node.OnProcess();
        node.processed = true;

    }
}


[System.Serializable, NodeMenuItem("Logic/Game Time")]
public class GameTimeNode : HCLogicNode
{
    public override string name => "Game Time";

    public override bool realtime => true;

    [Output(name = "Current Time")]
    public float currentTime;

    protected override void Process()
    {
        // TODO: have this also work with editor time
        if (HCCommandHost.activeCommandHost != null) currentTime = HCCommandHost.activeCommandHost.GetTime();
    }
}


#endregion


