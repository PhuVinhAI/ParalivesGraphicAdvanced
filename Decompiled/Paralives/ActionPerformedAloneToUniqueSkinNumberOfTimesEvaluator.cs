using System.Collections.Generic;
using Setting;

public class ActionPerformedAloneToUniqueSkinNumberOfTimesEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID != null && socialGroupByGUID.CharactersInGroup.Count > 1)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && requirement.RecentAction == assetCharacterMemoryLogSaveData.Data.ActionGUID)
			{
				if (dictionary.ContainsKey(assetCharacterMemoryLogSaveData.Data.ItemSkinGUID))
				{
					dictionary[assetCharacterMemoryLogSaveData.Data.ItemSkinGUID]++;
				}
				else
				{
					dictionary.Add(assetCharacterMemoryLogSaveData.Data.ItemSkinGUID, 1);
				}
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TimeMultiplier;
			}
		}
		float item = (float)dictionary.Count / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, dictionary.Count, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.RecentAction == 0L)
		{
			return $"Action [...] performed alone on {requirement.Rule} {requirement.Value} unique itemSkins";
		}
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		if (actionByGUID == null)
		{
			return $"Action [NULL] performed alone on {requirement.Rule} {requirement.Value} unique itemSkins";
		}
		return $"Action [{actionByGUID.DisplayName}] performed alone on {requirement.Rule} {requirement.Value} unique itemSkins";
	}
}
