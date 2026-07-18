using Setting;
using UnityEngine;

public class UpdateItemOnWall : ParaSystemBase
{
	public override void Update()
	{
		if (BuildModeRefreshManager.ClustersRefreshes < 2 || BuildModeRefreshManager.LoadingImpostorSteps > 0)
		{
			return;
		}
		Wall wall = Settings.Get<Wall>();
		if (ItemManager.Instance.ItemOnWallInitialize.Count == 0)
		{
			foreach (ItemObjectRoot item in ItemManager.Instance.DirtyCheckIfItemStillOnWall)
			{
				CheckIfItemStillOnWall(item, doDestroy: true);
			}
			ItemManager.Instance.DirtyCheckIfItemStillOnWall.Clear();
		}
		foreach (ItemObjectRoot item2 in ItemManager.Instance.ItemOnWallInitialize)
		{
			SegmentWallSectionObject wallSectionPlacedOn = item2.WallSectionPlacedOn;
			if (!(wallSectionPlacedOn == null))
			{
				SegmentWallObject wall2 = wallSectionPlacedOn.Wall;
				Vector3 position = wall2.NodeA.Position;
				float y = (float)WallHeightManager.Instance.GetFloorHeight(wall2.LotPlacedOnGUID, wall2.Cluster, wall2.Layer) * wall.StepHeight;
				Vector3 position2 = wall2.NodeB.Position;
				Vector3 vector = (position + position2) / 2f;
				vector.y = y;
				item2.PlacedOnData = new ItemObjectPlacedOn
				{
					Offset = item2.CubeTransform.LocalPosition - vector
				};
			}
		}
		ItemManager.Instance.ItemOnWallInitialize.Clear();
		foreach (ItemObjectRoot item3 in ItemManager.Instance.DirtyItemOnWall)
		{
			if (item3 == null)
			{
				continue;
			}
			SegmentWallSectionObject wallSectionPlacedOn2 = item3.WallSectionPlacedOn;
			if (wallSectionPlacedOn2 != null && wallSectionPlacedOn2.gameObject.activeInHierarchy && item3.PlacedOnData != null)
			{
				SegmentWallObject wall3 = wallSectionPlacedOn2.Wall;
				Vector3 position3 = wall3.NodeA.Position;
				Vector3 position4 = wall3.NodeB.Position;
				float y2 = (float)WallHeightManager.Instance.GetFloorHeight(wall3.LotPlacedOnGUID, wall3.Cluster, wall3.Layer) * wall.StepHeight;
				Vector3 vector2 = (position3 + position4) / 2f;
				vector2.y = y2;
				item3.CubeTransform.LocalPosition = vector2 + item3.PlacedOnData.Offset;
				item3.transform.localPosition = CubeTransformService.GetAnchoredLocalPosition(item3.Item, item3.CubeTransform);
				foreach (ItemObjectRoot itemsOnThi in item3.ItemsOnThis)
				{
					ItemManager.Instance.DirtyItemOnItem.AddUnique(itemsOnThi);
				}
				if (item3.Hole != null && item3.Hole.WallHole)
				{
					SegmentManager.Instance.DirtyMeshes.AddUnique(wall3);
				}
			}
			else
			{
				if (wallSectionPlacedOn2 == null && item3.PlacedOnData == null)
				{
					continue;
				}
				bool num = !WallMeshCreationManager.Instance.HasRequests;
				bool doDestroy = false;
				bool flag = false;
				Player player = PlayerManager.Instance.GetHybridPlayer(0).Player;
				int lastCreatedID = player.UndoRedo.LastCreatedID;
				if (!num && item3.PlacedOnData != null)
				{
					continue;
				}
				foreach (UndoRedoAction item4 in player.UndoRedoStack)
				{
					if (item4.ActionID != lastCreatedID)
					{
						continue;
					}
					if (item4.GetType() == typeof(DeleteWallSectionAction) && (item4 as DeleteWallSectionAction).WallSection == item3.WallSectionPlacedOn)
					{
						doDestroy = true;
					}
					else if (item4.GetType() == typeof(DeleteSegmentAction) && (item4 as DeleteSegmentAction).Segment == item3.WallSectionPlacedOn.Wall)
					{
						doDestroy = true;
					}
					else if (item4.GetType() == typeof(CreateSegmentAction))
					{
						SegmentObject segment = (item4 as CreateSegmentAction).Segment;
						SegmentWallObject wall4 = item3.WallSectionPlacedOn.Wall;
						if (segment.NodeA == wall4.NodeA || segment.NodeB == wall4.NodeA || segment.NodeA == wall4.NodeB || segment.NodeB == wall4.NodeB)
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					doDestroy = false;
				}
				item3.PlacedOnData = null;
				CheckIfItemStillOnWall(item3, doDestroy);
			}
		}
		ItemManager.Instance.DirtyItemOnWall.Clear();
		foreach (ItemObjectRoot item5 in ItemManager.Instance.DirtyItemOnWallCheckNextFrame)
		{
			ItemManager.Instance.DirtyItemOnWall.AddUnique(item5);
		}
		ItemManager.Instance.DirtyItemOnWallCheckNextFrame.Clear();
	}

	private void CheckIfItemStillOnWall(ItemObjectRoot item, bool doDestroy)
	{
		if (!item.gameObject.activeInHierarchy)
		{
			return;
		}
		SegmentWallSectionObject segmentWallSectionObject = null;
		GameObject gameObject = ItemManager.Instance.FindNewSegmentWallItemPlacedOn(item);
		if (gameObject != null)
		{
			segmentWallSectionObject = gameObject.GetComponent<SegmentWallSectionRenderer>().WallSection;
		}
		if (segmentWallSectionObject != null && !segmentWallSectionObject.IsFence && !segmentWallSectionObject.DisabledByUser)
		{
			item.WallSectionPlacedOn = segmentWallSectionObject;
			item.PlacedOnData = null;
			ItemManager.Instance.ItemOnWallInitialize.AddUnique(item);
			segmentWallSectionObject.ItemsOnThis.AddUnique(item);
			if (item.Hole != null && item.Hole.WallHole)
			{
				SegmentManager.Instance.DirtyMeshes.AddUnique(segmentWallSectionObject.Wall);
			}
		}
		else if (doDestroy)
		{
			SystemManager.Instance.RegisterMessage(new MessageDeleteItem
			{
				ItemToDelete = item,
				CombineWithLastUndoRedo = true,
				PlayerIndex = UndoRedoManager.Instance.LastActedPlayer
			});
		}
		else
		{
			ItemManager.Instance.DirtyItemOnWallCheckNextFrame.AddUnique(item);
		}
	}
}
