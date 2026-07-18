using Setting;
using UnityEngine;

public class ChangeSegmentSwatchAction : UndoRedoAction
{
	public SegmentWallSectionObject WallSection;

	public Color[] OldColors;

	public Color[] NewColors;

	public bool SideA;

	public bool IsFence;

	public override void Undo()
	{
		SetColorItem(OldColors);
	}

	public override void Redo()
	{
		SetColorItem(NewColors);
	}

	private void SetColorItem(Color[] colors)
	{
		if (IsFence)
		{
			WallSection.FenceColors = colors;
		}
		else if (SideA)
		{
			WallSection.ColorsSideA = colors;
		}
		else
		{
			WallSection.ColorsSideB = colors;
		}
		Swatch swatchByColor = SwatchManager.Instance.GetSwatchByColor(colors, 0uL);
		UISwatchSelection orNull = UI.GetOrNull<UISwatchSelection>(base.PlayerIndex);
		if (orNull != null)
		{
			orNull.SwatchList.RefreshSelected(swatchByColor?.GUID ?? 0);
		}
		SegmentManager.Instance.DirtyMaterials.AddUnique(WallSection.Wall);
	}
}
