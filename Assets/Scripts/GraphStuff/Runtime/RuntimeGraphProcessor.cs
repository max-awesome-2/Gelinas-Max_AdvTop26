using System.Linq;
using UnityEngine;
using GraphProcessor;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Collections;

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
            StartCoroutine(ProcessGraph());
        }
    }

    /// <summary>
    /// The goal of this function is simply to iterate through the graph in compute order.
    /// Later on, each node will represent one HC (Hyperchain) command, and at that point, we'll go through each node and call the corresponding command on an EntityManager.
    /// This will be functionally identical to hard-coding HC behaviour in an actual chain of functions.
    /// </summary>
    private IEnumerator ProcessGraph()
    {
        List<BaseNode> nodes = graph.nodes;

        // step 1: locate start node
        int startNodeCount = 0;
        StartNode lastStartNode = null;
        foreach (BaseNode node in nodes)
        {
            if (node is StartNode)
            {
                startNodeCount++;
                lastStartNode = (StartNode)node;
            }
        }

        if (startNodeCount > 1)
        {
            Debug.LogError($"Parsing failure: the graph {graph.name} contains multiple Start nodes. Ensure that the graph contains exactly one Start node.");
            yield break;
        } else if (startNodeCount < 1)
        {
            Debug.LogError($"Parsing failure: the graph {graph.name} contains multiple no Start node. Ensure that the graph contains exactly one Start node.");
            yield break;
        }

        HCFlowNode currentNode;

        Stack<HCFlowNode> flowStack = new Stack<HCFlowNode>();

        var nodesFromStart = lastStartNode.GetOutputNodes().ToList();
        if (nodesFromStart.Count < 1)
        {
            // stop, but don't necessarily alert the user as this isn't really an error
            yield break;
        }
        HCFlowNode nextNode = (HCFlowNode)nodesFromStart[0];

        while (true)
        {
            yield return null;
            if (nextNode != null)
            {
                // set currentnode to nextnode
                currentNode = nextNode;

                // recursively process all nodes leading up, so that math nodes and such can get their correct values
                var prevNodes = currentNode.GetInputNodes().ToList();

                foreach (BaseNode node in prevNodes)
                {
                    // make sure to skip prev, since that's just the flow chain - no data to  update
                    if (node == currentNode.prev) continue;

                    // if not prev, then recursively process each node chain
                    ProcessInputNodesRecursive(node);
                }

                // now, call the corresponding HC command on the EntityManager
                // (for now, just print out its ID)
                print("Parsing node with id " + currentNode.parseID);

                // check if currentNode is a split node
                if (currentNode is HCFlowSplitNode)
                {
                    // split! store the next node in the current flow in the flow stack
                    flowStack.Push(GetNextNode(currentNode));

                    // set nextNode to next node in flow offshoot chain
                    nextNode = GetNextNode(currentNode, "newFlow");
                }
                else
                {
                    nextNode = GetNextNode(currentNode);
                }

            }
            else
            {
                // if next node is null: 
                print("next node is null");
                if (flowStack.Count > 0)
                {
                    // if flow stack is not empty, continue from the last split point

                    // later: call Back_META() on the EntityManager here to indicate we're going back to the previous stack before we continue

                    // set nextnode to the node on top of the flow stack
                    print("Returning to node on top of flow stack");
                    nextNode = flowStack.Pop();
                } else
                {
                    // if flow stack is empty, parsing is complete!
                    print("Parsing complete!");
                    break;
                }
            }
        }
      

    }

    private void ProcessInputNodesRecursive(BaseNode node)
    {
        // just a depth first search basically
        var prevNodes = node.GetInputNodes().ToList();

        foreach (BaseNode prevNode in prevNodes)
        {
            ProcessInputNodesRecursive(prevNode);
        }

        node.OnProcess();
    }

    private HCFlowNode GetNextNode(HCFlowNode node, string portName = "next")
    {
        // the next node in the current flow chain will always be the one connected to the first output
        var edges = node.GetPort(portName, null).GetEdges();
        
        if (edges.Count < 1)
        {
            // no edges means next node is null
            return null;
        } else
        {
            // we can safely cast because the 'next' output port is of type HCFlowNode
            return (HCFlowNode) edges[0].inputNode;
        }

    }

}
