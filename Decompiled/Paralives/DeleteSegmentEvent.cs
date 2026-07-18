using System.Collections.Generic;
using Setting;

public class DeleteSegmentEvent : ParaMessageSystem<MessageDeleteSegment>
{
	public override void UpdateMessage(MessageDeleteSegment message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		int actionID = UndoRedoManager.Instance.GenerateID(player.PlayerIndex);
		SegmentObject segmentObject = message.SegmentToDelete;
		int segmentSectionIndex = message.SegmentSectionIndex;
		if (message.SegmentToDelete == null)
		{
			segmentObject = player.SegmentSelected ?? player.SegmentBulldozed;
		}
		if (!(segmentObject == null) && (segmentSectionIndex == -1 || !(segmentObject as SegmentWallObject).WallSections[segmentSectionIndex].DisabledButVisible))
		{
			SegmentManager.Instance.RefreshConnectedSegmentsMeshes(segmentObject);
			if (segmentSectionIndex == -1)
			{
				DeleteWall(message, segmentObject, actionID);
			}
			else
			{
				HideVerticalSection(message, segmentObject, segmentSectionIndex, actionID);
			}
			player.SegmentBulldozed = null;
			player.SegmentSelected = null;
			player.SegmentHovered = null;
			SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
			if (segmentObject.LotPlacedOnGUID != 0L)
			{
				LotManager.Instance.SetLotAssetOrTownLotSaveDirty(segmentObject.LotPlacedOnGUID);
			}
		}
	}

