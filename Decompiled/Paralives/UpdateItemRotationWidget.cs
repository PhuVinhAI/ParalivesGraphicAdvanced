using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateItemRotationWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetRotate = Settings.Get<Widgets>().WidgetRotate;
		ItemRotationWidget itemRotationWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetRotate.GUID) as ItemRotationWidget;
		if (itemRotationWidget == null)
		{
			return;
		}
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		MovementRotationScaleWidget movementRotationScaleWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetMovementRotationScale.GUID) as MovementRotationScaleWidget;
		Transform transform = itemRotationWidget.transform;
		if ((player.ItemInPlacement != null && player.ItemInRotation == null) || player.ItemInResize != null || player.ItemInScale != null || movementRotationScaleWidget != null || player.ItemSelected == null || player.ItemSelected.IsWallItem)
		{
			Object.Destroy(itemRotationWidget.MeshRenderer.sharedMaterial);
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetRotate.GUID);
			return;
		}
		ItemObjectRoot itemObjectRoot = (itemRotationWidget.CurrentItem = player.ItemSelected);
		Transform transform2 = itemObjectRoot.transform;
		WidgetProfile widgetItemFootprint = Settings.Get<Widgets>().WidgetItemFootprint;
		ItemFootprintWidget itemFootprintWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetItemFootprint.GUID) as ItemFootprintWidget;
		if (!widgetItemFootprint.IsVisible)
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		float num = 1f;
		if (widgetRotate.WidgetVisuals[0].IsSameScaleWithZoomLevel)
		{
			num = Vector3.Distance(itemObjectRoot.IsCeilingItem ? itemFootprintWidget.Transform.position : player.ItemSelected.Item.transform.position, hybridPlayer.MainCameraTransform.position) / Settings.Get<Widgets>().ReferenceDistanceBetweenCameraAndItemForScale;
		}
		float3 float5 = num * widgetRotate.WidgetVisuals[0].Offset;
		transform.localPosition = transform2.position;
		Vector3 vector = transform2.rotation * new Vector3(0f, 0f, 1f);
		transform.localScale = widgetRotate.WidgetVisuals[0].Scale * num;
		transform.localPosition = new Vector3(transform.localPosition.x, itemFootprintWidget.transform.localPosition.y, transform.localPosition.z);
		transform.localPosition += (itemFootprintWidget.ItemSize.y / 2f + transform.localScale.y / 2f) * vector;
		transform.localPosition += transform2.rotation * new Vector3(float5.x, float5.y, float5.z / transform.localScale.z);
		if (widgetRotate.WidgetVisuals[0].IsBillboard)
		{
			itemRotationWidget.transform.rotation = Quaternion.LookRotation(hybridPlayer.MainCameraTransform.forward, Vector3.up);
		}
		if (!hybridPlayer.ButtonConfirm.Down)
		{
			return;
		}
		GameObject item = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(player.PlayerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true).gameObject;
		if (!(item != null) || player.ItemInRotation != null)
		{
			return;
		}
		WidgetProfile widgetAlignmentLine = Settings.Get<Widgets>().WidgetAlignmentLine;
		if (widgetAlignmentLine.IsVisible && WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetAlignmentLine.GUID) == null)
		{
			WidgetVisualData widgetVisualData = widgetAlignmentLine.WidgetVisuals[0];
			for (int i = 0; i < 2; i++)
			{
				ItemAlignmentLineWidget itemAlignmentLineWidget = WidgetManager.Instance.CreateWidget<ItemAlignmentLineWidget>(player.PlayerIndex, widgetAlignmentLine.GUID, "ItemAlignmentLineWidget_" + i);
				itemAlignmentLineWidget.Item = itemObjectRoot;
				Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
					.BuildNew();
				Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
				material.mainTexture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
				itemAlignmentLineWidget.MeshRenderer.material = material;
				itemAlignmentLineWidget.MeshFilter.mesh = mesh;
				itemAlignmentLineWidget.transform.localScale = Vector3.zero;
			}
		}
		ItemRotationWidget component = item.GetComponent<ItemRotationWidget>();
		if (component != null)
		{
			ColliderType lastColliderType = ColliderType.None;
			GameObject lastCollidedObject = null;
			if (itemObjectRoot.PlacedOnTerrain)
			{
				lastColliderType = ColliderType.Terrain;
			}
			if (itemObjectRoot.ItemPlacedOn != null)
			{
				lastColliderType = ColliderType.Object;
			}
			if (itemObjectRoot.FloorPlacedOn != null)
			{
				lastColliderType = ColliderType.Floor;
				lastCollidedObject = itemObjectRoot.FloorPlacedOn.TopRenderer.gameObject;
			}
			player.ItemInPlacement = new ItemObjectInPlacement
			{
				Item = component.CurrentItem,
				LastColliderType = lastColliderType,
				LastCollidedObject = lastCollidedObject,
				FromRotationWidget = true
			};
		}
	}
}
