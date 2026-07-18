using System;

public class TooltipOpenerActionCallback : TooltipOpenerBase
{
	public UIWindow UITooltipPrefab;

	public Action OnTooltipReadyToShow { get; set; }

	public Action OnTooltipReadyToHide { get; set; }

	protected override void OnShowTooltip()
	{
		OnTooltipReadyToShow?.Invoke();
	}

	protected override void OnHideTooltip()
	{
		OnTooltipReadyToHide?.Invoke();
	}
}
