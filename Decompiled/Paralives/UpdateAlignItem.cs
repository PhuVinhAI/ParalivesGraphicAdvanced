using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateAlignItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		if (player.ItemInResize != null)
		{
			return;
		}
		if (itemInPlacement == null || player.ItemAlignmentLines.Count + player.ItemSnapLines.Count == 0 || InputManager.Alt)
		{
			AlignmentLineService.HideAlignmentLine(player.PlayerIndex, 0);
			AlignmentLineService.HideAlignmentLine(player.PlayerIndex, 1);
			return;
		}
		ItemObjectRoot item = itemInPlacement.Item;
		Items items = Settings.Get<Items>();
		SnappingAndAlignment snappingAndAlignment = Settings.Get<SnappingAndAlignment>();
		bool isWallItem = item.IsWallItem;
		if (!isWallItem && player.ItemInRotation != null && player.ItemInRotation.DidRotate)
		{
			AlignmentLineService.HideAlignmentLine(player.PlayerIndex, 0);
			AlignmentLineService.HideAlignmentLine(player.PlayerIndex, 1);
		}
		else
		{
			if (itemInPlacement.Item.ChairSlotPlacedOn != 0L || itemInPlacement.Item.PlacementSlotPlacedOn != 0L)
			{
				return;
			}
			ItemPlacementProfile snapProfile = items.GetItemByGUID(item.CatalogueGUID).GetSnapProfile();
			if (!snapProfile.IsEnabled())
			{
				return;
			}
			ItemCubeTransform cubeTransform = item.CubeTransform;
			Quaternion rotation = item.transform.rotation;
			Vector3 localPosition = cubeTransform.LocalPosition;
			Vector3 halfA = new Vector3(cubeTransform.FinalSize.x * 0.5f, 0f, 0f);
			Vector3 halfB = new Vector3(0f, isWallItem ? (cubeTransform.FinalSize.y * 0.5f) : 0f, isWallItem ? 0f : (cubeTransform.FinalSize.z * 0.5f));
			(Vector3, Vector3, Vector3, Vector3) points = GetPoints(cubeTransform.LocalPosition, halfA, halfB);
			Vector3 item2 = points.Item1;
			Vector3 item3 = points.Item2;
			Vector3 item4 = points.Item3;
			Vector3 item5 = points.Item4;
			float3 float5 = MathService.RotatePointAroundPivot(item2, cubeTransform.LocalPosition, rotation);
			float3 float6 = MathService.RotatePointAroundPivot(item3, cubeTransform.LocalPosition, rotation);
			float3 float7 = MathService.RotatePointAroundPivot(item4, cubeTransform.LocalPosition, rotation);
			MathService.RotatePointAroundPivot(item5, cubeTransform.LocalPosition, rotation);
			Vector3 vector = (item3 + item5) * 0.5f;
			Vector3 vector2 = (item2 + item3) * 0.5f;
			Vector3 vector3 = (item2 + item4) * 0.5f;
			Vector3 vector4 = (item4 + item5) * 0.5f;
			float3 dir = float5 - float7;
			float3 dir2 = float5 - float6;
			float num = float.PositiveInfinity;
			float num2 = float.PositiveInfinity;
			ItemAlignmentLine itemAlignmentLine = new ItemAlignmentLine
			{
				Direction = Vector3.zero
			};
			ItemAlignmentLine itemAlignmentLine2 = new ItemAlignmentLine
			{
				Direction = Vector3.zero
			};
			Vector3 vector5 = default(Vector3);
			Vector3 vector6 = default(Vector3);
			foreach (ItemSnapLine itemSnapLine in player.ItemSnapLines)
			{
				Vector3 vector7 = itemSnapLine.EndPoint - itemSnapLine.StartPoint;
				bool flag = MathService.AreDirectionsParralel(dir, vector7);
				bool flag2 = MathService.AreDirectionsParralel(dir2, vector7);
				if (!flag && !flag2)
				{
					continue;
				}
				float num3 = 0f;
				Vector3 zero = Vector3.zero;
				Vector3 zero2 = Vector3.zero;
				zero2 = ((!flag) ? ((Vector3)float7) : ((Vector3)float6));
				(bool, float3) isOnSegmentAndClosestPointOnSegment = MathService.GetIsOnSegmentAndClosestPointOnSegment(float5, itemSnapLine.StartPoint, itemSnapLine.EndPoint);
				float num4 = Vector3.Distance(float5, isOnSegmentAndClosestPointOnSegment.Item2);
				(bool, float3) isOnSegmentAndClosestPointOnSegment2 = MathService.GetIsOnSegmentAndClosestPointOnSegment(zero2, itemSnapLine.StartPoint, itemSnapLine.EndPoint);
				float num5 = Vector3.Distance(zero2, isOnSegmentAndClosestPointOnSegment2.Item2);
				if (num4 < num5)
				{
					zero = isOnSegmentAndClosestPointOnSegment.Item2;
					num3 = num4;
				}
				else
				{
					zero = isOnSegmentAndClosestPointOnSegment2.Item2;
					num3 = num5;
				}
				float num6 = ((itemSnapLine.Segment == null) ? snappingAndAlignment.SnapDistanceWithOtherItems : snappingAndAlignment.SnapDistanceWithWalls);
				if (!(num3 > num6))
				{
					if (flag && num3 < num)
					{
						num = num3;
						vector5 = zero;
					}
					if (flag2 && num3 < num2)
					{
						num2 = num3;
						vector6 = zero;
					}
				}
			}
			foreach (ItemAlignmentLine itemAlignmentLine3 in player.ItemAlignmentLines)
			{
				bool flag3 = MathService.AreDirectionsParralel(dir, itemAlignmentLine3.Direction);
				bool flag4 = MathService.AreDirectionsParralel(dir2, itemAlignmentLine3.Direction);
				if (!flag3 && !flag4)
				{
					continue;
				}
				float num7 = float.PositiveInfinity;
				Vector3 zero3 = Vector3.zero;
				if (itemAlignmentLine3.AlignmentPosition == AlignmentPositions.Middle)
				{
					Vector3 localPosition2 = cubeTransform.LocalPosition;
					if (!isWallItem)
					{
						localPosition2[(!isWallItem) ? 1 : 2] = itemAlignmentLine3.StartPoint[(!isWallItem) ? 1 : 2];
					}
					zero3 = MathService.GetClosestPointOnInfiniteLine(itemAlignmentLine3.StartPoint, itemAlignmentLine3.Direction, localPosition2);
					num7 = Vector3.Distance(localPosition2, zero3);
				}
				else
				{
					float3 float8 = float5;
					Vector3 zero4 = Vector3.zero;
					zero4 = ((!flag3) ? ((Vector3)float7) : ((Vector3)float6));
					if (!isWallItem)
					{
						float8.y = itemAlignmentLine3.StartPoint.y;
						zero4.y = itemAlignmentLine3.StartPoint.y;
					}
					float3 closestPointOnInfiniteLine = MathService.GetClosestPointOnInfiniteLine(itemAlignmentLine3.StartPoint, itemAlignmentLine3.Direction, float8);
					float num8 = Vector3.Distance(float8, closestPointOnInfiniteLine);
					float3 closestPointOnInfiniteLine2 = MathService.GetClosestPointOnInfiniteLine(itemAlignmentLine3.StartPoint, itemAlignmentLine3.Direction, zero4);
					float num9 = Vector3.Distance(zero4, closestPointOnInfiniteLine2);
					if (num8 < num9)
					{
						zero3 = closestPointOnInfiniteLine;
						num7 = num8;
					}
					else
					{
						zero3 = closestPointOnInfiniteLine2;
						num7 = num9;
					}
				}
				num7 = Mathf.Round(num7 * 1000f) * 0.001f;
				if (!(num7 > snappingAndAlignment.AlignmentDistance))
				{
					if (flag3 && (num7 < num || (num7 <= num && itemAlignmentLine3.AlignmentPosition == AlignmentPositions.Middle)))
					{
						itemAlignmentLine = itemAlignmentLine3;
						num = num7;
						vector5 = zero3;
					}
					if (flag4 && (num7 < num2 || (num7 <= num2 && itemAlignmentLine3.AlignmentPosition == AlignmentPositions.Middle)))
					{
						itemAlignmentLine2 = itemAlignmentLine3;
						num2 = num7;
						vector6 = zero3;
					}
				}
			}
			float3 float9 = MathService.RotatePointAroundPivot(localPosition, Vector3.zero, Quaternion.Inverse(rotation));
			if (num != float.PositiveInfinity)
			{
				Vector3 vector8 = MathService.RotatePointAroundPivot(vector5, Vector3.zero, Quaternion.Inverse(rotation));
				if (itemAlignmentLine.AlignmentPosition == AlignmentPositions.Middle)
				{
					float9.x = vector8.x;
				}
				else
				{
					Vector3 b = vector8 + (vector - localPosition);
					Vector3 b2 = vector8 + (vector3 - localPosition);
					if (Vector3.Distance(float9, b) < Vector3.Distance(float9, b2))
					{
						if (!snapProfile.AxisNegative.x)
						{
							num = float.PositiveInfinity;
						}
						float9.x = b.x;
					}
					else
					{
						if (!snapProfile.AxisPositive.x)
						{
							num = float.PositiveInfinity;
						}
						float9.x = b2.x;
					}
				}
				if (!itemAlignmentLine.Direction.Equals(Vector3.zero))
				{
					AlignmentLineService.DrawAligmentLine(player.PlayerIndex, itemAlignmentLine, 0, isWallItem);
				}
			}
			else
			{
				AlignmentLineService.HideAlignmentLine(player.PlayerIndex, 0);
			}
			if (num2 != float.PositiveInfinity)
			{
				Vector3 vector9 = MathService.RotatePointAroundPivot(vector6, Vector3.zero, Quaternion.Inverse(rotation));
				if (itemAlignmentLine2.AlignmentPosition == AlignmentPositions.Middle)
				{
					float9[isWallItem ? 1 : 2] = vector9[isWallItem ? 1 : 2];
				}
				else
				{
					Vector3 b3 = vector9 + (vector2 - localPosition);
					Vector3 b4 = vector9 + (vector4 - localPosition);
					if (Vector3.Distance(float9, b3) < Vector3.Distance(float9, b4))
					{
						if (!snapProfile.AxisNegative[isWallItem ? 1 : 2])
						{
							num2 = float.PositiveInfinity;
						}
						float9[isWallItem ? 1 : 2] = b3[isWallItem ? 1 : 2];
					}
					else
					{
						if (!snapProfile.AxisPositive[isWallItem ? 1 : 2])
						{
							num2 = float.PositiveInfinity;
						}
						float9[isWallItem ? 1 : 2] = b4[isWallItem ? 1 : 2];
					}
				}
				if (!itemAlignmentLine2.Direction.Equals(Vector3.zero))
				{
					AlignmentLineService.DrawAligmentLine(player.PlayerIndex, itemAlignmentLine2, 1, isWallItem);
				}
			}
			else
			{
				AlignmentLineService.HideAlignmentLine(player.PlayerIndex, 1);
			}
			if (num != float.PositiveInfinity || num2 != float.PositiveInfinity)
			{
				cubeTransform.LocalPosition = MathService.RotatePointAroundPivot(float9, Vector3.zero, rotation);
			}
		}
	}

	private (Vector3, Vector3, Vector3, Vector3) GetPoints(Vector3 center, Vector3 halfA, Vector3 halfB)
	{
		Vector3 item = center - halfA + halfB;
		Vector3 item2 = center + halfA + halfB;
		Vector3 item3 = center - halfA - halfB;
		Vector3 item4 = center + halfA - halfB;
		return (item, item2, item3, item4);
	}
}
