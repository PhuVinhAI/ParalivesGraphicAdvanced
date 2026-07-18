using System.Collections.Generic;
using Setting;

public class HasANumberOfItemsInLotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return EvaluateSince(requirement, data).evaluatesTrue;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		int num = 0;
		List<AssetLot> currentPlayerHouseholdLots = HouseholdManager.Instance.CurrentPlayerHouseholdLots;
		for (int i = 0; i < currentPlayerHouseholdLots.Count; i++)
		{
			if (requirement.CatalogueItemTag != 0L && currentPlayerHouseholdLots[i].ItemsByTag.ContainsKey(requirement.CatalogueItemTag))
			{
				num += currentPlayerHouseholdLots[i].ItemsByTag[requirement.CatalogueItemTag].Count;
			}
			else
			{
				if (requirement.CatalogueItem == 0L)
				{
					continue;
				}
				if (currentPlayerHouseholdLots[i].ItemsByCatalogueGUID.ContainsKey(requirement.CatalogueItem))
				{
					num += currentPlayerHouseholdLots[i].ItemsByCatalogueGUID[requirement.CatalogueItem];
					continue;
				}
				int num2 = 0;
				for (int j = 0; j < currentPlayerHouseholdLots[i].LotItems.Count; j++)
				{
					ItemObjectRoot itemObjectRoot = currentPlayerHouseholdLots[i].LotItems[j];
					if (!(itemObjectRoot == null) && itemObjectRoot.isActiveAndEnabled && itemObjectRoot.CatalogueGUID == requirement.CatalogueItem)
					{
						num++;
						num2++;
					}
				}
				currentPlayerHouseholdLots[i].ItemsByCatalogueGUID.Add(requirement.CatalogueItem, num2);
			}
		}
		bool item = ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
		float item2 = (float)num / requirement.Value;
		return (evaluatesTrue: item, progress: item2);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.CatalogueItem != 0L)
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(requirement.CatalogueItem);
			if (itemByGUID == null)
			{
				return $"Has {requirement.Rule} {requirement.Value} [ITEM] in lot";
			}
			return $"Has {requirement.Rule} {requirement.Value} {itemByGUID.DisplayName} in lot";
		}
		if (requirement.CatalogueItemTag != 0L)
		{
			BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(requirement.CatalogueItemTag);
			if (tagByGUID == null)
			{
				return $"Has {requirement.Rule} {requirement.Value}  item with tag [NULL] in lot";
			}
			return $"Has {requirement.Rule} {requirement.Value} items with tag {tagByGUID.DisplayName} in lot";
		}
		return $"Has {requirement.Rule} {requirement.Value} [ITEM] in lot";
	}
}
