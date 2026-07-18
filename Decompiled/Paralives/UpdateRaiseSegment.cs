using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateRaiseSegment : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Pressed)
		{
			SegmentRaisePreviewWidget segmentRaisePreviewWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentRaisePreview.GUID) as SegmentRaisePreviewWidget;
			if (!(segmentRaisePreviewWidget == null) && !(segmentRaisePreviewWidget.SegmentToRaise == null))
			{
				SegmentWallObject segmentWallObject = segmentRaisePreviewWidget.SegmentToRaise as SegmentWallObject;
				Wall wall = Settings.Get<Wall>();
				Vector3 positionA = segmentRaisePreviewWidget.PositionA;
				Vector3 positionB = segmentRaisePreviewWidget.PositionB;
				positionA.y = (positionB.y = (float)WallHeightManager.Instance.GetFloorHeight(segmentWallObject.LotPlacedOnGUID, segmentWallObject.Cluster, segmentWallObject.Layer) * wall.StepHeight);
				Vector3 vector = Vector3.Lerp(positionA, positionB, 0.5f);
				Vector3 forward = Camera.main.transform.forward;
				forward.y = 0f;
				Plane plane = new Plane(forward, segmentRaisePreviewWidget.PlanePosition);
				Vector3 up = Vector3.up;
				float3 planePosition = PlaneCastService.GetPlanePosition(plane);
				Vector3 vector2 = (Vector3)MathService.GetClosestPointOnInfiniteLine(segmentRaisePreviewWidget.PlanePosition, up, planePosition) - new Vector3(0f, segmentRaisePreviewWidget.PlanePosition.y - vector.y, 0f);
				float num = (float)segmentWallObject.Thickness * wall.ThicknessUnits;
				float value = Mathf.Round((vector2.y - positionA.y) / wall.StepHeight) + (float)segmentWallObject.Height;
				int num2 = wall.MinHeightSteps + segmentRaisePreviewWidget.HeightMinimum;
				value = Mathf.Clamp(value, num2, wall.MaxHeightSteps);
				float num3 = value * wall.StepHeight;
				Settings.Get<Audio>().BuildMode.AudioWidgetRaiseSegment.Play(new AudioUserActionData
				{
					Float = num3
				});
				segmentRaisePreviewWidget.Transform.localScale = new Vector3(Vector3.Distance(positionA, positionB) + 0.01f, num3, num + 0.01f);
				segmentRaisePreviewWidget.Transform.rotation = Quaternion.LookRotation(positionB - positionA, new Vector3(0f, 1f, 0f)) * Quaternion.Euler(0f, 90f, 0f);
				segmentRaisePreviewWidget.Transform.localPosition = vector + new Vector3(0f, num3 / 2f, 0f);
				segmentRaisePreviewWidget.Difference = (int)value - segmentWallObject.Height;
			}
		}
	}
}
