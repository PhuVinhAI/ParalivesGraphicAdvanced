using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public class InteractionPerformedWithAnyCharacterForLongerThanDurationSinceEvaluator : ContextEvaluator
{
	private List<KeyValuePair<ulong, float>> GetSortedCharacterDurations(AssetCharacter character, ContextRequirement requirement, ContextData data)
	{
		List<(float, float)> list = new List<(float, float)>();
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (!(assetCharacterMemoryLogSaveData.EndTime < data.TimeSince) && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Interaction && requirement.MultipleInteractions.Contains(assetCharacterMemoryLogSaveData.Data.InteractionGUID))
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				list.Add((Mathf.Max(data.TimeSince, assetCharacterMemoryLogSaveData.StartTime), assetCharacterMemoryLogSaveData.EndTime));
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		Dictionary<ulong, float> dictionary = new Dictionary<ulong, float>();
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData2 = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData2.MemoryLogType == MemoryLogType.InGroupWithCharacter && !(assetCharacterMemoryLogSaveData2.EndTime < data.TimeSince))
			{
				assetCharacterMemoryLogSaveData2.FlagTime = ParaTime.TotalMinutes;
				ulong otherCharacterGUID = assetCharacterMemoryLogSaveData2.Data.OtherCharacterGUID;
				float num3 = 0f;
				for (int i = 0; i < list.Count; i++)
				{
					(float, float) tuple = list[i];
					if (!(tuple.Item2 < assetCharacterMemoryLogSaveData2.StartTime) && !(tuple.Item1 > assetCharacterMemoryLogSaveData2.EndTime))
					{
						num3 += Mathf.Min(tuple.Item2, assetCharacterMemoryLogSaveData2.EndTime) - Mathf.Max(tuple.Item1, assetCharacterMemoryLogSaveData2.StartTime);
					}
				}
				if (!dictionary.ContainsKey(otherCharacterGUID))
				{
					dictionary.Add(otherCharacterGUID, 0f);
				}
				dictionary[otherCharacterGUID] += num3;
			}
		}
		if (dictionary.Count == 0)
		{
			return null;
		}
		List<KeyValuePair<ulong, float>> list2 = dictionary.ToList();
		list2.Sort((KeyValuePair<ulong, float> a, KeyValuePair<ulong, float> b) => b.Value.CompareTo(a.Value));
		return list2;
	}

	public override (bool, float) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		MustFlag = true;
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return (false, 0f);
		}
		List<KeyValuePair<ulong, float>> sortedCharacterDurations = GetSortedCharacterDurations(characterByGUID, requirement, data);
		if (sortedCharacterDurations == null)
		{
			return (false, 0f);
		}
		float num = sortedCharacterDurations[0].Value / requirement.MinutesValue;
		return (num >= 1f, num);
	}

	public override (bool evaluatesTrue, List<ulong> characters, bool hasEvaluatedCharacters) EvaluateCharacters(ContextRequirement requirement, ContextData data)
	{
		MustFlag = false;
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: false);
		}
		List<KeyValuePair<ulong, float>> sortedCharacterDurations = GetSortedCharacterDurations(characterByGUID, requirement, data);
		if (sortedCharacterDurations == null)
		{
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: false);
		}
		List<ulong> list = new List<ulong>();
		foreach (KeyValuePair<ulong, float> item in sortedCharacterDurations)
		{
			if (item.Value >= requirement.MinutesValue * (requirement.Value / 100f))
			{
				list.Add(item.Key);
			}
		}
		return (evaluatesTrue: list.Count > 0, characters: list, hasEvaluatedCharacters: true);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string arg = "not set";
		if (requirement.Interaction != 0L)
		{
			InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(requirement.Interaction);
			arg = ((interactionByGUID != null) ? interactionByGUID.DisplayName : "null");
		}
		return $"Interaction [{arg}] performed with any character for more than {requirement.Value}% of {FormatService.GetElapsedTimeFromMinutes(requirement.MinutesValue)} since (time provided by want)";
	}
}
