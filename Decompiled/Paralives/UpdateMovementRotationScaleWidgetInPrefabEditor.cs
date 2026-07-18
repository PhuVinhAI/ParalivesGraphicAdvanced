using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateMovementRotationScaleWidgetInPrefabEditor : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State != GameStates.PrefabEditor)
		{
			return;
		}
		Widgets widgets = Settings.Get<Widgets>();
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		MovementRotationScaleWidget movementRotationScaleWidget = (MovementRotationScaleWidget)WidgetManager.Instance.GetWidget(player.PlayerIndex, widgets.WidgetMovementRotationScale.GUID);
		if (movementRotationScaleWidget == null)
		{
			return;
		}
		float num = Vector3.Distance(hybridPlayer.HybridCamera.Camera.transform.position, movementRotationScaleWidget.transform.position) * widgets.MovementRotationScaleSize;
		movementRotationScaleWidget.transform.localScale = Vector3.one;
		movementRotationScaleWidget.transform.localScale = new Vector3(num / movementRotationScaleWidget.transform.lossyScale.x, num / movementRotationScaleWidget.transform.lossyScale.y, num / movementRotationScaleWidget.transform.lossyScale.z);
		if (hybridPlayer.ButtonConfirm.Up && (movementRotationScaleWidget.IsMoving || movementRotationScaleWidget.IsRotating || movementRotationScaleWidget.IsScaling))
		{
			ResetWidgets(movementRotationScaleWidget, player.PlayerIndex);
		}
		else if (movementRotationScaleWidget.IsMoving)
		{
			MoveWidget(movementRotationScaleWidget, player.PlayerIndex);
		}
		else if (movementRotationScaleWidget.IsRotating)
		{
			RotateWidget(movementRotationScaleWidget, player.PlayerIndex);
		}
		else if (movementRotationScaleWidget.IsScaling)
		{
			ScaleWidget(movementRotationScaleWidget, player.PlayerIndex);
		}
		else
		{
			GameObject item = RaycastSystem.ScreenCast(InputManager.Instance.GetCursorPosition(player.PlayerIndex), includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: true).gameObject;
			if (item != null)
			{
				MovementRotationScaleWidgetPart component = item.GetComponent<MovementRotationScaleWidgetPart>();
				if (component != null && hybridPlayer.ButtonConfirm.Down)
				{
					component.Clicked();
				}
			}
		}
		movementRotationScaleWidget.transform.position = movementRotationScaleWidget.CubeTransform.transform.position;
		movementRotationScaleWidget.transform.rotation = movementRotationScaleWidget.CubeTransform.transform.rotation;
	}

	private void RotateWidget(MovementRotationScaleWidget widget, int playerIndex)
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
		widget.CubeTransform.transform.RotateAround(widget.CubeTransform.transform.position, widget.RotationPlane.normal, num);
		widget.CubeTransform.LocalRotation = MathExtensions.RoundDecimal(widget.CubeTransform.transform.eulerAngles, 2);
		DirtyObject(playerIndex);
	}

	private void MoveWidget(MovementRotationScaleWidget widget, int playerIndex)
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
		Vector3 initialLocalPosition = widget.InitialLocalPosition;
		Vector3 vector3 = MathService.GetClosestPointOnInfiniteLine(widget.InitialPosition, widget.TranslationDirection, vector2);
		if (widget.StartingPositionOnAxisLine == Vector3.zero)
		{
			widget.StartingPositionOnAxisLine = vector3;
		}
		else
		{
			initialLocalPosition += vector3 - widget.StartingPositionOnAxisLine;
		}
		widget.CubeTransform.LocalPosition = MathExtensions.RoundDecimal(initialLocalPosition, 2);
		DirtyObject(playerIndex);
	}

	private void ScaleWidget(MovementRotationScaleWidget widget, int playerIndex)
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
		if (widget.StartingPositionOnAxisLine == Vector3.zero)
		{
			widget.StartingPositionOnAxisLine = vector3;
		}
		else
		{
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
			widget.CubeTransform.LocalScale = MathExtensions.RoundDecimal(initialAttachedScale, 2);
		}
		DirtyObject(playerIndex);
	}

	private void ResetWidgets(MovementRotationScaleWidget widget, int playerID)
	{
		UndoRedoManager.Instance.GenerateID(playerID);
		_ = widget.CubeTransform != null;
		widget.IsRotating = false;
		widget.IsMoving = false;
		widget.IsScaling = false;
	}

	private void DirtyObject(int playerIndex)
	{
		if (ItemManager.Instance.ItemInEdition != null)
		{
			ItemManager.Instance.ItemInEditionDirtyFrames = 2;
		}
		UI.Get<UIPrefabEditor>(playerIndex).SetSaveFlag();
	}
}
