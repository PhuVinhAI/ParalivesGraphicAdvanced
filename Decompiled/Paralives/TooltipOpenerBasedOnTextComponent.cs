using TMPro;
using UnityEngine;

public class TooltipOpenerBasedOnTextComponent : TooltipOpenerBase
{
	public TextMeshProUGUI TextMeshProUIText;

	protected override void OnShowTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UI.Get<UITooltipGenericSimple>(playerIndex).Show(GetComponent<RectTransform>(), TextMeshProUIText.text);
		}
		else
		{
			Debug.Log("Could not open tooltip with TooltipOpenerSimple because a parent UIWindow could not be found.");
		}
	}

	protected override void OnHideTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UI.Get<UITooltipGenericSimple>(playerIndex).Hide();
		}
	}
}
