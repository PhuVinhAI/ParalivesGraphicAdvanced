using Setting;
using UnityEngine;

public class UpdateSpotLightRangeWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (ItemManager.Instance.ItemInEditionRoot == null || ItemManager.Instance.ItemInEdition == null || ItemManager.Instance.ItemInEdition.GetComponent<ItemObjectLight>() == null)
		{
			return;
		}
		SpotLightRangeWidget spotLightRangeWidget = (SpotLightRangeWidget)WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetSpotLightRadius.GUID);
		if (spotLightRangeWidget == null)
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		if (hybridPlayer.ButtonConfirm.Up && (spotLightRangeWidget.IsChangingRange || spotLightRangeWidget.IsChangingAngle))
		{
			spotLightRangeWidget.IsChangingRange = false;
			spotLightRangeWidget.IsChangingAngle = false;
			spotLightRangeWidget.ResetSelected();
		}
		if (spotLightRangeWidget.IsChangingRange)
		{
			Vector3 vector = spotLightRangeWidget.PlaneNormal;
			if (Mathf.Abs(Vector3.Dot(vector, Camera.main.transform.position - spotLightRangeWidget.transform.position)) < 1f)
			{
				vector = spotLightRangeWidget.PlaneNormalAlternate;
			}
			Plane plane = new Plane(vector, spotLightRangeWidget.transform.position);
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			Vector3 vector2 = Vector3.zero;
			if (plane.Raycast(ray, out var enter))
			{
				vector2 = ray.GetPoint(enter);
			}
			float num = spotLightRangeWidget.StartingRange;
			Vector3 vector3 = MathService.GetClosestPointOnInfiniteLine(spotLightRangeWidget.transform.position, spotLightRangeWidget.TranslationDirection, vector2);
			if (spotLightRangeWidget.StartingPositionOnAxisLine == Vector3.zero)
			{
				spotLightRangeWidget.StartingPositionOnAxisLine = vector3;
			}
			else
			{
				float num2 = Vector3.Distance(spotLightRangeWidget.transform.position, vector3);
				float num3 = Vector3.Distance(spotLightRangeWidget.transform.position, spotLightRangeWidget.StartingPositionOnAxisLine);
				float value = num2 / num3;
				num *= MathExtensions.RoundDecimal(value, 2);
			}
			spotLightRangeWidget.Light.Range = num;
		}
		else if (spotLightRangeWidget.IsChangingAngle)
		{
			Vector3 vector4 = spotLightRangeWidget.PlaneNormal;
			if (Mathf.Abs(Vector3.Dot(vector4, Camera.main.transform.position - spotLightRangeWidget.CenterWidget.transform.position)) < 1f)
			{
				vector4 = spotLightRangeWidget.PlaneNormalAlternate;
			}
			Plane plane2 = new Plane(vector4, spotLightRangeWidget.transform.position);
			Ray ray2 = Camera.main.ScreenPointToRay(Input.mousePosition);
			Vector3 vector5 = Vector3.zero;
			if (plane2.Raycast(ray2, out var enter2))
			{
				vector5 = ray2.GetPoint(enter2);
			}
			float num4 = spotLightRangeWidget.StartingAngle;
			Vector3 vector6 = MathService.GetClosestPointOnInfiniteLine(spotLightRangeWidget.CenterWidget.transform.position, spotLightRangeWidget.TranslationDirection, vector5);
			if (spotLightRangeWidget.StartingPositionOnAxisLine == Vector3.zero)
			{
				spotLightRangeWidget.StartingPositionOnAxisLine = vector6;
			}
			else
			{
				float num5 = Vector3.Distance(spotLightRangeWidget.CenterWidget.transform.position, vector6);
				float num6 = Vector3.Distance(spotLightRangeWidget.CenterWidget.transform.position, spotLightRangeWidget.StartingPositionOnAxisLine);
				float value2 = num5 / num6;
				num4 *= MathExtensions.RoundDecimal(value2, 2);
			}
			if (num4 > 179f)
			{
				num4 = 179f;
			}
			spotLightRangeWidget.Light.Angle = num4;
		}
		else
		{
			GameObject item = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(player.PlayerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true).gameObject;
			if (item != null)
			{
				LightRadiusWidgetPart component = item.GetComponent<LightRadiusWidgetPart>();
				if (component != null && hybridPlayer.ButtonConfirm.Down)
				{
					component.OnClick();
				}
			}
		}
		if (spotLightRangeWidget.Light.Range != spotLightRangeWidget.CurrentRange || spotLightRangeWidget.Light.Angle != spotLightRangeWidget.CurrentAngle)
		{
			spotLightRangeWidget.CurrentRange = spotLightRangeWidget.Light.Range;
			spotLightRangeWidget.CurrentAngle = spotLightRangeWidget.Light.Angle;
			spotLightRangeWidget.UpdateVisual();
		}
		spotLightRangeWidget.transform.position = spotLightRangeWidget.Light.transform.position;
		spotLightRangeWidget.transform.forward = spotLightRangeWidget.Light.transform.forward;
		spotLightRangeWidget.transform.rotation = spotLightRangeWidget.Light.transform.rotation;
	}
}
