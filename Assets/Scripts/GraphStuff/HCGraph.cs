using GraphProcessor;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Danmaker/Hyperchain Graph", fileName = "Hyperchain Graph")]
[System.Serializable]
public class HCGraph : BaseGraph
{
    [NonSerialized]
    private StartNode _startNode;
    public StartNode StartNode =>
                PropertyUtils.LazyLoad(ref _startNode, () => GraphUtils.FindNodeInGraphOfType<StartNode>(this));

    public override void Initialize()
    {
        base.Initialize();


        if (StartNode == null || !nodesPerGUID.ContainsKey(StartNode.GUID))
        {
            if (StartNode != null)
                this.RemoveNode(StartNode);

            _startNode = BaseNode.CreateFromType<StartNode>(new Vector2(300, 300));
            AddNode(_startNode);
        }
    }
}
