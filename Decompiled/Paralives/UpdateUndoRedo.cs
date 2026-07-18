using Setting;
using UnityEngine;

public class UpdateUndoRedo : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.UndoRedo.ClearActionsStartID > 0)
		{
			UndoRedoManager.Instance.CleanupActionsBetweenIDs(player.PlayerIndex, player.UndoRedo.ClearActionsStartID, player.UndoRedo.ClearActionsEndID);
			player.UndoRedo.ClearActionsStartID = 0;
			player.UndoRedo.ClearActionsEndID = 0;
		}
		if (!player.CanUndoRedo() || ItemManager.Instance.AnimatedItems.Count > 0 || SegmentManager.Instance.AnimatedSegments.Count > 0 || WallMeshCreationManager.Instance.HasRequests)
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		if (hybridPlayer.HasInputFieldFocused)
		{
			return;
		}
		UIForm orNull = UI.GetOrNull<UIForm>(player.PlayerIndex);
		if (!(orNull != null) || !orNull.IsVisible)
		{
			bool flag = false;
			bool flag2 = false;
			if (hybridPlayer.ButtonUndo.Down || hybridPlayer.Player.HasPressedUndoButton)
			{
				flag = true;
			}
			else if (hybridPlayer.ButtonRedo.Down || hybridPlayer.Player.HasPressedRedoButton)
			{
				flag2 = true;
			}
			if (hybridPlayer.Player.HasPressedUndoButton)
			{
				hybridPlayer.Player.HasPressedUndoButton = false;
			}
			if (hybridPlayer.Player.HasPressedRedoButton)
			{
				hybridPlayer.Player.HasPressedRedoButton = false;
			}
			if (flag2 || flag)
			{
				player.LastStartUndoRedoTime = Time.unscaledTime;
			}
			UndoRedo undoRedo = Settings.Get<UndoRedo>();
			bool flag3 = Time.unscaledTime - player.LastStartUndoRedoTime > undoRedo.HeldKeyDelayStartOffset && Time.unscaledTime - player.LastActionUndoRedoTime > undoRedo.HeldKeyDelay;
			if (flag || (hybridPlayer.ButtonUndo.Pressed && flag3))
			{
				UndoRedo(player, undo: true);
			}
			else if (flag2 || (hybridPlayer.ButtonRedo.Pressed && flag3))
			{
				UndoRedo(player, undo: false);
			}
		}
	}

	private void UndoRedo(Player player, bool undo)
	{
		player.LastActionUndoRedoTime = Time.unscaledTime;
		int targetActionID = UndoRedoManager.Instance.GetTargetActionID(player.PlayerIndex, undo);
		if ((!undo || targetActionID != int.MinValue) && (undo || targetActionID != int.MaxValue))
		{
			(undo ? Settings.Get<Audio>().General.AudioUndo : Settings.Get<Audio>().General.AudioRedo).Play();
			UndoRedoManager.Instance.UndoRedoActions(player.PlayerIndex, targetActionID, undo);
			if (undo)
			{
				player.UndoRedo.ActionCursor = targetActionID;
			}
			else
			{
				player.UndoRedo.ActionCursor = targetActionID + 1;
			}
		}
	}
}
