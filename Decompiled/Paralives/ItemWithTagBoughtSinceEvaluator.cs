using Setting;

public class ItemWithTagBoughtSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		data.TimeSince = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		return EvaluateSince(requirement, data).evaluatesTrue;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (!(assetCharacterMemoryLogSaveData.StartTime < data.TimeSince) && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.LotItemPurchased)
			{
				CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(assetCharacterMemoryLogSaveData.Data.ItemGUID);
				if (itemByGUID != null && itemByGUID.Tag != null && itemByGUID.Tag.Length != 0)
				{
					UlongAndGuid[] tag = itemByGUID.Tag;
					foreach (UlongAndGuid ulongAndGuid in tag)
					{
						if (buildModeCatalogTags.IsTagOrChildOfTag(ulongAndGuid, requirement.CatalogueItemTag, force: true))
						{
							return (evaluatesTrue: true, progress: 1f);
						}
					}
				}
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.CatalogueItemTag == 0L)
		{
			return "Has bought item with tag [...]";
		}
		BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(requirement.CatalogueItemTag);
		if (tagByGUID == null)
		{
			return "Has bought item with tag [null]";
		}
		return "Has bought item with tag " + tagByGUID.DisplayName;
	}
}
