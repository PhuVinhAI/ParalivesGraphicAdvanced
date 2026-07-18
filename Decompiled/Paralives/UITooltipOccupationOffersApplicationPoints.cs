using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITooltipOccupationOffersApplicationPoints : UIWindow
{
	[Header("References")]
	public UIList UIListApplicationPointsItem;

	public TextMeshProUGUI LabelTotalPoints;

	public TextMeshProUGUI LabelRequiredPoints;

	public Color ColorTotalNotQualified;

	public Color ColorTotalCanApply;

	[Header("Layout Rebuilding for ContentSizeFitters")]
	public RectTransform ElementsContainer;

	public RectTransformPlacement TooltipPlacement;

	public void Show(RectTransform sourceRectTransform, AssetCharacter assetCharacter, OccupationOffer offer)
	{
		if (offer == null)
		{
			return;
		}
		int index = 0;
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(offer.Occupation);
		foreach (var item2 in OccupationsManager.Instance.GetApplicationPointsBreakdown(assetCharacter, occupationByGUID, offer))
		{
			object obj;
			if (item2.points != 0)
			{
				int item = item2.points;
				obj = item.ToString() ?? "";
			}
			else
			{
				obj = "-";
			}
			string points = (string)obj;
			UIListApplicationPointsItem.GetOrReplaceItemAtIndex<UIOccupationOffersApplicationPointsItem>(index++).Refresh(item2.applicationBonus, item2.parameters, points);
		}
		UIListApplicationPointsItem.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		int characterTotalApplicationPoints = OccupationsManager.Instance.GetCharacterTotalApplicationPoints(assetCharacter, occupationByGUID, offer);
		LabelTotalPoints.text = characterTotalApplicationPoints.ToString() ?? "";
		LabelRequiredPoints.text = offer.RequiredApplicationPoints.ToString() ?? "";
		LabelRequiredPoints.color = ((characterTotalApplicationPoints >= offer.RequiredApplicationPoints) ? ColorTotalCanApply : ColorTotalNotQualified);
		Show();
		TooltipPlacement.Place(sourceRectTransform, 0.5f);
		LayoutRebuilder.ForceRebuildLayoutImmediate(ElementsContainer);
	}
}
