using System.Collections.Generic;
using UnityEngine;

public class ToggleWallSectionFenceAction : UndoRedoAction
{
	public SegmentWallObject Wall;

	public ulong FenceGUIDBefore;

	public ulong FenceGUIDAfter;

	public bool WasFenceBefore;

	public bool IsFenceAfter;

	public Color[] ColorsBefore;

	public Color[] ColorsAfter;

	public List<bool> DisabledBefore;

	public override void Undo()
	{
		ToggleFenceStatus(WasFenceBefore, FenceGUIDBefore, ColorsBefore, DisabledBefore);
	}

	public override void Redo()
	{
		ToggleFenceStatus(IsFenceAfter, FenceGUIDAfter, ColorsAfter, null);
	}

	private void ToggleFenceStatus(bool fenceStatus, ulong fenceGUID, Color[] colors, List<bool> disabledStatus)
	{
		SegmentWallSectionObject segmentWallSectionObject = Wall.WallSections[Wall.WallSections.Count - 1];
		segmentWallSectionObject.IsFence = fenceStatus;
		segmentWallSectionObject.FenceColors = colors;
		segmentWallSectionObject.FenceGUID = fenceGUID;
		for (int i = 0; i < Wall.WallSections.Count; i++)
		{
			SegmentWallSectionObject segmentWallSectionObject2 = Wall.WallSections[i];
			bool flag = disabledStatus?[i] ?? false;
			segmentWallSectionObject2.DisabledButVisible = flag;
			segmentWallSectionObject2.DisabledByUser = flag;
			segmentWallSectionObject2.gameObject.SetActive(!flag);
			if (flag)
			{
				SegmentManager.Instance.DirtyDisabledButVisibleVerticalSections.Add(segmentWallSectionObject2);
			}
			foreach (MoldingObject molding in segmentWallSectionObject2.Moldings)
			{
				molding.gameObject.SetActive(!fenceStatus);
			}
		}
		SegmentManager.Instance.RefreshConnectedSegmentsMeshes(Wall);
		SegmentManager.Instance.DirtyMeshes.AddUnique(Wall);
		SegmentManager.Instance.DirtyMaterials.AddUnique(Wall);
	}
}
