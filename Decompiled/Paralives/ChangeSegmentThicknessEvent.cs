using Setting;
using UnityEngine;

public class ChangeSegmentThicknessEvent : ParaMessageSystem<MessageChangeSegmentThickness>
{
	public override void UpdateMessage(MessageChangeSegmentThickness message)
	{
		SegmentWallObject segmentWallObject = message.SegmentToChange as SegmentWallObject;
		if (!(segmentWallObject == null))
		{
			int thickness = segmentWallObject.Thickness;
			Wall wall = Settings.Get<Wall>();
			int value = thickness + (message.IncreaseThickness ? 1 : (-1));
			value = (segmentWallObject.Thickness = Mathf.Clamp(value, wall.MinThickness, wall.MaxThickness));
			UndoRedoManager.Instance.AddAction(new ChangeWallThicknessAction
			{
				Wall = segmentWallObject,
				HasIncreasedThickness = message.IncreaseThickness
			}, message.PlayerIndex);
			SegmentManager.Instance.DirtyMeshes.AddUnique(segmentWallObject);
			SegmentManager.Instance.RefreshConnectedSegmentsMeshes(segmentWallObject);
			SystemManager.Instance.RegisterMessage(new MessageUpdateConnectItemOnSegment
			{
				PlayerIndex = message.PlayerIndex,
				SegmentToChange = message.SegmentToChange,
				OldThickness = thickness,
				NewThickness = value
			});
			if (message.IncreaseThickness)
			{
				Settings.Get<Audio>().BuildMode.AudioWallThicknessMore.Play(new AudioUserActionData
				{
					Float = value
				});
			}
			else
			{
				Settings.Get<Audio>().BuildMode.AudioWallThicknessLess.Play(new AudioUserActionData
				{
					Float = value
				});
			}
			PathfindingManager.Instance.DirtyObjectLists.AddDirty(segmentWallObject);
			LotManager.Instance.SetLotAssetOrTownLotSaveDirty(segmentWallObject.LotPlacedOnGUID);
		}
	}
}