	private void DeleteWall(MessageDeleteSegment message, SegmentObject segment, int actionID)
	{
		int num = 0;
		Settings.Get<Audio>().BuildMode.AudioBuildWallDelete.Play();
		PlayerManager.Instance.Players[0].ShakeCamera(Settings.Get<CameraShake>().CameraShakeProfileDeleteWall);
		List<ZoneObject> list = new List<ZoneObject>();
		bool flag = false;
		foreach (ZoneObject zonesInOwnLot in ZoneManager.Instance.GetZonesInOwnLots())
		{
			if (zonesInOwnLot.IsGlobal || zonesInOwnLot.SegmentType != segment.SegmentType)
			{
				continue;
			}
			foreach (ZoneSegment segment2 in zonesInOwnLot.Segments)
			{
				if (segment2.Segment == segment)
				{
					list.Add(zonesInOwnLot);
				}
			}
		}
		bool flag2 = true;
		if (segment.SegmentType == SegmentTypes.Wall)
		{
			SegmentWallObject segmentWallObject = (SegmentWallObject)segment;
			List<SegmentWallSectionObject> wallSections = segmentWallObject.WallSections;
			flag = true;
			foreach (SegmentWallSectionObject item in wallSections)
			{
				if (!item.DisabledByUser)
				{
					flag = false;
				}
			}
			if (list.Count > 0)
			{
				bool flag3 = false;
				for (int i = 0; i < list.Count; i++)
				{
					if ((list[i] as ZoneWallObject).Platforms.Count > 0)
					{
						flag3 = true;
					}
				}
				if (flag3)
				{
					foreach (SegmentWallSectionObject item2 in wallSections)
					{
						if (item2.gameObject.activeInHierarchy && !item2.DisabledButVisible && item2.IsFence)
						{
							int wallSectionCost = MoneyManager.GetWallSectionCost(item2);
							item2.IsFence = false;
							UndoRedoManager.Instance.AddAction(new ToggleWallSectionFenceAction
							{
								ActionID = actionID,
								WasFenceBefore = true,
								IsFenceAfter = false,
								Wall = segmentWallObject,
								MoneyChange = 0,
								FenceGUIDAfter = 0uL,
								FenceGUIDBefore = item2.FenceGUID,
								ColorsBefore = item2.FenceColors,
								ColorsAfter = null
							}, message.PlayerIndex);
							UndoRedoManager.Instance.AddAction(new DeleteWallSectionAction
							{
								ActionID = actionID,
								WallSection = item2,
								Nodes = new List<NodeObject> { segment.NodeA, segment.NodeB },
								StartHeight = item2.StartHeight,
								EndHeight = item2.EndHeight,
								ColorsA = item2.ColorsSideA,
								ColorsB = item2.ColorsSideB,
								SurfaceAGUID = item2.SurfaceSideAGUID,
								SurfaceBGUID = item2.SurfaceSideBGUID,
								MoneyChange = wallSectionCost
							}, message.PlayerIndex);
							item2.gameObject.SetActive(value: false);
							PathfindingManager.Instance.DirtyObjectLists.AddDirty(segment);
							item2.DisabledByUser = true;
							MoneyManager.Instance.CurrentTransaction += num;
							return;
						}
					}
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (!flag2)
				{
					break;
				}
				ZoneWallObject zoneWallObject = list[j] as ZoneWallObject;
				List<ZoneWallPlatformObject> platforms = zoneWallObject.Platforms;
				Dictionary<int, ZoneWallPlatformObject> dictionary = new Dictionary<int, ZoneWallPlatformObject>();
				foreach (ZoneWallPlatformObject item3 in platforms)
				{
					if (item3.gameObject.activeInHierarchy && !dictionary.ContainsKey(item3.Height + (item3.IsCeiling ? 1000 : 0) + zoneWallObject.Layer * 1000))
					{
						dictionary.Add(item3.Height + (item3.IsCeiling ? 1000 : 0) + zoneWallObject.Layer * 1000, item3);
					}
				}
				for (int k = 0; k < list.Count; k++)
				{
					if (j == k)
					{
						continue;
					}
					if (!flag2)
					{
						break;
					}
					ZoneWallObject zoneWallObject2 = list[k] as ZoneWallObject;
					List<ZoneWallPlatformObject> platforms2 = zoneWallObject2.Platforms;
					Dictionary<int, ZoneWallPlatformObject> dictionary2 = new Dictionary<int, ZoneWallPlatformObject>();
					foreach (ZoneWallPlatformObject item4 in platforms2)
					{
						if (item4.gameObject.activeInHierarchy)
						{
							dictionary2.Add(item4.Height + (item4.IsCeiling ? 1000 : 0) + zoneWallObject2.Layer * 1000, item4);
						}
					}
					foreach (KeyValuePair<int, ZoneWallPlatformObject> item5 in dictionary)
					{
						int key = item5.Key;
						if (!dictionary2.ContainsKey(key))
						{
							flag2 = false;
						}
					}
				}
			}
			foreach (SegmentWallSectionObject wallSection in (segment as SegmentWallObject).WallSections)
			{
				if (!wallSection.gameObject.activeInHierarchy || wallSection.DisabledByUser)
				{
					continue;
				}
				num += MoneyManager.GetWallSectionCost(wallSection);
				foreach (ItemObjectRoot itemsOnThi in wallSection.ItemsOnThis)
				{
					if (itemsOnThi.gameObject.activeInHierarchy)
					{
						ItemManager.Instance.DirtyItemOnWall.AddUnique(itemsOnThi);
					}
				}
			}
		}
		if (list.Count <= 1 || flag2 || flag)
		{
			DeleteSegmentAction deleteSegmentAction = new DeleteSegmentAction
			{
				ActionID = actionID
			};
			UndoRedoManager.Instance.AddAction(deleteSegmentAction, message.PlayerIndex);
			deleteSegmentAction.Segment = segment;
			segment.gameObject.SetActive(value: false);
			segment.NodeA.ConnectedSegments.Remove(segment);
			segment.NodeB.ConnectedSegments.Remove(segment);
			deleteSegmentAction.MoneyChange = num;
			SegmentManager.Instance.CheckMergeSegment(segment.NodeA, message.PlayerIndex, actionID);
			SegmentManager.Instance.CheckMergeSegment(segment.NodeB, message.PlayerIndex, actionID);
		}
		else
		{
			foreach (SegmentWallSectionObject wallSection2 in (segment as SegmentWallObject).WallSections)
			{
				if (wallSection2.gameObject.activeInHierarchy && !wallSection2.DisabledButVisible)
				{
					UndoRedoManager.Instance.AddAction(new DeleteWallSectionAction
					{
						ActionID = actionID,
						WallSection = wallSection2,
						Nodes = new List<NodeObject> { segment.NodeA, segment.NodeB },
						StartHeight = wallSection2.StartHeight,
						EndHeight = wallSection2.EndHeight,
						ColorsA = wallSection2.ColorsSideA,
						ColorsB = wallSection2.ColorsSideB,
						SurfaceAGUID = wallSection2.SurfaceSideAGUID,
						SurfaceBGUID = wallSection2.SurfaceSideBGUID,
						MoneyChange = num
					}, message.PlayerIndex);
					wallSection2.gameObject.SetActive(value: false);
					PathfindingManager.Instance.DirtyObjectLists.AddDirty(segment);
					wallSection2.DisabledByUser = true;
				}
			}
		}
		MoneyManager.Instance.CurrentTransaction += num;
	}

	private void HideVerticalSection(MessageDeleteSegment message, SegmentObject segment, int segmentSectionIndex, int actionID)
	{
		Settings.Get<Audio>().BuildMode.AudioHideSegment.Play();
		SegmentWallSectionObject segmentWallSectionObject = (segment as SegmentWallObject).WallSections[segmentSectionIndex];
		int wallSectionCost = MoneyManager.GetWallSectionCost(segmentWallSectionObject);
		foreach (ItemObjectRoot itemsOnThi in segmentWallSectionObject.ItemsOnThis)
		{
			if (itemsOnThi.gameObject.activeInHierarchy)
			{
				ItemManager.Instance.DirtyItemOnWall.AddUnique(itemsOnThi);
			}
		}
		UndoRedoManager.Instance.AddAction(new DeleteWallSectionAction
		{
			ActionID = actionID,
			WallSection = segmentWallSectionObject,
			Nodes = new List<NodeObject> { segment.NodeA, segment.NodeB },
			StartHeight = segmentWallSectionObject.StartHeight,
			EndHeight = segmentWallSectionObject.EndHeight,
			ColorsA = segmentWallSectionObject.ColorsSideA,
			ColorsB = segmentWallSectionObject.ColorsSideB,
			SurfaceAGUID = segmentWallSectionObject.SurfaceSideAGUID,
			SurfaceBGUID = segmentWallSectionObject.SurfaceSideBGUID,
			MoneyChange = wallSectionCost
		}, message.PlayerIndex);
		MoneyManager.Instance.ChangeMoney(wallSectionCost, message.PlayerIndex, "HideVerticalSection", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Messages\\Segments\\MessageDeleteSegment.cs", 255);
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(segment);
		segmentWallSectionObject.gameObject.SetActive(value: false);
		segmentWallSectionObject.DisabledByUser = true;
	}
}
