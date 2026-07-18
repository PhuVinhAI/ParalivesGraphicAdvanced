using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateMeasuringLine : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!player.PlayerActionsAreAllowed || player.State != GameStates.PlaceSegment || player.CatalogueOpened)
		{
			return;
		}
		UIFloatingText uIFloatingText = UI.Get<UIFloatingText>(player.PlayerIndex);
		Wall wall = Settings.Get<Wall>();
		Settings.Get<NodeSegment>();
		WidgetProfile widgetMeasuringLine = Settings.Get<Widgets>().WidgetMeasuringLine;
		MeasuringLineWidget measuringLineWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetMeasuringLine.GUID) as MeasuringLineWidget;
		if (measuringLineWidget == null || measuringLineWidget.Segment == null)
		{
			return;
		}
		SegmentObject segment = measuringLineWidget.Segment;
		Vector3 position = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).MainCameraTransform.transform.position;
		bool isCurved = segment.IsCurved;
		List<Vector3> segmentPoints = segment.SegmentPoints;
		if (segmentPoints.Count < 2)
		{
			return;
		}
		List<Vector3> list = new List<Vector3>();
		float y = (float)WallHeightManager.Instance.GetFloorHeight(segment.LotPlacedOnGUID, segment.Cluster, segment.Layer) * Settings.Get<Wall>().StepHeight;
		float num = 0f;
		Vector3 vector = segmentPoints[0] + new Vector3(0f, y, 0f);
		Vector3 vector2 = segmentPoints[segmentPoints.Count - 1] + new Vector3(0f, y, 0f);
		Vector3 vector3 = Vector3.zero;
		Vector3 vector4 = Vector3.zero;
		for (int i = 0; i < segmentPoints.Count; i++)
		{
			if (i < segmentPoints.Count - 1)
			{
				num += Vector3.Distance(segmentPoints[i], segmentPoints[i + 1]);
			}
			list.Add(segmentPoints[i] + new Vector3(0f, 0.011f, 0f));
		}
		bool flag = true;
		Vector3 zero = Vector3.zero;
		if (isCurved)
		{
			Vector3 position2 = segment.NodeA.transform.position;
			Vector3 position3 = segment.NodeB.transform.position;
			Vector3 vector5 = segment.CurveControlPoint + position2;
			vector3 = (position2 + vector5) / 2f;
			vector4 = (position3 + vector5) / 2f;
			flag = Mathf.Sign((position3.x - position2.x) * (vector5.z - position2.z) - (position3.z - position2.z) * (vector5.x - position2.x)) < 0f;
			zero = MathService.GetQuadraticPointAt(position2, vector5, position3, 0.5f);
		}
		else
		{
			flag = GetPointsVisibilityStatus(position, vector, vector2);
			zero = Vector3.Lerp(vector, vector2, 0.5f);
		}
		Vector3 worldPosition = Vector3.zero;
		uIFloatingText.HideItemByID(measuringLineWidget.TextID);
		Widgets widgets = Settings.Get<Widgets>();
		Vector3 localPosition = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgets.WidgetNodeCursor.GUID).transform.localPosition;
		if (num > 0f)
		{
			Vector3 position4 = (isCurved ? vector3 : vector);
			Vector3 position5 = (isCurved ? vector4 : vector2);
			Vector3 vector6 = PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera.WorldToScreenPoint(position4);
			Vector3 vector7 = PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera.WorldToScreenPoint(position5);
			float num2 = Vector3.SignedAngle(vector6 - vector7, Vector3.right, Vector3.up);
			if (vector.x != vector2.x || vector.z != vector2.z)
			{
				worldPosition = zero - 1f * (flag ? (-1f) : 1f) * Vector3.Normalize(Vector3.Cross(vector2 - vector, Vector3.up));
			}
			FloatingText floatingText = Settings.Get<FloatingText>();
			string text = ((num == 0f) ? "" : MeasurementUnitService.FormatLength(num));
			UIFloatingTextItem uIFloatingTextItem = uIFloatingText.ShowAtWorldPosition(floatingText.ProfileMeasuringLine, text, worldPosition);
			measuringLineWidget.TextID = uIFloatingTextItem.ItemID;
			if (num2 < -90f || num2 > 90f)
			{
				num2 += 180f;
			}
			uIFloatingTextItem.SetZRotation(num2);
		}
		measuringLineWidget.LastLength = num;
		if (segment.SegmentType == SegmentTypes.LotPerimeter)
		{
			Settings.Get<Audio>().BuildMode.AudioWallPlaceLot.Play(new AudioUserActionData
			{
				Float = num
			});
			return;
		}
		WidgetProfile widgetMeasurineLinePoint = widgets.WidgetMeasurineLinePoint;
		List<WidgetVisual> list2 = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetMeasurineLinePoint.GUID);
		if (list2 == null)
		{
			WidgetVisualData widgetVisualData = widgetMeasurineLinePoint.WidgetVisuals[0];
			WidgetVisual item = WidgetManager.Instance.CreateWidget(player.PlayerIndex, widgetMeasurineLinePoint.GUID, "WallPointA");
			WidgetVisual item2 = WidgetManager.Instance.CreateWidget(player.PlayerIndex, widgetMeasurineLinePoint.GUID, "WallPointB");
			list2 = new List<WidgetVisual> { item, item2 };
			foreach (WidgetVisual item3 in list2)
			{
				item3.Transform.rotation = Quaternion.Euler(widgetVisualData.RotationEuler);
				item3.Transform.localScale = widgetVisualData.Scale;
				Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
					.BuildNew();
				Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
				item3.MeshRenderer.material = material;
				item3.MeshFilter.mesh = mesh;
			}
		}
		MeshFilter meshFilter = measuringLineWidget.MeshFilter;
		Mesh mesh2 = ((segment.SegmentType != SegmentTypes.Wall) ? CreateMesh(list, !flag, 0.1f, measuringLineWidget, segment, list2.ToArray(), localPosition.y) : CreateMesh(list, !flag, (float)(segment as SegmentWallObject).Thickness * wall.ThicknessUnits, measuringLineWidget, segment, list2.ToArray(), localPosition.y));
		if (meshFilter.mesh != null)
		{
			Object.Destroy(meshFilter.mesh);
		}
		meshFilter.mesh = mesh2;
		if (player.CurrentWallHeightType == WallHeightType.Fence)
		{
			Settings.Get<Audio>().BuildMode.AudioStructureFenceStretcht.Play(new AudioUserActionData
			{
				Float = num
			});
		}
		else if (player.CurrentWallHeightType == WallHeightType.HalfWall)
		{
			Settings.Get<Audio>().BuildMode.AudioWallPlaceHalf.Play(new AudioUserActionData
			{
				Float = num
			});
		}
		else if (player.CurrentWallHeightType == WallHeightType.SeparatorWall)
		{
			Settings.Get<Audio>().BuildMode.AudioWallPlaceSeparator.Play(new AudioUserActionData
			{
				Float = num
			});
		}
		else if (!isCurved)
		{
			Settings.Get<Audio>().BuildMode.AudioWallStretcht.Play(new AudioUserActionData
			{
				Float = num
			});
		}
	}

	private bool GetPointsVisibilityStatus(Vector3 cameraPosition, Vector3 pointAPosition, Vector3 pointBPosition)
	{
		float z = pointBPosition.x - pointAPosition.x;
		float num = pointBPosition.z - pointAPosition.z;
		return Vector3.Dot(new Vector3(0f - num, 0f, z), cameraPosition - (pointAPosition + pointBPosition) / 2f) > 0f;
	}

	private Mesh CreateMesh(List<Vector3> segmentPoints, bool onSideA, float wallThickness, MeasuringLineWidget widget, SegmentObject segment, WidgetVisual[] pointWidgets, float cursorHeight)
	{
		NodeSegment nodeSegment = Settings.Get<NodeSegment>();
		float measuringLineThickness = nodeSegment.MeasuringLineThickness;
		float num = wallThickness * 0.5f + nodeSegment.MeasuringLineOffsetFromWall;
		if (!onSideA)
		{
			num *= -1f;
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		for (int i = 0; i < segmentPoints.Count; i++)
		{
			Vector3 vector = segmentPoints[i];
			Vector3 zero = Vector3.zero;
			if (i == 0)
			{
				zero = segmentPoints[i + 1] - segmentPoints[i];
			}
			else if (i == segmentPoints.Count - 1)
			{
				zero = segmentPoints[i] - segmentPoints[i - 1];
			}
			else
			{
				Vector3 vector2 = Vector3.Normalize(segmentPoints[i] - segmentPoints[i - 1]);
				Vector3 vector3 = Vector3.Normalize(segmentPoints[i + 1] - segmentPoints[i]);
				zero = (vector2 + vector3) * 0.5f;
			}
			Vector3 normalized = new Vector3(zero.z, 0f, 0f - zero.x).normalized;
			Vector3 vector4 = normalized * measuringLineThickness * 0.5f;
			Vector3 vector5 = normalized * num;
			Vector3 vector6 = new Vector3(0f, cursorHeight, 0f);
			Vector3 item = vector + vector4 + vector5 + vector6;
			Vector3 item2 = vector - vector4 + vector5 + vector6;
			list.Add(item);
			list2.Add(item2);
			float num2 = (onSideA ? 1f : (-1f));
			if (i == 0)
			{
				pointWidgets[0].Transform.localPosition = segment.NodeA.transform.position + num2 * vector4 + vector5 + new Vector3(0f, 0.01f + cursorHeight, 0f);
			}
			else if (i == segmentPoints.Count - 1)
			{
				pointWidgets[1].Transform.localPosition = segment.NodeB.transform.position + num2 * vector4 + vector5 + new Vector3(0f, 0.01f + cursorHeight, 0f);
			}
		}
		List<Vector3> list3 = new List<Vector3>();
		List<Vector2> list4 = new List<Vector2>();
		List<int> list5 = new List<int>();
		float num3 = 0f;
		for (int j = 0; j < segmentPoints.Count - 1; j++)
		{
			Vector3 vector7 = list[j];
			Vector3 vector8 = list[j + 1];
			Vector3 vector9 = list2[j];
			Vector3 vector10 = list2[j + 1];
			list3.Add(vector7);
			list3.Add(vector8);
			list3.Add(vector9);
			list3.Add(vector10);
			float num4 = Vector3.Distance(Vector3.Lerp(vector7, vector9, 0.5f), Vector3.Lerp(vector8, vector10, 0.5f));
			num4 *= nodeSegment.NumberOfDashPerUnit;
			list4.Add(new Vector2(0f, num3));
			list4.Add(new Vector2(0f, num3 + num4));
			list4.Add(new Vector2(1f, num3));
			list4.Add(new Vector2(1f, num3 + num4));
			num3 += num4;
			int num5 = j * 4;
			list5.Add(num5);
			list5.Add(num5 + 2);
			list5.Add(num5 + 1);
			list5.Add(num5 + 3);
			list5.Add(num5 + 1);
			list5.Add(num5 + 2);
		}
		Object.Destroy(widget.LineMesh);
		widget.LineMesh = new Mesh();
		widget.LineMesh.vertices = list3.ToArray();
		widget.LineMesh.triangles = list5.ToArray();
		widget.LineMesh.uv = list4.ToArray();
		widget.LineMesh.RecalculateNormals();
		return widget.LineMesh;
	}
}
