using System.Collections.Generic;
using UnityEngine;

public class UpdateCheckSegmentsCameraVisibility : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (PlayerManager.WallVisibility != WallVisibilityState.Camera)
		{
			return;
		}
		Vector3 position = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).MainCameraTransform.transform.position;
		int num = (int)Mathf.Pow(2f, player.PlayerIndex);
		List<ZoneObject> zonesInOwnLots = ZoneManager.Instance.GetZonesInOwnLots();
		foreach (ulong visitedLot in SavedGameManager.Instance.VisitedLots)
		{
			zonesInOwnLots.AddRange(ZoneManager.Instance.GetLotZones(visitedLot));
		}
		foreach (ZoneObject item in zonesInOwnLots)
		{
			int lotLayer = player.GetLotLayer(item.LotPlacedOnGUID);
			if (item.Layer != lotLayer || item.IsGlobal || item.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (ZoneSegment segment in item.Segments)
			{
				if (segment.Segment.InvisibleBecauseOfWallMode)
				{
					continue;
				}
				List<Vector3> segmentPoints = segment.Segment.SegmentPoints;
				bool invisibleBecauseOfCamera = segment.Segment.InvisibleBecauseOfCamera;
				bool segmentVisibilityStatus = SegmentManager.Instance.GetSegmentVisibilityStatus(position, segment.FromAToB, segmentPoints);
				if (segmentVisibilityStatus && invisibleBecauseOfCamera)
				{
					int cameraVisibilityBitmask = segment.Segment.CameraVisibilityBitmask;
					cameraVisibilityBitmask &= ~num;
					if (cameraVisibilityBitmask == 0)
					{
						segment.Segment.InvisibleBecauseOfCamera = false;
						SegmentManager.Instance.DirtyVisibilities.AddUnique(segment.Segment);
					}
					else
					{
						segment.Segment.InvisibleBecauseOfCamera = true;
						segment.Segment.CameraVisibilityBitmask = cameraVisibilityBitmask;
					}
				}
				if (segmentVisibilityStatus)
				{
					continue;
				}
				if (!invisibleBecauseOfCamera)
				{
					segment.Segment.InvisibleBecauseOfCamera = true;
					segment.Segment.CameraVisibilityBitmask = num;
					SegmentManager.Instance.DirtyVisibilities.AddUnique(segment.Segment);
					continue;
				}
				int cameraVisibilityBitmask2 = segment.Segment.CameraVisibilityBitmask;
				if ((cameraVisibilityBitmask2 & num) != num)
				{
					cameraVisibilityBitmask2 |= num;
					segment.Segment.CameraVisibilityBitmask = cameraVisibilityBitmask2;
				}
			}
		}
	}
}
