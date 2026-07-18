using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateAngleWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetAngleCurve.GUID);
		if (widgets == null)
		{
			return;
		}
		ulong gUID = Settings.Get<Widgets>().WidgetRightAngle.GUID;
		List<WidgetVisual> widgets2 = WidgetManager.Instance.GetWidgets(player.PlayerIndex, gUID);
		int num = 0;
		UIFloatingText uIFloatingText = UI.Get<UIFloatingText>(player.PlayerIndex);
		FloatingText floatingText = Settings.Get<FloatingText>();
		foreach (NodeAngleWidget item in widgets)
		{
			Vector3 lookAt = item.LookAt;
			int signedAngle = item.SignedAngle;
			int num2 = Mathf.Abs(signedAngle);
			FloatingTextBackplates backplate = floatingText.GetBackplate((num2 % 90 == 0) ? floatingText.BackplateRightAngle : floatingText.BackplateOtherAngle);
			float value = (float)num2 / 360f;
			if ((float)num2 > 0f)
			{
				Vector3 vector = item.Position - 1.1f * item.Direction;
				vector = MathService.RotatePointAroundPivot(vector, item.Position, new Vector3(0f, (item.FlipTextAngle ? (-1f) : 1f) * (float)signedAngle / 2f, 0f));
				UIFloatingTextItem uIFloatingTextItem = uIFloatingText.ShowAtWorldPosition(floatingText.ProfileAngleWidgetText, FormatService.GetAngle(num2), vector);
				if (backplate != null)
				{
					uIFloatingTextItem.SetBackplateImage(AssetManager.Instance.GetSprite(backplate.SpriteGUID), backplate.SpriteColor, Vector2.one * backplate.SpriteSize);
				}
				item.TextID = uIFloatingTextItem.ItemID;
				if (lookAt != Vector3.zero)
				{
					item.Transform.rotation = Quaternion.LookRotation(lookAt);
				}
				item.Transform.localPosition = item.Position + new Vector3(0f, 0.1f, 0f);
				if ((float)num2 == 90f)
				{
					WidgetVisualData widgetVisualData = Settings.Get<Widgets>().WidgetRightAngle.WidgetVisuals[0];
					WidgetVisual widgetVisual = ((widgets2 == null || num >= widgets2.Count) ? WidgetManager.Instance.CreateWidget(player.PlayerIndex, gUID, "RightAngleWidget") : widgets2[num]);
					Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
					Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
						.BuildNew();
					material.mainTexture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
					material.color = widgetVisualData.Color;
					widgetVisual.MeshFilter.mesh = mesh;
					widgetVisual.MeshRenderer.material = material;
					widgetVisual.Transform.position = item.Position;
					if (item.IsCurveWidget)
					{
						widgetVisual.Transform.localEulerAngles = new Vector3(90f, item.RightAngleRotation, 0f);
					}
					else
					{
						Vector3 position = player.SegmentInPlacement.NodeA.Position;
						Vector3 position2 = player.SegmentInPlacement.NodeB.Position;
						Vector3 normalized = (position - position2).normalized;
						if (item.IsSegmentWidget)
						{
							normalized = (position2 - position).normalized;
						}
						Vector3 position3 = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).MainCameraTransform.transform.position;
						bool pointsVisibilityStatus = GetPointsVisibilityStatus(position3, position, position2);
						Vector3 vector2 = (pointsVisibilityStatus ? new Vector3(1f, 0f, -1f) : new Vector3(-1f, 0f, -1f));
						if (item.IsSegmentWidget)
						{
							vector2 = (pointsVisibilityStatus ? new Vector3(-1f, 0f, -1f) : new Vector3(1f, 0f, -1f));
						}
						widgetVisual.Transform.localEulerAngles = new Vector3(90f, 45f + Vector3.SignedAngle(vector2, normalized, Vector3.up), 0f);
					}
					widgetVisual.Transform.localScale = widgetVisualData.Scale;
					num++;
				}
				else if (widgets2 != null && num < widgets2.Count)
				{
					WidgetManager.Instance.DestroyWidget(player.PlayerIndex, gUID, num);
					widgets2.RemoveAt(num);
				}
			}
			else if (widgets2 != null && num < widgets2.Count)
			{
				WidgetManager.Instance.DestroyWidget(player.PlayerIndex, gUID, num);
				widgets2.RemoveAt(num);
			}
			item.MeshRenderer.material.SetFloat("_Frac", value);
		}
	}

	private bool GetPointsVisibilityStatus(Vector3 cameraPosition, Vector3 pointAPosition, Vector3 pointBPosition)
	{
		float z = pointBPosition.x - pointAPosition.x;
		float num = pointBPosition.z - pointAPosition.z;
		return Vector3.Dot(new Vector3(0f - num, 0f, z), cameraPosition - (pointAPosition + pointBPosition) / 2f) > 0f;
	}
}
