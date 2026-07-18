using Setting;
using UnityEngine;

public class ChangeItemColorAction : UndoRedoAction
{
	public ItemObjectRoot Item;

	public Color[] OldColors;

	public Color[] NewColors;

	public ulong[] OldSurfaceOverride;

	public ulong[] NewSurfaceOverride;

	public override void Undo()
	{
		SetColorItem(OldColors, OldSurfaceOverride);
	}

	public override void Redo()
	{
		SetColorItem(NewColors, NewSurfaceOverride);
	}

	private void SetColorItem(Color[] colors, ulong[] surfaceOverrides)
	{
		Item.Colors = colors;
		Item.SurfaceOverrides = surfaceOverrides;
		Swatch swatchByColor = SwatchManager.Instance.GetSwatchByColor(colors, 0uL);
		UISwatchSelection orNull = UI.GetOrNull<UISwatchSelection>(base.PlayerIndex);
		if (orNull != null)
		{
			orNull.SwatchList.RefreshSelected(swatchByColor?.GUID ?? 0);
		}
		ItemMeshReference[] componentsInChildren = Item.GetComponentsInChildren<ItemMeshReference>();
		foreach (ItemMeshReference item in componentsInChildren)
		{
			ItemManager.Instance.DirtyMaterials.AddUnique(item);
		}
		foreach (ItemObjectText child in Item.GetChildren<ItemObjectText>())
		{
			ItemManager.Instance.DirtyTexts.AddUnique(child);
		}
	}
}
