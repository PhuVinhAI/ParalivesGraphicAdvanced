using System.Collections.Generic;
using Setting;

public class HasCompletedNumberOfWorkdaysAtSameCompanySinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		for (int num2 = characterByGUID.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < num)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsAtOccupation)
			{
				Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(assetCharacterMemoryLogSaveData.Data.OccupationGUID);
				if (occupationByGUID != null)
				{
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
					if (dictionary.ContainsKey(occupationByGUID.GUID))
					{
						dictionary[occupationByGUID.GUID]++;
					}
					else
					{
						dictionary.Add(occupationByGUID.GUID, 1);
					}
					if ((float)dictionary[occupationByGUID.GUID] >= requirement.Value)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		for (int num2 = characterByGUID.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < num)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsAtOccupation)
			{
				Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(assetCharacterMemoryLogSaveData.Data.OccupationGUID);
				if (occupationByGUID != null)
				{
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
					if (dictionary.ContainsKey(occupationByGUID.GUID))
					{
						dictionary[occupationByGUID.GUID]++;
					}
					else
					{
						dictionary.Add(occupationByGUID.GUID, 1);
					}
					if ((float)dictionary[occupationByGUID.GUID] >= requirement.Value)
					{
						return (evaluatesTrue: true, progress: (float)dictionary[occupationByGUID.GUID] / requirement.Value);
					}
				}
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}
}
