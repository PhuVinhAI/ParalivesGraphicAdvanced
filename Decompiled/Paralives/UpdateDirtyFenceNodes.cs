using Setting;
using UnityEngine;

public class UpdateDirtyFenceNodes : ParaSystemBase
{
	public override void Update()
	{
		if (NodeManager.Instance.DirtyFenceNodes.Count == 0)
		{
			NodeManager.Instance.DirtyFenceFrames = 0;
			return;
		}
		Fences fences = Settings.Get<Fences>();
		Wall wall = Settings.Get<Wall>();
		Surfaces surfaceSettings = Settings.Get<Surfaces>();
		Player player = PlayerManager.Instance.Players[0];
		for (int i = 0; i < NodeManager.Instance.DirtyFenceNodes.Count; i++)
		{
			if (NodeManager.Instance.DirtyFenceNodes[i] == null)
			{
				continue;
			}
			ulong fenceGUID = 0uL;
			float num = 0f;
			int num2 = 0;
			int num3 = 0;
			NodeWallObject nodeWallObject = NodeManager.Instance.DirtyFenceNodes[i] as NodeWallObject;
			float num4 = 0f;
			for (int j = 0; j < nodeWallObject.ConnectedSegments.Count; j++)
			{
				SegmentWallObject segmentWallObject = nodeWallObject.ConnectedSegments[j] as SegmentWallObject;
				if (segmentWallObject == null || segmentWallObject.gameObject == null || !segmentWallObject.gameObject.activeInHierarchy)
				{
					continue;
				}
				SegmentWallSectionObject segmentWallSectionObject = segmentWallObject.WallSections[segmentWallObject.WallSections.Count - 1];
				if (segmentWallSectionObject.DisabledByUser || !segmentWallSectionObject.gameObject.activeInHierarchy)
				{
					continue;
				}
				if (segmentWallSectionObject.IsFence)
				{
					FenceData fenceByGUID = fences.GetFenceByGUID(segmentWallSectionObject.FenceGUID);
					num2++;
					float fencePostVolume = GetFencePostVolume(fenceByGUID);
					if (!(fencePostVolume >= num))
					{
						continue;
					}
					num = fencePostVolume;
					fenceGUID = segmentWallSectionObject.FenceGUID;
					if (segmentWallSectionObject.FenceGUID == nodeWallObject.FencePost.GetFenceGUID())
					{
						if (segmentWallSectionObject.FenceColors == null || segmentWallSectionObject.FenceColors.Length == 0)
						{
							segmentWallSectionObject.FenceColors = SwatchManager.Instance.GetNullColors();
						}
						nodeWallObject.FencePost.transform.localEulerAngles = segmentWallSectionObject.Fence.transform.localEulerAngles;
						SegmentManager.Instance.CreateOrUpdateWallMaterial(nodeWallObject.FencePost.GetFenceMeshRenderer(), 0f, fenceByGUID.Surfaces.ToUlongArray(), isSelected: false, isHovered: false, isFlashingRed: false, isDisabledButVisible: false, segmentWallSectionObject, surfaceSettings, wall, segmentWallSectionObject.FenceColors);
					}
					num4 = segmentWallSectionObject.EndHeight - segmentWallSectionObject.StartHeight;
				}
				else
				{
					num3++;
				}
			}
			if (player.NodeInPlacement == nodeWallObject || player.ExistingStartNode == nodeWallObject)
			{
				NodeManager.Instance.DirtyFenceFrames = 0;
				if (player.CurrentSegmentType == SegmentTypes.Wall && player.CurrentWallHeightType == WallHeightType.Fence)
				{
					FenceData fenceByGUID2 = fences.GetFenceByGUID(player.SelectedFence);
					num2++;
					if (GetFencePostVolume(fenceByGUID2) >= num)
					{
						fenceGUID = player.SelectedFence;
						Vector3 worldPosition = Vector3.zero;
						if (player.ExistingStartNode == nodeWallObject && player.NodeInPlacement != null)
						{
							worldPosition = player.NodeInPlacement.Position;
						}
						if (player.NodeInPlacement == nodeWallObject && player.ExistingStartNode != null)
						{
							worldPosition = player.ExistingStartNode.Position;
						}
						worldPosition.y = nodeWallObject.FencePost.transform.position.y;
						nodeWallObject.FencePost.transform.LookAt(worldPosition);
					}
				}
			}
			nodeWallObject.FencePost.TogglePostMesh(num2 > 0 && (num3 == 0 || num2 > 1), fenceGUID, num4 * wall.StepHeight);
		}
		NodeManager.Instance.DirtyFenceFrames++;
		if (NodeManager.Instance.DirtyFenceFrames > 2)
		{
			NodeManager.Instance.DirtyFenceNodes.Clear();
		}
	}

	private float GetFencePostVolume(FenceData fenceData)
	{
		Mesh mesh = AssetManager.Instance.GetMesh(fenceData.ExtremityMesh);
		if (mesh == null)
		{
			return 0f;
		}
		return mesh.bounds.size.x * mesh.bounds.size.y * mesh.bounds.size.z;
	}
}
