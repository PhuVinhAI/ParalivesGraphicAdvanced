using System;
using Setting;
using UnityEngine;

public sealed class LifeStageManager
{
	private static readonly Lazy<LifeStageManager> _lazy = new Lazy<LifeStageManager>(() => new LifeStageManager());

	public LifeStages Setting;

	public static LifeStageManager Instance => _lazy.Value;

	private LifeStageManager()
	{
		Setting = Settings.Get<LifeStages>();
	}

	public LifeStage GetCurrentLifeStageOfCharacter(ulong characterGUID)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterGUID);
		return GetLifeStageAtAge((int)characterByGUID.Data.Age, characterByGUID.Data.CurrentSpeciesGUID);
	}

	public LifeStage GetCurrentLifeStageOfCharacter(AssetCharacter character)
	{
		return GetLifeStageAtAge((int)character.Data.Age, character.Data.CurrentSpeciesGUID);
	}

	public LifeStage GetLifeStageAtAge(int characterAge, ulong characterSpecies)
	{
		LifeStage lifeStage = null;
		LifeStage[] allLifeStages = Setting.AllLifeStages;
		foreach (LifeStage lifeStage2 in allLifeStages)
		{
			if ((characterSpecies == 0L || lifeStage2.CharacterSpecies == characterSpecies) && characterAge >= lifeStage2.StartAge && (lifeStage == null || (characterAge >= lifeStage2.StartAge && lifeStage2.StartAge > lifeStage.StartAge)))
			{
				lifeStage = lifeStage2;
			}
		}
		return lifeStage;
	}

	public float GetLifeStageDurationInYears(LifeStage currentLifeStage, ulong characterSpecies)
	{
		LifeStage nextLifeStage = GetNextLifeStage(currentLifeStage);
		if (nextLifeStage == null)
		{
			return Settings.Get<Species>().GetItemByGUID(characterSpecies).LifespanInYears - currentLifeStage.StartAge;
		}
		return Mathf.Abs(nextLifeStage.StartAge - currentLifeStage.StartAge);
	}

	public LifeStage GetNextLifeStage(LifeStage currentLifeStage)
	{
		if (currentLifeStage == null)
		{
			return null;
		}
		LifeStage lifeStage = null;
		LifeStage[] allLifeStages = Setting.AllLifeStages;
		foreach (LifeStage lifeStage2 in allLifeStages)
		{
			if (lifeStage2 != currentLifeStage && lifeStage2.CharacterSpecies == currentLifeStage.CharacterSpecies && (lifeStage == null || lifeStage2.StartAge < lifeStage.StartAge) && lifeStage2.StartAge > currentLifeStage.StartAge)
			{
				lifeStage = lifeStage2;
			}
		}
		return lifeStage;
	}

	public LifeStage GetPreviousLifeStage(LifeStage currentLifeStage)
	{
		if (currentLifeStage == null)
		{
			return null;
		}
		LifeStage lifeStage = null;
		LifeStage[] allLifeStages = Setting.AllLifeStages;
		foreach (LifeStage lifeStage2 in allLifeStages)
		{
			if (lifeStage2 != currentLifeStage && lifeStage2.CharacterSpecies == currentLifeStage.CharacterSpecies && (lifeStage == null || lifeStage2.StartAge > lifeStage.StartAge) && lifeStage2.StartAge < currentLifeStage.StartAge)
			{
				lifeStage = lifeStage2;
			}
		}
		return lifeStage;
	}

	public float GetLifestageDurationMultiplier()
	{
		return Setting.GetLifeStageDurationByGUID(StorytellerManager.Instance.CurrentStoryteller.LifestageDuration)?.StageDurationInMinutesMultiplier ?? Setting.DefaultDurationMultiplier;
	}

	public float GetNextGrowthSpurt(LifeStage lifestage, float currentGrowthSpurt)
	{
		if (lifestage.GrowthSpurts == null || lifestage.GrowthSpurts.Length == 0)
		{
			return 2f;
		}
		float num = 2f;
		FloatAndGuid[] growthSpurts = lifestage.GrowthSpurts;
		foreach (FloatAndGuid floatAndGuid in growthSpurts)
		{
			if ((float)floatAndGuid < num && (float)floatAndGuid > currentGrowthSpurt)
			{
				num = floatAndGuid;
			}
		}
		return num;
	}

	public float GetPreviousGrowthSpurt(LifeStage lifestage, float currentGrowthSpurt)
	{
		if (lifestage.GrowthSpurts == null || lifestage.GrowthSpurts.Length == 0)
		{
			return 0f;
		}
		float num = 0f;
		FloatAndGuid[] growthSpurts = lifestage.GrowthSpurts;
		foreach (FloatAndGuid floatAndGuid in growthSpurts)
		{
			if ((float)floatAndGuid > num && (float)floatAndGuid < currentGrowthSpurt)
			{
				num = floatAndGuid;
			}
		}
		return num;
	}

	public (ulong, LevelUpTrait) GetNextLifestageUnlock(AssetCharacter character)
	{
		foreach (AssetCharacterDataLifestageUnlocks item in character.Data.LifestagePersonalityUnlocksAvailable)
		{
			if (item.UnlocksRemaining == 0)
			{
				continue;
			}
			LifeStage lifeStageByGUID = Setting.GetLifeStageByGUID(item.LifestageGUID);
			if (lifeStageByGUID != null && lifeStageByGUID.PersonalityUnlocks != null)
			{
				int num = lifeStageByGUID.PersonalityUnlocks.Length - item.UnlocksRemaining;
				if (num >= 0)
				{
					return (lifeStageByGUID.GUID, lifeStageByGUID.PersonalityUnlocks[num]);
				}
			}
		}
		return (0uL, null);
	}

	public void DecrementLifestageUnlock(ulong lifestageGUID, AssetCharacter character)
	{
		foreach (AssetCharacterDataLifestageUnlocks item in character.Data.LifestagePersonalityUnlocksAvailable)
		{
			if (item.UnlocksRemaining != 0 && item.LifestageGUID == lifestageGUID)
			{
				item.UnlocksRemaining--;
			}
		}
	}
}
