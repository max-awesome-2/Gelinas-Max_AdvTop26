using System.Linq;
using UnityEngine;
using GraphProcessor;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class RuntimeGraphProcessor : MonoBehaviour
{
    [SerializeField]
    private TestGraph graph;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ProcessGraph();
        }
    }

    /// <summary>
    /// The goal of this function is simply to iterate through the graph in compute order.
    /// Later on, each node will represent one HC (Hyperchain) command, and at that point, we'll go through each node and call the corresponding command on an EntityManager.
    /// This will be functionally identical to hard-coding HC behaviour in an actual chain of functions.
    /// </summary>
    private void ProcessGraph()
    {
        List<BaseNode> processList = graph.nodes.OrderBy(n => n.computeOrder).ToList();

        foreach (BaseNode node in processList)
        {
            if (node is FlowNode)
            {
                FlowNode fNode = (FlowNode)node;

                print("ID: " + fNode.id);
            }
        }

    }
}
