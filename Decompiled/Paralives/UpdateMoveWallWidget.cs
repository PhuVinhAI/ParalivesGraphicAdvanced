using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateMoveWallWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		SegmentWallObject segmentWallObject = ((!(player.SegmentSelected != null)) ? null : ((player.SegmentSelected.SegmentType == SegmentTypes.Wall) ? (player.SegmentSelected as SegmentWallObject) : null));
		bool flag = segmentWallObject != null && segmentWallObject.gameObject.activeInHierarchy && !segmentWallObject.IsCurved;
		List<WidgetVisual> list = WidgetManager.Instance.GetWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetMoveWalls.GUID);
		bool flag2 = list != null;
		if (flag && !flag2)
		{
			list = new List<WidgetVisual>
			{
				CreateWidget(player.PlayerIndex),
				CreateWidget(player.PlayerIndex)
			};
		}
		else if (!flag)
		{
			if (!flag2)
			{
				return;
			}
			foreach (WidgetVisual item in list)
			{
				Object.Destroy(item.MeshRenderer.material);
			}
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetMoveWalls.GUID);
			return;
		}
		int cluster = segmentWallObject.Cluster;
		int layer = segmentWallObject.Layer;
		Wall wall = Settings.Get<Wall>();
		float num = (float)WallHeightManager.Instance.GetFloorHeight(segmentWallObject.LotPlacedOnGUID, cluster, layer) * wall.StepHeight;
		Vector3 position = segmentWallObject.NodeA.Position;
		Vector3 position2 = segmentWallObject.NodeB.Position;
		Vector3 vector = (position + position2) / 2f;
		WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentMovePreview.GUID);
		if (segmentWallObject.IsCurved)
		{
			Vector3 vector2 = segmentWallObject.CurveControlPoint + position;
			vector = MathService.GetQuadraticPointAt(position, vector2, position2, 0.5f);
		}
		if (widget != null)
		{
			vector = widget.Transform.localPosition;
		}
		WidgetProfile widgetMoveWalls = Settings.Get<Widgets>().WidgetMoveWalls;
		WidgetVisualData widgetVisualData = widgetMoveWalls.WidgetVisuals[0];
		Vector3 vector3 = Vector3.Normalize(new Vector3(z: position2.x - position.x, x: 0f - (position2.z - position.z), y: 0f));
		float num2 = 1f;
		if (widgetMoveWalls.WidgetVisuals[0].IsSameScaleWithZoomLevel)
		{
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
			num2 = Vector3.Distance(vector, hybridPlayer.MainCameraTransform.position) / Settings.Get<Widgets>().ReferenceDistanceBetweenCameraAndItemForScale;
		}
		for (int i = 0; i < 2; i++)
		{
			Vector3 vector4 = ((i == 0) ? (-vector3) : vector3);
			WidgetVisual widgetVisual = list[i];
			(widgetVisual as MoveWallWidget).Segment = segmentWallObject;
			widgetVisual.Transform.rotation = Quaternion.LookRotation(Vector3.up, vector4);
			widgetVisual.Transform.localEulerAngles += new Vector3(widgetVisualData.RotationEuler.x, widgetVisualData.RotationEuler.y, widgetVisualData.RotationEuler.z);
			Vector3 vector5 = vector + vector4 * widgetVisualData.Offset.x * num2;
			widgetVisual.Transform.localPosition = new Vector3(vector5.x, num + (float)segmentWallObject.Height * wall.StepHeight * 0.5f, vector5.z);
			widgetVisual.Transform.localScale = widgetVisualData.Scale * num2;
		}
	}

	private MoveWallWidget CreateWidget(int playerIndex)
	{
		WidgetProfile widgetMoveWalls = Settings.Get<Widgets>().WidgetMoveWalls;
		WidgetVisualData widgetVisualData = widgetMoveWalls.WidgetVisuals[0];
		Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
		MoveWallWidget moveWallWidget = WidgetManager.Instance.CreateWidget<MoveWallWidget>(playerIndex, widgetMoveWalls.GUID, "MoveWall");
		moveWallWidget.Transform.localScale = widgetVisualData.Scale;
		moveWallWidget.Transform.localEulerAngles = widgetVisualData.RotationEuler;
		Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
			.BuildNew();
		Texture2D texture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
		if (texture != null)
		{
			material.mainTexture = texture;
		}
		moveWallWidget.MeshRenderer.material = material;
		moveWallWidget.MeshFilter.mesh = mesh;
		moveWallWidget.AddCollider();
		return moveWallWidget;
	}
}
