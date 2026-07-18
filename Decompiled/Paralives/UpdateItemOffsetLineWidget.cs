using Setting;
using UnityEngine;

public class UpdateItemOffsetLineWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		bool shift = InputManager.Shift;
		WidgetProfile widgetOffsetLineExtension = Settings.Get<Widgets>().WidgetOffsetLineExtension;
		WidgetVisualData widgetVisualData = widgetOffsetLineExtension.WidgetVisuals[0];
		WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetOffsetLineExtension.GUID);
		if (widget == null)
		{
			return;
		}
		Transform transform = widget.transform;
		if (player.ItemInPlacement == null)
		{
			Object.Destroy(widget.MeshRenderer.sharedMaterial);
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetOffsetLineExtension.GUID);
		}
		else if (player.ItemInPlacement.Item.ItemOffset != null)
		{
			Transform transform2 = player.ItemInPlacement.Item.transform;
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Quaternion rotation = transform2.rotation;
			ItemObjectOffset itemOffset = player.ItemInPlacement.Item.ItemOffset;
			if (shift)
			{
				zero = itemOffset.OriginalPosition;
				zero2 = itemOffset.OriginalPosition + rotation * itemOffset.Offset;
			}
			else
			{
				ItemCubeTransform cubeTransform = player.ItemInPlacement.Item.CubeTransform;
				zero = cubeTransform.LocalPosition - rotation * itemOffset.Offset;
				zero2 = cubeTransform.LocalPosition;
			}
			if (Vector3.Lerp(zero, zero2, 0.5f).Equals(transform.localPosition))
			{
				return;
			}
			float num = Vector3.Distance(zero, zero2);
			transform.localPosition = Vector3.Lerp(zero, zero2, 0.5f);
			transform.localScale = new Vector3(num, widgetVisualData.Scale.x, widgetVisualData.Scale.z);
			Vector3 forward = Vector3.Normalize(zero2 - zero);
			if (forward.x == 0f && forward.y == 0f)
			{
				if (zero.y < zero2.y)
				{
					transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
				}
				else
				{
					transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
				}
			}
			else
			{
				Vector3 up = Vector3.up;
				transform.localRotation = Quaternion.LookRotation(forward, up) * Quaternion.Euler(90f, 90f, 0f);
			}
			widget.MeshRenderer.material.SetVector("_Tiling", new Vector4(num / widgetVisualData.Scale.y, 1f, 0f, 0f));
		}
		else
		{
			transform.localScale = Vector3.zero;
		}
	}
}
