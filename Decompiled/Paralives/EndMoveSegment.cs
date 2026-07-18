using System.Collections.Generic;
using Setting;
using UnityEngine;

public class EndMoveSegment : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		int playerIndex = player.PlayerIndex;
		if (!PlayerManager.Instance.GetHybridPlayer(playerIndex).ButtonConfirm.Up || player.PlayerActionBlockedByUIWindow)
		{
			return;
		}
		SegmentMovePreviewWidget segmentMovePreviewWidget = WidgetManager.Instance.GetWidget(playerIndex, Settings.Get<Widgets>().WidgetSegmentMovePreview.GUID) as SegmentMovePreviewWidget;
		if (segmentMovePreviewWidget == null || segmentMovePreviewWidget.SegmentToMove == null)
		{
			return;
		}
		SegmentObject segmentToMove = segmentMovePreviewWidget.SegmentToMove;
		if (segmentMovePreviewWidget.IsPositionIllegal)
		{
			UI.Get<UIFloatingText>(playerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_WallAreaRestriction"), segmentMovePreviewWidget.Transform.position);
			DeleteWidgets();
			return;
		}
		Vector3 expansionVector = segmentMovePreviewWidget.ExpansionVector;
		if (Vector3.Distance(Vector3.zero, expansionVector) < 0.01f)
		{
			DeleteWidgets();
			return;
		}
		int moveCost = GetMoveCost(segmentToMove, expansionVector);
		if (!MoneyManager.Instance.CanPurchase(moveCost))
		{
			UI.Get<UIFloatingText>(playerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_CannotAffordMovingWall"), segmentMovePreviewWidget.Transform.localPosition);
			DeleteWidgets();
			return;
		}
		int actionID = UndoRedoManager.Instance.GenerateID(playerIndex);
		float num = float.PositiveInfinity;
		foreach (SegmentMoveClamp segmentMoveClamp in segmentMovePreviewWidget.SegmentMoveClamps)
		{
			if (segmentMoveClamp.Distance < num)
			{
				num = segmentMoveClamp.Distance;
			}
		}
		UndoRedoManager.Instance.AddAction(new MoveNodeAction
		{
			ActionID = actionID,
			Node = segmentToMove.NodeA,
			Movement = expansionVector,
			MovedSegment = segmentToMove,
			MoneyChange = moveCost
		}, playerIndex);
		UndoRedoManager.Instance.AddAction(new MoveNodeAction
		{
			ActionID = actionID,
			Node = segmentToMove.NodeB,
			Movement = expansionVector,
			MovedSegment = segmentToMove,
			MoneyChange = moveCost
		}, playerIndex);
		Dictionary<NodeObject, (bool, List<SegmentObject>)> dictionary = new Dictionary<NodeObject, (bool, List<SegmentObject>)>();
		Dictionary<SegmentObject, (bool, NodeObject, NodeObject)> dictionary2 = new Dictionary<SegmentObject, (bool, NodeObject, NodeObject)>();
		foreach (NodeObject nodesInOwnLot in NodeManager.Instance.GetNodesInOwnLots())
		{
			if (nodesInOwnLot.Cluster != segmentToMove.Cluster || nodesInOwnLot.SegmentType != segmentToMove.SegmentType || nodesInOwnLot.Layer != segmentToMove.Layer)
			{
				continue;
			}
			dictionary.Add(nodesInOwnLot, (nodesInOwnLot.gameObject.activeInHierarchy, new List<SegmentObject>()));
			foreach (SegmentObject connectedSegment in nodesInOwnLot.ConnectedSegments)
			{
				dictionary[nodesInOwnLot].Item2.AddUnique(connectedSegment);
			}
		}
		foreach (SegmentObject segmentsInOwnLot in SegmentManager.Instance.GetSegmentsInOwnLots())
		{
			if (segmentsInOwnLot.Cluster == segmentToMove.Cluster && segmentsInOwnLot.SegmentType == segmentToMove.SegmentType && segmentsInOwnLot.Layer == segmentToMove.Layer)
			{
				dictionary2.Add(segmentsInOwnLot, (segmentsInOwnLot.gameObject.activeInHierarchy, segmentsInOwnLot.NodeA, segmentsInOwnLot.NodeB));
			}
		}
		foreach (SegmentMoveClamp segmentMoveClamp2 in segmentMovePreviewWidget.SegmentMoveClamps)
		{
			if (!(segmentMoveClamp2.Distance > num))
			{
				if (segmentMoveClamp2.ClampType == SegmentMoveClampTypes.SegmentMerge)
				{
					MergeSegment(segmentMoveClamp2.SegmentToMerge, segmentToMove);
				}
				if (segmentMoveClamp2.ClampType == SegmentMoveClampTypes.NodeClampInside)
				{
					ClampNodesInside(segmentMoveClamp2.NodeToClamp, segmentToMove);
				}
			}
		}
		if (segmentMovePreviewWidget.SegmentSplitA.segment != null)
		{
			SplitSegment(segmentMovePreviewWidget.SegmentSplitA.segment, segmentToMove, segmentMovePreviewWidget.SegmentSplitA.node);
		}
		if (segmentMovePreviewWidget.SegmentSplitB.segment != null)
		{
			SplitSegment(segmentMovePreviewWidget.SegmentSplitB.segment, segmentToMove, segmentMovePreviewWidget.SegmentSplitB.node);
		}
		if (segmentMovePreviewWidget.PotentiallyWillExtrude)
		{
			CheckForExtrudedSegments(segmentToMove, segmentMovePreviewWidget);
		}
		foreach (SegmentMoveClamp segmentMoveClamp3 in segmentMovePreviewWidget.SegmentMoveClamps)
		{
			if (!(segmentMoveClamp3.Distance > num) && segmentMoveClamp3.ClampType == SegmentMoveClampTypes.NodeClampOutside)
			{
				ClampNodesOutside(segmentMoveClamp3.NodeToClamp, segmentToMove);
			}
		}
		MoneyManager.Instance.ChangeMoney(-moveCost, playerIndex, "UpdateForPlayer", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Segments\\EndMoveSegment.cs", 105);
		segmentToMove.NodeA.Position += expansionVector;
		segmentToMove.NodeB.Position += expansionVector;
		List<SegmentObject> segmentsInOwnLots = SegmentManager.Instance.GetSegmentsInOwnLots();
		foreach (SegmentObject item3 in segmentsInOwnLots)
		{
			if (item3.Cluster == segmentToMove.Cluster && item3.SegmentType == segmentToMove.SegmentType && item3.Layer == segmentToMove.Layer && item3.NodeA == item3.NodeB)
			{
				item3.NodeA.ConnectedSegments.Remove(item3);
				item3.gameObject.SetActive(value: false);
			}
		}
		foreach (NodeObject nodesInOwnLot2 in NodeManager.Instance.GetNodesInOwnLots())
		{
			if (nodesInOwnLot2.Cluster != segmentToMove.Cluster || nodesInOwnLot2.SegmentType != segmentToMove.SegmentType || nodesInOwnLot2.Layer != segmentToMove.Layer)
			{
				continue;
			}
			List<SegmentObject> list = new List<SegmentObject>();
			List<SegmentObject> list2 = new List<SegmentObject>();
			if (dictionary.ContainsKey(nodesInOwnLot2))
			{
				foreach (SegmentObject item4 in dictionary[nodesInOwnLot2].Item2)
				{
					if (!nodesInOwnLot2.ConnectedSegments.Contains(item4))
					{
						list2.AddUnique(item4);
					}
				}
				foreach (SegmentObject connectedSegment2 in nodesInOwnLot2.ConnectedSegments)
				{
					if (!dictionary[nodesInOwnLot2].Item2.Contains(connectedSegment2))
					{
						list.AddUnique(connectedSegment2);
					}
				}
				if (!nodesInOwnLot2.gameObject.activeInHierarchy && dictionary[nodesInOwnLot2].Item1)
				{
					UndoRedoManager.Instance.AddAction(new DisableNodeAction
					{
						Node = nodesInOwnLot2,
						ActionID = actionID
					}, playerIndex);
				}
			}
			else
			{
				foreach (SegmentObject connectedSegment3 in nodesInOwnLot2.ConnectedSegments)
				{
					list.AddUnique(connectedSegment3);
				}
				UndoRedoManager.Instance.AddAction(new EnableNodeAction
				{
					Node = nodesInOwnLot2,
					ActionID = actionID
				}, playerIndex);
			}
			if (list.Count + list2.Count > 0)
			{
				UndoRedoManager.Instance.AddAction(new ChangeSegmentsConnectedToNodeAction
				{
					Node = nodesInOwnLot2,
					SegmentsAdded = list,
					SegmentsRemoved = list2,
					ActionID = actionID
				}, playerIndex);
			}
		}
		List<SegmentObject> list3 = new List<SegmentObject>();
		List<SegmentObject> list4 = new List<SegmentObject>();
		foreach (SegmentObject item5 in segmentsInOwnLots)
		{
			if (item5.Cluster != segmentToMove.Cluster || item5.SegmentType != segmentToMove.SegmentType || item5.Layer != segmentToMove.Layer)
			{
				continue;
			}
			if (dictionary2.ContainsKey(item5))
			{
				NodeObject item = dictionary2[item5].Item2;
				NodeObject item2 = dictionary2[item5].Item3;
				NodeObject nodeA = item5.NodeA;
				NodeObject nodeB = item5.NodeB;
				if (item != nodeA || item2 != nodeB)
				{
					UndoRedoManager.Instance.AddAction(new ChangeNodesOfSegmentAction
					{
						Segment = item5,
						OldNodeA = item,
						OldNodeB = item2,
						NewNodeA = nodeA,
						NewNodeB = nodeB,
						ActionID = actionID
					}, playerIndex);
				}
				if (!item5.gameObject.activeInHierarchy && dictionary2[item5].Item1)
				{
					list4.Add(item5);
				}
			}
			else
			{
				list3.Add(item5);
			}
		}
		SegmentManager.Instance.RefreshSegments(segmentToMove);
		WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentMovePreview.GUID);
		WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentSidePreview.GUID);
		if (list3.Count + list4.Count > 0)
		{
			UndoRedoManager.Instance.AddAction(new GenericEnableDisableSegmentAction
			{
				ActionID = actionID,
				SegmentsEnabled = list3,
				SegmentsDisabled = list4
			}, playerIndex);
		}
		Settings.Get<Audio>().BuildMode.AudioWallMove.Play();
		void DeleteWidgets()
		{
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentMovePreview.GUID);
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentSidePreview.GUID);
		}
	}

	private void SplitSegment(SegmentObject segmentToSplit, SegmentObject segment, NodeObject node)
	{
		if (node.ConnectedSegments.Count <= 3)
		{
			bool flag = true;
			foreach (SegmentObject connectedSegment in node.ConnectedSegments)
			{
				if (!(connectedSegment == segment))
				{
					flag &= !MathService.AreDirectionsParralel(segment.NodeA.Position - segment.NodeB.Position, connectedSegment.NodeA.Position - connectedSegment.NodeB.Position);
					if (!flag)
					{
						break;
					}
				}
			}
			if (flag)
			{
				return;
			}
		}
		int height = 0;
		int thickness = 0;
		SegmentTypes segmentType = segment.SegmentType;
		if (segmentType == SegmentTypes.Wall)
		{
			SegmentWallObject obj = segment as SegmentWallObject;
			height = obj.Height;
			thickness = obj.Thickness;
		}
		ulong lotPlacedOnGUID = segment.LotPlacedOnGUID;
		NodeManager instance = NodeManager.Instance;
		int cluster = segment.Cluster;
		int layer = segment.Layer;
		NodeObject nodeObject = instance.CreateNodeObject(segmentType, layer);
		nodeObject.InstanceID = InstanceIDManager.Get();
		nodeObject.PlacementPlayer = -1;
		nodeObject.LotPlacedOnGUID = lotPlacedOnGUID;
		nodeObject.Cluster = cluster;
		nodeObject.Position = node.Position;
		instance.AllNodes.Add(nodeObject);
		instance.AddLotNode(lotPlacedOnGUID, nodeObject);
		SegmentObject item = CreateSegmentForMoveWall(segmentType, height, cluster, thickness, layer, nodeObject, node, segment, lotPlacedOnGUID);
		foreach (SegmentObject connectedSegment2 in node.ConnectedSegments)
		{
			if (!(connectedSegment2 == segment) && !(connectedSegment2 == segmentToSplit))
			{
				if (connectedSegment2.NodeA == node)
				{
					connectedSegment2.NodeA = nodeObject;
				}
				if (connectedSegment2.NodeB == node)
				{
					connectedSegment2.NodeB = nodeObject;
				}
			}
		}
		foreach (SegmentObject connectedSegment3 in node.ConnectedSegments)
		{
			if (!(connectedSegment3 == segment) && !(connectedSegment3 == segmentToSplit))
			{
				nodeObject.ConnectedSegments.AddUnique(connectedSegment3);
			}
		}
		nodeObject.ConnectedSegments.AddUnique(item);
		node.ConnectedSegments.Clear();
		node.ConnectedSegments.AddUnique(segment);
		node.ConnectedSegments.AddUnique(item);
		node.ConnectedSegments.AddUnique(segmentToSplit);
	}

	private SegmentObject CreateSegmentForMoveWall(SegmentTypes segmentType, int height, int cluster, int thickness, int layer, NodeObject newNode, NodeObject node, SegmentObject segment, ulong lotGUID)
	{
		SegmentManager instance = SegmentManager.Instance;
		SegmentObject segmentObject = instance.CreateSegmentObject(segmentType, height, cluster, thickness, layer, WallHeightType.FullWall, 0);
		segmentObject.NodeA = newNode;
		segmentObject.NodeB = node;
		segmentObject.InstanceID = InstanceIDManager.Get();
		segmentObject.PlacedAtHeight = segment.PlacedAtHeight;
		segmentObject.Position = segmentObject.NodeA.Position;
		segmentObject.LotPlacedOnGUID = lotGUID;
		segmentObject.SegmentPoints.Add(segmentObject.NodeA.Position);
		segmentObject.SegmentPoints.Add(segmentObject.NodeB.Position);
		instance.AllSegments.Add(segmentObject);
		instance.AddLotSegment(lotGUID, segmentObject);
		instance.DirtyMaterials.AddUnique(segmentObject);
		instance.DirtyPoints.AddUnique(segmentObject);
		instance.DirtyMeshes.AddUnique(segmentObject);
		instance.DirtyVerticalSections.Add(segmentObject);
		if (segmentType == SegmentTypes.Wall)
		{
			SegmentWallObject segmentWallObject = segment as SegmentWallObject;
			SegmentWallObject segmentWallObject2 = segmentObject as SegmentWallObject;
			segmentWallObject2.WallSections.Clear();
			for (int i = 0; i < segmentWallObject.WallSections.Count; i++)
			{
				SegmentWallSectionObject segmentWallSectionObject = segmentWallObject.WallSections[i];
				Color[] colorsSideA = segmentWallSectionObject.ColorsSideA;
				Color[] colorsSideB = segmentWallSectionObject.ColorsSideB;
				ulong surfaceSideAGUID = segmentWallSectionObject.SurfaceSideAGUID;
				ulong surfaceSideBGUID = segmentWallSectionObject.SurfaceSideBGUID;
				SegmentWallSectionObject segmentWallSectionObject2 = instance.CreateWallSection(segmentWallObject2, segmentWallSectionObject.StartHeight, segmentWallSectionObject.EndHeight, layer, colorsSideA, colorsSideB, surfaceSideAGUID, surfaceSideBGUID);
				if (segmentWallSectionObject.IsFence)
				{
					segmentWallSectionObject2.IsFence = true;
					segmentWallSectionObject2.FenceGUID = segmentWallSectionObject.FenceGUID;
					segmentWallSectionObject2.FenceColors = segmentWallSectionObject.FenceColors;
				}
				segmentWallObject2.WallSections.Add(segmentWallSectionObject2);
			}
		}
		return segmentObject;
	}

	private void CheckForExtrudedSegments(SegmentObject segment, SegmentMovePreviewWidget segmentMovePreview)
	{
		Vector3 direction = (segment.NodeA.Position - segment.NodeB.Position).normalized;
		int height = 0;
		int thickness = 0;
		SegmentTypes segmentType = segment.SegmentType;
		if (segmentType == SegmentTypes.Wall)
		{
			SegmentWallObject segmentWallObject = segment as SegmentWallObject;
			height = segmentWallObject.Height;
			thickness = segmentWallObject.Thickness;
		}
		ulong lotGUID = segment.LotPlacedOnGUID;
		NodeManager nodeManager = NodeManager.Instance;
		SegmentManager instance = SegmentManager.Instance;
		int cluster = segment.Cluster;
		int layer = segment.Layer;
		List<NodeObject> nodesInCluster = new List<NodeObject>();
		foreach (NodeObject nodesInOwnLot in nodeManager.GetNodesInOwnLots())
		{
			if (nodesInOwnLot.SegmentType == segmentType && nodesInOwnLot.Layer == layer && nodesInOwnLot.Cluster == cluster)
			{
				nodesInCluster.Add(nodesInOwnLot);
			}
		}
		bool flag = NeedsToExtrude(segment.NodeA);
		bool flag2 = NeedsToExtrude(segment.NodeB);
		if (!flag && !flag2)
		{
			return;
		}
		List<SegmentObject> segmentsInCluster = new List<SegmentObject>();
		foreach (SegmentObject segmentsInOwnLot in instance.GetSegmentsInOwnLots())
		{
			if (segmentsInOwnLot.SegmentType == segmentType && !(segmentsInOwnLot == segment) && segmentsInOwnLot.Layer == layer && segmentsInOwnLot.Cluster == cluster)
			{
				segmentsInCluster.Add(segmentsInOwnLot);
			}
		}
		if (flag)
		{
			ExtrudeSide(segment.NodeA);
		}
		if (flag2)
		{
			ExtrudeSide(segment.NodeB);
		}
		void ExtrudeSide(NodeObject node)
		{
			NodeObject nodeObject = nodeManager.CreateNodeObject(segmentType, layer);
			nodeObject.InstanceID = InstanceIDManager.Get();
			nodeObject.PlacementPlayer = -1;
			nodeObject.LotPlacedOnGUID = lotGUID;
			nodeObject.Cluster = cluster;
			nodeObject.Position = node.Position;
			nodeManager.AllNodes.Add(nodeObject);
			nodeManager.AddLotNode(lotGUID, nodeObject);
			SegmentObject segmentObject = null;
			foreach (SegmentObject item in segmentsInCluster)
			{
				if ((item.NodeA.Position == node.Position && item.NodeB.Position == node.Position + segmentMovePreview.ExpansionVector) || (item.NodeB.Position == node.Position && item.NodeA.Position == node.Position + segmentMovePreview.ExpansionVector))
				{
					segmentObject = item;
					break;
				}
			}
			if (segmentObject == null)
			{
				segmentObject = CreateSegmentForMoveWall(segmentType, height, cluster, thickness, layer, nodeObject, node, segment, lotGUID);
			}
			foreach (SegmentObject connectedSegment in node.ConnectedSegments)
			{
				if (!(connectedSegment == segment))
				{
					if (connectedSegment.NodeA == node)
					{
						connectedSegment.NodeA = nodeObject;
					}
					if (connectedSegment.NodeB == node)
					{
						connectedSegment.NodeB = nodeObject;
					}
				}
			}
			foreach (SegmentObject connectedSegment2 in node.ConnectedSegments)
			{
				if (!(connectedSegment2 == segment))
				{
					nodeObject.ConnectedSegments.AddUnique(connectedSegment2);
				}
			}
			nodeObject.ConnectedSegments.AddUnique(segmentObject);
			node.ConnectedSegments.Clear();
			node.ConnectedSegments.AddUnique(segment);
			node.ConnectedSegments.AddUnique(segmentObject);
		}
		bool NeedsToExtrude(NodeObject node)
		{
			if ((segmentMovePreview.SegmentSplitA.segment != null && segmentMovePreview.SegmentSplitA.node == node) || (segmentMovePreview.SegmentSplitB.segment != null && segmentMovePreview.SegmentSplitB.node == node))
			{
				return false;
			}
			Vector3 vector = node.Position + segmentMovePreview.ExpansionVector;
			foreach (NodeObject item2 in nodesInCluster)
			{
				if (item2 != node && item2.Position == vector)
				{
					return false;
				}
			}
			if (node.ConnectedSegments.Count >= 3)
			{
				return true;
			}
			foreach (SegmentObject connectedSegment3 in node.ConnectedSegments)
			{
				if (!(connectedSegment3 == segment))
				{
					foreach (SegmentMoveClamp segmentMoveClamp in segmentMovePreview.SegmentMoveClamps)
					{
						if (!(segmentMoveClamp.NodeToClamp == connectedSegment3.NodeA))
						{
							_ = segmentMoveClamp.NodeToClamp == connectedSegment3.NodeB;
						}
					}
					Vector3 position = connectedSegment3.NodeA.Position;
					Vector3 position2 = connectedSegment3.NodeB.Position;
					Vector3 normalized = (position2 - position).normalized;
					if (direction == normalized || direction * -1f == normalized)
					{
						return true;
					}
					float num = Vector3.Angle(segment.NodeA.Position - segment.NodeB.Position, position - position2) % 90f;
					if (num >= 0.01f && num <= 89.99f)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	private void ClampNodesOutside(NodeObject node, SegmentObject segment)
	{
		NodeObject nodeA = segment.NodeA;
		NodeObject nodeB = segment.NodeB;
		NodeObject nodeReplacement = ((Vector3.Distance(node.Position, nodeA.Position) < Vector3.Distance(node.Position, nodeB.Position)) ? nodeA : nodeB);
		CreateNewNodesForMerge(nodeReplacement, segment);
		foreach (SegmentObject connectedSegment in node.ConnectedSegments)
		{
			ChangeConnectedSegmentNodes(connectedSegment);
		}
		node.ConnectedSegments.Clear();
		node.gameObject.SetActive(value: false);
		void ChangeConnectedSegmentNodes(SegmentObject otherSegment)
		{
			nodeReplacement.ConnectedSegments.AddUnique(otherSegment);
			if (otherSegment.NodeA == node)
			{
				otherSegment.NodeA = nodeReplacement;
			}
			if (otherSegment.NodeB == node)
			{
				otherSegment.NodeB = nodeReplacement;
			}
		}
	}

	private void ClampNodesInside(NodeObject node, SegmentObject segment)
	{
		NodeObject nodeA = segment.NodeA;
		NodeObject nodeB = segment.NodeB;
		List<SegmentObject> segmentsDisabled = new List<SegmentObject>();
		NodeObject nodeReplacement = ((Vector3.Distance(node.Position, nodeA.Position) < Vector3.Distance(node.Position, nodeB.Position)) ? nodeA : nodeB);
		CreateNewNodesForMerge(nodeReplacement, segment);
		foreach (SegmentObject connectedSegment in node.ConnectedSegments)
		{
			ChangeConnectedSegmentNodes(connectedSegment, isNodeA: true);
			ChangeConnectedSegmentNodes(connectedSegment, isNodeA: false);
		}
		node.gameObject.SetActive(value: false);
		void ChangeConnectedSegmentNodes(SegmentObject otherSegment, bool isNodeA)
		{
			NodeObject obj = (isNodeA ? otherSegment.NodeA : otherSegment.NodeB);
			NodeObject nodeObject = (isNodeA ? otherSegment.NodeB : otherSegment.NodeA);
			if (!(obj != node))
			{
				if (nodeObject == nodeA || nodeObject == nodeB)
				{
					nodeReplacement.ConnectedSegments.Remove(otherSegment);
					otherSegment.gameObject.SetActive(value: false);
					segmentsDisabled.Add(otherSegment);
				}
				else
				{
					nodeReplacement.ConnectedSegments.AddUnique(otherSegment);
					if (isNodeA)
					{
						otherSegment.NodeA = nodeReplacement;
					}
					else
					{
						otherSegment.NodeB = nodeReplacement;
					}
				}
			}
		}
	}

	private void MergeSegment(SegmentObject segmentToMerge, SegmentObject segment)
	{
		NodeObject nodeA = segmentToMerge.NodeA;
		NodeObject nodeB = segmentToMerge.NodeB;
		NodeObject nodeReplacement = ((Vector3.Distance(segmentToMerge.NodeA.Position, segment.NodeA.Position) < Vector3.Distance(segmentToMerge.NodeA.Position, segment.NodeB.Position)) ? segment.NodeA : segment.NodeB);
		NodeObject nodeReplacement2 = ((Vector3.Distance(segmentToMerge.NodeB.Position, segment.NodeA.Position) < Vector3.Distance(segmentToMerge.NodeB.Position, segment.NodeB.Position)) ? segment.NodeA : segment.NodeB);
		CreateNewNodesForMerge(segment.NodeA, segment);
		CreateNewNodesForMerge(segment.NodeB, segment);
		DisableMergedSegments(nodeA);
		DisableMergedSegments(nodeB);
		ChangeConnectedSegmentNodes(nodeA, nodeReplacement);
		ChangeConnectedSegmentNodes(nodeB, nodeReplacement2);
		nodeA.gameObject.SetActive(value: false);
		nodeB.gameObject.SetActive(value: false);
		segmentToMerge.gameObject.SetActive(value: false);
		void ChangeConnectedSegmentNodes(NodeObject node, NodeObject nodeObject)
		{
			foreach (SegmentObject connectedSegment in node.ConnectedSegments)
			{
				if (!connectedSegment.gameObject.activeInHierarchy || connectedSegment == segmentToMerge)
				{
					if (nodeObject.ConnectedSegments.Contains(connectedSegment))
					{
						nodeObject.ConnectedSegments.Remove(connectedSegment);
					}
				}
				else
				{
					nodeObject.ConnectedSegments.AddUnique(connectedSegment);
					if (connectedSegment.NodeA == node)
					{
						connectedSegment.NodeA = nodeObject;
					}
					if (connectedSegment.NodeB == node)
					{
						connectedSegment.NodeB = nodeObject;
					}
				}
			}
		}
		void DisableMergedSegments(NodeObject node)
		{
			foreach (SegmentObject connectedSegment2 in node.ConnectedSegments)
			{
				if (connectedSegment2.gameObject.activeInHierarchy)
				{
					if (connectedSegment2.NodeA == node && (connectedSegment2.NodeB == segment.NodeA || connectedSegment2.NodeB == segment.NodeB))
					{
						connectedSegment2.gameObject.SetActive(value: false);
					}
					else if (connectedSegment2.NodeB == node && (connectedSegment2.NodeA == segment.NodeA || connectedSegment2.NodeA == segment.NodeB))
					{
						connectedSegment2.gameObject.SetActive(value: false);
					}
				}
			}
		}
	}

	private void CreateNewNodesForMerge(NodeObject node, SegmentObject segment)
	{
		if (node.ConnectedSegments.Count <= 3)
		{
			bool flag = true;
			foreach (SegmentObject connectedSegment in node.ConnectedSegments)
			{
				if (!(connectedSegment == segment))
				{
					flag &= !MathService.AreDirectionsParralel(segment.NodeA.Position - segment.NodeB.Position, connectedSegment.NodeA.Position - connectedSegment.NodeB.Position);
					if (!flag)
					{
						break;
					}
				}
			}
			if (flag)
			{
				return;
			}
		}
		SegmentTypes segmentType = segment.SegmentType;
		ulong lotPlacedOnGUID = segment.LotPlacedOnGUID;
		NodeManager instance = NodeManager.Instance;
		int cluster = segment.Cluster;
		int layer = segment.Layer;
		NodeObject nodeObject = instance.CreateNodeObject(segmentType, layer);
		nodeObject.InstanceID = InstanceIDManager.Get();
		nodeObject.PlacementPlayer = -1;
		nodeObject.LotPlacedOnGUID = lotPlacedOnGUID;
		nodeObject.Cluster = cluster;
		nodeObject.Position = node.Position;
		instance.AllNodes.Add(nodeObject);
		instance.AddLotNode(lotPlacedOnGUID, nodeObject);
		List<SegmentObject> list = new List<SegmentObject>();
		foreach (SegmentObject connectedSegment2 in node.ConnectedSegments)
		{
			if (!(connectedSegment2 == segment))
			{
				nodeObject.ConnectedSegments.AddUnique(connectedSegment2);
				list.Add(connectedSegment2);
				if (connectedSegment2.NodeA == node)
				{
					connectedSegment2.NodeA = nodeObject;
				}
				if (connectedSegment2.NodeB == node)
				{
					connectedSegment2.NodeB = nodeObject;
				}
			}
		}
		foreach (SegmentObject item in list)
		{
			node.ConnectedSegments.Remove(item);
		}
	}

	private int GetMoveCost(SegmentObject segmentToMove, Vector3 moveVector)
	{
		int num = 0;
		foreach (SegmentObject segmentsInOwnLot in SegmentManager.Instance.GetSegmentsInOwnLots())
		{
			if (segmentsInOwnLot == segmentToMove || segmentsInOwnLot.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			SegmentWallObject obj = segmentsInOwnLot as SegmentWallObject;
			int num2 = 0;
			foreach (SegmentWallSectionObject wallSection in obj.WallSections)
			{
				if (wallSection.gameObject.activeInHierarchy)
				{
					num2 += wallSection.EndHeight - wallSection.StartHeight;
				}
			}
			Vector3 position = segmentsInOwnLot.NodeA.Position;
			Vector3 position2 = segmentsInOwnLot.NodeB.Position;
			float num3 = Vector3.Distance(position, position2);
			Vector3 a = position;
			Vector3 a2 = position2;
			float num4 = num3;
			bool flag = false;
			if (segmentsInOwnLot.NodeA == segmentToMove.NodeA || segmentsInOwnLot.NodeA == segmentToMove.NodeB)
			{
				a += moveVector;
				num4 = Vector3.Distance(a, position2);
				flag = true;
			}
			if (segmentsInOwnLot.NodeB == segmentToMove.NodeA || segmentsInOwnLot.NodeB == segmentToMove.NodeB)
			{
				a2 += moveVector;
				num4 = Vector3.Distance(a2, position);
				flag = true;
			}
			float length = num4 - num3;
			if (flag && segmentsInOwnLot.SegmentType == SegmentTypes.Wall)
			{
				num += MoneyManager.GetWallCost(num2, length);
			}
		}
		return num;
	}
}
