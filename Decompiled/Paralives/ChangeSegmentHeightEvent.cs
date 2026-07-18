using Setting;
using UnityEngine;

public class ChangeSegmentHeightEvent : ParaMessageSystem<MessageChangeSegmentHeight>
{
	public override void UpdateMessage(MessageChangeSegmentHeight message)
	{
		int difference = message.Difference;
		if (difference == 0)
		{
			return;
		}
		SegmentWallObject segmentWallObject = message.SegmentToChange as SegmentWallObject;
		float num = 0f;
		int cluster = segmentWallObject.Cluster;
		int height = segmentWallObject.Height;
		Wall wall = Settings.Get<Wall>();
		int layer = segmentWallObject.Layer;
		int num2 = height;
		bool flag = true;
		foreach (SegmentObject segmentsInOwnLot in SegmentManager.Instance.GetSegmentsInOwnLots())
		{
			if (segmentsInOwnLot.SegmentType != SegmentTypes.Wall || segmentsInOwnLot.Layer != layer || segmentsInOwnLot.Cluster != cluster || !segmentsInOwnLot.gameObject.activeInHierarchy)
			{
				continue;
			}
			num += Vector3.Distance(segmentsInOwnLot.NodeA.Position, segmentsInOwnLot.NodeB.Position);
			if (difference >= 0)
			{
				continue;
			}
			foreach (SegmentWallSectionObject wallSection in (segmentsInOwnLot as SegmentWallObject).WallSections)
			{
				if (wallSection.StartHeight == num2 - 1)
				{
					flag = false;
				}
			}
		}
		if (!flag)
		{
			UI.Get<UIFloatingText>(message.PlayerIndex).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_CannotLowerWallsBelowPlatform"));
			return;
		}
		Settings.Get<Audio>().BuildMode.AudioChangeHeightSegment.Play();
		int num3 = MoneyManager.GetWallCost(1, num) * difference;
		if (height + difference > wall.MaxHeightSteps)
		{
			UI.Get<UIFloatingText>(message.PlayerIndex).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_AtWallsMaxHeight"));
		}
		else if (MoneyManager.Instance.CanPurchase(num3))
		{
			difference = Mathf.Clamp(height + difference, wall.MinHeightSteps, wall.MaxHeightSteps) - height;
			ChangeWallHeightAction changeWallHeightAction = new ChangeWallHeightAction
			{
				Wall = segmentWallObject,
				Difference = difference,
				MoneyChange = num3
			};
			MoneyManager.Instance.ChangeMoney(-num3, message.PlayerIndex, "UpdateMessage", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Messages\\Segments\\MessageChangeSegmentHeight.cs", 72);
			UndoRedoManager.Instance.AddAction(changeWallHeightAction, message.PlayerIndex);
			changeWallHeightAction.Redo();
		}
		else
		{
			UI.Get<UIFloatingText>(message.PlayerIndex).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_RaisingWallCost", (num3 * -1).ToString()));
		}
	}
}
