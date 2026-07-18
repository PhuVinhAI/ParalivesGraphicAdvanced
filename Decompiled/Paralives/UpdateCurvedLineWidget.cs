using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCurvedLineWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		UIFloatingText uIFloatingText = UI.Get<UIFloatingText>(player.PlayerIndex);
		if (!player.PlayerActionsAreAllowed || player.State != GameStates.PlaceSegment || player.CatalogueOpened || player.SegmentInPlacement == null || !player.SegmentInPlacement.IsCurved)
		{
			return;
		}
		Widgets widgets = Settings.Get<Widgets>();
		FloatingText floatingText = Settings.Get<FloatingText>();
		WidgetVisualData widgetVisualData = widgets.WidgetAngleCurve.WidgetVisuals[0];
		if (WidgetManager.Instance.GetWidget(player.PlayerIndex, widgets.WidgetMeasuringLine.GUID) != null)
		{
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgets.WidgetMeasuringLine.GUID);
		}
		Vector3 localPosition = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgets.WidgetNodeCursor.GUID).transform.localPosition;
		Vector3 position = player.SegmentInPlacement.NodeA.Position;
		position.y = localPosition.y;
		Vector3 position2 = player.SegmentInPlacement.NodeB.Position;
		position2.y = localPosition.y;
		Vector3 vector = player.SegmentInPlacement.CurveControlPoint + position;
		vector.y = localPosition.y;
		int num = 0;
		List<WidgetVisual> widgets2 = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgets.WidgedCurvedWallExtensionLine.GUID);
		if (widgets2 == null)
		{
			return;
		}
		List<WidgetVisual> widgets3 = WidgetManager.Instance.GetWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetMeasurineLinePoint.GUID);
		widgets3[0].Transform.position = position + new Vector3(0f, 0.1f, 0f);
		widgets3[1].Transform.position = position2 + new Vector3(0f, 0.1f, 0f);
		float num2 = Vector3.Angle(vector - position, position2 - position);
		Camera camera = PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera;
		foreach (WidgetVisual item in widgets2)
		{
			Vector3 vector2 = ((num == 0) ? position : position2);
			Vector3 vector3 = vector;
			float num3 = Vector3.Distance(vector2, vector3);
			float num4 = 0.1f;
			float num5 = 0.25f;
			item.Transform.localPosition = Vector3.Lerp(vector2, vector3, 0.5f) + new Vector3(0f, num4 * 0.5f, 0f);
			item.Transform.localScale = new Vector3(num3, num5, 1f);
			if (vector3 - vector2 != Vector3.zero)
			{
				item.Transform.rotation = Quaternion.LookRotation(vector3 - vector2, new Vector3(0f, 1f, 0f)) * Quaternion.Euler(-90f, -90f, 0f);
			}
			item.MeshRenderer.material.SetVector("_Tiling", new Vector4(1f * num3 / num5, 1f, 0f, 0f));
			uIFloatingText.HideItemByID(item.TextID);
			Vector3 localPosition2 = item.Transform.localPosition;
			Vector3 vector4 = ((num == 0) ? (vector3 - vector2) : (vector2 - vector3));
			bool flag = Vector3.SignedAngle((num == 0) ? (position - position2) : (position2 - position), vector4, Vector3.up) < 0f;
			vector4 *= (flag ? (-1f) : 1f);
			localPosition2 += 0.8f * Vector3.Normalize(Vector3.Cross(vector4, Vector3.up));
			UIFloatingTextItem uIFloatingTextItem = uIFloatingText.ShowAtWorldPosition(floatingText.ProfileMeasuringLine, MeasurementUnitService.FormatLength(num3), localPosition2);
			Vector3 vector5 = camera.WorldToScreenPoint(vector3);
			Vector3 vector6 = camera.WorldToScreenPoint(vector2);
			float num6 = Vector3.SignedAngle((vector5 - vector6).normalized, Vector3.right, Vector3.up);
			float num7 = Mathf.Abs(num6);
			float num8 = ((num6 < 0f) ? (-1f) : 1f);
			float zRotation = ((num7 > 90f) ? ((0f - num8) * (180f - num7)) : num6);
			uIFloatingTextItem.SetZRotation(zRotation);
			item.TextID = uIFloatingTextItem.ItemID;
			num++;
		}
		List<WidgetVisual> widgets4 = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgets.WidgetAngleCurve.GUID);
		int num9 = Mathf.RoundToInt(Vector3.SignedAngle(position - vector, position2 - vector, Vector3.up));
		int num10 = Mathf.Abs(num9);
		Settings.Get<Audio>().BuildMode.AudioBuildWallPlaceCurve.Play(new AudioUserActionData
		{
			Float = num10
		});
		foreach (NodeAngleWidget item2 in widgets4)
		{
			if (item2.IsCurveWidget)
			{
				int textID = item2.TextID;
				uIFloatingText.HideItemByID(textID);
				item2.Transform.localScale = widgetVisualData.Scale;
				Vector3 zero = Vector3.zero;
				Vector3 direction = Vector3.Normalize(position - vector);
				zero = ((num10 <= num9) ? (vector - position) : (vector - position2));
				item2.LookAt = zero;
				item2.SignedAngle = num9;
				item2.Position = vector;
				item2.Direction = direction;
				Vector3 to = (position - vector).normalized + (position2 - vector).normalized;
				item2.RightAngleRotation = Vector3.SignedAngle(new Vector3(1f, 0f, -1f), to, Vector3.up);
			}
		}
		bool flag2 = Vector3.Distance(position, vector) == Vector3.Distance(position2, vector);
		ulong profilePerfectCurveText = Settings.Get<FloatingText>().ProfilePerfectCurveText;
		uIFloatingText.HideAllItemsWithProfile(profilePerfectCurveText);
		if ((float)num10 == 90f && flag2)
		{
			Vector3 vector7 = position + (position2 - position) / 2f - vector;
			Vector3 worldPosition = vector + vector7 * 1.5f;
			FloatingTextProfile profile = Settings.Get<FloatingText>().GetProfile(profilePerfectCurveText);
			uIFloatingText.ShowAtWorldPosition(profilePerfectCurveText, profile.DefaultText, worldPosition);
		}
	}
}
