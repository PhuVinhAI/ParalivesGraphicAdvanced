using System.Collections.Generic;
using Setting;

public class DifferentSkillsLeveledForDurationSinceEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		Dictionary<ulong, float> dictionary = new Dictionary<ulong, float>();
		Skills skills = Settings.Get<Skills>();
		for (int num = characterByGUID.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsLearningSkill)
			{
				Skill skillByGUID = skills.GetSkillByGUID(assetCharacterMemoryLogSaveData.Data.SkillGUID);
				if (skillByGUID != null && skillByGUID.ParentKnowledgeSkill != 0L)
				{
					if (!dictionary.ContainsKey(assetCharacterMemoryLogSaveData.Data.SkillGUID))
					{
						dictionary.Add(assetCharacterMemoryLogSaveData.Data.SkillGUID, 0f);
					}
					dictionary[assetCharacterMemoryLogSaveData.Data.SkillGUID] += assetCharacterMemoryLogSaveData.EndTime - assetCharacterMemoryLogSaveData.StartTime;
				}
			}
		}
		if (dictionary.Count == 0)
		{
			return 0f;
		}
		int num2 = 0;
		foreach (KeyValuePair<ulong, float> item in dictionary)
		{
			if (ComparaisonService.Compare(requirement.Rule, item.Value, requirement.Value))
			{
				num2++;
			}
		}
		return num2;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		Skills skills = Settings.Get<Skills>();
		Dictionary<ulong, float> dictionary = new Dictionary<ulong, float>();
		for (int num = characterByGUID.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsLearningSkill && skills.GetSkillByGUID(assetCharacterMemoryLogSaveData.Data.SkillGUID) != null)
			{
				if (!dictionary.ContainsKey(assetCharacterMemoryLogSaveData.Data.SkillGUID))
				{
					dictionary.Add(assetCharacterMemoryLogSaveData.Data.SkillGUID, 0f);
				}
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				dictionary[assetCharacterMemoryLogSaveData.Data.SkillGUID] += assetCharacterMemoryLogSaveData.EndTime - assetCharacterMemoryLogSaveData.StartTime;
			}
		}
		if (dictionary.Count == 0)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		int num2 = 0;
		foreach (KeyValuePair<ulong, float> item in dictionary)
		{
			if (ComparaisonService.Compare(requirement.Rule, item.Value, requirement.Value))
			{
				num2++;
			}
		}
		return (evaluatesTrue: num2 >= requirement.NumberOfSkillsToHaveLeveled, progress: (float)num2 / (float)requirement.NumberOfSkillsToHaveLeveled);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Leveled more than {requirement.NumberOfSkillsToHaveLeveled} for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)}";
	}
}
