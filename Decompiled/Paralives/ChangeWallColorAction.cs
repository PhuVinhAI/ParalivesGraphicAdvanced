using System.Collections.Generic;
using UnityEngine;

public class ChangeWallColorAction : UndoRedoAction
{
	public SegmentWallSectionObject WallSection;

	public WallVerticalSectionPartSides Side;

	public Color[] OldColors;

	public Color[] NewColors;

	public ulong OldSurfaceGUID;

	public ulong NewSurfaceGUID;

	public List<NodeObject> Nodes;

	public int Height;

	public override void Undo()
	{
		if (WallSection == null)
		{
			WallSection = SegmentManager.Instance.GetWallSectionFromNodesAndStartHeight(Nodes, Height);
		}
		SetWallColor(OldColors, OldSurfaceGUID);
	}

	public override void Redo()
	{
		if (WallSection == null)
		{
			WallSection = SegmentManager.Instance.GetWallSectionFromNodesAndStartHeight(Nodes, Height);
		}
		SetWallColor(NewColors, NewSurfaceGUID);
	}

	private void SetWallColor(Color[] colors, ulong surfaceGUID)
	{
		if (Side == WallVerticalSectionPartSides.SideA)
		{
			WallSection.SurfaceSideAGUID = surfaceGUID;
			WallSection.ColorsSideA = colors;
		}
		else
		{
			WallSection.SurfaceSideBGUID = surfaceGUID;
			WallSection.ColorsSideB = colors;
		}
		SegmentManager.Instance.DirtyMaterials.AddUnique(WallSection.Wall);
	}
}
