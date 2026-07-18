using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateSnapItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		if (itemInPlacement == null || player.ItemSnapLines.Count == 0 || InputManager.Alt || (player.ItemInRotation != null && player.ItemInRotation.DidRotate))
		{
			return;
		}
		ItemObjectRoot item = itemInPlacement.Item;
		ItemCubeTransform cubeTransform = item.CubeTransform;
		Quaternion rotation = item.transform.rotation;
		Items items = Settings.Get<Items>();
		SnappingAndAlignment snappingAndAlignment = Settings.Get<SnappingAndAlignment>();
		Vector3 localPosition = cubeTransform.LocalPosition;
		ItemPlacementProfile snapProfile = items.GetItemByGUID(item.CatalogueGUID).GetSnapProfile();
		if (!snapProfile.IsEnabled() || item.ChairSlotPlacedOn != 0L || item.PlacementSlotPlacedOn != 0L)
		{
			return;
		}
		bool[] array = new bool[4];
		ItemObjectFitToRoomHeight component = item.GetComponent<ItemObjectFitToRoomHeight>();
		if (component != null)
		{
			component.AdjacentWallSnapLine = null;
			item.SegmentSnappedTo = null;
			array = new bool[4]
			{
				component.AdjacentSnapPlus.z,
				component.AdjacentSnapPlus.x,
				component.AdjacentSnapMinus.z,
				component.AdjacentSnapMinus.x
			};
		}
		Vector3 vector = new Vector3(cubeTransform.FinalSize.x * 0.5f, 0f, 0f);
		Vector3 vector2 = new Vector3(0f, 0f, cubeTransform.FinalSize.z * 0.5f);
		Vector3 vector3 = localPosition - vector + vector2;
		Vector3 vector4 = localPosition + vector + vector2;
		Vector3 vector5 = localPosition - vector - vector2;
		Vector3 vector6 = localPosition + vector - vector2;
		float3 float5 = MathService.RotatePointAroundPivot(vector3, localPosition, rotation);
		float3 float6 = MathService.RotatePointAroundPivot(vector4, localPosition, rotation);
		float3 float7 = MathService.RotatePointAroundPivot(vector5, localPosition, rotation);
		float3 float8 = MathService.RotatePointAroundPivot(vector6, localPosition, rotation);
		float num = snappingAndAlignment.SnapDistanceWithOtherItems;
		float num2 = snappingAndAlignment.SnapDistanceWithWalls;
		float num3 = snappingAndAlignment.SnapMaximumAngle;
		_ = Vector3.zero;
		bool flag = false;
		_ = Vector3.zero;
		float num4 = float.PositiveInfinity;
		ItemSnapLine itemSnapLine = new ItemSnapLine();
		List<ItemSnapLine> itemSnapLines = player.ItemSnapLines;
		Vector3 vector7 = Vector3.zero;
		foreach (ItemSnapLine item3 in itemSnapLines)
		{
			if (Mathf.Abs(item3.StartPoint.y - localPosition.y) > 0.1f)
			{
				continue;
			}
			float z = item3.EndPoint.x - item3.StartPoint.x;
			float num5 = item3.EndPoint.z - item3.StartPoint.z;
			if (Vector3.Dot(new Vector3(0f - num5, 0f, z), localPosition - (item3.StartPoint + item3.EndPoint) / 2f) < 0f)
			{
				continue;
			}
			_ = Vector3.zero;
			_ = Vector3.zero;
			Vector3[] array2 = new Vector3[4] { float5, float6, float8, float7 };
			Vector3[] array3 = new Vector3[4] { float6, float8, float7, float5 };
			bool[] array4 = new bool[4]
			{
				snapProfile.AxisPositive.z,
				snapProfile.AxisPositive.x,
				snapProfile.AxisNegative.z,
				snapProfile.AxisNegative.x
			};
			int[] array5 = new int[4] { 1, 0, 1, 0 };
			for (int i = 0; i < array2.Length; i++)
			{
				if (!array4[i])
				{
					continue;
				}
				float num6 = Vector3.Distance(array2[i], array3[i]);
				float num7 = num6 / snappingAndAlignment.SnapPointsInterval;
				Vector3 vector8 = Vector3.Normalize(array3[i] - array2[i]);
				float num8 = Vector3.SignedAngle(item3.StartPoint - item3.EndPoint, array2[i] - array3[i], Vector3.up);
				if (num8 > 180f - snappingAndAlignment.SnapMaximumAngle)
				{
					num8 -= 180f;
				}
				if (num8 < -180f + snappingAndAlignment.SnapMaximumAngle)
				{
					num8 += 180f;
				}
				float num9 = Mathf.Abs(num8);
				if (!(num9 < snappingAndAlignment.SnapMaximumAngle))
				{
					continue;
				}
				float num10 = 0f;
				int num11 = 0;
				for (int j = 0; (float)j <= num7; j++)
				{
					Vector3 vector9 = array2[i] + vector8 * num6 * ((float)j / num7);
					(bool, float3) isOnSegmentAndClosestPointOnSegment = MathService.GetIsOnSegmentAndClosestPointOnSegment(vector9, item3.StartPoint, item3.EndPoint);
					float num12 = Vector3.Distance(isOnSegmentAndClosestPointOnSegment.Item2, vector9);
					if (!isOnSegmentAndClosestPointOnSegment.Equals(item3.StartPoint) && !isOnSegmentAndClosestPointOnSegment.Equals(item3.EndPoint))
					{
						num11++;
					}
					num10 += num12;
				}
				if (num11 <= 1 || !(num10 <= num4))
				{
					continue;
				}
				num4 = num10;
				for (int k = 0; (float)k <= num7; k++)
				{
					Vector3 vector10 = array2[i] + vector8 * num6 * ((float)k / num7);
					Vector3 vector11 = MathService.GetIsOnSegmentAndClosestPointOnSegment(vector10, item3.StartPoint, item3.EndPoint).closestPointOnSegment;
					float num13 = Vector3.Distance(vector11, vector10);
					float num14 = ((item3.Segment == null) ? num : num2);
					if (!(num13 < num14) || !(num9 <= num3))
					{
						continue;
					}
					if (item3.Segment == null)
					{
						num = num13;
					}
					else
					{
						num2 = num13;
					}
					vector7 = vector10;
					_ = vector10 - vector11;
					num3 = num8;
					flag = true;
					_ = array5[i];
					itemSnapLine = item3;
					if (component != null && array[i])
					{
						component.AdjacentWallSnapLine = item3;
						if (item3.Segment != null)
						{
							item.SegmentSnappedTo = item3.Segment;
						}
					}
				}
			}
		}
		bool flag2 = false;
		if (flag)
		{
			float y = 0f - num3;
			if (!player.HasSnap)
			{
				Settings.Get<Audio>().BuildMode.AudioItemAutoPosition.Play();
				player.HasSnap = true;
				player.DefaultSnapRotation = rotation;
				item.transform.rotation = rotation * Quaternion.Euler(0f, y, 0f);
				cubeTransform.LocalRotation = item.transform.eulerAngles;
				vector7 = MathService.RotatePointAroundPivot(vector7, item.CubeTransform.LocalPosition, Quaternion.Euler(0f, y, 0f));
				(bool, float3) isOnSegmentAndClosestPointOnSegment2 = MathService.GetIsOnSegmentAndClosestPointOnSegment(vector7, itemSnapLine.StartPoint, itemSnapLine.EndPoint);
				if (isOnSegmentAndClosestPointOnSegment2.Item1)
				{
					Vector3 localPosition2 = item.CubeTransform.LocalPosition;
					item.CubeTransform.LocalPosition += (Vector3)isOnSegmentAndClosestPointOnSegment2.Item2 - vector7;
					player.SnapOffset = localPosition2 - item.CubeTransform.LocalPosition;
					flag2 = true;
				}
			}
		}
		else if (player.HasSnap)
		{
			player.HasSnap = false;
			item.transform.rotation = player.DefaultSnapRotation;
			cubeTransform.LocalRotation = item.transform.eulerAngles;
			item.CubeTransform.LocalPosition += player.SnapOffset;
			flag2 = true;
			UpdateForPlayer(player);
		}
		if (flag2)
		{
			RaycastHit item2 = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(player.PlayerIndex), includeTerrain: true, includeFloor: true, includeWalls: true, includeObjects: true).hit;
			Vector3 vector12 = item.CubeTransform.LocalPosition - item2.point;
			Vector3 localMouseOffset = Quaternion.Inverse(item.transform.rotation) * vector12;
			if (!player.HasSnap)
			{
				localMouseOffset = player.ItemInPlacement.OriginalMouseOffset;
			}
			player.ItemInPlacement.LocalMouseOffset = localMouseOffset;
		}
	}
}
