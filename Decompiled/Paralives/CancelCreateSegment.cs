using Setting;
using UnityEngine;

public class CancelCreateSegment : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		if (player.SegmentInPlacement == null || (!hybridPlayer.ButtonCancel.Down && !hybridPlayer.ButtonUndo.Down && !player.PlayerActionBlockedByUIWindow && player.State == GameStates.PlaceSegment && !hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick))
		{
			return;
		}
		if (hybridPlayer.ButtonUndo.Down)
		{
			player.LastStartUndoRedoTime = Time.unscaledTime;
		}
		if (hybridPlayer.ButtonCancel.Down)
		{
			Settings.Get<Audio>().BuildMode.AudioWallPlaceCancel.Play();
		}
		if (hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick)
		{
			hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick = false;
		}
		SegmentObject segmentInPlacement = player.SegmentInPlacement;
		SegmentManager.Instance.AllSegments.Remove(segmentInPlacement);
		SegmentManager.Instance.RemoveSegmentFromLot(segmentInPlacement);
		SegmentManager.Instance.RefreshConnectedSegmentsMeshes(segmentInPlacement);
		SegmentManager.Instance.DestroyOneSegment(segmentInPlacement);
		NodeManager.Instance.AllNodes.Remove(player.NodeInPlacement);
		NodeManager.Instance.RemoveNodeFromLot(player.NodeInPlacement);
		foreach (NodeObject item in NodeManager.Instance.NodesInPlacement)
		{
			Object.Destroy(item.gameObject);
		}
		NodeManager.Instance.NodesInPlacement.Clear();
		segmentInPlacement.OnDestroy();
		player.NodeInPlacement = null;
		player.SegmentInPlacement = null;
		SystemManager.Instance.RegisterMessage(new MessageCleanupSegmentPlacement
		{
			PlayerIndex = player.PlayerIndex
		});
		player.IsDoingCancelableAction = false;
		if (player.PlayerActionBlockedByUIWindow)
		{
			player.CatalogueOpened = false;
		}
		player.PreviousGridPosition = Vector3.zero;
	}
}
