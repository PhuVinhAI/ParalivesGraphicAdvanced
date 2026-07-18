using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCreateSegmentCurved : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.SegmentInPlacement == null || Time.unscaledTime - player.SegmentInPlacement.PlacementTime <= 0f || !PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down)
		{
			return;
		}
		if (player.CurrentWallHeightType == WallHeightType.Fence)
		{
			if (InputManager.ControlOrCommand)
			{
				UI.Get<UIFloatingText>(0).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_CannotDrawCurvedFences"), player.CurrentObjectRaycastWorldPosition);
			}
		}
		else
		{
			if ((player.WallPlacementMode == WallPlacementMode.Straight && !InputManager.ControlOrCommand) || (player.WallPlacementMode == WallPlacementMode.Curved && (player.SegmentInPlacement.IsCurved || InputManager.ControlOrCommand)))
			{
				return;
			}
			WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetNodeCursor.GUID);
			if (widget == null || player.NodeCursor.StickToNode != null || player.NodeCursor.StickToSegment != null)
			{
				return;
			}
			float num = 0f;
			List<Vector3> segmentPoints = player.SegmentInPlacement.SegmentPoints;
			for (int i = 0; i < segmentPoints.Count - 1; i++)
			{
				Vector3 a = segmentPoints[i];
				Vector3 b = segmentPoints[i + 1];
				num += Vector3.Distance(a, b);
			}
			NodeSegment nodeSegment = Settings.Get<NodeSegment>();
			if (num < nodeSegment.MinimalLength)
			{
				UI.Get<UIFloatingText>(0).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_WallNotLongEnough"), player.CurrentObjectRaycastWorldPosition);
				return;
			}
			Vector3 position = widget.Transform.position;
			Vector3 curveControlPoint = position - player.SegmentInPlacement.NodeA.transform.position;
			if (!player.SegmentInPlacement.IsCurved)
			{
				player.SegmentInPlacement.PlacementTime = Time.unscaledTime;
				player.SegmentInPlacement.IsCurved = true;
				player.SegmentInPlacement.CurveControlPoint = curveControlPoint;
				CreateWidgets(player.PlayerIndex, position);
				player.NodeAngleSnaps = new List<NodeAngleSnaps>();
			}
		}
	}

	private void CreateWidgets(int playerIndex, Vector3 cursorPosition)
	{
		Widgets widgets = Settings.Get<Widgets>();
		WidgetProfile widgetAngleCurve = widgets.WidgetAngleCurve;
		NodeAngleWidget nodeAngleWidget = WidgetManager.Instance.CreateWidget<NodeAngleWidget>(playerIndex, widgetAngleCurve.GUID, "AngleWidget");
		nodeAngleWidget.Transform.localScale = widgetAngleCurve.WidgetVisuals[0].Scale;
		nodeAngleWidget.Transform.localPosition = cursorPosition + new Vector3(0f, 0.1f, 0f);
		nodeAngleWidget.TextID = -1;
		nodeAngleWidget.IsCurveWidget = true;
		if (widgetAngleCurve.IsVisible)
		{
			HybridReferences instance = HybridReferences.Instance;
			nodeAngleWidget.MeshRenderer.material = new Material(instance.SegmentAngleWidgetMaterial);
			nodeAngleWidget.MeshFilter.mesh = instance.SegmentAngleWidgetMesh;
		}
		WidgetVisualData widgetVisualData = widgets.WidgetNodeCursorExtensionLine.WidgetVisuals[0];
		for (int i = 0; i < 2; i++)
		{
			WidgetVisual widgetVisual = WidgetManager.Instance.CreateWidget(playerIndex, widgets.WidgedCurvedWallExtensionLine.GUID, "CurvedWallExtensionLine_" + i);
			widgetVisual.Transform.rotation = Quaternion.identity;
			widgetVisual.Transform.localScale = Vector3.zero;
			Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
			Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
				.BuildNew();
			material.mainTexture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
			material.color = widgetVisualData.Color;
			widgetVisual.MeshFilter.mesh = mesh;
			widgetVisual.MeshRenderer.material = material;
		}
		WidgetProfile widgetCurvedWallControl = widgets.WidgetCurvedWallControl;
		if (widgetCurvedWallControl.IsVisible)
		{
			WidgetVisualData widgetVisualData2 = widgetCurvedWallControl.WidgetVisuals[0];
			WidgetVisual widgetVisual2 = WidgetManager.Instance.CreateWidget(playerIndex, widgets.WidgetCurvedWallControl.GUID, "CurvedWallControlPoint");
			widgetVisual2.Transform.localPosition = cursorPosition + new Vector3(0f, 0.1f, 0f);
			widgetVisual2.Transform.rotation = Quaternion.Euler(widgetVisualData2.RotationEuler);
			widgetVisual2.Transform.localScale = widgetVisualData2.Scale;
			Material material2 = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData2.ShaderDefiner).WithColor(widgetVisualData2.Color)
				.BuildNew();
			Mesh mesh2 = AssetManager.Instance.GetMesh(widgetVisualData2.MeshGUID);
			widgetVisual2.MeshRenderer.material = material2;
			widgetVisual2.MeshFilter.mesh = mesh2;
		}
	}
}
