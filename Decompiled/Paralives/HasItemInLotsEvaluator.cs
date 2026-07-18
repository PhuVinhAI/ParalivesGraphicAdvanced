using System.Collections.Generic;
using Setting;

public class HasItemInLotsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		List<AssetLot> list = new List<AssetLot>();
		if (requirement.CheckContextDataLots)
		{
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(data.LotGUID);
			if (lotByGUID != null)
			{
				list.Add(lotByGUID);
			}
		}
		if (requirement.CheckCurrentHouseholdLots)
		{
			list.AddRange(HouseholdManager.Instance.CurrentPlayerHouseholdLots);
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].ItemsByCatalogueGUID.ContainsKey(requirement.CatalogueItem))
			{
				return list[i].ItemsByCatalogueGUID[requirement.CatalogueItem] > 0;
			}
			int num = 0;
			for (int j = 0; j < list[i].LotItems.Count; j++)
			{
				ItemObjectRoot itemObjectRoot = list[i].LotItems[j];
				if (!(itemObjectRoot == null) && itemObjectRoot.isActiveAndEnabled && itemObjectRoot.CatalogueGUID == requirement.CatalogueItem)
				{
					num++;
				}
			}
			list[i].ItemsByCatalogueGUID.Add(requirement.CatalogueItem, num);
			if (num > 0)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.CatalogueItem == 0L)
		{
			return "Has item [...] in lots";
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(requirement.CatalogueItem);
		if (itemByGUID == null)
		{
			return "Has item [null] in lots";
		}
		return "Has item " + itemByGUID.DisplayName + " in lots";
	}
}
