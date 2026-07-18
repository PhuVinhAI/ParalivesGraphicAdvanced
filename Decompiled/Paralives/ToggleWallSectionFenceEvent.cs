using System.Collections.Generic;
using Setting;
using UnityEngine;

public class ToggleWallSectionFenceEvent : ParaMessageSystem<MessageToggleWallSectionFence>
{
	public override void UpdateMessage(MessageToggleWallSectionFence message)
	{
		SegmentWallObject segmentWallObject = message.WallToToggle as SegmentWallObject;
		SegmentWallSectionObject segmentWallSectionObject = segmentWallObject.WallSections[segmentWallObject.WallSections.Count - 1];
		if (segmentWallSectionObject.IsFence && message.IsFence && segmentWallSectionObject.FenceGUID == message.FenceGUID && SwatchManager.Instance.CompareColors(message.Colors, segmentWallSectionObject.FenceColors))
		{
			return;
		}
		int num = MoneyManager.GetWallSectionCost(segmentWallSectionObject);
		if (segmentWallSectionObject.DisabledByUser)
		{
			num = 0;
		}
		bool isFence = segmentWallSectionObject.IsFence;
		bool isFence2 = message.IsFence;
		ulong fenceGUID = segmentWallSectionObject.FenceGUID;
		ulong fenceGUID2 = message.FenceGUID;
		Color[] fenceColors = segmentWallSectionObject.FenceColors;
		Color[] colors = message.Colors;
		segmentWallSectionObject.IsFence = message.IsFence;
		if (segmentWallSectionObject.IsFence)
		{
			segmentWallSectionObject.FenceGUID = message.FenceGUID;
			segmentWallSectionObject.FenceColors = message.Colors;
		}
		int wallSectionCost = MoneyManager.GetWallSectionCost(segmentWallSectionObject);
		int num2 = num - wallSectionCost;
		if (!MoneyManager.Instance.CanPurchase(-num2))
		{
			segmentWallSectionObject.IsFence = !message.IsFence;
			if (message.IsFence)
			{
				UI.Get<UIFloatingText>(0).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_CannotAffordFenceSwitch"), PlayerManager.Instance.Players[message.PlayerIndex].CurrentObjectRaycastWorldPosition);
			}
			else
			{
				UI.Get<UIFloatingText>(0).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_CannotAffordWallSwitch"), PlayerManager.Instance.Players[message.PlayerIndex].CurrentObjectRaycastWorldPosition);
			}
			return;
		}
		List<bool> list = new List<bool>();
		foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
		{
			list.Add(wallSection.DisabledByUser);
			wallSection.DisabledByUser = false;
			wallSection.DisabledButVisible = false;
			foreach (MoldingObject molding in wallSection.Moldings)
			{
				molding.gameObject.SetActive(value: false);
			}
		}
		MoneyManager.Instance.ChangeMoney(num2, 0, "UpdateMessage", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Messages\\Segments\\MessageToggleWallSectionFence.cs", 64);
		UndoRedoManager.Instance.AddAction(new ToggleWallSectionFenceAction
		{
			WasFenceBefore = isFence,
			IsFenceAfter = isFence2,
			Wall = segmentWallObject,
			MoneyChange = num2,
			FenceGUIDAfter = fenceGUID2,
			FenceGUIDBefore = fenceGUID,
			ColorsBefore = fenceColors,
			ColorsAfter = colors,
			DisabledBefore = list
		}, message.PlayerIndex);
		foreach (ItemObjectRoot itemsOnThi in segmentWallSectionObject.ItemsOnThis)
		{
			if (itemsOnThi.gameObject.activeInHierarchy)
			{
				SystemManager.Instance.RegisterMessage(new MessageDeleteItem
				{
					ItemToDelete = itemsOnThi,
					CombineWithLastUndoRedo = true,
					PlayerIndex = message.PlayerIndex
				});
			}
		}
		Settings.Get<Audio>().BuildMode.AudioBuildFenceConvertWall.Play();
		SegmentManager.Instance.DirtyMaterials.AddUnique(segmentWallObject);
		SegmentManager.Instance.RefreshConnectedSegmentsMeshes(segmentWallObject);
		SegmentManager.Instance.DirtyMeshes.AddUnique(segmentWallObject);
	}
}
