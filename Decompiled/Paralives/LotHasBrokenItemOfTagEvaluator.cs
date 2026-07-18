using Setting;

public class LotHasBrokenItemOfTagEvaluator : ContextEvaluator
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
			if (item.IsBroken)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.CatalogueItemTag == 0L)
		{
			return "Has broken item with tag [...] on lot";
		}
		BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(requirement.CatalogueItemTag);
		if (tagByGUID == null)
		{
			return "Has broken item with tag [null] on lot";
		}
		return "Has broken item " + tagByGUID.DisplayName + " on lot";
	}
}
