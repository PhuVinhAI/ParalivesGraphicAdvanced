using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class ControlPanel : SettingBase
{
	public ControlPanelCategoryItem[] Categories;

	[Header("Inspector")]
	public bool ForceOnlyOneUnfoldedItemAtATime;

	public bool UnfoldArrayInTheSamePanelInSplitView;
}
