using Setting;

public class ActionPerformedNumberOfTimesSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		MustFlag = false;
		float timeSince = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		data.TimeSince = timeSince;
		return EvaluateSince(requirement, data).evaluatesTrue;
	}

	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		MustFlag = false;
		return EvaluateSince(requirement, data).progress;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RecentAction))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		int num = 0;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		Items items = Settings.Get<Items>();
		Skins skins = Settings.Get<Skins>();
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType != MemoryLogType.Action || assetCharacterMemoryLogSaveData.EndTime >= ParaTime.TotalMinutes || assetCharacterMemoryLogSaveData.WasCancelled)
			{
				continue;
			}
			if (requirement.TargettingSpecificItemTag && assetCharacterMemoryLogSaveData.Data.ItemInstanceID != 0)
			{
				bool flag = false;
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(assetCharacterMemoryLogSaveData.Data.ItemInstanceID);
				if (itemByInstanceID == null)
				{
					continue;
				}
				CatalogueItem itemByGUID = items.GetItemByGUID(itemByInstanceID.CatalogueGUID);
				if (itemByGUID != null && itemByGUID.Tag != null && itemByGUID.Tag.Length != 0)
				{
					UlongAndGuid[] tag = itemByGUID.Tag;
					for (int i = 0; i < tag.Length; i++)
					{
						if (tag[i] == requirement.CatalogueItemTag)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			if (requirement.TargettingSpecificItemSkin && requirement.ItemSkin != assetCharacterMemoryLogSaveData.Data.ItemSkinGUID)
			{
				continue;
			}
			if (requirement.TargettingSpecificItemSkinProperty)
			{
				Skin skinByGUID = skins.GetSkinByGUID(assetCharacterMemoryLogSaveData.Data.ItemSkinGUID);
				if (skinByGUID == null || skinByGUID.GetProperty(requirement.SkinPropertyTag) == null)
				{
					continue;
				}
			}
			if (assetCharacterMemoryLogSaveData.Data.ActionGUID == requirement.RecentAction)
			{
				if (MustFlag)
				{
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				}
				num++;
			}
		}
		float item = (float)num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "";
		if (requirement.TimePeriodSinceInMinutes != 0f)
		{
			text = " in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		if (requirement.RecentAction == 0L)
		{
			return $"Action [...] performed {requirement.Rule} {requirement.Value} times{text}";
		}
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		if (actionByGUID == null)
		{
			return $"Action [NULL] performed {requirement.Rule} {requirement.Value} times{text}";
		}
		return $"Action [{actionByGUID.DisplayName}] performed {requirement.Rule} {requirement.Value} times{text}";
	}
}
