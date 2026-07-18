using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateResizeItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.ItemInResize == null)
		{
			return;
		}
		ItemResizeSnapProfiles itemResizeSnapProfiles = Settings.Get<ItemResizeSnapProfiles>();
		SnappingAndAlignment snappingAndAlignment = Settings.Get<SnappingAndAlignment>();
		Wall wall = Settings.Get<Wall>();
		ItemManager instance = ItemManager.Instance;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		ItemObjectInResize itemInResize = player.ItemInResize;
		WidgetSide resizeSide = itemInResize.ResizeSide;
		ItemObjectRoot item = itemInResize.Item;
		Transform transform = item.transform;
		ItemCubeTransform cubeTransform = item.CubeTransform;
		Vector2 dynamicPictureSize = itemInResize.DynamicPictureSize;
		Vector2 dynamicPicturePadding = itemInResize.DynamicPicturePadding;
		Vector3 forward = hybridPlayer.MainCameraTransform.forward;
		bool isWallItem = item.IsWallItem;
		_ = item.IsCeilingItem;
		bool flag = item.GetChildren<ItemObjectFitToRoomHeight>().Count > 0;
		int num = (int)resizeSide;
		int[] array = new int[6] { 2, 2, 0, 0, 1, 1 };
		Vector3[] array2 = new Vector3[6] { transform.forward, transform.forward, transform.right, transform.right, transform.up, transform.up };
		Vector3[] array3 = new Vector3[6] { transform.right, transform.right, transform.forward, transform.forward, transform.right, transform.right };
		Vector3[] array4 = new Vector3[6] { transform.up, transform.up, transform.up, transform.up, transform.forward, transform.forward };
		int[] array5 = new int[6] { -1, 1, -1, 1, 1, -1 };
		int[] array6 = new int[6] { 1, -1, -1, 1, 1, -1 };
		int num2 = array[num];
		bool flag2 = InputManager.ControlOrCommand && !flag;
		bool isSnapping = !InputManager.Alt && !flag2;
		List<float> listSnapPoints = GetListSnapPoints(item, cubeTransform.FinalSize, num2, dynamicPictureSize, dynamicPicturePadding, isSnapping);
		Vector3 vector = array2[num];
		Vector3 vector2 = new Plane(vector, itemInResize.StartPlanePosition).ClosestPointOnPlane(forward + itemInResize.StartPlanePosition);
		ItemObjectFitToRoomHeight itemObjectFitToRoomHeight = null;
		if (num2 == 1)
		{
			List<Object> children = item.GetChildren<ItemObjectFitToRoomHeight>();
			if (children.Count > 0)
			{
				itemObjectFitToRoomHeight = children[0] as ItemObjectFitToRoomHeight;
			}
		}
		Vector3 vector3 = vector2 - itemInResize.StartPlanePosition;
		float f = Vector2.SignedAngle(new Vector2(forward.x, forward.z), new Vector2(vector.x, vector.z));
		f = Mathf.Abs((90f - Mathf.Abs(f)) / 90f);
		Vector3 value = new Vector3(0f, vector3.y, 0f);
		f = Mathf.Pow(f, 6f);
		Vector3 up = Vector3.up;
		up = ((!isWallItem && num != 4 && num != 5) ? Vector3.Lerp(Vector3.Normalize(vector3), Vector3.Normalize(value), f) : vector3);
		Vector3 vector4 = MathService.GetClosestPointOnInfiniteLine(point: PlaneCastService.GetPlanePosition(new Plane(up, itemInResize.StartPlanePosition)), origin: itemInResize.StartPlanePosition, direction: vector);
		float num3 = Vector3.Distance(vector4, itemInResize.StartPlanePosition);
		bool flag3 = flag2 || (InputManager.Shift && (num2 != 1 || isWallItem));
		Vector3 direction = vector4 - itemInResize.StartPlanePosition;
		Vector3 zero = Vector3.zero;
		Vector3 vector5 = Vector3.zero;
		int num4 = array5[num] * MathService.InGeneralDirection(array3[num], direction, array4[num]);
		zero[num2] = num3 * (float)num4;
		zero = ClampSizeIncrement(itemInResize.OriginalItemSize, zero, item.MinSizes, item.HasMaxSize ? item.MaxSizes : new Vector3(float.MaxValue, float.MaxValue, float.MaxValue));
		if (flag3)
		{
			zero *= 2f;
		}
		if (itemObjectFitToRoomHeight != null && itemObjectFitToRoomHeight.RoundToStepHeight)
		{
			zero.x = (float)Mathf.RoundToInt(zero.x / wall.StepHeight) * wall.StepHeight;
			zero.y = (float)Mathf.RoundToInt(zero.y / wall.StepHeight) * wall.StepHeight;
			zero.z = (float)Mathf.RoundToInt(zero.z / wall.StepHeight) * wall.StepHeight;
		}
		Vector3 vector6 = itemInResize.OriginalItemSize + zero;
		if (itemObjectFitToRoomHeight != null && itemObjectFitToRoomHeight.RoundToStepHeight)
		{
			vector6.y = (float)Mathf.RoundToInt(vector6.y / wall.StepHeight) * wall.StepHeight;
		}
		float num5 = GetAlignmentSnap(isSnapping, item, player, num2, num, snappingAndAlignment.AlignmentDistance, (cubeTransform.FinalSize[num2] > vector6[num2]) ? (-1f) : 1f);
		foreach (float item5 in listSnapPoints)
		{
			if (Mathf.Abs(vector6[num2] - item5) <= itemResizeSnapProfiles.SnapDistance)
			{
				vector6[num2] = item5;
				zero = vector6 - itemInResize.OriginalItemSize;
			}
		}
		if (itemInResize.CurrentSnap != 0f)
		{
			num5 = itemInResize.CurrentSnap;
		}
		if (Mathf.Abs(vector6[num2] - itemInResize.CurrentSnap) > snappingAndAlignment.AlignmentDistance)
		{
			itemInResize.CurrentSnap = 0f;
		}
		if (num5 != 0f && Mathf.Abs(vector6[num2] - num5) <= snappingAndAlignment.AlignmentDistance)
		{
			vector6[num2] = num5;
			zero = vector6 - itemInResize.OriginalItemSize;
			itemInResize.CurrentSnap = num5;
		}
		if (!flag3)
		{
			vector5 = array6[num] * vector * zero[num2] * cubeTransform.Pivot[num2];
		}
		if (num2 == 1 && !item.IsWallItem)
		{
			vector5 = Vector3.zero;
		}
		if (flag2)
		{
			if (item.ResizableAxes.x && num2 != 0)
			{
				vector6.x = vector6[num2] * itemInResize.OriginalItemSize.x / itemInResize.OriginalItemSize[num2];
			}
			if (item.ResizableAxes.y && num2 != 1)
			{
				vector6.y = vector6[num2] * itemInResize.OriginalItemSize.y / itemInResize.OriginalItemSize[num2];
			}
			if (item.ResizableAxes.z && num2 != 2)
			{
				vector6.z = vector6[num2] * itemInResize.OriginalItemSize.z / itemInResize.OriginalItemSize[num2];
			}
		}
		if (item.ResizableAxes.x)
		{
			vector6.x = Mathf.Clamp(vector6.x, item.MinSizes.x, item.HasMaxSize ? item.MaxSizes.x : float.MaxValue);
		}
		if (item.ResizableAxes.y)
		{
			vector6.y = Mathf.Clamp(vector6.y, item.MinSizes.y, item.HasMaxSize ? item.MaxSizes.y : float.MaxValue);
		}
		if (item.ResizableAxes.z)
		{
			vector6.z = Mathf.Clamp(vector6.z, item.MinSizes.z, item.HasMaxSize ? item.MaxSizes.z : float.MaxValue);
		}
		if (num2 == 1 && itemObjectFitToRoomHeight != null)
		{
			if (itemObjectFitToRoomHeight.XRatio != 0f)
			{
				vector6.x = vector6.y / wall.StepHeight * itemObjectFitToRoomHeight.XRatio;
			}
			if (itemObjectFitToRoomHeight.ZRatio != 0f)
			{
				vector6.z = vector6.y / wall.StepHeight * itemObjectFitToRoomHeight.ZRatio;
			}
		}
		if (!cubeTransform.Size.Equals(vector6))
		{
			if (item.CenterToWallThickness && item.WallSectionPlacedOn != null)
			{
				Wall wall2 = Settings.Get<Wall>();
				float num6 = (float)wall2.DefaultThickness * wall2.ThicknessUnits;
				float num7 = (float)item.WallSectionPlacedOn.Wall.Thickness * wall2.ThicknessUnits;
				float num8 = item.OriginalSize.z - num6;
				vector6.z = num7 + num8;
			}
			cubeTransform.Size = vector6;
			cubeTransform.LocalPosition = itemInResize.OriginalPosition + vector5;
			foreach (ItemObjectRoot itemsOnThi in item.ItemsOnThis)
			{
				instance.ItemOnItemInitialize.AddUnique(itemsOnThi);
				if (itemsOnThi.PlacementSlotPlacedOn == 0L)
				{
					instance.CheckItemOnItemSizes.AddUnique(itemsOnThi);
				}
			}
			foreach (ItemObjectRoot itemsAttachedToThi in item.ItemsAttachedToThis)
			{
				instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
			}
			if (!item.ManuallyResized && itemObjectFitToRoomHeight != null && item.FloorPlacedOn != null)
			{
				itemObjectFitToRoomHeight.PreviousHeight = -1f;
				instance.DirtyFitToRooms.AddUnique(itemObjectFitToRoomHeight);
			}
			else
			{
				foreach (ItemCubeTransform child in item.GetChildren<ItemCubeTransform>())
				{
					instance.DirtyCubeTransforms.AddUnique(child);
					instance.DirtySizes.AddUnique(child);
				}
			}
			foreach (ItemMeshReference child2 in item.GetChildren<ItemMeshReference>())
			{
				instance.DirtyMaterials.AddUnique(child2);
			}
			if (item.IsWallItem && item.WallSectionPlacedOn != null && item.Hole != null && item.Hole.WallHole)
			{
				instance.RefreshWallsInFacadeForItemHoles(item);
			}
			foreach (ItemObjectRoot itemsOnThi2 in item.ItemsOnThis)
			{
				instance.DirtyItemOnItem.AddUnique(itemsOnThi2);
			}
			foreach (ItemObjectPicture child3 in item.GetChildren<ItemObjectPicture>())
			{
				instance.DirtyFitPictures.AddUnique(child3);
			}
			float num9 = Mathf.Abs(vector6[num2] - itemInResize.OriginalItemSize[num2]);
			if (num9 != 0f)
			{
				Settings.Get<Audio>().BuildMode.AudioResizeItem.Play(new AudioUserActionData
				{
					Float = num9
				});
			}
		}
		player.IsDoingCancelableAction = true;
	}

	private List<float> GetListSnapPoints(ItemObjectRoot item, Vector3 itemSize, int resizeAxis, Vector2 dynamicPictureSize, Vector2 dynamicPicturePadding, bool isSnapping)
	{
		List<float> list = new List<float>();
		int[][] obj = new int[3][]
		{
			new int[2] { 1, 2 },
			new int[2] { 0, 2 },
			new int[2] { 0, 1 }
		};
		int index = obj[resizeAxis][0];
		int index2 = obj[resizeAxis][1];
		if (!isSnapping)
		{
			return list;
		}
		ulong catalogueGUID = item.CatalogueGUID;
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(catalogueGUID);
		if (itemByGUID.ResizeSnapProfiles == null)
		{
			return list;
		}
		UlongAndGuid[] resizeSnapProfiles = itemByGUID.ResizeSnapProfiles;
		foreach (UlongAndGuid ulongAndGuid in resizeSnapProfiles)
		{
			ItemResizeSnapProfile profileByGUID = Settings.Get<ItemResizeSnapProfiles>().GetProfileByGUID(ulongAndGuid);
			if (profileByGUID.SnapType == SnapTypes.Fixed && profileByGUID.Snap[resizeAxis] != 0f)
			{
				if (profileByGUID.FixedSnapType == FixedSnapTypes.Value)
				{
					list.Add(profileByGUID.Snap[resizeAxis]);
				}
				else
				{
					if (profileByGUID.Snap[index] != 0f)
					{
						list.Add(itemSize[index] * profileByGUID.Snap[resizeAxis] / profileByGUID.Snap[index]);
					}
					if (profileByGUID.Snap[index2] != 0f)
					{
						list.Add(itemSize[index2] * profileByGUID.Snap[resizeAxis] / profileByGUID.Snap[index2]);
					}
				}
			}
			if (profileByGUID.SnapType != SnapTypes.DynamicPictureRatio || dynamicPictureSize.x == 0f || dynamicPictureSize.y == 0f)
			{
				continue;
			}
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			if (resizeAxis == 0)
			{
				num4 = dynamicPicturePadding.x;
				num2 = dynamicPictureSize.x;
				num3 = dynamicPictureSize.y;
				if (profileByGUID.DynamicPictureAlignment == DynamicPictureAlignments.XY)
				{
					num = itemSize[1] - dynamicPicturePadding.y;
				}
				if (profileByGUID.DynamicPictureAlignment == DynamicPictureAlignments.XZ)
				{
					num = itemSize[2];
				}
			}
			if (resizeAxis == 1)
			{
				num4 = dynamicPicturePadding.y;
				num2 = dynamicPictureSize.y;
				num3 = dynamicPictureSize.x;
				if (profileByGUID.DynamicPictureAlignment == DynamicPictureAlignments.XY)
				{
					num = itemSize[0] - dynamicPicturePadding.x;
				}
				if (profileByGUID.DynamicPictureAlignment == DynamicPictureAlignments.YZ)
				{
					num = itemSize[2];
				}
			}
			if (resizeAxis == 2)
			{
				if (profileByGUID.DynamicPictureAlignment == DynamicPictureAlignments.XZ)
				{
					num2 = dynamicPictureSize.x;
					num3 = dynamicPictureSize.y;
					num = itemSize[0];
				}
				if (profileByGUID.DynamicPictureAlignment == DynamicPictureAlignments.YZ)
				{
					num2 = dynamicPictureSize.y;
					num3 = dynamicPictureSize.x;
					num = itemSize[1];
				}
			}
			list.Add(num * num2 / num3 + num4);
		}
		return list;
	}

	private Vector3 ClampSizeIncrement(Vector3 originalSize, Vector3 sizeIncrement, Vector3 minSize, Vector3 maxSize)
	{
		Vector3 result = sizeIncrement;
		if (maxSize.x > 0f)
		{
			if (originalSize.x + sizeIncrement.x > maxSize.x)
			{
				result.x -= originalSize.x + sizeIncrement.x - maxSize.x;
			}
			else if (originalSize.x + sizeIncrement.x < minSize.x)
			{
				result.x += minSize.x - (originalSize.x + sizeIncrement.x);
			}
		}
		if (maxSize.y > 0f)
		{
			if (originalSize.y + sizeIncrement.y > maxSize.y)
			{
				result.y -= originalSize.y + sizeIncrement.y - maxSize.y;
			}
			else if (originalSize.y + sizeIncrement.y < minSize.y)
			{
				result.y += minSize.y - (originalSize.y + sizeIncrement.y);
			}
		}
		if (maxSize.z > 0f)
		{
			if (originalSize.z + sizeIncrement.z > maxSize.z)
			{
				result.z -= originalSize.z + sizeIncrement.z - maxSize.z;
			}
			else if (originalSize.z + sizeIncrement.z < minSize.z)
			{
				result.z += minSize.z - (originalSize.z + sizeIncrement.z);
			}
		}
		return result;
	}

	private float GetAlignmentSnap(bool isSnapping, ItemObjectRoot item, Player player, int resizeAxis, int resizeSide, float distance, float sign)
	{
		float result = 0f;
		if (!isSnapping || (player.ItemAlignmentLines.Count == 0 && player.ItemSnapLines.Count == 0))
		{
			return 0f;
		}
		bool isWallItem = item.IsWallItem;
		ItemCubeTransform cubeTransform = item.CubeTransform;
		Quaternion rotation = item.transform.rotation;
		Vector3 vector = new Vector3(cubeTransform.Size.x * 0.5f, 0f, 0f);
		Vector3 vector2 = new Vector3(0f, isWallItem ? (cubeTransform.Size.y * 0.5f) : 0f, isWallItem ? 0f : (cubeTransform.Size.z * 0.5f));
		Vector3 vector3 = cubeTransform.LocalPosition - vector + vector2;
		Vector3 vector4 = cubeTransform.LocalPosition + vector + vector2;
		Vector3 vector5 = cubeTransform.LocalPosition - vector - vector2;
		float3 float5 = MathService.RotatePointAroundPivot(vector3, cubeTransform.LocalPosition, rotation);
		float3 float6 = MathService.RotatePointAroundPivot(vector4, cubeTransform.LocalPosition, rotation);
		float3 float7 = MathService.RotatePointAroundPivot(vector5, cubeTransform.LocalPosition, rotation);
		float3 dir = float5 - float7;
		float3 float8 = float5 - float6;
		float num = float.PositiveInfinity;
		ItemAlignmentLine line = new ItemAlignmentLine();
		List<ItemAlignmentLine> itemAlignmentLines = player.ItemAlignmentLines;
		foreach (ItemSnapLine itemSnapLine in player.ItemSnapLines)
		{
			Vector3 direction = itemSnapLine.EndPoint - itemSnapLine.StartPoint;
			itemAlignmentLines.Add(new ItemAlignmentLine
			{
				AlignmentPosition = AlignmentPositions.Max,
				StartPoint = itemSnapLine.StartPoint,
				Direction = direction
			});
		}
		foreach (ItemAlignmentLine item2 in itemAlignmentLines)
		{
			if (item2.AlignmentPosition == AlignmentPositions.Middle)
			{
				continue;
			}
			bool flag = resizeAxis == 0 && MathService.AreDirectionsParralel(dir, item2.Direction);
			bool flag2 = resizeAxis == (isWallItem ? 1 : 2) && MathService.AreDirectionsParralel(float8, item2.Direction);
			if (flag || flag2)
			{
				float3 float9 = float5;
				if (flag && resizeSide == 3)
				{
					float9 = float6;
				}
				if (flag2 && resizeSide == ((!isWallItem) ? 1 : 5))
				{
					float9 = float7;
				}
				if (!isWallItem)
				{
					float9.y = item2.StartPoint.y;
				}
				else if (resizeAxis == 1)
				{
					float9.x = item2.StartPoint.x;
					float9.z = item2.StartPoint.z;
				}
				float3 closestPointOnInfiniteLine = MathService.GetClosestPointOnInfiniteLine(item2.StartPoint, item2.Direction, float9);
				if (isWallItem && resizeAxis == 0)
				{
					closestPointOnInfiniteLine = MathService.GetClosestPointOnInfiniteLine(float5, float8, closestPointOnInfiniteLine);
				}
				float num2 = Vector3.Distance(float9, closestPointOnInfiniteLine);
				num2 = Mathf.Round(num2 * 1000f) * 0.001f;
				if (!(num2 > distance) && num2 < num)
				{
					num = num2;
					line = item2;
				}
			}
		}
		if (num != float.PositiveInfinity)
		{
			result = ((resizeAxis == 0) ? cubeTransform.Size.x : ((!isWallItem) ? cubeTransform.Size.z : cubeTransform.Size.y));
			result += num * sign;
			AlignmentLineService.DrawAligmentLine(player.PlayerIndex, line, 0, isWallItem);
		}
		else
		{
			AlignmentLineService.HideAlignmentLine(player.PlayerIndex, 0);
		}
		return result;
	}
}
