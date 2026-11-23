using GraphProcessor;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public static class RuntimeGraphParser
{

    public static IEnumerator ProcessGraph(HCGraph originalGraph, HCCommandHost entityManager)
    {
        // create a copy of the graph so that edits to it don't affect the runtime simulation
        HCGraph graph = GameObject.Instantiate(originalGraph);
        graph.hideFlags = HideFlags.HideAndDontSave ^ HideFlags.NotEditable;


        List<BaseNode> nodes = graph.nodes;

        // step 1: locate start node
        int startNodeCount = 0;
        HCStartNode lastStartNode = null;

        List<HCBaseNode> hcNodes = new List<HCBaseNode>();

        // get all nodes inheriting from HCBaseNode and add them to the hcNodes list
        // while we're at it, process backwards from all leaf nodes
        foreach (BaseNode node in nodes)
        {

            if (node is HCBaseNode hcNodeConverted)
            {
                // add it to the list
                hcNodes.Add(hcNodeConverted);

            }

        }


        // do a preliminary pass through the graph
        foreach (HCBaseNode node in hcNodes)
        {
            // switch processed to false on all nodes
            node.processed = false;

            // switch calculatedRealtime to false on all logic nodes
            if (node is HCLogicNode logicNode)
            {
                logicNode.calculatedRealtime = false;
            }

            // count start nodes
            if (node is HCStartNode)
            {
                startNodeCount++;
                lastStartNode = (HCStartNode)node;
            }
        }

        // process backwards from all leaf nodes
        foreach (HCBaseNode node in hcNodes)
        {

            // if it's a leaf node:
            if (node is HCFlowNode flowNode)
            {
                if (flowNode.GetPort("next", null).GetEdges().Count() == 0)
                {
                    // recursively process all previous nodes
                    ProcessNodeRecursive(flowNode);
                }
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
                
                // now, call the corresponding HC command on the EntityManager
                // (for now, just print out its ID)
                //Debug.Log("Parsing node with id " + currentNode.parseID);

                // later slot in the entitymanager here
                currentNode.AddCommand(entityManager);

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
                //Debug.Log("next node is null");
                if (flowStack.Count > 0)
                {
                    // if flow stack is not empty, continue from the last split point

                    // later: call Back_META() on the EntityManager here to indicate we're going back to the previous stack before we continue
                    if (entityManager != null)
                    {
                        Debug.Log("BACK");
                        entityManager.BackMeta();
                    }

                    // set nextnode to the node on top of the flow stack
                    //Debug.Log("Returning to node on top of flow stack");
                    nextNode = flowStack.Pop();
                } else
                {
                    // if flow stack is empty, parsing is complete!
                    //Debug.Log("Parsing complete!");
                    break;
                }
            }
        }
      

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

        // if this is a logic node, inherit realtimeiness from previous nodes in logic tree
        if (node is HCLogicNode logicNode)
        {
            Debug.Log("PROCESSING LOGIC NODE: " + logicNode.realtime);
            // if this node is inherently a realtime node, pass the realtimeiness to the calculatedRealtime bool
            if (logicNode.realtime)
            {
                Debug.Log("setting calcrealtime to true");
                logicNode.calculatedRealtime = true;
                Debug.Log(logicNode.calculatedRealtime);
            }
            else
            {
                // if any previous nodes have calculatedRealtime set to true, set our calculatedRealtime flag to true as well
                if (prevNodes.Any(node => node is HCLogicNode prevLogicNode && prevLogicNode.calculatedRealtime))
                {
                    logicNode.calculatedRealtime = true;
                    Debug.Log("setting calced realtime to true");
                }
            }

        }
        
        // once all previous nodes are processed, process this node
        node.OnProcess();
        node.processed = true;

    }


    private static HCFlowNode GetNextNode(HCFlowNode node, string portName = "next")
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
