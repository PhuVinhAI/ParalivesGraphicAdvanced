using Setting;
using UnityEngine;

public class ChangeItemSwatchEvent : ParaMessageSystem<MessageChangeItemSwatch>
{
	public override void UpdateMessage(MessageChangeItemSwatch message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ItemObjectRoot itemObjectRoot = message.Item;
		if (itemObjectRoot == null)
		{
			itemObjectRoot = ((player.ItemSelected != null && player.ItemSelected == player.ItemSelectedPreviousFrame) ? player.ItemSelected : player.ItemSelectedPreviousFrame);
		}
		if (itemObjectRoot == null)
		{
			return;
		}
		Swatch swatch = message.Swatch;
		itemObjectRoot.PreviewColors = null;
		Color[] colors = itemObjectRoot.Colors;
		ulong[] surfaceOverrides = itemObjectRoot.SurfaceOverrides;
		Color[] array = colors;
		ulong[] array2 = surfaceOverrides;
		if (swatch != null)
		{
			array = swatch.GetColors();
			array2 = swatch.GetSurfaceOverrides();
		}
		if (colors == null)
		{
			itemObjectRoot.Colors = array;
		}
		if (swatch != null && !swatch.HasSameColors(itemObjectRoot.Colors))
		{
			UndoRedoManager.Instance.AddAction(new ChangeItemColorAction
			{
				Item = itemObjectRoot,
				OldColors = colors,
				NewColors = array,
				OldSurfaceOverride = surfaceOverrides,
				NewSurfaceOverride = array2
			}, player.PlayerIndex);
		}
		itemObjectRoot.Colors = array;
		itemObjectRoot.SurfaceOverrides = array2;
		foreach (ItemMeshReference child in itemObjectRoot.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.Add(child);
		}
		foreach (ItemObjectText child2 in itemObjectRoot.GetChildren<ItemObjectText>())
		{
			ItemManager.Instance.DirtyTexts.Add(child2);
		}
		foreach (ItemObjectLight child3 in itemObjectRoot.GetChildren<ItemObjectLight>())
		{
			if (child3.LightColorMethod == LightColorMethod.BySwatch)
			{
				child3.Light.color = array[^1];
			}
		}
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(itemObjectRoot.LotPlacedOnGUID);
	}
}
