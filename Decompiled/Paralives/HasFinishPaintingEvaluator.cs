using System.Collections.Generic;
using Setting;

public class HasFinishPaintingEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RecentAction))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		Skins skins = Settings.Get<Skins>();
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (!(assetCharacterMemoryLogSaveData.StartTime < data.TimeSince) && !(assetCharacterMemoryLogSaveData.EndTime >= ParaTime.TotalMinutes) && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && assetCharacterMemoryLogSaveData.Data.ActionGUID == requirement.RecentAction)
			{
				Skin skinByGUID = skins.GetSkinByGUID(assetCharacterMemoryLogSaveData.Data.ItemSkinGUID);
				if (skinByGUID != null && ContainsSkinRecursive(skins, requirement.ItemSkins, assetCharacterMemoryLogSaveData.Data.ItemSkinGUID))
				{
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
					if (requirement.TargettingSpecificItemSkinProperty)
					{
						SkinProperty property = skinByGUID.GetProperty(requirement.SkinPropertyTag);
						if (property != null)
						{
							if (dictionary.ContainsKey(property.SkinReference))
							{
								dictionary[property.SkinReference]++;
							}
							else
							{
								dictionary.Add(property.SkinReference, 1);
							}
						}
					}
				}
			}
		}
		float item = (float)dictionary.Count / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, dictionary.Count, requirement.Value), progress: item);
	}

	private bool ContainsSkinRecursive(Skins skinSetting, UlongAndGuid[] requiredItemSkin, ulong itemSkin)
	{
		if (requiredItemSkin.Contains(itemSkin))
		{
			return true;
		}
		Skin skinByGUID = skinSetting.GetSkinByGUID(itemSkin);
		if (skinByGUID.ParentSkins == null)
		{
			return false;
		}
		UlongAndGuid[] parentSkins = skinByGUID.ParentSkins;
		foreach (UlongAndGuid ulongAndGuid in parentSkins)
		{
			if (ContainsSkinRecursive(skinSetting, requiredItemSkin, ulongAndGuid))
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Finish {requirement.Rule} {requirement.Value} painting of different style";
	}
}
