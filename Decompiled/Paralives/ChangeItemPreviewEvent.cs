using Setting;
using UnityEngine;

public class ChangeItemPreviewEvent : ParaMessageSystem<MessageChangeItemPreview>
{
	public override void UpdateMessage(MessageChangeItemPreview message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ItemObjectRoot itemObjectRoot = message.Item;
		if (itemObjectRoot == null)
		{
			itemObjectRoot = ((player.ItemSelected != null) ? player.ItemSelected : player.ItemSelectedPreviousFrame);
		}
		if (itemObjectRoot == null)
		{
			return;
		}
		Swatch previewSwatch = message.PreviewSwatch;
		bool num = itemObjectRoot.PreviewColors != null && previewSwatch != null && (previewSwatch.HasSameColors(itemObjectRoot.PreviewColors) || previewSwatch.HasSameColors(itemObjectRoot.Colors));
		bool flag = itemObjectRoot.SurfaceOverridePreviews != null && previewSwatch != null && previewSwatch.HasSameSurfaceOverrides(itemObjectRoot.SurfaceOverridePreviews);
		if (num && flag)
		{
			return;
		}
		if (message.PreviewSwatch != null)
		{
			itemObjectRoot.PreviewColors = previewSwatch.GetColors();
			itemObjectRoot.SurfaceOverridePreviews = previewSwatch.GetSurfaceOverrides();
		}
		else
		{
			itemObjectRoot.PreviewColors = null;
			itemObjectRoot.SurfaceOverridePreviews = null;
		}
		foreach (ItemMeshReference child in itemObjectRoot.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.AddUnique(child);
		}
		foreach (ItemObjectText child2 in itemObjectRoot.GetChildren<ItemObjectText>())
		{
			ItemManager.Instance.DirtyTexts.AddUnique(child2);
		}
		foreach (ItemObjectLight child3 in itemObjectRoot.GetChildren<ItemObjectLight>())
		{
			if (child3.LightColorMethod == LightColorMethod.BySwatch)
			{
				Color color = ((message.PreviewSwatch == null) ? itemObjectRoot.Colors[itemObjectRoot.Colors.Length - 1] : previewSwatch.GetColors()[previewSwatch.GetColors().Length - 1]);
				child3.Light.color = color;
			}
		}
	}
}
