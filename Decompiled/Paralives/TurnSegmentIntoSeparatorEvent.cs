using System.Collections.Generic;
using Setting;

public class TurnSegmentIntoSeparatorEvent : ParaMessageSystem<MessageTurnSegmentIntoSeparator>
{
	public override void UpdateMessage(MessageTurnSegmentIntoSeparator message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		int actionID = UndoRedoManager.Instance.GenerateID(player.PlayerIndex);
		SegmentObject segment = message.Segment;
		if (segment == null)
		{
			return;
		}
		int num = 0;
		SegmentManager.Instance.RefreshConnectedSegmentsMeshes(segment);
		Settings.Get<Audio>().BuildMode.AudioHideSegment.Play();
		foreach (SegmentWallSectionObject wallSection in (segment as SegmentWallObject).WallSections)
		{
			if (!wallSection.gameObject.activeInHierarchy || wallSection.DisabledByUser)
			{
				continue;
			}
			foreach (ItemObjectRoot itemsOnThi in wallSection.ItemsOnThis)
			{
				if (itemsOnThi.gameObject.activeInHierarchy)
				{
					ItemManager.Instance.DirtyItemOnWall.AddUnique(itemsOnThi);
				}
			}
			num += MoneyManager.GetWallSectionCost(wallSection);
			UndoRedoManager.Instance.AddAction(new DeleteWallSectionAction
			{
				ActionID = actionID,
				WallSection = wallSection,
				Nodes = new List<NodeObject> { segment.NodeA, segment.NodeB },
				StartHeight = wallSection.StartHeight,
				EndHeight = wallSection.EndHeight,
				ColorsA = wallSection.ColorsSideA,
				ColorsB = wallSection.ColorsSideB,
				SurfaceAGUID = wallSection.SurfaceSideAGUID,
				SurfaceBGUID = wallSection.SurfaceSideBGUID,
				MoneyChange = num
			}, message.PlayerIndex);
			wallSection.gameObject.SetActive(value: false);
			wallSection.DisabledByUser = true;
		}
		MoneyManager.Instance.ChangeMoney(num, player.PlayerIndex, "UpdateMessage", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Messages\\Segments\\MessageTurnSegmentIntoSeparator.cs", 53);
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(segment);
		player.SegmentBulldozed = null;
		player.SegmentSelected = null;
		player.SegmentHovered = null;
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(segment.LotPlacedOnGUID);
	}
}
