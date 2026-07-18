using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateMoveRotateCharacterInPhotoMode : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State != GameStates.Photo)
		{
			return;
		}
		if (WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetMovementRotationScale.GUID) != null)
		{
			player.MovedCharacterInPhotoMode = null;
			player.RotatedCharacterInPhotoMode = null;
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		Vector3 cursorPosition = InputManager.Instance.GetCursorPosition(player.PlayerIndex);
		if (player.MovedCharacterInPhotoMode != null)
		{
			if (hybridPlayer.ButtonConfirm.Down)
			{
				StartRotatingCharacter(player, cursorPosition);
			}
			else
			{
				UpdateMoveCharacter(player, cursorPosition);
			}
		}
		else if (player.RotatedCharacterInPhotoMode != null)
		{
			if (hybridPlayer.ButtonConfirm.Up)
			{
				EndRotatingCharacter(player);
			}
			else
			{
				UpdateRotatingCharacter(player, cursorPosition);
			}
		}
		else if (hybridPlayer.ButtonConfirm.Down && !InputManager.Shift && player.MovedCharacterInPhotoMode == null && player.CurrentRaycastCharacterVisual != null && !InputManager.Instance.IsPointerOverUI(player.PlayerIndex) && CharacterManager.Instance.GetPhotoModeCharacterByGUID(player.CurrentRaycastCharacterVisual.CharacterGUID).GetSelectingPlayer() == player.PlayerIndex)
		{
			StartMovingCharacter(player);
		}
	}

	private void StartMovingCharacter(Player player)
	{
		player.MovedCharacterInPhotoMode = player.CurrentRaycastCharacterVisual.gameObject.transform;
		player.CharacterInPhotoModeShoeHeight = CharacterManager.Instance.GetCharacterByGUID(player.CurrentRaycastCharacterVisual.CharacterGUID).Visual.Data.CharacterYOffset;
		Vector3 currentObjectRaycastWorldPosition = player.CurrentObjectRaycastWorldPosition;
		player.CharacterInPhotoModeOffset = player.MovedCharacterInPhotoMode.position - currentObjectRaycastWorldPosition;
	}

	private void UpdateRotatingCharacter(Player player, Vector3 playerCursorPosition)
	{
		if (!(math.distance(playerCursorPosition, player.CharacterInPhotoModeOffset) >= Settings.Get<SnappingAndAlignment>().MouseDragRotateDistanceTreshold))
		{
			return;
		}
		float3 xZPlanePosition = PlaneCastService.GetXZPlanePosition(player.PlayerIndex, playerCursorPosition, player.RotatedCharacterInPhotoMode.position, 0uL);
		Vector3 vector = (Vector3)xZPlanePosition - player.RotatedCharacterInPhotoMode.position;
		if (!xZPlanePosition.Equals(float3.zero))
		{
			if (player.RotatedCharacterRotationOffset == Vector3.zero)
			{
				player.RotatedCharacterRotationOffset = vector;
			}
			float num = MathExtensions.SignedAngle(math.mul(player.RotatedCharacterInPhotoModeAngle, math.forward()), player.RotatedCharacterRotationOffset, math.up());
			quaternion quaternion2 = math.mul(quaternion.LookRotation(vector, new float3(0f, 1f, 0f)), quaternion.RotateY(0f - num));
			player.RotatedCharacterInPhotoMode.rotation = quaternion2;
			CursorManager.Instance.CurrentCursorGUID = Settings.Get<Cursors>().RotateItemCursor;
		}
	}

	private void EndRotatingCharacter(Player player)
	{
		player.RotatedCharacterInPhotoMode = null;
		player.RotatedCharacterRotationOffset = Vector3.zero;
	}

	private void StartRotatingCharacter(Player player, Vector3 playerCursorPosition)
	{
		player.RotatedCharacterInPhotoMode = player.MovedCharacterInPhotoMode;
		player.CharacterInPhotoModeOffset = playerCursorPosition;
		player.RotatedCharacterInPhotoModeAngle = player.MovedCharacterInPhotoMode.rotation;
		player.MovedCharacterInPhotoMode = null;
	}

	private void UpdateMoveCharacter(Player player, Vector3 playerCursorPosition)
	{
		RaycastHit item = RaycastSystem.ScreenCast(playerCursorPosition, includeTerrain: true).hit;
		player.MovedCharacterInPhotoMode.transform.position = item.point + new Vector3(0f, player.CharacterInPhotoModeShoeHeight, 0f);
		CursorManager.Instance.CurrentCursorGUID = Settings.Get<Cursors>().MoveItemCursor;
	}
}
