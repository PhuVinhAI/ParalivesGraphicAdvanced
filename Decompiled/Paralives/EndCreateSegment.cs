using System.Collections.Generic;
using Setting;
using UnityEngine;

public class EndCreateSegment : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down || player.SegmentInPlacement == null || (player.WallPlacementMode == WallPlacementMode.Straight && !player.SegmentInPlacement.IsCurved && InputManager.ControlOrCommand) || (player.CurrentWallHeightType == WallHeightType.Fence && InputManager.ControlOrCommand) || Time.unscaledTime - player.SegmentInPlacement.PlacementTime <= 0f || InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
		{
			return;
		}
		Vector3 worldPosition = default(Vector3);
		UIFloatingText uIFloatingText = UI.Get<UIFloatingText>(player.PlayerIndex);
		bool flag = false;
		SegmentObject segmentObject = null;
		if (player.NodeInPlacement != null && Time.unscaledTime - player.NodeInPlacement.PlacementTime != 0f)
		{
			flag = true;
			worldPosition = player.NodeInPlacement.transform.localPosition;
		}
		NodeSegment nodeSegment = Settings.Get<NodeSegment>();
		if (player.NodeCursor != null)
		{
			if (player.NodeCursor.PositionIllegal)
			{
				uIFloatingText.ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_InvalidWallPosition"), worldPosition);
				flag = false;
			}
			if (segmentObject == null)
			{
				segmentObject = player.NodeCursor.StickToSegment;
			}
			if (player.SegmentInPlacement.IsCurved)
			{
				if (player.NodeCursor.StickToSegment == null && player.NodeCursor.StickToNode == null && player.SegmentInPlacement.CurveControlPoint == player.SegmentInPlacement.NodeB.Position - player.SegmentInPlacement.NodeA.Position)
				{
					uIFloatingText.ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_InvalidWallPosition"), worldPosition);
					flag = false;
				}
				else
				{
					Vector3 position = player.SegmentInPlacement.NodeA.Position;
					Vector3 vector = player.SegmentInPlacement.CurveControlPoint + position;
					Vector3 position2 = player.SegmentInPlacement.NodeB.Position;
					if (Vector3.Angle(position - vector, position2 - vector) == 0f)
					{
						uIFloatingText.ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_InvalidWallPosition"), worldPosition);
						flag = false;
					}
				}
			}
		}
		if (!flag)
		{
			return;
		}
		if (!CanConnectWallSegmentToOtherCluster(player))
		{
			uIFloatingText.ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_ConflictingClusterHeights"), worldPosition);
		}
		else if (player.CurrentSegmentType == SegmentTypes.Wall)
		{
			float num = 0f;
			List<Vector3> segmentPoints = player.SegmentInPlacement.SegmentPoints;
			for (int i = 0; i < segmentPoints.Count - 1; i++)
			{
				Vector3 a = segmentPoints[i];
				Vector3 b = segmentPoints[i + 1];
				num += Vector3.Distance(a, b);
			}
			int wallCostFromWall = MoneyManager.GetWallCostFromWall(player.SegmentInPlacement as SegmentWallObject);
			if (num < nodeSegment.MinimalLength)
			{
				uIFloatingText.ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_WallNotLongEnough"), worldPosition);
			}
			else if (MoneyManager.Instance.CanPurchase(wallCostFromWall))
			{
				MoneyManager.Instance.CurrentTransaction -= wallCostFromWall;
				CompletePlaceSegment(player, wallCostFromWall, segmentObject);
			}
			else
			{
				uIFloatingText.ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_NotEnoughMoneyForWall"), worldPosition);
			}
		}
		else
		{
			CompletePlaceSegment(player, 0, segmentObject);
		}
	}

	private void CompletePlaceSegment(Player player, int price, SegmentObject segmentSnappedToCursor)
	{
		bool flag = false;
		int num = -1;
		int num2 = 0;
		bool flag2 = false;
		SegmentTypes currentSegmentType = player.CurrentSegmentType;
		int currentHoveredFloorLayer = player.CurrentHoveredFloorLayer;
		SegmentObject segmentObject = null;
		if (player.SegmentInPlacement != null && Time.unscaledTime - player.SegmentInPlacement.PlacementTime > 0f)
		{
			segmentObject = player.SegmentInPlacement;
			segmentObject.PlacementPlayer = -1;
			flag = segmentObject.IsCurved;
			if (!player.SegmentInPlacementIsReplacement)
			{
				num = UndoRedoManager.Instance.GenerateID(player.PlayerIndex);
				UndoRedoManager.Instance.AddAction(new CreateSegmentAction
				{
					ActionID = num,
					MoneyChange = -price,
					Segment = segmentObject
				}, player.PlayerIndex);
			}
			else
			{
				num = player.UndoRedo.ActionCursor;
			}
			StickMergeSegmentNode(player, isNodeA: true);
			StickMergeSegmentNode(player, isNodeA: false);
			if (player.SegmentInPlacement.SegmentType == SegmentTypes.Road)
			{
				SystemManager.Instance.RegisterMessage(new MessageRefreshStampedTerrainHeight
				{
					Segment = player.SegmentInPlacement
				});
			}
			segmentObject.IsSnappable = true;
			num2++;
			SpawnWallParticles(segmentObject);
		}
		segmentObject.LotPlacedOnGUID = segmentObject.NodeA.LotPlacedOnGUID;
		if (!segmentObject.NodeA.ConnectedSegments.Contains(segmentObject))
		{
			segmentObject.NodeA.ConnectedSegments.Add(segmentObject);
		}
		if (!segmentObject.NodeB.ConnectedSegments.Contains(segmentObject))
		{
			segmentObject.NodeB.ConnectedSegments.Add(segmentObject);
		}
		bool flag3 = false;
		bool flag4 = false;
		if (segmentSnappedToCursor != null && !segmentSnappedToCursor.IsCurved && !player.SegmentInPlacement.IsCurved)
		{
			NodeObject nodeA = segmentSnappedToCursor.NodeA;
			NodeObject nodeB = segmentSnappedToCursor.NodeB;
			flag3 = segmentObject.NodeA == nodeA || segmentObject.NodeB == nodeA;
			flag4 = segmentObject.NodeA == nodeB || segmentObject.NodeB == nodeB;
		}
		Dictionary<SegmentObject, List<NodeObject>> dictionary = new Dictionary<SegmentObject, List<NodeObject>>();
		List<NodeObject> list = new List<NodeObject>();
		List<NodeObject> list2 = new List<NodeObject>();
		bool flag5 = false;
		NodeObject nodeObject = null;
		foreach (NodeObject item in NodeManager.Instance.NodesInPlacement)
		{
			if (item.PlacementPlayer != player.PlayerIndex || Time.unscaledTime - item.PlacementTime <= 0f)
			{
				continue;
			}
			num = ((num == -1) ? UndoRedoManager.Instance.GenerateID(player.PlayerIndex) : num);
			list.Add(item);
			if (item.NodeEditSplitStartSegment != null)
			{
				SegmentObject nodeEditSplitStartSegment = item.NodeEditSplitStartSegment;
				NodeObject nodeA2 = nodeEditSplitStartSegment.NodeA;
				NodeObject nodeB2 = nodeEditSplitStartSegment.NodeB;
				flag3 = segmentObject.NodeA == nodeA2 || segmentObject.NodeB == nodeA2 || MathService.GetIsOnSegmentAndClosestPointOnSegment(nodeA2.Position, segmentObject.NodeA.Position, segmentObject.NodeB.Position).Equals(nodeA2.Position);
				flag4 = segmentObject.NodeA == nodeB2 || segmentObject.NodeB == nodeB2 || MathService.GetIsOnSegmentAndClosestPointOnSegment(nodeB2.Position, segmentObject.NodeA.Position, segmentObject.NodeB.Position).Equals(nodeB2.Position);
				flag5 = true;
				if (!dictionary.ContainsKey(nodeEditSplitStartSegment))
				{
					dictionary.Add(nodeEditSplitStartSegment, new List<NodeObject> { item });
				}
				else
				{
					dictionary[nodeEditSplitStartSegment].Add(item);
				}
				item.NodeEditSplitStartSegment = null;
				flag2 = true;
			}
			if (!(player.NodeInPlacement == item))
			{
				continue;
			}
			bool flag6 = item.StickToNode != null;
			if (flag6)
			{
				list2.Add(item);
				list.Remove(item);
				flag2 = true;
			}
			else
			{
				nodeObject = player.NodeInPlacement;
				item.Position = player.SegmentInPlacement.SegmentPoints[player.SegmentInPlacement.SegmentPoints.Count - 1];
				if (player.CurrentSegmentType == SegmentTypes.LotPerimeter)
				{
					item.Position = new Vector3(item.Position.x, 0.02f, item.Position.z);
				}
				player.NodeInPlacement = null;
				item.IsSnappable = true;
			}
			if (item.StickToSegment != null && !flag6)
			{
				if (!dictionary.ContainsKey(item.StickToSegment))
				{
					dictionary.Add(item.StickToSegment, new List<NodeObject> { item });
				}
				else
				{
					dictionary[item.StickToSegment].Add(item);
				}
				flag2 = true;
			}
		}
		foreach (NodeObject item2 in list)
		{
			item2.PlacementPlayer = -1;
			NodeManager.Instance.NodesInPlacement.Remove(item2);
			NodeManager.Instance.AllNodes.AddUnique(item2);
			NodeManager.Instance.AddLotNode(item2.LotPlacedOnGUID, item2);
			UndoRedoManager.Instance.AddAction(new CreateNodeAction
			{
				ActionID = num,
				Node = item2
			}, player.PlayerIndex);
		}
		foreach (NodeObject item3 in list2)
		{
			Object.Destroy(item3.gameObject);
			NodeManager.Instance.AllNodes.Remove(item3);
			NodeManager.Instance.NodesInPlacement.Remove(item3);
			NodeManager.Instance.RemoveNodeFromLot(item3);
		}
		foreach (KeyValuePair<SegmentObject, List<NodeObject>> item4 in dictionary)
		{
			SegmentObject key = item4.Key;
			bool isCurved = item4.Key.IsCurved;
			if (key != segmentSnappedToCursor && !flag5)
			{
				flag3 = false;
				flag4 = false;
			}
			if (item4.Value.Count == 1)
			{
				SegmentManager.Instance.SplitSegmentInTwo(currentSegmentType, item4.Value[0], key, num, currentHoveredFloorLayer, player.PlayerIndex, autoSplit: false, !flag3, !flag4);
			}
			else if (item4.Value.Count == 2)
			{
				bool createMiddlePart = key != segmentSnappedToCursor || flag || isCurved;
				SegmentManager.Instance.SplitSegmentInThree(currentSegmentType, item4.Value[0], item4.Value[1], key, num, currentHoveredFloorLayer, player.PlayerIndex, autoSplit: false, createMiddlePart);
				UndoRedoManager.Instance.RemoveActionsByActionID<DeleteSegmentAction>(num, player.PlayerIndex);
				UndoRedoManager.Instance.AddAction(new SplitSegmentAction
				{
					ActionID = num
				}, player.PlayerIndex);
			}
		}
		SegmentManager.Instance.RefreshConnectedSegmentsMeshes(segmentObject);
		if (segmentObject.SegmentType == SegmentTypes.Wall)
		{
			SegmentManager.Instance.AnimatedSegments.Add(new SegmentAnimation
			{
				Segment = segmentObject,
				StartingPosition = segmentObject.Position
			});
		}
		player.SegmentInPlacementIsReplacement = false;
		if (num2 > 0)
		{
			SystemManager.Instance.RegisterMessage(new MessageCleanupSegmentPlacement
			{
				PlayerIndex = player.PlayerIndex
			});
			Settings.Get<Audio>().BuildMode.AudioPlaceLotNode.Play();
			player.ShakeCamera(Settings.Get<CameraShake>().CameraShakeProfilePlaceWall);
			player.IsDoingCancelableAction = false;
		}
		if (flag2 || num2 > 0)
		{
			SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
		}
		player.SegmentInPlacement.IsCurvedPreview = false;
		SplitCurvedSegments(player.SegmentInPlacement, player.PlayerIndex, num, price);
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(player.SegmentInPlacement);
		player.SegmentInPlacement = null;
		player.PreviousGridPosition = Vector3.zero;
		if (nodeObject != null)
		{
			bool automaticallyStartNewWallWhenDonePlacingWall = Settings.Get<Gameplay>().AutomaticallyStartNewWallWhenDonePlacingWall;
			if ((InputManager.Shift && !automaticallyStartNewWallWhenDonePlacingWall) || (automaticallyStartNewWallWhenDonePlacingWall && !InputManager.Shift))
			{
				player.StartNewSegmentNextFrame = true;
				player.StickToNodeNextFrame = nodeObject;
			}
		}
	}

	private void SplitCurvedSegments(SegmentObject segmentJustPlaced, int playerID, int actionID, int cost)
	{
		BuildModeRefreshManager.ShouldWaitToRefreshZones = false;
		for (int i = 0; i < SegmentManager.Instance.AllSegments.Count; i++)
		{
			SegmentObject segmentObject = SegmentManager.Instance.AllSegments[i];
			if (!(segmentJustPlaced == segmentObject) && segmentObject.gameObject.activeInHierarchy && (((segmentObject.IsCurved || segmentJustPlaced.IsCurved) && segmentObject.NodeA == segmentJustPlaced.NodeA && segmentObject.NodeB == segmentJustPlaced.NodeB) || (segmentObject.NodeB == segmentJustPlaced.NodeA && segmentObject.NodeA == segmentJustPlaced.NodeB)))
			{
				SegmentObject segmentObject2 = (segmentJustPlaced.IsCurved ? segmentJustPlaced : segmentObject);
				Vector3 position = segmentObject2.NodeA.Position;
				Vector3 position2 = segmentObject2.NodeB.Position;
				Vector3 middlePoint = (position + position2) / 2f;
				if (segmentObject2.IsCurved)
				{
					Vector3 vector = segmentObject2.CurveControlPoint + position;
					middlePoint = MathService.GetQuadraticPointAt(position, vector, position2, 0.5f);
					middlePoint.y = 0f;
				}
				CreateNodeAndSplitWall(segmentObject2, middlePoint, actionID, segmentObject2.Layer, playerID, segmentObject2.SegmentType, wasJustPlaced: false);
				UndoRedoManager.Instance.GetActionByID(playerID, actionID).MoneyChange = cost;
				BuildModeRefreshManager.ShouldWaitToRefreshZones = true;
				break;
			}
		}
	}

	private void CreateNodeAndSplitWall(SegmentObject segment, Vector3 middlePoint, int actionID, int currentFloorLayer, int playerIndex, SegmentTypes segmentType, bool wasJustPlaced)
	{
		NodeObject nodeObject = NodeManager.Instance.CreateNodeObject(segmentType, currentFloorLayer);
		NodeManager.Instance.AllNodes.AddUnique(nodeObject);
		nodeObject.InstanceID = InstanceIDManager.Get();
		nodeObject.Cluster = segment.Cluster;
		nodeObject.Position = middlePoint;
		nodeObject.IsSnappable = true;
		nodeObject.LotPlacedOnGUID = segment.LotPlacedOnGUID;
		NodeManager.Instance.AddLotNode(nodeObject.LotPlacedOnGUID, nodeObject);
		SegmentManager.Instance.SplitSegmentInTwo(segmentType, nodeObject, segment, actionID, currentFloorLayer, playerIndex, wasJustPlaced);
		UndoRedoManager.Instance.AddAction(new CreateNodeAction
		{
			ActionID = actionID,
			Node = nodeObject
		}, playerIndex);
	}

	private void SpawnWallParticles(SegmentObject segment)
	{
		float wallPlacementParticleDistance = Settings.Get<Wall>().WallPlacementParticleDistance;
		List<Vector3> segmentPoints = segment.SegmentPoints;
		float num = 0f;
		float num2 = 0f;
		num2 = ((!WallHeightManager.Instance.PlacedOnHeights.ContainsKey((segment.LotPlacedOnGUID, segment.Cluster))) ? TerrainManager.Instance.GetHeightAtWorldPosition(segment.Position) : WallHeightManager.Instance.GetFloorWorldY(segment.LotPlacedOnGUID, segment.Cluster, segment.Layer));
		for (int i = 0; i < segmentPoints.Count - 1; i++)
		{
			Vector3 vector = segmentPoints[i];
			vector.y = num2;
			Vector3 vector2 = segmentPoints[i + 1];
			vector2.y = num2;
			float num3 = Vector3.Distance(vector, vector2);
			Vector3 value = vector2 - vector;
			float num4 = 0f;
			if (num3 < num)
			{
				num -= num3;
				continue;
			}
			while (num4 < num3)
			{
				ParticleManager.Instance.PlayParticleEffect(ParticleManager.Instance.GetParticleEffectSetting(ParticleEffectTypes.Wall), vector + Vector3.Normalize(value) * (num4 + num) + new Vector3(0f, 0.05f, 0f), Quaternion.identity);
				num4 += wallPlacementParticleDistance;
				num = 0f;
			}
			num = num4 - num3;
		}
	}

	private bool StickMergeSegmentNode(Player player, bool isNodeA)
	{
		SegmentManager.Instance.RefreshConnectedSegmentsMeshes(player.SegmentInPlacement);
		NodeObject nodeObject = (isNodeA ? player.SegmentInPlacement.NodeA : player.SegmentInPlacement.NodeB);
		if (nodeObject == player.NodeInPlacement && nodeObject.StickToNode != null)
		{
			if (isNodeA)
			{
				player.SegmentInPlacement.NodeA = nodeObject.StickToNode;
			}
			else if (!isNodeA)
			{
				player.SegmentInPlacement.NodeB = nodeObject.StickToNode;
			}
			return true;
		}
		return false;
	}

	private bool CanConnectWallSegmentToOtherCluster(Player player)
	{
		if (player.SegmentInPlacement.SegmentType == SegmentTypes.LotPerimeter && player.IsEditingTown)
		{
			return true;
		}
		int num = WallHeightManager.Instance.GetPlacedOnHeight(player.SegmentInPlacement.LotPlacedOnGUID, player.SegmentInPlacement.Cluster);
		if (player.SegmentInPlacement.Cluster == -1)
		{
			num = player.SegmentInPlacement.PlacedAtHeight;
		}
		if (player.NodeCursor.StickToSegment != null)
		{
			int placedOnHeight = WallHeightManager.Instance.GetPlacedOnHeight(player.NodeCursor.StickToSegment.LotPlacedOnGUID, player.NodeCursor.StickToSegment.Cluster);
			if (num != placedOnHeight)
			{
				return false;
			}
		}
		if (player.NodeCursor.StickToNode != null && player.SegmentInPlacement.PlacedAtHeight != player.NodeCursor.StickToNode.PlacedAtHeight)
		{
			return false;
		}
		int cluster = player.SegmentInPlacement.Cluster;
		int num2 = -1;
		if (cluster == -1)
		{
			return true;
		}
		ulong lotPlacedOnGUID = player.SegmentInPlacement.LotPlacedOnGUID;
		int stickToCluster = player.NodeCursor.StickToCluster;
		int num3 = -1;
		if (player.NodeCursor.StickToNode != null)
		{
			num3 = player.NodeCursor.StickToNode.Cluster;
			lotPlacedOnGUID = player.NodeCursor.StickToNode.LotPlacedOnGUID;
		}
		int num4 = -1;
		if (player.NodeCursor.StickToSegment != null)
		{
			num4 = player.NodeCursor.StickToSegment.Cluster;
			lotPlacedOnGUID = player.NodeCursor.StickToSegment.LotPlacedOnGUID;
		}
		if (num4 != -1)
		{
			num2 = num4;
		}
		else if (num3 != -1)
		{
			num2 = num3;
		}
		else if (stickToCluster != -1)
		{
			num2 = stickToCluster;
		}
		if (num2 == -1)
		{
			return true;
		}
		return WallHeightManager.Instance.CanMergeClusters(player.SegmentInPlacement.LotPlacedOnGUID, cluster, lotPlacedOnGUID, num2);
	}
}
