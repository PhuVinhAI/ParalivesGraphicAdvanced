using UnityEngine;

public class TooltipOpenerNumericBreakdown : TooltipOpenerSimple
{
	public bool ShowAboveTextInSimpleTooltip;

	public bool IsVertical;

	public bool IsTooltipVisible => UITooltipNumericBreakdown != null;

	public UITooltipNumericBreakdown UITooltipNumericBreakdown { get; private set; }

	public RectTransform RectTransform { get; private set; }

	protected override void OnShowTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			RectTransform = GetComponent<RectTransform>();
			UITooltipNumericBreakdown = UI.Get<UITooltipNumericBreakdown>(playerIndex);
			UITooltipNumericBreakdown.Show();
			UITooltipNumericBreakdown.TooltipPlacement.Place(RectTransform, 0f, 0f, 15f, IsVertical);
			if (ShowAboveTextInSimpleTooltip)
			{
				base.OnShowTooltip();
			}
		}
		else
		{
			Debug.Log("Could not open tooltip with TooltipOpenerNumericBreakdown because a parent UIWindow could not be found.");
		}
	}

	private void LateUpdate()
	{
		if (IsTooltipVisible && ShowAboveTextInSimpleTooltip && GetPlayerOwnerIndex(out var playerIndex))
		{
			UITooltipGenericSimple uITooltipGenericSimple = UI.Get<UITooltipGenericSimple>(playerIndex);
			uITooltipGenericSimple.TooltipPlacement.Place(UITooltipNumericBreakdown.PanelRectTransform, 1f, 0f, 25f, placeVertically: true);
			string text = ((TranslationKeyOfTextToShow == null || TranslationKeyOfTextToShow.Length == 0) ? TextToShow : TranslationKeyOfTextToShow);
			if (text != null && text.Length != 0)
			{
				uITooltipGenericSimple.UpdateText(text);
			}
		}
	}

	protected override void OnHideTooltip()
	{
		if (IsTooltipVisible)
		{
			UITooltipNumericBreakdown.Hide();
			UITooltipNumericBreakdown = null;
		}
		if (ShowAboveTextInSimpleTooltip)
		{
			base.OnHideTooltip();
		}
	}
}
