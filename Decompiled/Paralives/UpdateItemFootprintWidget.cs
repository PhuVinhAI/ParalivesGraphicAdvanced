using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateItemFootprintWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetItemFootprint = Settings.Get<Widgets>().WidgetItemFootprint;
		ItemFootprintWidget itemFootprintWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetItemFootprint.GUID) as ItemFootprintWidget;
		if (itemFootprintWidget == null)
		{
			return;
		}
		if (player.ItemInPlacement == null && player.ItemSelected == null)
		{
			Object.Destroy(itemFootprintWidget.MeshRenderer.sharedMaterial);
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetItemFootprint.GUID);
			return;
		}
		ItemObjectRoot itemObjectRoot = ((player.ItemSelected == null) ? player.ItemInPlacement.Item : player.ItemSelected);
		if (itemObjectRoot.IsAnimated)
		{
			return;
		}
		Vector3 vector = new Vector3(0f, -100f, 0f);
		Vector3 zero = Vector3.zero;
		Quaternion identity = Quaternion.identity;
		bool isWallItem = itemObjectRoot.IsWallItem;
		bool centerToWallThickness = itemObjectRoot.CenterToWallThickness;
		bool isCeilingItem = itemObjectRoot.IsCeilingItem;
		ItemCubeTransform cubeTransform = itemObjectRoot.CubeTransform;
		Transform transform = itemObjectRoot.transform;
		Vector3 finalSize = cubeTransform.FinalSize;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		float num = 0f;
		if (isWallItem)
		{
			identity = transform.rotation;
			zero = new Vector3(finalSize.x + num, finalSize.y + num, 0f);
			vector = transform.localPosition;
			if (centerToWallThickness)
			{
				if (Vector3.Dot(hybridPlayer.MainCameraTransform.position - cubeTransform.LocalPosition, transform.forward) < 0f)
				{
					identity = math.mul(transform.rotation, quaternion.Euler(0f, math.radians(180f), 0f));
				}
				Wall wall = Settings.Get<Wall>();
				vector -= (Vector3)math.forward(identity) * ((float)wall.DefaultThickness * wall.ThicknessUnits * 0.5f + 0.003f);
			}
			else if (itemObjectRoot.IsResizable)
			{
				vector -= (Vector3)math.forward(identity) * (finalSize.z / 2f - 0.003f);
			}
			else
			{
				vector += (Vector3)math.forward(identity) * 0.003f;
				vector -= (Vector3)math.forward(identity) * itemObjectRoot.WallOffset.z;
			}
		}
		else
		{
			identity = math.mul(transform.rotation, quaternion.Euler(math.radians(-90f), 0f, 0f));
			zero = new float3(finalSize.x + num, finalSize.z + num, 0f);
			vector = transform.localPosition;
		}
		if (isCeilingItem)
		{
			vector.y = RaycastSystem.Cast(transform.position + new Vector3(0f, 0.1f, 0f), new Vector3(0f, -1f, 0f), 2000f, includeTerrain: false, includeFloor: true, includeWalls: false, includeObjects: false).hit.point.y + 0.003f;
		}
		else
		{
			vector.y = cubeTransform.LocalPosition.y + 0.003f;
		}
		if (!isCeilingItem && itemObjectRoot.ItemOffset != null)
		{
			if (isWallItem)
			{
				vector -= identity * itemObjectRoot.ItemOffset.Offset;
			}
			else
			{
				vector -= itemObjectRoot.ItemOffset.Offset;
			}
		}
		WidgetVisualData widgetVisualData = Settings.Get<Widgets>().WidgetItemFootprint.WidgetVisuals[0];
		WidgetVisualData widgetVisualData2 = Settings.Get<Widgets>().WidgetItemFootprint.WidgetVisuals[1];
		AssetMesh meshData = (AssetMesh)AssetManager.Instance.GetAsset(widgetVisualData.MeshGUID);
		itemFootprintWidget.transform.localPosition = vector;
		itemFootprintWidget.transform.rotation = identity;
		itemFootprintWidget.DirectionArrow.transform.localPosition = Vector3.zero;
		itemFootprintWidget.DirectionArrow.transform.localPosition -= Vector3.up * (zero.y / 2f + itemFootprintWidget.DirectionArrow.transform.localScale.y / 2f);
		itemFootprintWidget.DirectionArrow.transform.localPosition += (Vector3)widgetVisualData2.Offset * widgetVisualData2.Scale.y;
		itemFootprintWidget.DirectionArrow.transform.localScale = widgetVisualData2.Scale;
		if (!zero.Equals(itemFootprintWidget.ItemSize))
		{
			itemFootprintWidget.MeshFilter.mesh = MeshResizeManager.ResizeMesh(meshData, zero, new bool3(x: true, y: true, z: true), Vector3.one * 0.5f, itemFootprintWidget.MeshFilter.mesh);
			itemFootprintWidget.ItemSize = zero;
		}
	}
}
