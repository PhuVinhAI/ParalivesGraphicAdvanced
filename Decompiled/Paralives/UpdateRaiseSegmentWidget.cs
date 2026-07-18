using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateRaiseSegmentWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		SegmentWallObject segmentWallObject = ((!(player.SegmentSelected != null)) ? null : ((player.SegmentSelected.SegmentType == SegmentTypes.Wall) ? (player.SegmentSelected as SegmentWallObject) : null));
		bool flag = segmentWallObject != null && segmentWallObject.gameObject.activeInHierarchy;
		WidgetVisual widgetVisual = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetRaiseWalls.GUID);
		bool flag2 = widgetVisual != null;
		if (flag && !flag2)
		{
			widgetVisual = CreateWidget(player.PlayerIndex);
		}
		else if (!flag)
		{
			if (flag2)
			{
				Object.Destroy(widgetVisual.MeshRenderer.material);
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetRaiseWalls.GUID);
			}
			return;
		}
		int cluster = segmentWallObject.Cluster;
		int layer = segmentWallObject.Layer;
		Wall wall = Settings.Get<Wall>();
		float num = (float)WallHeightManager.Instance.GetFloorHeight(segmentWallObject.LotPlacedOnGUID, cluster, layer) * wall.StepHeight;
		Vector3 position = segmentWallObject.NodeA.Position;
		Vector3 position2 = segmentWallObject.NodeB.Position;
		Vector3 a = (position + position2) / 2f;
		if (segmentWallObject.IsCurved)
		{
			Vector3 vector = segmentWallObject.CurveControlPoint + position;
			a = MathService.GetQuadraticPointAt(position, vector, position2, 0.5f);
		}
		WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentRaisePreview.GUID);
		if (widget != null)
		{
			a = widget.Transform.localPosition;
		}
		float z = position2.x - position.x;
		Vector3 forward = Vector3.Normalize(new Vector3(0f - (position2.z - position.z), 0f, z));
		(widgetVisual as RaiseWallWidget).Segment = segmentWallObject;
		WidgetProfile widgetRaiseWalls = Settings.Get<Widgets>().WidgetRaiseWalls;
		WidgetVisualData widgetVisualData = widgetRaiseWalls.WidgetVisuals[0];
		float num2 = 1f;
		if (widgetRaiseWalls.WidgetVisuals[0].IsSameScaleWithZoomLevel)
		{
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
			num2 = Vector3.Distance(a, hybridPlayer.MainCameraTransform.position) / Settings.Get<Widgets>().ReferenceDistanceBetweenCameraAndItemForScale;
		}
		widgetVisual.Transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
		widgetVisual.Transform.localEulerAngles += new Vector3(widgetVisualData.RotationEuler.x, widgetVisualData.RotationEuler.y, widgetVisualData.RotationEuler.z);
		float3 float5 = widgetVisualData.Offset * num2;
		float num3 = 0f;
		if (widget != null)
		{
			num3 = (widget as SegmentRaisePreviewWidget).Difference;
		}
		widgetVisual.transform.localPosition = new Vector3(a.x + float5.x, num + ((float)segmentWallObject.Height + num3) * wall.StepHeight + float5.y, a.z + float5.z);
		widgetVisual.Transform.localScale = widgetVisualData.Scale * num2;
	}

	private RaiseWallWidget CreateWidget(int playerIndex)
	{
		WidgetProfile widgetRaiseWalls = Settings.Get<Widgets>().WidgetRaiseWalls;
		WidgetVisualData widgetVisualData = widgetRaiseWalls.WidgetVisuals[0];
		Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
		RaiseWallWidget raiseWallWidget = WidgetManager.Instance.CreateWidget<RaiseWallWidget>(playerIndex, widgetRaiseWalls.GUID, "RaiseWall");
		raiseWallWidget.Transform.localScale = widgetVisualData.Scale;
		Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
			.BuildNew();
		Texture2D texture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
		if (texture != null)
		{
			material.mainTexture = texture;
		}
		raiseWallWidget.MeshRenderer.material = material;
		raiseWallWidget.MeshFilter.mesh = mesh;
		raiseWallWidget.AddCollider();
		return raiseWallWidget;
	}
}
