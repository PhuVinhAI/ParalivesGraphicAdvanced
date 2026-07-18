using System;

public class UIContextMenuItemData
{
	public string ItemName;

	public string ItemDescriptionToDisplayInFooterAndTooltip;

	public int ItemIndex;

	public ulong ItemGUID;

	public bool IsOn;

	public bool AlwaysVisibleNoMatterTheSearchFilter;

	public Action ClickAction;
}
