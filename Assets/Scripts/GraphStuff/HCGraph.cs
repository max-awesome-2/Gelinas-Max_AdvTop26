using GraphProcessor;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Danmaker/Hyperchain Graph", fileName = "Hyperchain Graph")]
[System.Serializable]
public class HCGraph : BaseGraph
{
    [NonSerialized]
    private HCStartNode _startNode;
    public HCStartNode StartNode =>
                PropertyUtils.LazyLoad(ref _startNode, () => GraphUtils.FindNodeInGraphOfType<HCStartNode>(this));

    public override void Initialize()
    {
        base.Initialize();


        if (StartNode == null || !nodesPerGUID.ContainsKey(StartNode.GUID))
        {
            if (StartNode != null)
                this.RemoveNode(StartNode);

            _startNode = BaseNode.CreateFromType<HCStartNode>(new Vector2(300, 300));
            AddNode(_startNode);
        }
    }
}
