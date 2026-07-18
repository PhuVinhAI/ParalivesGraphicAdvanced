using Setting;
using UnityEngine;

public class TooltipOpenerWithPage : TooltipOpenerBase
{
	public string DisplayNameOrGUIDOfPageToShow;

	protected override void OnShowTooltip()
	{
		if (DisplayNameOrGUIDOfPageToShow == null || DisplayNameOrGUIDOfPageToShow == string.Empty)
		{
			return;
		}
		Page pageByDisplayName = Settings.Get<Pages>().GetPageByDisplayName(DisplayNameOrGUIDOfPageToShow);
		if (pageByDisplayName != null)
		{
			if (GetPlayerOwnerIndex(out var playerIndex))
			{
				UI.Get<UITooltipWithPage>(playerIndex).Show(GetComponent<RectTransform>(), pageByDisplayName);
			}
			else
			{
				Debug.Log("Could not open tooltip with TooltipOpenerWithPage because a parent UIWindow could not be found.");
			}
		}
	}

	protected override void OnHideTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UI.GetOrNull<UITooltipWithPage>(playerIndex)?.Hide();
		}
	}
}
