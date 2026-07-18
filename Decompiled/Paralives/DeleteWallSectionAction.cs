using System.Collections.Generic;
using UnityEngine;

public class DeleteWallSectionAction : UndoRedoAction
{
	public SegmentWallSectionObject WallSection;

	public List<NodeObject> Nodes;

	public int StartHeight;

	public int EndHeight;

	public Color[] ColorsA;

	public Color[] ColorsB;

	public ulong SurfaceAGUID;

	public ulong SurfaceBGUID;

	public override void Undo()
	{
		SetActive(active: true);
	}

	public override void Redo()
	{
		SetActive(active: false);
	}

	private void SetActive(bool active)
	{
		if (WallSection == null)
		{
			WallSection = SegmentManager.Instance.GetWallSectionFromNodesAndStartHeight(Nodes, StartHeight);
		}
		if (WallSection == null)
		{
			SegmentWallObject segmentWallObject = SegmentManager.Instance.GetWallFromNodes(Nodes) as SegmentWallObject;
			WallSection = SegmentManager.Instance.CreateWallSection(segmentWallObject, StartHeight, EndHeight, segmentWallObject.Layer, ColorsA, ColorsB, SurfaceAGUID, SurfaceBGUID);
			segmentWallObject.WallSections.Add(WallSection);
			segmentWallObject.WallSectionHeights.Add(StartHeight);
		}
		WallSection.gameObject.SetActive(active);
		WallSection.DisabledByUser = !active;
		WallSection.DisabledButVisible = !active;
		PlayerManager.Instance.GetHybridPlayer(base.PlayerIndex).Player.SegmentSelected = null;
		SegmentManager.Instance.DirtyMeshes.AddUnique(WallSection.Wall);
		SegmentManager.Instance.DirtyDisabledButVisibleVerticalSections.AddUnique(WallSection);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(WallSection.Wall);
		WallSection.SideA.MeshCollider.enabled = active;
		WallSection.SideB.MeshCollider.enabled = active;
		WallSection.Top.MeshCollider.enabled = active;
		WallSection.NavmeshColliderSideA.enabled = active;
		WallSection.NavmeshColliderSideB.enabled = active;
		SegmentManager.Instance.RefreshConnectedSegmentsMeshes(WallSection.Wall);
	}
}
