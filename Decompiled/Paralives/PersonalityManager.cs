using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public sealed class PersonalityManager
{
	private static readonly Lazy<PersonalityManager> lazy = new Lazy<PersonalityManager>(() => new PersonalityManager());

	public Dictionary<ulong, PersonalityTrait> Traits = new Dictionary<ulong, PersonalityTrait>();

	public ulong AdvancedPersonalityCategory;

	public static PersonalityManager Instance => lazy.Value;

	public PersonalityTraitCategory GetTraitCategoryByGUID(ulong personalityTraitCategory)
	{
		return Settings.Get<Personalities>().GetPersonalityTraitCategoryByGUID(personalityTraitCategory);
	}

	public PersonalityTrait GetMainTraitFromEvolution(ulong personalityTrait)
	{
		foreach (KeyValuePair<ulong, PersonalityTrait> trait in Traits)
		{
			if (trait.Key == personalityTrait)
			{
				return trait.Value;
			}
			if (IsFoundInChildren(trait.Value, personalityTrait))
			{
				return trait.Value;
			}
		}
		return null;
		static bool IsFoundInChildren(PersonalityTrait parentTrait, ulong traitToFind)
		{
			if (parentTrait.Evolutions == null || parentTrait.Evolutions.Length == 0)
			{
				return false;
			}
			PersonalityTraitEvolutions[] evolutions = parentTrait.Evolutions;
			foreach (PersonalityTraitEvolutions personalityTraitEvolutions in evolutions)
			{
				if (personalityTraitEvolutions.Choices != null && personalityTraitEvolutions.Choices.Length != 0)
				{
					UlongAndGuid[] choices = personalityTraitEvolutions.Choices;
					for (int j = 0; j < choices.Length; j++)
					{
						if (choices[j] == traitToFind)
						{
							return true;
						}
					}
				}
			}
			return false;
		}
	}

	public bool CharacterHasTrait(AssetCharacter character, ulong personalityTrait)
	{
		return GetCharacterTraitPoints(character, personalityTrait) != -1;
	}

	public int GetCharacterTraitPoints(AssetCharacter character, ulong personalityTrait)
	{
		if (character.Data.Personality == null)
		{
			character.Data.Personality = new Personality();
		}
		if (character.Data.Personality.PersonalityTraits == null)
		{
			character.Data.Personality.PersonalityTraits = new List<PersonalityTraitSaveData>();
		}
		int num = GetPoints();
		if (num == -1)
		{
			return -1;
		}
		if (!Traits.ContainsKey(personalityTrait))
		{
			return -1;
		}
		PersonalityTrait personalityTrait2 = Traits[personalityTrait];
		if (!character.IsInHousehold)
		{
			return num;
		}
		if (personalityTrait2.Type == PersonalityTraitType.Stat)
		{
			int num2 = (int)StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.BaseStatChange, personalityTrait, character).value;
			(bool, float) statusEffectValueForEffectType = StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.BaseStatMaxCapChange, personalityTrait, character);
			(bool, float) statusEffectValueForEffectType2 = StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.BaseStatMinCapChange, personalityTrait, character);
			num += num2;
			if (statusEffectValueForEffectType.Item1)
			{
				num = (int)Mathf.Min(num, statusEffectValueForEffectType.Item2);
			}
			if (statusEffectValueForEffectType2.Item1)
			{
				num = (int)Mathf.Max(num, statusEffectValueForEffectType2.Item2);
			}
		}
		return num;
		int GetPoints()
		{
			foreach (PersonalityTraitSaveData personalityTrait4 in character.Data.Personality.PersonalityTraits)
			{
				if (personalityTrait4.PersonalityTrait == personalityTrait)
				{
					return personalityTrait4.Points;
				}
				if (personalityTrait4.Evolutions != null)
				{
					UlongAndGuid[] evolutions = personalityTrait4.Evolutions;
					for (int i = 0; i < evolutions.Length; i++)
					{
						if (evolutions[i] == personalityTrait)
						{
							return personalityTrait4.Points;
						}
					}
				}
			}
			if (!Traits.ContainsKey(personalityTrait))
			{
				return 0;
			}
			PersonalityTrait personalityTrait3 = Traits[personalityTrait];
			if (personalityTrait3.Type == PersonalityTraitType.Stat)
			{
				int num3 = 0;
				character.Data.Personality.PersonalityTraits.Add(new PersonalityTraitSaveData
				{
					PersonalityTrait = personalityTrait,
					Points = num3
				});
				character.IsSaveDirty = true;
				return num3;
			}
			if (personalityTrait3.Type == PersonalityTraitType.Dropdown)
			{
				UlongAndGuid ulongAndGuid = personalityTrait3.Choices[0];
				character.Data.Personality.PersonalityTraits.Add(new PersonalityTraitSaveData
				{
					PersonalityTrait = ulongAndGuid
				});
				character.IsSaveDirty = true;
				return 0;
			}
			if (personalityTrait3.PersonalityTraitCategory == AdvancedPersonalityCategory)
			{
				PersonalityTrait parentTrait = GetParentTrait(personalityTrait);
				if (parentTrait != null)
				{
					foreach (PersonalityTraitSaveData personalityTrait5 in character.Data.Personality.PersonalityTraits)
					{
						UlongAndGuid[] evolutions = parentTrait.Choices;
						for (int i = 0; i < evolutions.Length; i++)
						{
							if (evolutions[i] == personalityTrait5.PersonalityTrait)
							{
								return -1;
							}
						}
					}
				}
				if (personalityTrait3.DefaultValueRequirement == null)
				{
					return -1;
				}
				if (!ContextEvaluationManager.Instance.Evaluate(personalityTrait3.DefaultValueRequirement, new ContextData
				{
					CharacterGUID = character.GUID
				}))
				{
					return -1;
				}
				return 0;
			}
			return -1;
		}
	}

	public void AddTraitToCharacter(AssetCharacter character, ulong personalityTrait)
	{
		if (!CharacterHasTrait(character, personalityTrait))
		{
			character.Data.Personality.PersonalityTraits.Add(new PersonalityTraitSaveData
			{
				PersonalityTrait = personalityTrait,
				Points = 1
			});
			character.IsSaveDirty = true;
		}
	}

	public void AddEvolutionTraitToCharacter(AssetCharacter character, ulong personalityTrait, ulong evolutionTrait)
	{
		foreach (PersonalityTraitSaveData personalityTrait2 in character.Data.Personality.PersonalityTraits)
		{
			if (personalityTrait2.PersonalityTrait != personalityTrait)
			{
				continue;
			}
			List<UlongAndGuid> list = new List<UlongAndGuid>();
			if (personalityTrait2.Evolutions != null)
			{
				UlongAndGuid[] evolutions = personalityTrait2.Evolutions;
				foreach (UlongAndGuid item in evolutions)
				{
					list.Add(item);
				}
			}
			list.Add(evolutionTrait);
			personalityTrait2.Evolutions = list.ToArray();
			break;
		}
	}

	public void RemoveTrait(AssetCharacter character, ulong personalityTrait)
	{
		if (personalityTrait == 0L)
		{
			return;
		}
		PersonalityTraitSaveData personalityTraitSaveData = null;
		foreach (PersonalityTraitSaveData personalityTrait2 in character.Data.Personality.PersonalityTraits)
		{
			if (personalityTrait2.PersonalityTrait == personalityTrait)
			{
				personalityTraitSaveData = personalityTrait2;
				break;
			}
			if (personalityTrait2.Evolutions == null)
			{
				continue;
			}
			int num = -1;
			for (int i = 0; i < personalityTrait2.Evolutions.Length; i++)
			{
				if (personalityTrait2.Evolutions[i] == personalityTrait)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				UlongAndGuid[] array = new UlongAndGuid[num];
				for (int j = 0; j < num; j++)
				{
					array[j] = personalityTrait2.Evolutions[j];
				}
				personalityTrait2.Evolutions = array;
			}
		}
		if (personalityTraitSaveData != null)
		{
			character.Data.Personality.PersonalityTraits.Remove(personalityTraitSaveData);
		}
	}

	public void ToggleTraitOnCharacter(AssetCharacter character, ulong personalityTrait)
	{
		if (CharacterHasTrait(character, personalityTrait))
		{
			for (int i = 0; i < character.Data.Personality.PersonalityTraits.Count; i++)
			{
				if (character.Data.Personality.PersonalityTraits[i].PersonalityTrait == personalityTrait)
				{
					character.Data.Personality.PersonalityTraits.RemoveAt(i);
					character.IsSaveDirty = true;
					i--;
				}
			}
		}
		else
		{
			character.Data.Personality.PersonalityTraits.Add(new PersonalityTraitSaveData
			{
				PersonalityTrait = personalityTrait,
				Points = 1
			});
			character.IsSaveDirty = true;
		}
	}

	public void IncrementCharacterTraitStatPoints(AssetCharacter character, ulong personalityTrait, int increment, bool blockAtCap)
	{
		bool flag = false;
		foreach (PersonalityTraitSaveData personalityTrait2 in character.Data.Personality.PersonalityTraits)
		{
			if (personalityTrait2.PersonalityTrait == personalityTrait)
			{
				personalityTrait2.Points += increment;
				flag = true;
			}
		}
		if (!flag)
		{
			character.Data.Personality.PersonalityTraits.Add(new PersonalityTraitSaveData
			{
				PersonalityTrait = personalityTrait,
				Points = 1 + increment
			});
		}
		character.IsSaveDirty = true;
	}

	public void SetCharacterTraitStatPoints(AssetCharacter character, ulong personalityTrait, int newValue)
	{
		bool flag = false;
		foreach (PersonalityTraitSaveData personalityTrait2 in character.Data.Personality.PersonalityTraits)
		{
			if (personalityTrait2.PersonalityTrait == personalityTrait)
			{
				personalityTrait2.Points = newValue;
				flag = true;
			}
		}
		if (!flag)
		{
			character.Data.Personality.PersonalityTraits.Add(new PersonalityTraitSaveData
			{
				PersonalityTrait = personalityTrait,
				Points = newValue
			});
		}
		character.IsSaveDirty = true;
	}

	public bool CharacterHasTraitInCategory(AssetCharacter character, ulong personalityTraitCategory)
	{
		foreach (PersonalityTraitSaveData personalityTrait in character.Data.Personality.PersonalityTraits)
		{
			if (Traits.ContainsKey(personalityTrait.PersonalityTrait) && Traits[personalityTrait.PersonalityTrait].PersonalityTraitCategory == personalityTraitCategory)
			{
				return true;
			}
		}
		return false;
	}

	public int GetNumberOfEvolutionsFromTraitGUID(ulong personalityTraitGUID)
	{
		if (!Traits.ContainsKey(personalityTraitGUID))
		{
			return 0;
		}
		PersonalityTrait personalityTrait = Traits[personalityTraitGUID];
		if (personalityTrait.Evolutions == null)
		{
			return 1;
		}
		return personalityTrait.Evolutions.Length + 1;
	}

	public void RemoveAllTraitsOfCharacterInCategory(AssetCharacter character, ulong personalityTraitCategory)
	{
		for (int num = character.Data.Personality.PersonalityTraits.Count - 1; num >= 0; num--)
		{
			PersonalityTraitSaveData personalityTraitSaveData = character.Data.Personality.PersonalityTraits[num];
			if (Traits.ContainsKey(personalityTraitSaveData.PersonalityTrait) && Traits[personalityTraitSaveData.PersonalityTrait].PersonalityTraitCategory == personalityTraitCategory)
			{
				character.Data.Personality.PersonalityTraits.RemoveAt(num);
				character.IsSaveDirty = true;
			}
		}
	}

	public bool CharacterCanLevelUpPersonality(AssetCharacter character)
	{
		return CharacterCanLevelUpPersonalityHowManyTimes(character) >= 1;
	}

	public int CharacterCanLevelUpPersonalityHowManyTimes(AssetCharacter character)
	{
		return character.Data.PersonalityLevelPlayerCanCurrentlyLevelTo - character.Data.PersonalityLevel;
	}

	public bool CharacterCanGainLifestageUnlocks(AssetCharacter character)
	{
		return CharacterCanGainHowManyLifestageUnlocks(character) >= 1;
	}

	public int CharacterCanGainHowManyLifestageUnlocks(AssetCharacter character)
	{
		int num = 0;
		foreach (AssetCharacterDataLifestageUnlocks item in character.Data.LifestagePersonalityUnlocksAvailable)
		{
			num += item.UnlocksRemaining;
		}
		return num;
	}

	public void MarkCharacterReadyToLevelUp(AssetCharacter character)
	{
		if (!CharacterReachedMaxPersonalityLevel(character))
		{
			character.Data.PersonalityLevelPlayerCanCurrentlyLevelTo++;
			character.IsSaveDirty = true;
		}
	}

	public bool CharacterReachedMaxPersonalityLevel(AssetCharacter character)
	{
		return character.Data.PersonalityLevelPlayerCanCurrentlyLevelTo >= GetMaxPersonalityLevel(character);
	}

	public int GetMaxPersonalityLevel(AssetCharacter character)
	{
		Personalities personalities = Settings.Get<Personalities>();
		int a = 1;
		if (personalities.LevelUnlocks != null)
		{
			a = personalities.LevelUnlocks.Length + 1;
		}
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
		return Mathf.Min(a, currentLifeStageOfCharacter.MaximumPersonalityLevel);
	}

	public PersonalityTrait[] IsOneOfTheTraitInSameCategoryAtOrAbove(AssetCharacter character, ulong category, int points)
	{
		List<PersonalityTrait> list = new List<PersonalityTrait>();
		foreach (PersonalityTraitSaveData personalityTrait2 in character.Data.Personality.PersonalityTraits)
		{
			if (Traits.ContainsKey(personalityTrait2.PersonalityTrait))
			{
				PersonalityTrait personalityTrait = Traits[personalityTrait2.PersonalityTrait];
				if (personalityTrait.PersonalityTraitCategory == category && personalityTrait2.Points >= points)
				{
					list.Add(personalityTrait);
				}
			}
		}
		return list.ToArray();
	}

	public void AddPersonalityExperience(AssetCharacter character, int experience)
	{
		if (CharacterReachedMaxPersonalityLevel(character))
		{
			return;
		}
		Personalities personalities = Settings.Get<Personalities>();
		character.Data.PersonalityLevelBeforeAnimation = character.Data.PersonalityLevel;
		character.Data.PersonalityExperiencePointsBeforeAnimation = character.Data.PersonalityExperiencePoints;
		character.Data.PersonalityExperienceGainedDuringAnimation = experience;
		character.Data.PersonalityLevelPlayerCanLevelToBeforeAnimation = character.Data.PersonalityLevelPlayerCanCurrentlyLevelTo;
		int num = 1;
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
			if (statusEffectByGUID == null || statusEffectByGUID.Effects == null)
			{
				continue;
			}
			StatusEffectEffect[] effects = statusEffectByGUID.Effects;
			foreach (StatusEffectEffect statusEffectEffect in effects)
			{
				if (statusEffectEffect.EffectType == StatusEffectEffectTypes.PersonalityExperienceMultiplier)
				{
					num += Mathf.RoundToInt(statusEffectEffect.Value);
				}
			}
		}
		character.Data.PersonalityExperiencePoints += experience * num;
		while (character.Data.PersonalityExperiencePoints >= GetExperienceForLevel(character.Data.PersonalityLevelPlayerCanCurrentlyLevelTo))
		{
			character.Data.PersonalityExperiencePoints = Mathf.Max(0, character.Data.PersonalityExperiencePoints - GetExperienceForLevel(character.Data.PersonalityLevelPlayerCanCurrentlyLevelTo));
			character.Data.PersonalityLevelPlayerCanCurrentlyLevelTo++;
			NotificationData notificationData = new NotificationData
			{
				NotificationGUID = personalities.PersonalityLevelUpNotification
			};
			notificationData.CharacterGUIDs = new ulong[1] { character.GUID };
			NotificationManager.Instance.ShowNotification(notificationData);
			Settings.Get<Audio>().LiveMode.AudioPersonalityUpgradeReady.Play();
		}
		character.Data.PersonalityLevelAfterAnimation = character.Data.PersonalityLevelPlayerCanCurrentlyLevelTo;
	}

	public int GetExperienceForLevel(int level)
	{
		Personalities personalities = Settings.Get<Personalities>();
		return personalities.BaseExperience + personalities.ExperiencePerLevel * level;
	}

	public void RandomizePersonality(AssetCharacter character)
	{
		Personalities personalities = Settings.Get<Personalities>();
		for (int num = character.Data.Personality.PersonalityTraits.Count - 1; num >= 0; num--)
		{
			PersonalityTrait personalityTraitByGUID = personalities.GetPersonalityTraitByGUID(character.Data.Personality.PersonalityTraits[num].PersonalityTrait);
			if (personalityTraitByGUID == null || personalityTraitByGUID.PersonalityTraitCategory != personalities.AdvancedPersonality)
			{
				character.Data.Personality.PersonalityTraits.RemoveAt(num);
			}
		}
		character.Data.PersonalityExperiencePoints = 0;
		character.Data.PersonalityLevel = 1;
		Dictionary<ulong, ulong[]> dictionary = new Dictionary<ulong, ulong[]>();
		PersonalityTraitCategory[] personalityTraitCategory = personalities.PersonalityTraitCategory;
		foreach (PersonalityTraitCategory personalityTraitCategory2 in personalityTraitCategory)
		{
			if (!IsCategoryEnabledFromLifestage(personalityTraitCategory2, character) || personalityTraitCategory2.ShowInAdvancedPersonalityPanel)
			{
				continue;
			}
			List<ulong> list = new List<ulong>();
			PersonalityTrait[] personalityTraits = personalities.PersonalityTraits;
			foreach (PersonalityTrait personalityTrait in personalityTraits)
			{
				if (personalityTrait.PersonalityTraitCategory == personalityTraitCategory2.GUID && personalityTrait.Enabled)
				{
					list.Add(personalityTrait.GUID);
				}
			}
			dictionary.Add(personalityTraitCategory2.GUID, list.ToArray());
		}
		foreach (KeyValuePair<ulong, ulong[]> item in dictionary)
		{
			PersonalityTraitCategory personalityTraitCategoryByGUID = personalities.GetPersonalityTraitCategoryByGUID(item.Key);
			ulong[] value = item.Value;
			if (value.Length != 0)
			{
				switch (personalityTraitCategoryByGUID.DisplayType)
				{
				case PersonalityTraitType.Stat:
					RandomizePersonalityCategoryStat(character, personalityTraitCategoryByGUID, value);
					break;
				case PersonalityTraitType.Simple:
					RandomizePersonalityCategorySimple(character, personalityTraitCategoryByGUID, value);
					break;
				case PersonalityTraitType.Toggle:
				case PersonalityTraitType.Dropdown:
					RandomizePersonalityCategoryMix(character, value);
					break;
				}
			}
		}
	}

	public void RandomizePersonalityCategoryStat(AssetCharacter character, PersonalityTraitCategory category, ulong[] traits)
	{
		ulong[] array = traits;
		foreach (ulong personalityTrait in array)
		{
			SetCharacterTraitStatPoints(character, personalityTrait, 0);
		}
		int num = GetNumberOfPointsInCategory(category, character);
		while (num > 0)
		{
			List<ulong> list = new List<ulong>();
			array = traits;
			foreach (ulong num2 in array)
			{
				if (GetCharacterTraitPoints(character, num2) < category.MaxPointsPerStat)
				{
					list.Add(num2);
				}
			}
			if (list.Count == 0)
			{
				num = 0;
				continue;
			}
			int index = UnityEngine.Random.Range(0, list.Count);
			IncrementCharacterTraitStatPoints(character, list[index], 1, blockAtCap: true);
			num--;
		}
	}

	public void RandomizePersonalityCategorySimple(AssetCharacter character, PersonalityTraitCategory category, ulong[] traits)
	{
		RemoveAllTraitsOfCharacterInCategory(character, category.GUID);
		int num = UnityEngine.Random.Range(0, traits.Length);
		AddTraitToCharacter(character, traits[num]);
	}

	public void RandomizePersonalityCategoryMix(AssetCharacter character, ulong[] traits)
	{
		Personalities personalities = Settings.Get<Personalities>();
		foreach (ulong num in traits)
		{
			PersonalityTrait personalityTraitByGUID = personalities.GetPersonalityTraitByGUID(num);
			if (personalityTraitByGUID.Type == PersonalityTraitType.Toggle)
			{
				if (UnityEngine.Random.Range(0f, 1f) > 0.5f)
				{
					ToggleTraitOnCharacter(character, num);
				}
			}
			else if (personalityTraitByGUID.Type == PersonalityTraitType.Dropdown)
			{
				UlongAndGuid[] choices = personalityTraitByGUID.Choices;
				foreach (UlongAndGuid ulongAndGuid in choices)
				{
					RemoveTrait(character, ulongAndGuid);
				}
				int num2 = UnityEngine.Random.Range(0, personalityTraitByGUID.Choices.Length);
				AddTraitToCharacter(character, personalityTraitByGUID.Choices[num2]);
			}
		}
	}

	public PersonalityTrait GetPersonalityTraitToEvolve(Personalities setting, AssetCharacter character, LevelUpTrait levelUpTrait)
	{
		int num = 0;
		foreach (PersonalityTraitSaveData personalityTrait in character.Data.Personality.PersonalityTraits)
		{
			PersonalityTrait personalityTraitByGUID = setting.GetPersonalityTraitByGUID(personalityTrait.PersonalityTrait);
			if (personalityTraitByGUID != null && personalityTraitByGUID.Type == PersonalityTraitType.Simple && personalityTraitByGUID.PersonalityTraitCategory == levelUpTrait.PersonalityCategory)
			{
				if (num == levelUpTrait.TraitIndex)
				{
					return personalityTraitByGUID;
				}
				num++;
			}
		}
		return null;
	}

	public int GetNumberOfPointsInCategory(PersonalityTraitCategory category, AssetCharacter character)
	{
		LifeStages lifeStages = Settings.Get<LifeStages>();
		float age = character.Data.Age;
		int num = 0;
		LifeStage[] allLifeStages = lifeStages.AllLifeStages;
		foreach (LifeStage lifeStage in allLifeStages)
		{
			if (lifeStage.CharacterSpecies != character.Data.CurrentSpeciesGUID || age < (float)lifeStage.StartAge || lifeStage.PersonalityUnlocks == null)
			{
				continue;
			}
			LevelUpTrait[] personalityUnlocks = lifeStage.PersonalityUnlocks;
			for (int j = 0; j < personalityUnlocks.Length; j++)
			{
				if (personalityUnlocks[j].PersonalityCategory == category.GUID)
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool IsCategoryEnabledFromLifestage(PersonalityTraitCategory category, AssetCharacter character)
	{
		if (category.DisabledBeforeLifestage == 0L)
		{
			return true;
		}
		LifeStage lifeStageByGUID = Settings.Get<LifeStages>().GetLifeStageByGUID(category.DisabledBeforeLifestage);
		if (lifeStageByGUID == null)
		{
			return true;
		}
		return character.Data.Age >= (float)lifeStageByGUID.StartAge;
	}

	private void RemoveOnePointInHighestStat(AssetCharacter character)
	{
		Personalities personalities = Settings.Get<Personalities>();
		ulong num = 0uL;
		int num2 = -1;
		PersonalityTrait[] personalityTraits = personalities.PersonalityTraits;
		foreach (PersonalityTrait personalityTrait in personalityTraits)
		{
			if (!personalityTrait.Enabled || personalityTrait.Type != PersonalityTraitType.Stat)
			{
				continue;
			}
			foreach (PersonalityTraitSaveData personalityTrait2 in character.Data.Personality.PersonalityTraits)
			{
				if (personalityTrait2.PersonalityTrait == personalityTrait.GUID && personalityTrait2.Points > num2)
				{
					num2 = personalityTrait2.Points;
					num = personalityTrait2.PersonalityTrait;
				}
			}
		}
		foreach (PersonalityTraitSaveData personalityTrait3 in character.Data.Personality.PersonalityTraits)
		{
			if (personalityTrait3.PersonalityTrait == num)
			{
				personalityTrait3.Points--;
				break;
			}
		}
	}

	public void RefreshLifestagePersonality(AssetCharacter character)
	{
		LifeStages lifeStages = Settings.Get<LifeStages>();
		Personalities personalities = Settings.Get<Personalities>();
		PersonalityTraitCategory[] personalityTraitCategory = personalities.PersonalityTraitCategory;
		foreach (PersonalityTraitCategory personalityTraitCategory2 in personalityTraitCategory)
		{
			if (!IsCategoryEnabledFromLifestage(personalityTraitCategory2, character))
			{
				RemoveAllTraitsOfCharacterInCategory(character, personalityTraitCategory2.GUID);
			}
		}
		int num = 0;
		ulong gUID = 0uL;
		PersonalityTrait[] personalityTraits = personalities.PersonalityTraits;
		foreach (PersonalityTrait personalityTrait in personalityTraits)
		{
			if (personalityTrait.Enabled && personalityTrait.Type == PersonalityTraitType.Stat)
			{
				gUID = personalityTrait.PersonalityTraitCategory;
				num += GetCharacterTraitPoints(character, personalityTrait.GUID);
			}
		}
		for (int num2 = num - GetNumberOfPointsInCategory(personalities.GetPersonalityTraitCategoryByGUID(gUID), character); num2 > 0; num2--)
		{
			RemoveOnePointInHighestStat(character);
		}
		float age = character.Data.Age;
		LifeStage lifeStageAtAge = LifeStageManager.Instance.GetLifeStageAtAge(Mathf.RoundToInt(age), character.Data.CurrentSpeciesGUID);
		LifeStage[] allLifeStages = lifeStages.AllLifeStages;
		foreach (LifeStage lifeStage in allLifeStages)
		{
			if (lifeStage.CharacterSpecies != character.Data.CurrentSpeciesGUID || lifeStage.PersonalityUnlocks == null)
			{
				continue;
			}
			if (age < (float)lifeStage.StartAge)
			{
				for (int num3 = character.Data.LifestagePersonalityUnlocksAvailable.Count - 1; num3 >= 0; num3--)
				{
					if (character.Data.LifestagePersonalityUnlocksAvailable[num3].LifestageGUID == lifeStage.GUID)
					{
						character.Data.LifestagePersonalityUnlocksAvailable.RemoveAt(num3);
					}
				}
			}
			else
			{
				if (lifeStageAtAge.GUID != lifeStage.GUID)
				{
					continue;
				}
				bool flag = false;
				for (int j = 0; j < character.Data.LifestagePersonalityUnlocksAvailable.Count; j++)
				{
					if (character.Data.LifestagePersonalityUnlocksAvailable[j].LifestageGUID == lifeStage.GUID)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					character.Data.LifestagePersonalityUnlocksAvailable.Add(new AssetCharacterDataLifestageUnlocks
					{
						LifestageGUID = lifeStage.GUID,
						UnlocksRemaining = lifeStage.PersonalityUnlocks.Length
					});
				}
			}
		}
	}

	private PersonalityTrait GetParentTrait(ulong choiceGUID)
	{
		Personalities personalities = Settings.Get<Personalities>();
		PersonalityTrait[] personalityTraits = personalities.PersonalityTraits;
		foreach (PersonalityTrait personalityTrait in personalityTraits)
		{
			if (personalityTrait.PersonalityTraitCategory != personalities.AdvancedPersonality || personalityTrait.Choices == null || personalityTrait.Choices.Length == 0)
			{
				continue;
			}
			UlongAndGuid[] choices = personalityTrait.Choices;
			for (int j = 0; j < choices.Length; j++)
			{
				if (choices[j] == choiceGUID)
				{
					return personalityTrait;
				}
			}
		}
		return null;
	}

	public void AddAdvancedPersonalityTrait(AssetCharacter character, ulong traitGUID, ulong choiceGUID)
	{
		PersonalityTrait personalityTraitByGUID = Settings.Get<Personalities>().GetPersonalityTraitByGUID(traitGUID);
		if (personalityTraitByGUID != null)
		{
			for (int num = character.Data.Personality.PersonalityTraits.Count - 1; num >= 0; num--)
			{
				PersonalityTraitSaveData personalityTraitSaveData = character.Data.Personality.PersonalityTraits[num];
				UlongAndGuid[] choices = personalityTraitByGUID.Choices;
				for (int i = 0; i < choices.Length; i++)
				{
					if (choices[i] == personalityTraitSaveData.PersonalityTrait)
					{
						character.Data.Personality.PersonalityTraits.RemoveAt(num);
					}
				}
			}
		}
		character.Data.Personality.PersonalityTraits.Add(new PersonalityTraitSaveData
		{
			PersonalityTrait = choiceGUID,
			Points = 0
		});
		character.IsSaveDirty = true;
	}

	public (bool inOverride, bool overriden) GetOverridenChoice(ulong characterGUID, ulong choiceGUID)
	{
		PersonalityTrait parentTrait = GetParentTrait(choiceGUID);
		if (parentTrait == null)
		{
			return (inOverride: false, overriden: false);
		}
		List<PersonalityTraitSaveData> personalityTraits = AssetManager.Instance.GetCharacter(characterGUID).Data.Personality.PersonalityTraits;
		bool item = false;
		foreach (PersonalityTraitSaveData item2 in personalityTraits)
		{
			UlongAndGuid[] choices = parentTrait.Choices;
			foreach (UlongAndGuid ulongAndGuid in choices)
			{
				if (item2.PersonalityTrait == ulongAndGuid)
				{
					item = true;
				}
			}
			if (item2.PersonalityTrait == choiceGUID)
			{
				return (inOverride: true, overriden: true);
			}
		}
		return (inOverride: item, overriden: false);
	}

	public ulong GetGenderFromPronouns(AssetCharacter character)
	{
		Personalities personalities = Settings.Get<Personalities>();
		PersonalityTrait personalityTraitByGUID = personalities.GetPersonalityTraitByGUID(personalities.PronounsTrait);
		if (personalityTraitByGUID == null)
		{
			return 0uL;
		}
		UlongAndGuid[] choices = personalityTraitByGUID.Choices;
		foreach (UlongAndGuid ulongAndGuid in choices)
		{
			if (CharacterHasTrait(character, ulongAndGuid))
			{
				PersonalityTrait personalityTraitByGUID2 = personalities.GetPersonalityTraitByGUID(ulongAndGuid);
				if (personalityTraitByGUID2 != null && personalityTraitByGUID2.DefaultValueRequirement != null && personalityTraitByGUID2.DefaultValueRequirement.Type == ContextRequirementType.CharacterGender)
				{
					return personalityTraitByGUID2.DefaultValueRequirement.Gender;
				}
			}
		}
		return 0uL;
	}
}
