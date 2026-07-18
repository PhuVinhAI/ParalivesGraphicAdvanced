using System.Collections.Generic;
using Setting;
using UnityEngine;

public class AnySkillLeveledNumberOfTimesFromSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int valueFrom = requirement.ValueFrom;
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.SkillLevelUp)
			{
				if (!dictionary.ContainsKey(assetCharacterMemoryLogSaveData.Data.SkillGUID))
				{
					dictionary.Add(assetCharacterMemoryLogSaveData.Data.SkillGUID, 0);
				}
				dictionary[assetCharacterMemoryLogSaveData.Data.SkillGUID]++;
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
			}
		}
		if (dictionary.Count == 0)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		float num2 = 0f;
		foreach (KeyValuePair<ulong, int> item2 in dictionary)
		{
			if (SkillManager.Instance.GetCharacterSkillLevel(character, item2.Key) - item2.Value <= valueFrom)
			{
				num2 = Mathf.Max(num2, item2.Value);
			}
		}
		float item = num2 / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num2, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Level any skill from level {requirement.ValueFrom} to level {(float)requirement.ValueFrom + requirement.Value}";
	}
}
