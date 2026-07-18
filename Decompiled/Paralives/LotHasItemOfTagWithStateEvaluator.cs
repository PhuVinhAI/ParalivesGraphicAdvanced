using Setting;

public class LotHasItemOfTagWithStateEvaluator : ContextEvaluator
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
		if (!lotByGUID.ItemsByTag.ContainsKey(requirement.CatalogueItemTag))
		{
			return false;
		}
		foreach (ItemObjectRoot item in lotByGUID.ItemsByTag[requirement.CatalogueItemTag])
		{
			if (item.StateValues.ContainsKey(requirement.ItemState) && ComparaisonService.Compare(requirement.Rule, item.StateValues[requirement.ItemState], requirement.Value))
			{
				return true;
			}
		}
		return false;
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
			return $"Has item with tag [...] on lot with state {text} {requirement.Rule} {requirement.Value}";
		}
		BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(requirement.CatalogueItemTag);
		if (tagByGUID == null)
		{
			return $"Has item with tag [null] on lot with state {text} {requirement.Rule} {requirement.Value}";
		}
		return $"Has item {tagByGUID.DisplayName} on lot with state {text} {requirement.Rule} {requirement.Value}";
	}
}
