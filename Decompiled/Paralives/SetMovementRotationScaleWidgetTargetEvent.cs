using System;
using Setting;
using UnityEngine;

public class SetMovementRotationScaleWidgetTargetEvent : ParaMessageSystem<MessageSetMovementRotationScaleWidgetTarget>
{
	public override void UpdateMessage(MessageSetMovementRotationScaleWidgetTarget message)
	{
		Player player = PlayerManager.Instance.Players[message.PlayerIndex];
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		MovementRotationScaleWidget movementRotationScaleWidget = (MovementRotationScaleWidget)WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetMovementRotationScale.GUID);
		if (message.OnTargetObject != null)
		{
			if (movementRotationScaleWidget != null)
			{
				if (movementRotationScaleWidget.CurrentItemObjectRoot == message.OnTargetObject)
				{
					return;
				}
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetMovementRotationScale.GUID);
			}
			movementRotationScaleWidget = (MovementRotationScaleWidget)CreateWidget(player.PlayerIndex, message.OnTargetObject);
		}
		else if (message.OnTargetCharacter.TargetCharacterGUID != 0)
		{
			if (movementRotationScaleWidget != null)
			{
				if (movementRotationScaleWidget.CharacterVisual != null && movementRotationScaleWidget.CharacterVisual.CharacterGUID == message.OnTargetCharacter.TargetCharacterGUID)
				{
					return;
				}
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetMovementRotationScale.GUID);
			}
			player.ItemSelected = null;
			player.IsDoingCancelableAction = true;
			CreateWidget(player.PlayerIndex, message.OnTargetCharacter.TargetTransform, message.OnTargetCharacter.TargetCharacterGUID);
		}
		else if (message.OnTargetCharacterVisual.CharacterVisual != null)
		{
			if (movementRotationScaleWidget != null)
			{
				if (movementRotationScaleWidget.CharacterVisual != null && movementRotationScaleWidget.CharacterVisual.CharacterGUID == message.OnTargetCharacterVisual.CharacterVisual.CharacterGUID)
				{
					return;
				}
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetMovementRotationScale.GUID);
			}
			player.ItemSelected = null;
			player.IsDoingCancelableAction = true;
			CreateWidget(player.PlayerIndex, message.OnTargetCharacterVisual.TargetTransform, message.OnTargetCharacterVisual.CharacterVisual);
		}
		else if (message.OnItemCubeTransform != null)
		{
			if (movementRotationScaleWidget != null)
			{
				if (movementRotationScaleWidget.CubeTransform == message.OnItemCubeTransform)
				{
					return;
				}
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetMovementRotationScale.GUID);
			}
			player.ItemSelected = null;
			if (player.State != GameStates.PrefabEditor)
			{
				player.IsDoingCancelableAction = true;
			}
			CreateWidget(player.PlayerIndex, message.OnItemCubeTransform);
		}
		else if (message.LotToChangeImpostorEntrance != null)
		{
			if (movementRotationScaleWidget != null)
			{
				if (movementRotationScaleWidget.LotToChangeImpostorEntrance == message.LotToChangeImpostorEntrance)
				{
					return;
				}
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetMovementRotationScale.GUID);
			}
			player.IsDoingCancelableAction = true;
			CreateWidget(player.PlayerIndex, message.LotToChangeImpostorEntrance);
		}
		else if (message.ItemToChangeFastTravelDestination != null)
		{
			if (movementRotationScaleWidget != null)
			{
				if (movementRotationScaleWidget.ItemToChangeFastTravelDestination == message.ItemToChangeFastTravelDestination)
				{
					return;
				}
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetMovementRotationScale.GUID);
			}
			player.IsDoingCancelableAction = true;
			CreateWidgetForFastTravelDestination(player.PlayerIndex, message.ItemToChangeFastTravelDestination);
		}
		else
		{
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetMovementRotationScale.GUID);
			player.IsDoingCancelableAction = false;
		}
	}

	private WidgetVisual CreateWidget(int playerID, AssetLotData lotToChangeImpostorEntrance)
	{
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		MovementRotationScaleWidget movementRotationScaleWidget = WidgetManager.Instance.CreateWidget<MovementRotationScaleWidget>(playerID, widgetMovementRotationScale.GUID, "MovementRotationScale");
		Transform transform = movementRotationScaleWidget.transform;
		movementRotationScaleWidget.LotToChangeImpostorEntrance = lotToChangeImpostorEntrance;
		CreateWidgetHandles(movementRotationScaleWidget, transform);
		return movementRotationScaleWidget;
	}

	private WidgetVisual CreateWidgetForFastTravelDestination(int playerID, ItemObjectRoot objectRoot)
	{
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		MovementRotationScaleWidget movementRotationScaleWidget = WidgetManager.Instance.CreateWidget<MovementRotationScaleWidget>(playerID, widgetMovementRotationScale.GUID, "MovementRotationScale");
		Transform transform = movementRotationScaleWidget.Transform;
		movementRotationScaleWidget.ItemToChangeFastTravelDestination = objectRoot;
		CreateWidgetHandles(movementRotationScaleWidget, transform);
		return movementRotationScaleWidget;
	}

	private WidgetVisual CreateWidget(int playerID, ItemObjectRoot objectRoot = null)
	{
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		MovementRotationScaleWidget movementRotationScaleWidget = WidgetManager.Instance.CreateWidget<MovementRotationScaleWidget>(playerID, widgetMovementRotationScale.GUID, "MovementRotationScale");
		Transform transform = movementRotationScaleWidget.Transform;
		UpdateMovementRotationScaleWidget.AssociateObjectRoot(movementRotationScaleWidget, objectRoot);
		CreateWidgetHandles(movementRotationScaleWidget, transform);
		return movementRotationScaleWidget;
	}

	private WidgetVisual CreateWidget(int playerID, ItemCubeTransform cubeTransform)
	{
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		MovementRotationScaleWidget movementRotationScaleWidget = WidgetManager.Instance.CreateWidget<MovementRotationScaleWidget>(playerID, widgetMovementRotationScale.GUID, "MovementRotationScale");
		Transform transform = movementRotationScaleWidget.Transform;
		UpdateMovementRotationScaleWidget.AssociateCubeTransform(movementRotationScaleWidget, cubeTransform);
		CreateWidgetHandles(movementRotationScaleWidget, transform);
		return movementRotationScaleWidget;
	}

	private WidgetVisual CreateWidget(int playerID, Transform transformToAttach, ulong targetCharacterGUID)
	{
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		MovementRotationScaleWidget movementRotationScaleWidget = WidgetManager.Instance.CreateWidget<MovementRotationScaleWidget>(playerID, widgetMovementRotationScale.GUID, "MovementRotationScale");
		Transform transform = movementRotationScaleWidget.Transform;
		AssetCharacter character = AssetManager.Instance.GetCharacter(targetCharacterGUID);
		if (character == null)
		{
			Debug.LogError($"Character with GUID {targetCharacterGUID} not found");
			return null;
		}
		movementRotationScaleWidget.CharacterData = character.Data;
		movementRotationScaleWidget.CharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(targetCharacterGUID);
		UpdateMovementRotationScaleWidget.AssociateTransformCharacterData(movementRotationScaleWidget, transformToAttach, movementRotationScaleWidget.CharacterVisual, character.Data);
		CreateWidgetHandles(movementRotationScaleWidget, transform);
		return movementRotationScaleWidget;
	}

	private WidgetVisual CreateWidget(int playerID, Transform transformToAttach, CharacterVisual characterVisual)
	{
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		MovementRotationScaleWidget movementRotationScaleWidget = WidgetManager.Instance.CreateWidget<MovementRotationScaleWidget>(playerID, widgetMovementRotationScale.GUID, "MovementRotationScale");
		Transform transform = movementRotationScaleWidget.Transform;
		movementRotationScaleWidget.CharacterVisual = characterVisual;
		UpdateMovementRotationScaleWidget.AssociateTransformCharacterVisual(movementRotationScaleWidget, transformToAttach, movementRotationScaleWidget.CharacterVisual);
		CreateWidgetHandles(movementRotationScaleWidget, transform);
		return movementRotationScaleWidget;
	}

	private void CreateWidgetHandles(MovementRotationScaleWidget script, Transform widget)
	{
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		script.TranslationTransform = CreatePartTransform("Translations", widget);
		script.TranslationPlaneTransform = CreatePartTransform("TranslationPlanes", widget);
		script.RotationTransform = CreatePartTransform("Rotations", widget);
		script.ScaleTransform = CreatePartTransform("Scales", widget);
		for (int i = 0; i < 3; i++)
		{
			CreatePart(widgetMovementRotationScale.WidgetVisuals[i], MovementRotationScaleWidgetPartType.Translation, script.TranslationTransform);
			CreatePart(widgetMovementRotationScale.WidgetVisuals[i + 3], MovementRotationScaleWidgetPartType.Rotation, script.RotationTransform);
			CreatePart(widgetMovementRotationScale.WidgetVisuals[i + 9], MovementRotationScaleWidgetPartType.Scale, script.ScaleTransform);
		}
		void CreatePart(WidgetVisualData visual, MovementRotationScaleWidgetPartType type, Transform parent)
		{
			Mesh mesh = AssetManager.Instance.GetMesh(visual.MeshGUID);
			Material material = MaterialBuilder.Init().WithShaderDefiner(visual.ShaderDefiner).BuildNew();
			Transform transform = new GameObject(type.ToString() + visual.WidgetAxes).transform;
			transform.gameObject.layer = LayerMask.NameToLayer("ResizeWidget");
			MovementRotationScaleWidgetPart movementRotationScaleWidgetPart = transform.gameObject.AddComponent<MovementRotationScaleWidgetPart>();
			RaycastTarget raycastTarget = transform.gameObject.AddComponent<RaycastTarget>();
			raycastTarget.ColliderType = ColliderType.Widget;
			raycastTarget.RaycastObject = transform.gameObject;
			script.WidgetParts.Add(movementRotationScaleWidgetPart);
			transform.SetParent(parent);
			transform.localPosition = visual.Offset;
			transform.localEulerAngles = visual.RotationEuler;
			transform.localScale = visual.Scale;
			movementRotationScaleWidgetPart.VisualOffset = visual.Offset;
			movementRotationScaleWidgetPart.Init(visual.Color, type, mesh, material);
			movementRotationScaleWidgetPart.OnClickCallback = (Action)Delegate.Combine(movementRotationScaleWidgetPart.OnClickCallback, (Action)delegate
			{
				if (type == MovementRotationScaleWidgetPartType.Translation)
				{
					StartMoving(script, visual.WidgetAxes, moveOnPlane: false);
				}
				else if (type == MovementRotationScaleWidgetPartType.TranslationPlane)
				{
					StartMoving(script, visual.WidgetAxes, moveOnPlane: true);
				}
				else if (type == MovementRotationScaleWidgetPartType.Rotation)
				{
					StartRotating(script, visual.WidgetAxes);
				}
				else
				{
					StartScaling(script, visual.WidgetAxes);
				}
				if (script.CurrentItemObjectRoot != null)
				{
					script.InitialFloorPlacedOn = script.CurrentItemObjectRoot.FloorPlacedOn;
					script.InitialPlacedOnTerrain = script.CurrentItemObjectRoot.PlacedOnTerrain;
				}
			});
		}
		Transform CreatePartTransform(string name, Transform parent)
		{
			Transform transform = new GameObject(name).transform;
			transform.SetParent(widget);
			transform.localScale = Vector3.one;
			transform.localEulerAngles = Vector3.zero;
			transform.localPosition = Vector3.zero;
			return transform;
		}
	}

	private void StartMoving(MovementRotationScaleWidget translationRotationScaleWidget, WidgetAxes axis, bool moveOnPlane)
	{
		if (moveOnPlane)
		{
			if (axis == WidgetAxes.XAxis)
			{
				Vector3 planeNormal = (translationRotationScaleWidget.PlaneNormalAlternate = translationRotationScaleWidget.transform.right);
				translationRotationScaleWidget.PlaneNormal = planeNormal;
			}
			if (axis == WidgetAxes.YAxis)
			{
				Vector3 planeNormal = (translationRotationScaleWidget.PlaneNormalAlternate = translationRotationScaleWidget.transform.up);
				translationRotationScaleWidget.PlaneNormal = planeNormal;
			}
			if (axis == WidgetAxes.ZAxis)
			{
				Vector3 planeNormal = (translationRotationScaleWidget.PlaneNormalAlternate = translationRotationScaleWidget.transform.forward);
				translationRotationScaleWidget.PlaneNormal = planeNormal;
			}
		}
		else
		{
			if (axis == WidgetAxes.XAxis)
			{
				translationRotationScaleWidget.PlaneNormal = translationRotationScaleWidget.transform.up;
				translationRotationScaleWidget.PlaneNormalAlternate = translationRotationScaleWidget.transform.forward;
			}
			if (axis == WidgetAxes.YAxis)
			{
				translationRotationScaleWidget.PlaneNormal = translationRotationScaleWidget.transform.right;
				translationRotationScaleWidget.PlaneNormalAlternate = translationRotationScaleWidget.transform.forward;
			}
			if (axis == WidgetAxes.ZAxis)
			{
				translationRotationScaleWidget.PlaneNormal = translationRotationScaleWidget.transform.up;
				translationRotationScaleWidget.PlaneNormalAlternate = translationRotationScaleWidget.transform.right;
			}
		}
		translationRotationScaleWidget.MovingOnPlane = moveOnPlane;
		translationRotationScaleWidget.IsMoving = true;
		if (axis == WidgetAxes.XAxis)
		{
			translationRotationScaleWidget.TranslationDirection = translationRotationScaleWidget.transform.right;
		}
		if (axis == WidgetAxes.YAxis)
		{
			translationRotationScaleWidget.TranslationDirection = translationRotationScaleWidget.transform.up;
		}
		if (axis == WidgetAxes.ZAxis)
		{
			translationRotationScaleWidget.TranslationDirection = translationRotationScaleWidget.transform.forward;
		}
		translationRotationScaleWidget.StartingPositionOnAxisLine = Vector3.zero;
		translationRotationScaleWidget.InitialPosition = translationRotationScaleWidget.transform.position;
		if (ItemManager.Instance.ItemInEditionRoot != null && translationRotationScaleWidget.CubeTransform != null)
		{
			translationRotationScaleWidget.InitialLocalPosition = translationRotationScaleWidget.CubeTransform.LocalPosition;
		}
	}

	private void StartRotating(MovementRotationScaleWidget translationRotationScaleWidget, WidgetAxes axis)
	{
		translationRotationScaleWidget.CurrentAxis = axis;
		translationRotationScaleWidget.IsRotating = true;
		if (axis == WidgetAxes.XAxis)
		{
			translationRotationScaleWidget.RotationPlane = new Plane(translationRotationScaleWidget.transform.right, translationRotationScaleWidget.transform.position);
		}
		if (axis == WidgetAxes.YAxis)
		{
			translationRotationScaleWidget.RotationPlane = new Plane(translationRotationScaleWidget.transform.up, translationRotationScaleWidget.transform.position);
		}
		if (axis == WidgetAxes.ZAxis)
		{
			translationRotationScaleWidget.RotationPlane = new Plane(translationRotationScaleWidget.transform.forward, translationRotationScaleWidget.transform.position);
		}
		translationRotationScaleWidget.RotationMouseCursorPosition = PlaneCastService.GetPlanePosition(translationRotationScaleWidget.RotationPlane);
		translationRotationScaleWidget.InitialRotation = translationRotationScaleWidget.transform.rotation;
	}

	private void StartScaling(MovementRotationScaleWidget translationRotationScaleWidget, WidgetAxes axis)
	{
		if (axis == WidgetAxes.XAxis)
		{
			translationRotationScaleWidget.PlaneNormal = translationRotationScaleWidget.transform.up;
			translationRotationScaleWidget.PlaneNormalAlternate = translationRotationScaleWidget.transform.forward;
		}
		if (axis == WidgetAxes.YAxis)
		{
			translationRotationScaleWidget.PlaneNormal = translationRotationScaleWidget.transform.right;
			translationRotationScaleWidget.PlaneNormalAlternate = translationRotationScaleWidget.transform.forward;
		}
		if (axis == WidgetAxes.ZAxis)
		{
			translationRotationScaleWidget.PlaneNormal = translationRotationScaleWidget.transform.up;
			translationRotationScaleWidget.PlaneNormalAlternate = translationRotationScaleWidget.transform.right;
		}
		translationRotationScaleWidget.IsScaling = true;
		if (axis == WidgetAxes.XAxis)
		{
			translationRotationScaleWidget.TranslationDirection = translationRotationScaleWidget.transform.right;
		}
		if (axis == WidgetAxes.YAxis)
		{
			translationRotationScaleWidget.TranslationDirection = translationRotationScaleWidget.transform.up;
		}
		if (axis == WidgetAxes.ZAxis)
		{
			translationRotationScaleWidget.TranslationDirection = translationRotationScaleWidget.transform.forward;
		}
		translationRotationScaleWidget.CurrentAxis = axis;
		if (translationRotationScaleWidget.CharacterVisual != null)
		{
			Vector3 rootScale = translationRotationScaleWidget.CharacterVisual.RootScale;
			ref float z = ref rootScale.z;
			ref float y = ref rootScale.y;
			float y2 = rootScale.y;
			float z2 = rootScale.z;
			z = y2;
			y = z2;
			translationRotationScaleWidget.CharacterVisual.RootScale = rootScale;
			translationRotationScaleWidget.AttachedScale = rootScale;
		}
		else
		{
			translationRotationScaleWidget.AttachedScale = translationRotationScaleWidget.AttachedTransform.localScale;
		}
		translationRotationScaleWidget.InitialAttachedScale = translationRotationScaleWidget.AttachedScale;
		translationRotationScaleWidget.StartingPositionOnAxisLine = Vector3.zero;
	}
}
