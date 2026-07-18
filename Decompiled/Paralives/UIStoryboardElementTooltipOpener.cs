using UnityEngine;

public class UIStoryboardElementTooltipOpener : TooltipOpenerBase
{
	public UIStoryboardElement UIStoryboardElement;

	protected override void OnShowTooltip()
	{
		if (!(UIStoryboardElement == null) && !UIStoryboardElement.UIStoryboards.IsDraggingOrResizingAnElement)
		{
			UI.Get<UITooltipGenericSimple>(0).Show(GetComponent<RectTransform>(), UIStoryboardElement.LabelNameTranslatedText.Text.text);
		}
	}

	protected override void OnHideTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UI.GetOrNull<UITooltipGenericSimple>(playerIndex)?.Hide();
		}
	}
}
