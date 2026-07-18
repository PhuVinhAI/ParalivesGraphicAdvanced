using Setting;

public class LotHasItemWithStateEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character.Data.OnLotPerimeterZone == null)
		{
			return false;
		}
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(character.Data.OnLotPerimeterZone.RealLotGUID);
		if (lotByGUID == null)
		{
			return false;
		}
		int num = 0;
		foreach (ItemObjectRoot lotItem in lotByGUID.LotItems)
		{
			if (lotItem.StateValues.ContainsKey(requirement.ItemState) && ComparaisonService.Compare(requirement.Rule, lotItem.StateValues[requirement.ItemState], requirement.Value))
			{
				num++;
			}
		}
		return ComparaisonService.Compare(requirement.NumberOfItemsRule, num, requirement.NumberOfItemsValue);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "Not Set";
		if (requirement.ItemState != 0L)
		{
			ItemState stateByGUID = Settings.Get<ItemStates>().GetStateByGUID(requirement.ItemState);
			text = ((stateByGUID != null) ? stateByGUID.DisplayName : "Null");
		}
		if (requirement.CatalogueItemTag == 0L)
		{
			return $"Has {requirement.NumberOfItemsRule} {requirement.NumberOfItemsValue} items on lot with state {text} {requirement.Rule} {requirement.Value}";
		}
		if (Settings.Get<BuildModeCatalogTags>().GetTagByGUID(requirement.CatalogueItemTag) == null)
		{
			return $"Has {requirement.NumberOfItemsRule} {requirement.NumberOfItemsValue} items on lot with state {text} {requirement.Rule} {requirement.Value}";
		}
		return $"Has {requirement.NumberOfItemsRule} {requirement.NumberOfItemsValue} items on lot with state {text} {requirement.Rule} {requirement.Value}";
	}
}
