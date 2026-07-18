using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.Rendering;

public class NodeManager : MonoBehaviour
{
	public List<NodeObject> AllNodes = new List<NodeObject>();

	public List<NodeObject> NodesInPlacement = new List<NodeObject>();

	public List<NodeObject> DirtyFenceNodes = new List<NodeObject>();

	public int DirtyFenceFrames;

	private Dictionary<ulong, List<NodeObject>> _lotNodes = new Dictionary<ulong, List<NodeObject>>();

	private readonly List<NodeObject> _emptyList = new List<NodeObject>(0);

	public static NodeManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public List<NodeObject> GetNodesInOwnLots()
	{
		if (PlayerManager.Instance.Players[0].IsEditingTown)
		{
			return AllNodes;
		}
		if (!HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Count == 0)
		{
			return _emptyList;
		}
		if (HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Count == 1)
		{
			return GetLotNodes(HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots[0]);
		}
		List<NodeObject> list = new List<NodeObject>();
		foreach (ulong ownedLot in HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots)
		{
			list.AddRange(GetLotNodes(ownedLot));
		}
		return list;
	}

	public List<NodeObject> GetLotNodes(ulong lotGUID)
	{
		if (_lotNodes.ContainsKey(lotGUID))
		{
			return _lotNodes[lotGUID];
		}
		return _emptyList;
	}

	public void ClearLotNodeList(ulong lotGUID)
	{
		if (_lotNodes.ContainsKey(lotGUID))
		{
			_lotNodes[lotGUID].Clear();
		}
	}

	public void AddLotNode(ulong lotGUID, NodeObject node, bool fromLoad = false)
	{
		if (lotGUID != 0L)
		{
			if (!_lotNodes.ContainsKey(lotGUID))
			{
				_lotNodes.Add(lotGUID, new List<NodeObject>());
			}
			_lotNodes[lotGUID].Add(node);
			if (!fromLoad)
			{
				LotManager.Instance.SetLotAssetOrTownLotSaveDirty(lotGUID);
			}
		}
	}

	public void RemoveNodeFromLot(NodeObject node)
	{
		if (node.LotPlacedOnGUID != 0L && _lotNodes.ContainsKey(node.LotPlacedOnGUID))
		{
			_lotNodes[node.LotPlacedOnGUID].Remove(node);
			LotManager.Instance.SetLotAssetOrTownLotSaveDirty(node.LotPlacedOnGUID);
		}
	}

	public void RemoveLotNode(ulong lotGUID)
	{
		if (_lotNodes.ContainsKey(lotGUID))
		{
			_lotNodes.Remove(lotGUID);
		}
	}

	public void DestroyAllNodes()
	{
		foreach (NodeObject allNode in AllNodes)
		{
			Object.Destroy(allNode.gameObject);
		}
		AllNodes.Clear();
		_lotNodes.Clear();
	}

	public NodeObject CreateNodeObject(SegmentTypes segmentType, int currentLayer)
	{
		HybridReferences instance = HybridReferences.Instance;
		GameObject gameObject = new GameObject("Node");
		switch (segmentType)
		{
		case SegmentTypes.Wall:
		{
			NodeWallObject nodeWallObject = gameObject.AddComponent<NodeWallObject>();
			nodeWallObject.Layer = currentLayer;
			if (Settings.Get<NodeSegment>().ShowWallDebugNodes)
			{
				MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
				MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
				meshRenderer.material = MaterialBuilder.Init().WithShaderType(ShaderType.Simple).BuildNew();
				meshFilter.mesh = instance.WallNodeMesh;
			}
			return nodeWallObject;
		}
		case SegmentTypes.LotPerimeter:
		{
			gameObject.transform.localScale = Vector3.one * 0.25f;
			NodeLotPerimeterObject nodeLotPerimeterObject = gameObject.AddComponent<NodeLotPerimeterObject>();
			nodeLotPerimeterObject.Layer = 0;
			nodeLotPerimeterObject.MeshRenderer = gameObject.AddComponent<MeshRenderer>();
			nodeLotPerimeterObject.MeshFilter = gameObject.AddComponent<MeshFilter>();
			nodeLotPerimeterObject.MeshRenderer.material = instance.LotNodeMaterial;
			nodeLotPerimeterObject.MeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			nodeLotPerimeterObject.MeshRenderer.receiveShadows = false;
			nodeLotPerimeterObject.MeshFilter.mesh = instance.LotNodeMesh;
			return nodeLotPerimeterObject;
		}
		case SegmentTypes.Road:
		{
			NodeRoadObject nodeRoadObject = gameObject.AddComponent<NodeRoadObject>();
			nodeRoadObject.Layer = 0;
			return nodeRoadObject;
		}
		default:
			Debug.LogError("Creating node with no type, should never happen");
			return null;
		}
	}
}
