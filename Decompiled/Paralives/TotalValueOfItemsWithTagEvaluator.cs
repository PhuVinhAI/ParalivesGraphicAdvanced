using System.Collections.Generic;
using Setting;

public class TotalValueOfItemsWithTagEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		List<ulong> ownedLotsOfCharacterHousehold = HouseholdManager.Instance.GetOwnedLotsOfCharacterHousehold(characterByGUID);
		int num = 0;
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		Items items = Settings.Get<Items>();
		foreach (ulong item in ownedLotsOfCharacterHousehold)
		{
			foreach (ItemObjectRoot lotItem in ItemManager.Instance.GetLotItems(item))
			{
				CatalogueItem itemByGUID = items.GetItemByGUID(lotItem.CatalogueGUID);
				if (itemByGUID == null || itemByGUID.Tag == null)
				{
					continue;
				}
				UlongAndGuid[] tag = itemByGUID.Tag;
				foreach (UlongAndGuid ulongAndGuid in tag)
				{
					if (buildModeCatalogTags.IsTagOrChildOfTag(ulongAndGuid, requirement.CatalogueItemTag, force: true))
					{
						num += lotItem.GetPrice();
					}
				}
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}
}
