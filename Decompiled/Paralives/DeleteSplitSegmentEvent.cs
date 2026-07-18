using UnityEngine;

public class DeleteSplitSegmentEvent : ParaMessageSystem<MessageDeleteSplitSegment>
{
	public override void UpdateMessage(MessageDeleteSplitSegment message)
	{
		int moneyChange = 0;
		UndoRedoAction actionByID = UndoRedoManager.Instance.GetActionByID(message.PlayerIndex, message.ActionID);
		if (!message.AutoSplit)
		{
			bool redoOnly = false;
			if (actionByID.GetType() == typeof(CreateSegmentAction))
			{
				CreateSegmentAction obj = actionByID as CreateSegmentAction;
				if (obj.Segment == message.SegmentToSplit)
				{
					redoOnly = true;
				}
				SegmentObject segment = obj.Segment;
				int num = 0;
				if (segment.SegmentType == SegmentTypes.Wall)
				{
					num = MoneyManager.GetWallCostFromWall(segment as SegmentWallObject);
				}
				moneyChange = message.OldCost - num;
			}
			UndoRedoManager.Instance.AddAction(new DeleteSegmentAction
			{
				Segment = message.SegmentToSplit,
				ActionID = message.ActionID,
				RedoOnly = redoOnly
			}, message.PlayerIndex);
			message.SegmentToSplit.gameObject.SetActive(value: false);
		}
		if (message.IsWall)
		{
			foreach (SegmentWallSectionObject wallSection in (message.SegmentToSplit as SegmentWallObject).WallSections)
			{
				foreach (ItemObjectRoot itemsOnThi in wallSection.ItemsOnThis)
				{
					ItemManager.Instance.DirtyItemOnWall.AddUnique(itemsOnThi);
				}
				(message.SegmentToSplit as SegmentWallObject).IsOutline = false;
				wallSection.gameObject.SetActive(value: false);
			}
		}
		if (actionByID.GetType() == typeof(CreateSegmentAction))
		{
			actionByID.MoneyChange = moneyChange;
		}
		message.SegmentToSplit.NodeA.ConnectedSegments.Remove(message.SegmentToSplit);
		message.SegmentToSplit.NodeB.ConnectedSegments.Remove(message.SegmentToSplit);
		if (message.AutoSplit)
		{
			SegmentManager.Instance.AllSegments.Remove(message.SegmentToSplit);
			SegmentManager.Instance.RemoveSegmentFromLot(message.SegmentToSplit);
			Object.Destroy(message.SegmentToSplit.gameObject);
		}
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
	}
}
