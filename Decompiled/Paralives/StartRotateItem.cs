using System.Collections.Generic;
using Setting;
using UnityEngine;

public class StartRotateItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		if (!hybridPlayer.ButtonConfirm.Down)
		{
			return;
		}
		Vector3 cursorPosition = InputManager.Instance.GetCursorPosition(player.PlayerIndex);
		bool isUsingGamePad = hybridPlayer.IsUsingGamePad;
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		if (itemInPlacement == null || itemInPlacement.NeedToConsumeAMouseUp || InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
		{
			return;
		}
		ItemObjectRoot item = itemInPlacement.Item;
		Transform transform = item.transform;
		Vector3 position = transform.position;
		WidgetProfile widgetItemFootprint = Settings.Get<Widgets>().WidgetItemFootprint;
		ItemFootprintWidget itemFootprintWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetItemFootprint.GUID) as ItemFootprintWidget;
		if (itemInPlacement.FromRotationWidget && item.IsCeilingItem)
		{
			position = itemFootprintWidget.Transform.position;
		}
		player.ItemInRotation = new ItemObjectInRotation
		{
			Item = item,
			ItemPositionOnStartRotation = position,
			MouseScreenPositionOnStartRotation = cursorPosition,
			ColliderTypeOnStartRotation = itemInPlacement.LastColliderType,
			RotationOnStartRotation = transform.rotation,
			ItemPlacementSlot = item.PlacementSlotPlacedOn,
			ChairSlot = item.ChairSlotPlacedOn
		};
		if (isUsingGamePad)
		{
			player.FreezeCameraMovement = true;
		}
		player.ItemRotationWallSnap = new List<(float, float)>();
		if (!InputManager.Alt && Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID).RotatesToSnap())
		{
			WidgetProfile widgetAlignmentLine = Settings.Get<Widgets>().WidgetAlignmentLine;
			if (widgetAlignmentLine.IsVisible && WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetAlignmentLine.GUID) != null)
			{
				WidgetVisualData widgetVisualData = widgetAlignmentLine.WidgetVisuals[0];
				ItemAlignmentLineWidget itemAlignmentLineWidget = WidgetManager.Instance.CreateWidget<ItemAlignmentLineWidget>(player.PlayerIndex, widgetAlignmentLine.GUID, "RotationWallSnapLine");
				itemAlignmentLineWidget.Item = item;
				Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
					.BuildNew();
				Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
				material.mainTexture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
				itemAlignmentLineWidget.MeshRenderer.material = material;
				itemAlignmentLineWidget.MeshFilter.mesh = mesh;
				itemAlignmentLineWidget.transform.localScale = Vector3.zero;
			}
			if (itemInPlacement.LastColliderType == ColliderType.Floor)
			{
				AddLinesForZoneWalls(player, item, itemInPlacement, transform);
			}
			else
			{
				AddLinesForTerrainWalls(player, item, transform);
			}
		}
	}

	private void AddLinesForZoneWalls(Player player, ItemObjectRoot rootItem, ItemObjectInPlacement itemInPlacement, Transform transform)
	{
		float tresholdForWallAlignmentRotation = Settings.Get<SnappingAndAlignment>().TresholdForWallAlignmentRotation;
		List<ZoneSegment> segments = itemInPlacement.LastCollidedObject.GetComponent<ZoneWallPlatformRenderer>().WallZonePlatform.WallZone.Segments;
		List<float> list = new List<float>();
		foreach (ZoneSegment item2 in segments)
		{
			SegmentObject segment = item2.Segment;
			if (!segment.gameObject.activeInHierarchy || segment.IsCurved)
			{
				continue;
			}
			Vector3 vector = (item2.FromAToB ? segment.NodeA.Position : segment.NodeB.Position);
			Vector3 vector2 = (item2.FromAToB ? segment.NodeB.Position : segment.NodeA.Position);
			float num = Vector3.SignedAngle(vector - vector2, Vector3.forward, Vector3.up);
			float item = Vector3.Distance(transform.position, MathService.GetIsOnSegmentAndClosestPointOnSegment(transform.position, vector, vector2).closestPointOnSegment) - rootItem.CubeTransform.FinalSize.z * 0.5f;
			bool flag = true;
			foreach (float item3 in list)
			{
				if (Mathf.Abs(item3 - num) <= tresholdForWallAlignmentRotation)
				{
					flag = false;
				}
			}
			if (flag)
			{
				player.ItemRotationWallSnap.Add((num, item));
				list.Add(num);
			}
		}
	}

	private void AddLinesForTerrainWalls(Player player, ItemObjectRoot rootItem, Transform transform)
	{
		SnappingAndAlignment snappingAndAlignment = Settings.Get<SnappingAndAlignment>();
		float tresholdForWallAlignmentRotation = snappingAndAlignment.TresholdForWallAlignmentRotation;
		float terrainItemsRotationDistance = snappingAndAlignment.TerrainItemsRotationDistance;
		List<SegmentObject> lotSegments = SegmentManager.Instance.GetLotSegments(rootItem.LotPlacedOnGUID);
		List<float> list = new List<float>();
		foreach (SegmentObject item in lotSegments)
		{
			if (!item.gameObject.activeInHierarchy || item.IsCurved)
			{
				continue;
			}
			float num = Vector3.Distance(transform.position, MathService.GetIsOnSegmentAndClosestPointOnSegment(transform.position, item.NodeA.Position, item.NodeB.Position).closestPointOnSegment) - rootItem.CubeTransform.FinalSize.z * 0.5f;
			if (num > terrainItemsRotationDistance)
			{
				continue;
			}
			float z = item.NodeB.Position.x - item.NodeA.Position.x;
			float num2 = item.NodeB.Position.z - item.NodeA.Position.z;
			Vector3 vector = new Vector3(0f - num2, 0f, z);
			float num3 = Vector3.Distance(transform.position, item.NodeA.Position + vector);
			float num4 = Vector3.Distance(transform.position, item.NodeA.Position - vector);
			bool num5 = num3 > num4;
			Vector3 vector2 = (num5 ? item.NodeA.Position : item.NodeB.Position);
			Vector3 vector3 = (num5 ? item.NodeB.Position : item.NodeA.Position);
			float num6 = Vector3.SignedAngle(vector2 - vector3, Vector3.forward, Vector3.up);
			num = Vector3.Distance(transform.position, MathService.GetIsOnSegmentAndClosestPointOnSegment(transform.position, vector2, vector3).closestPointOnSegment) - rootItem.CubeTransform.FinalSize.z * 0.5f;
			if (num > terrainItemsRotationDistance)
			{
				continue;
			}
			bool flag = true;
			foreach (float item2 in list)
			{
				if (Mathf.Abs(item2 - num6) <= tresholdForWallAlignmentRotation)
				{
					flag = false;
				}
			}
			if (flag)
			{
				player.ItemRotationWallSnap.Add((num6, num));
				list.Add(num6);
			}
		}
	}
}
