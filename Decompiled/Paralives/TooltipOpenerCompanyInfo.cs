using UnityEngine;

public class TooltipOpenerCompanyInfo : TooltipOpenerBase
{
	public RectTransform RectTransformToPlaceTheTooltipNextTo;

	public ulong CompanyGUID { get; set; }

	protected override void OnShowTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UI.Get<UITooltipCompanyInfo>(playerIndex).Show(this, RectTransformToPlaceTheTooltipNextTo);
			UITooltipOccupationOffersApplicationPoints orNull = UI.GetOrNull<UITooltipOccupationOffersApplicationPoints>(playerIndex);
			if (orNull != null)
			{
				orNull.Hide();
			}
		}
		else
		{
			Debug.Log("Could not open tooltip with TooltipOpenerCompanyInfo because a parent UIWindow could not be found.");
		}
	}

	protected override void OnHideTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UITooltipCompanyInfo orNull = UI.GetOrNull<UITooltipCompanyInfo>(playerIndex);
			if (orNull != null)
			{
				orNull.Hide();
			}
		}
	}
}
