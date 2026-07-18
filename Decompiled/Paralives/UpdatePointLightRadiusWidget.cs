using Setting;
using UnityEngine;

public class UpdatePointLightRadiusWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (ItemManager.Instance.ItemInEditionRoot == null || ItemManager.Instance.ItemInEdition == null || ItemManager.Instance.ItemInEdition.GetComponent<ItemObjectLight>() == null)
		{
			return;
		}
		PointLightRangeWidget pointLightRangeWidget = (PointLightRangeWidget)WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetPointLightRadius.GUID);
		if (pointLightRangeWidget == null)
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		ItemManager.Instance.ItemInEdition.GetComponent<ItemObjectLight>();
		if (hybridPlayer.ButtonConfirm.Up && pointLightRangeWidget.IsChangingRange)
		{
			pointLightRangeWidget.IsChangingRange = false;
			pointLightRangeWidget.ResetSelected();
		}
		if (pointLightRangeWidget.IsChangingRange)
		{
			Vector3 vector = pointLightRangeWidget.PlaneNormal;
			if (Mathf.Abs(Vector3.Dot(vector, Camera.main.transform.position - pointLightRangeWidget.transform.position)) < 1f)
			{
				vector = pointLightRangeWidget.PlaneNormalAlternate;
			}
			Plane plane = new Plane(vector, pointLightRangeWidget.transform.position);
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			Vector3 vector2 = Vector3.zero;
			if (plane.Raycast(ray, out var enter))
			{
				vector2 = ray.GetPoint(enter);
			}
			float num = pointLightRangeWidget.StartingRange;
			Vector3 vector3 = MathService.GetClosestPointOnInfiniteLine(pointLightRangeWidget.transform.position, pointLightRangeWidget.TranslationDirection, vector2);
			if (pointLightRangeWidget.StartingPositionOnAxisLine == Vector3.zero)
			{
				pointLightRangeWidget.StartingPositionOnAxisLine = vector3;
			}
			else
			{
				float num2 = Vector3.Distance(pointLightRangeWidget.transform.position, vector3);
				float num3 = Vector3.Distance(pointLightRangeWidget.transform.position, pointLightRangeWidget.StartingPositionOnAxisLine);
				float f = num2 / num3;
				num *= MathExtensions.RoundDecimal(Mathf.Pow(f, 1f), 2);
			}
			pointLightRangeWidget.Light.Range = num;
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
		if (pointLightRangeWidget.Light.Range != pointLightRangeWidget.CurrentRange)
		{
			pointLightRangeWidget.CurrentRange = pointLightRangeWidget.Light.Range;
			pointLightRangeWidget.UpdateVisual();
		}
		pointLightRangeWidget.transform.position = pointLightRangeWidget.Light.transform.position;
	}
}
