using Setting;
using UnityEngine;

public class TooltipOpenerOccupationApplicationPoints : TooltipOpenerBase
{
	public AssetCharacter AssetCharacter { get; set; }

	public OccupationOffer OccupationOffer { get; set; }

	protected override void OnShowTooltip()
	{
		if (AssetCharacter != null && OccupationOffer != null)
		{
			if (GetPlayerOwnerIndex(out var playerIndex))
			{
				UI.Get<UITooltipOccupationOffersApplicationPoints>(playerIndex).Show(GetComponent<RectTransform>(), AssetCharacter, OccupationOffer);
			}
			else
			{
				Debug.Log("Could not open tooltip with TooltipOpenerSimple because a parent UIWindow could not be found.");
			}
		}
	}

	protected override void OnHideTooltip()
	{
		if (GetPlayerOwnerIndex(out var playerIndex))
		{
			UI.GetOrNull<UITooltipOccupationOffersApplicationPoints>(playerIndex)?.Hide();
		}
	}
}
