using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateMovementRotationScaleWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State == GameStates.PrefabEditor)
		{
			return;
		}
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		MovementRotationScaleWidget movementRotationScaleWidget = (MovementRotationScaleWidget)WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetMovementRotationScale.GUID);
		if (movementRotationScaleWidget == null)
		{
			return;
		}
		if (ShouldDestroyWidget(hybridPlayer, movementRotationScaleWidget))
		{
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetMovementRotationScale.GUID);
			player.IsDoingCancelableAction = false;
			return;
		}
		if (player.ItemInPlacement != null)
		{
			if (!movementRotationScaleWidget.IsHiddenUntilItemInPlacementNull)
			{
				movementRotationScaleWidget.ChangeVisibility(show: false);
			}
			movementRotationScaleWidget.IsHiddenUntilItemInPlacementNull = true;
			return;
		}
		if (movementRotationScaleWidget.IsHiddenUntilItemInPlacementNull)
		{
			movementRotationScaleWidget.ChangeVisibility(show: true);
			movementRotationScaleWidget.IsHiddenUntilItemInPlacementNull = false;
		}
		if (movementRotationScaleWidget.JustCreated)
		{
			if (!hybridPlayer.ButtonConfirm.Down)
			{
				movementRotationScaleWidget.JustCreated = false;
			}
			return;
		}
		player.IsDrawingSelectionBox = false;
		player.IsStartingToDrawSelectionBox = false;
		float num = Vector3.Distance(hybridPlayer.HybridCamera.Camera.transform.position, movementRotationScaleWidget.transform.position) * Settings.Get<Widgets>().MovementRotationScaleSize;
		movementRotationScaleWidget.transform.localScale = Vector3.one;
		movementRotationScaleWidget.transform.localScale = new Vector3(num / movementRotationScaleWidget.transform.lossyScale.x, num / movementRotationScaleWidget.transform.lossyScale.y, num / movementRotationScaleWidget.transform.lossyScale.z);
		if (hybridPlayer.ButtonConfirm.Up && (movementRotationScaleWidget.IsMoving || movementRotationScaleWidget.IsRotating || movementRotationScaleWidget.IsScaling))
		{
			ResetWidgets(movementRotationScaleWidget, player.PlayerIndex);
			return;
		}
		if (movementRotationScaleWidget.IsMoving)
		{
			MoveWidget(movementRotationScaleWidget);
			UpdateAssociated(movementRotationScaleWidget);
			return;
		}
		if (movementRotationScaleWidget.IsRotating)
		{
			RotateWidget(movementRotationScaleWidget);
			UpdateAssociated(movementRotationScaleWidget);
			return;
		}
		if (movementRotationScaleWidget.IsScaling)
		{
			ScaleWidget(movementRotationScaleWidget);
			UpdateAssociated(movementRotationScaleWidget);
			return;
		}
		GameObject item = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(player.PlayerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true).gameObject;
		if (item != null)
		{
			MovementRotationScaleWidgetPart component = item.GetComponent<MovementRotationScaleWidgetPart>();
			if (component != null && hybridPlayer.ButtonConfirm.Down)
			{
				component.Clicked();
			}
		}
		if (movementRotationScaleWidget.CharacterData != null)
		{
			AssociateTransformCharacterData(movementRotationScaleWidget, movementRotationScaleWidget.AttachedTransform, movementRotationScaleWidget.CharacterVisual, movementRotationScaleWidget.CharacterData);
		}
		else if ((bool)movementRotationScaleWidget.CharacterVisual)
		{
			AssociateTransformCharacterVisual(movementRotationScaleWidget, movementRotationScaleWidget.AttachedTransform, movementRotationScaleWidget.CharacterVisual);
		}
		else if (movementRotationScaleWidget.LotToChangeImpostorEntrance != null)
		{
			movementRotationScaleWidget.transform.position = movementRotationScaleWidget.LotToChangeImpostorEntrance.ImpostorEntrancePosition;
		}
		else if (movementRotationScaleWidget.ItemToChangeFastTravelDestination != null)
		{
			movementRotationScaleWidget.transform.position = movementRotationScaleWidget.ItemToChangeFastTravelDestination.FastTravelDestination;
		}
		else
		{
			AssociateCubeTransform(movementRotationScaleWidget, movementRotationScaleWidget.CubeTransform);
		}
	}

	private bool ShouldDestroyWidget(HybridPlayer hybridPlayer, MovementRotationScaleWidget currentWidget)
	{
		if (currentWidget == null)
		{
			return false;
		}
		if (currentWidget.LotToChangeImpostorEntrance == null && currentWidget.ItemToChangeFastTravelDestination == null && currentWidget.AttachedTransform == null)
		{
			return true;
		}
		if (currentWidget.LotToChangeImpostorEntrance == null && currentWidget.ItemToChangeFastTravelDestination == null && !currentWidget.AttachedTransform.gameObject.activeSelf)
		{
			return true;
		}
		if (hybridPlayer.ButtonCancel.Down)
		{
			return true;
		}
		if (hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick)
		{
			hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick = false;
			return true;
		}
		return false;
	}

	private void RotateWidget(MovementRotationScaleWidget widget)
	{
		float3 planePosition = PlaneCastService.GetPlanePosition(widget.RotationPlane);
		Vector3 vector = widget.transform.position - widget.RotationMouseCursorPosition;
		Vector3 to = widget.transform.position - (Vector3)planePosition;
		float num = Vector3.SignedAngle(vector, to, widget.RotationPlane.normal);
		widget.RotationMouseCursorPosition = planePosition;
		if (InputManager.Shift)
		{
			float movementRotationScaleAngleSnapping = Settings.Get<Widgets>().MovementRotationScaleAngleSnapping;
			widget.AddedRotation += num;
			if (widget.AddedRotation >= movementRotationScaleAngleSnapping)
			{
				widget.AddedRotation = 0f;
				num = movementRotationScaleAngleSnapping;
			}
			else if (widget.AddedRotation <= 0f - movementRotationScaleAngleSnapping)
			{
				widget.AddedRotation = 0f;
				num = 0f - movementRotationScaleAngleSnapping;
			}
			else
			{
				num = 0f;
			}
		}
		else
		{
			widget.AddedRotation = 0f;
		}
		widget.transform.RotateAround(widget.transform.position, widget.RotationPlane.normal, num);
	}

	private void MoveWidget(MovementRotationScaleWidget widget)
	{
		Vector3 vector = widget.PlaneNormal;
		if (Mathf.Abs(Vector3.Dot(vector, Camera.main.transform.position - widget.transform.position)) < 1f)
		{
			vector = widget.PlaneNormalAlternate;
		}
		Plane plane = new Plane(vector, widget.transform.position);
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		Vector3 vector2 = Vector3.zero;
		if (plane.Raycast(ray, out var enter))
		{
			vector2 = ray.GetPoint(enter);
		}
		if (widget.MovingOnPlane)
		{
			if (widget.StartingPositionOnAxisLine == Vector3.zero)
			{
				widget.StartingPositionOnAxisLine = vector2 - widget.transform.position;
			}
			else
			{
				widget.transform.position = vector2 - widget.StartingPositionOnAxisLine;
			}
		}
		else if (widget.StartingPositionOnAxisLine == Vector3.zero)
		{
			widget.StartingPositionOnAxisLine = (Vector3)MathService.GetClosestPointOnInfiniteLine(widget.transform.position, widget.TranslationDirection, vector2) - widget.transform.position;
		}
		else
		{
			widget.transform.position = MathService.GetClosestPointOnInfiniteLine(widget.transform.position, widget.TranslationDirection, vector2 - widget.StartingPositionOnAxisLine);
		}
	}

	private void ScaleWidget(MovementRotationScaleWidget widget)
	{
		Vector3 vector = widget.PlaneNormal;
		if (Mathf.Abs(Vector3.Dot(vector, Camera.main.transform.position - widget.ScaleTransform.position)) < 1f)
		{
			vector = widget.PlaneNormalAlternate;
		}
		Plane plane = new Plane(vector, widget.ScaleTransform.position);
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		Vector3 vector2 = Vector3.zero;
		if (plane.Raycast(ray, out var enter))
		{
			vector2 = ray.GetPoint(enter);
		}
		Vector3 vector3 = MathService.GetClosestPointOnInfiniteLine(widget.ScaleTransform.position, widget.TranslationDirection, vector2);
		_ = vector3 - widget.ScaleTransform.position;
		if (widget.StartingPositionOnAxisLine == Vector3.zero)
		{
			widget.StartingPositionOnAxisLine = vector3;
			return;
		}
		Vector3 initialAttachedScale = widget.InitialAttachedScale;
		float num = Vector3.Distance(widget.ScaleTransform.position, vector3);
		float num2 = Vector3.Distance(widget.ScaleTransform.position, widget.StartingPositionOnAxisLine);
		float num3 = num / num2;
		switch (widget.CurrentAxis)
		{
		case WidgetAxes.XAxis:
			initialAttachedScale.x *= num3;
			break;
		case WidgetAxes.YAxis:
			initialAttachedScale.y *= num3;
			break;
		case WidgetAxes.ZAxis:
			initialAttachedScale.z *= num3;
			break;
		}
		widget.AttachedScale = initialAttachedScale;
	}

	public void ResetWidgets(MovementRotationScaleWidget widget, int playerID)
	{
		int actionID = UndoRedoManager.Instance.GenerateID(playerID);
		if (widget.CharacterVisual != null && widget.CharacterVisual.IsFakePhotoModeModel)
		{
			if (widget.IsRotating)
			{
				quaternion quaternion2 = math.mul(math.inverse(widget.AttachedTransform.rotation), widget.InitialRotation);
				UndoRedoManager.Instance.AddAction(new RotateCharacterAction
				{
					ActionID = actionID,
					characterVisual = widget.CharacterVisual,
					characterTransform = widget.AttachedTransform,
					RotationDifference = quaternion2
				}, playerID);
			}
			if (widget.IsMoving)
			{
				Vector3 movement = widget.AttachedTransform.localPosition - widget.InitialPosition;
				UndoRedoManager.Instance.AddAction(new MoveCharacterAction
				{
					ActionID = actionID,
					characterVisual = widget.CharacterVisual,
					characterTransform = widget.AttachedTransform,
					Movement = movement
				}, playerID);
			}
			if (widget.IsScaling)
			{
				Vector3 scale = widget.AttachedTransform.localScale - widget.InitialAttachedScale;
				UndoRedoManager.Instance.AddAction(new ScaleCharacterAction
				{
					ActionID = actionID,
					characterVisual = widget.CharacterVisual,
					characterTransform = widget.AttachedTransform,
					Scale = scale
				}, playerID);
			}
		}
		else if (widget.CharacterVisual != null)
		{
			if (widget.IsRotating)
			{
				quaternion quaternion3 = math.mul(math.inverse(widget.CharacterData.Rotation), widget.InitialRotation);
				UndoRedoManager.Instance.AddAction(new RotateCharacterAction
				{
					ActionID = actionID,
					characterData = widget.CharacterData,
					characterVisual = widget.CharacterVisual,
					RotationDifference = quaternion3
				}, playerID);
			}
			if (widget.IsMoving)
			{
				Vector3 movement2 = widget.CharacterData.Position - widget.InitialPosition;
				UndoRedoManager.Instance.AddAction(new MoveCharacterAction
				{
					ActionID = actionID,
					characterData = widget.CharacterData,
					characterVisual = widget.CharacterVisual,
					Movement = movement2
				}, playerID);
			}
			if (widget.IsScaling)
			{
				Vector3 scale2 = widget.CharacterVisual.RootScale - widget.InitialAttachedScale;
				UndoRedoManager.Instance.AddAction(new ScaleCharacterAction
				{
					ActionID = actionID,
					characterData = widget.CharacterData,
					characterVisual = widget.CharacterVisual,
					Scale = scale2
				}, playerID);
			}
		}
		else if (widget.CurrentItemObjectRoot != null)
		{
			if (widget.IsRotating)
			{
				quaternion quaternion4 = math.mul(math.inverse(widget.InitialRotation), widget.CurrentItemObjectRoot.transform.rotation);
				RotateItemAction rotateItemAction = new RotateItemAction
				{
					ActionID = actionID,
					GameFrame = Time.frameCount,
					Item = widget.CurrentItemObjectRoot,
					RotationDifference = quaternion4
				};
				UndoRedoManager.Instance.AddAction(rotateItemAction, playerID);
				rotateItemAction.NotifyChanges();
			}
			if (widget.IsMoving)
			{
				Vector3 movement3 = widget.CurrentItemObjectRoot.transform.position - widget.InitialPosition;
				MoveItemAction action = new MoveItemAction
				{
					ActionID = actionID,
					Item = widget.CurrentItemObjectRoot,
					Movement = movement3,
					OldFloorPlacedOn = widget.InitialFloorPlacedOn,
					OldPlacedOnTerrain = widget.InitialPlacedOnTerrain,
					NewFloorPlacedOn = widget.CurrentItemObjectRoot.FloorPlacedOn,
					NewPlacedOnTerrain = widget.CurrentItemObjectRoot.PlacedOnTerrain
				};
				UndoRedoManager.Instance.AddAction(action, playerID);
				PathfindingManager.Instance.DirtyObjectLists.ItemOnNavmesh.AddUnique(widget.CurrentItemObjectRoot);
			}
			if (widget.IsScaling)
			{
				Vector3 scaleDiff = widget.CubeTransform.LocalScale - widget.InitialAttachedScale;
				UndoRedoManager.Instance.AddAction(new ScaleItemAction
				{
					ActionID = actionID,
					Item = widget.CurrentItemObjectRoot,
					ScaleDiff = scaleDiff
				}, playerID);
			}
			LotManager.Instance.SetLotAssetOrTownLotSaveDirty(widget.CurrentItemObjectRoot.LotPlacedOnGUID);
		}
		else
		{
			_ = widget.CubeTransform != null;
		}
		widget.IsRotating = false;
		widget.IsMoving = false;
		widget.IsScaling = false;
	}

	public static void AssociateTransformCharacterData(MovementRotationScaleWidget widget, Transform transform, CharacterVisual characterVisual, AssetCharacterData characterData)
	{
		widget.AttachedTransform = transform;
		widget.transform.position = characterData.Position;
		widget.transform.rotation = transform.rotation;
		Vector3 rootScale = characterVisual.RootScale;
		ref float z = ref rootScale.z;
		ref float y = ref rootScale.y;
		float y2 = rootScale.y;
		float z2 = rootScale.z;
		z = y2;
		y = z2;
		widget.AttachedScale = rootScale;
	}

	public static void AssociateTransformCharacterVisual(MovementRotationScaleWidget widget, Transform transform, CharacterVisual characterVisual)
	{
		widget.AttachedTransform = transform;
		widget.transform.position = characterVisual.transform.position;
		widget.transform.rotation = transform.rotation;
		Vector3 rootScale = characterVisual.RootScale;
		ref float z = ref rootScale.z;
		ref float y = ref rootScale.y;
		float y2 = rootScale.y;
		float z2 = rootScale.z;
		z = y2;
		y = z2;
		widget.AttachedScale = rootScale;
	}

	public static void AssociateCubeTransform(MovementRotationScaleWidget widget, ItemCubeTransform cubeTransform)
	{
		widget.CubeTransform = cubeTransform;
		widget.transform.SetParent(cubeTransform.transform.parent);
		widget.transform.localPosition = cubeTransform.LocalPosition;
		widget.transform.rotation = cubeTransform.transform.rotation;
		widget.AttachedTransform = cubeTransform.transform;
		widget.AttachedScale = widget.AttachedTransform.localScale;
	}

	public static void AssociateObjectRoot(MovementRotationScaleWidget widget, ItemObjectRoot objectRoot)
	{
		widget.CurrentItemObjectRoot = objectRoot;
		widget.CubeTransform = objectRoot.CubeTransform;
		widget.transform.position = widget.CubeTransform.LocalPosition;
		widget.transform.rotation = objectRoot.transform.rotation;
		widget.AttachedTransform = objectRoot.transform;
		widget.AttachedScale = widget.AttachedTransform.localScale;
	}

	public void UpdateAssociated(MovementRotationScaleWidget widget)
	{
		Vector3 eulerAngles = widget.transform.rotation.eulerAngles;
		Vector3 localPosition = widget.transform.localPosition;
		Vector3 attachedScale = widget.AttachedScale;
		if (widget.CharacterVisual != null && widget.CharacterVisual.IsFakePhotoModeModel)
		{
			widget.AttachedTransform.localPosition = localPosition;
			widget.AttachedTransform.rotation = Quaternion.Euler(eulerAngles);
			Vector3 localScale = attachedScale;
			ref float z = ref localScale.z;
			ref float y = ref localScale.y;
			float y2 = localScale.y;
			float z2 = localScale.z;
			z = y2;
			y = z2;
			widget.AttachedTransform.localScale = localScale;
			return;
		}
		if (widget.CharacterVisual != null)
		{
			widget.CharacterData.Position = localPosition;
			widget.CharacterData.Rotation = Quaternion.Euler(eulerAngles);
			Vector3 rootScale = attachedScale;
			ref float z = ref rootScale.z;
			ref float y3 = ref rootScale.y;
			float z2 = rootScale.y;
			float y2 = rootScale.z;
			z = z2;
			y3 = y2;
			widget.CharacterVisual.RootScale = rootScale;
			return;
		}
		if (widget.LotToChangeImpostorEntrance != null)
		{
			widget.LotToChangeImpostorEntrance.ImpostorEntrancePosition = localPosition;
			return;
		}
		if (widget.ItemToChangeFastTravelDestination != null)
		{
			widget.ItemToChangeFastTravelDestination.FastTravelDestination = localPosition;
			return;
		}
		Vector3 localPosition2 = widget.CubeTransform.LocalPosition;
		widget.CubeTransform.LocalPosition = localPosition;
		widget.CubeTransform.LocalRotation = eulerAngles;
		widget.AttachedTransform.rotation = Quaternion.Euler(eulerAngles);
		widget.CubeTransform.LocalScale = attachedScale;
		ItemManager.Instance.DirtySizes.AddUnique(widget.CubeTransform);
		ItemManager.Instance.DirtyCubeTransforms.AddUnique(widget.CubeTransform);
		ItemObjectRoot currentItemObjectRoot = widget.CurrentItemObjectRoot;
		if (!(currentItemObjectRoot != null))
		{
			return;
		}
		if (currentItemObjectRoot.ItemOffset == null)
		{
			currentItemObjectRoot.ItemOffset = new ItemObjectOffset();
		}
		float y4 = localPosition.y - localPosition2.y + currentItemObjectRoot.ItemOffset.Offset.y;
		currentItemObjectRoot.ItemOffset.Offset = new Vector3(0f, y4, 0f);
		Vector3 vector = -Vector3.up;
		float distance = 2f;
		Vector3 origin = currentItemObjectRoot.transform.localPosition - vector;
		if (currentItemObjectRoot.ItemOffset != null)
		{
			distance = 2f + currentItemObjectRoot.ItemOffset.Offset.y;
		}
		(RaycastHit hit, ColliderType type, GameObject gameObject) tuple = RaycastSystem.Cast(origin, vector, distance, includeTerrain: false, includeFloor: true, includeWalls: false, includeObjects: false, includeWidgets: false, includeInvisibleObjects: false, includeInvisibleWalls: false, includeInvisibleFloors: true);
		ColliderType item = tuple.type;
		GameObject item2 = tuple.gameObject;
		if (item == ColliderType.Floor)
		{
			ZoneWallPlatformObject wallZonePlatform = item2.GetComponent<ZoneWallPlatformRenderer>().WallZonePlatform;
			if (currentItemObjectRoot.FloorPlacedOn != wallZonePlatform)
			{
				if (currentItemObjectRoot.FloorPlacedOn != null)
				{
					currentItemObjectRoot.FloorPlacedOn.ItemsOnThis.Remove(currentItemObjectRoot);
					currentItemObjectRoot.FloorPlacedOn = null;
				}
				currentItemObjectRoot.FloorPlacedOn = wallZonePlatform;
				currentItemObjectRoot.FloorPlacedOn.ItemsOnThis.Add(currentItemObjectRoot);
			}
		}
		else if (currentItemObjectRoot.FloorPlacedOn != null)
		{
			currentItemObjectRoot.FloorPlacedOn.ItemsOnThis.Remove(currentItemObjectRoot);
			currentItemObjectRoot.FloorPlacedOn = null;
		}
		foreach (ItemObjectRoot itemsOnThi in currentItemObjectRoot.ItemsOnThis)
		{
			ItemManager.Instance.DirtyItemOnItem.Add(itemsOnThi);
		}
		foreach (ItemObjectRoot itemsAttachedToThi in currentItemObjectRoot.ItemsAttachedToThis)
		{
			ItemManager.Instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
		}
		if (currentItemObjectRoot.FloorPlacedOn != null)
		{
			ItemManager.Instance.ItemOnFloorInitialize.AddUnique(currentItemObjectRoot);
		}
	}
}
