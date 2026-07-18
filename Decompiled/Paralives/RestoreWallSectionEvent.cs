using System.Collections.Generic;
using Setting;

public class RestoreWallSectionEvent : ParaMessageSystem<MessageRestoreWallSection>
{
	public override void UpdateMessage(MessageRestoreWallSection message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		if (player.SegmentSectionSelectedIndex != -1)
		{
			SegmentObject segmentToRestore = message.SegmentToRestore;
			SegmentWallSectionObject segmentWallSectionObject = (segmentToRestore as SegmentWallObject).WallSections[player.SegmentSectionSelectedIndex];
			int wallSectionCost = MoneyManager.GetWallSectionCost(segmentWallSectionObject);
			if (MoneyManager.Instance.CanPurchase(wallSectionCost))
			{
				SegmentManager.Instance.DirtyDisabledButVisibleVerticalSections.Remove(segmentWallSectionObject);
				UndoRedoManager.Instance.AddAction(new RestoreWallSectionAction
				{
					WallSection = segmentWallSectionObject,
					Nodes = new List<NodeObject> { segmentToRestore.NodeA, segmentToRestore.NodeB },
					StartHeight = segmentWallSectionObject.StartHeight,
					EndHeight = segmentWallSectionObject.EndHeight,
					ColorsA = segmentWallSectionObject.ColorsSideA,
					ColorsB = segmentWallSectionObject.ColorsSideB,
					SurfaceAGUID = segmentWallSectionObject.SurfaceSideAGUID,
					SurfaceBGUID = segmentWallSectionObject.SurfaceSideBGUID,
					MoneyChange = -wallSectionCost
				}, message.PlayerIndex);
				MoneyManager.Instance.ChangeMoney(-wallSectionCost, player.PlayerIndex, "UpdateMessage", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Messages\\Segments\\MessageRestoreWallSection.cs", 33);
				segmentWallSectionObject.DisabledButVisible = false;
				segmentWallSectionObject.DisabledByUser = false;
				SegmentManager.Instance.DirtyMaterials.AddUnique(segmentToRestore);
				SegmentManager.Instance.RefreshConnectedSegmentsMeshes(segmentToRestore);
				PathfindingManager.Instance.DirtyObjectLists.AddDirty(segmentToRestore);
				Settings.Get<Audio>().BuildMode.AudioSeparatorConvertWall.Play();
			}
			else
			{
				UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_CannotAffordWall"));
			}
		}
	}
}
