using System;
using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public sealed class WantsManager
{
	private static readonly Lazy<WantsManager> lazy = new Lazy<WantsManager>(() => new WantsManager());

	public bool AlwaysShowAllAvailableWants;

	public static WantsManager Instance => lazy.Value;

	private WantsManager()
	{
	}

	public void AddWant(AssetCharacter character, ulong wantGUID, ulong brainLogicGUID, ulong characterTargetGUID = 0uL, ulong skillGUID = 0uL, ulong skinGUID = 0uL, ulong catalogueGUID = 0uL, bool doesNotCount = false)
	{
		character.Data.Wants.Add(new AssetCharacterWantData
		{
			WantGUID = wantGUID,
			BrainLogicGUID = brainLogicGUID,
			CharacterTargetGUID = characterTargetGUID,
			Timestamp = ParaTime.TotalMinutes,
			SkillGUID = skillGUID,
			SkinGUID = skinGUID,
			CatalogueGUID = catalogueGUID,
			DoesNotCount = doesNotCount
		});
	}

	public void SetCooldowns(AssetCharacter character, ulong brainLogicGUID, ulong emotionGUID)
	{
		character.Data.BrainLogicForWantsUsedToday.AddUnique(brainLogicGUID);
		foreach (LastTimePickedWantForEmotion lastTimePickedWantForEmotion in character.Data.LastTimePickedWantForEmotions)
		{
			if (lastTimePickedWantForEmotion.EmotionGUID == emotionGUID)
			{
				lastTimePickedWantForEmotion.Timestamp = ParaTime.TotalMinutes;
				return;
			}
		}
		character.Data.LastTimePickedWantForEmotions.Add(new LastTimePickedWantForEmotion
		{
			EmotionGUID = emotionGUID,
			Timestamp = ParaTime.TotalMinutes
		});
	}

	public int GetWantCapacity(AssetCharacter character)
	{
		if (!LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character).HasWants)
		{
			return 0;
		}
		return Settings.Get<Wants>().WantCapacity + Mathf.RoundToInt(StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.WantCapacity, 0uL, character).value);
	}

	public bool CanGetNewWants(AssetCharacter character)
	{
		if (character == null)
		{
			return false;
		}
		int num = 0;
		foreach (AssetCharacterWantData want in character.Data.Wants)
		{
			if (!want.DoesNotCount && want.Status == AssetCharacterWantStatus.Active)
			{
				num++;
			}
		}
		return num < GetWantCapacity(character);
	}

	public void AddRandomOccupationWant(AssetCharacter character, int occupationIndex)
	{
		Occupations occupations = Settings.Get<Occupations>();
		Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, occupationIndex);
		if (occupationByIndex == null || occupationByIndex.Type == SchoolJobTypes.Job || occupationByIndex.GenerateTaskType == GenerateOccupationTask.Never)
		{
			return;
		}
		if (occupationByIndex.GenerateTaskType == GenerateOccupationTask.OnSpecificDays)
		{
			int dayOfWeek = ParaTime.DayOfWeek;
			if (!occupationByIndex.SpecificDays.HasFlag((ScheduleDaysOfWeek)(1 << dayOfWeek)))
			{
				return;
			}
		}
		float num = occupations.ChanceOfGettingATaskPerDay;
		if (occupations.ChanceOfGettingATaskPerDayModifiers != null)
		{
			ContextRequirement[] chanceOfGettingATaskPerDayModifiers = occupations.ChanceOfGettingATaskPerDayModifiers;
			foreach (ContextRequirement contextRequirement in chanceOfGettingATaskPerDayModifiers)
			{
				ContextData data = new ContextData
				{
					CharacterGUID = character.GUID,
					OccupationIndex = occupationIndex
				};
				if (ContextEvaluationManager.Instance.Evaluate(contextRequirement, data))
				{
					num += contextRequirement.Score;
				}
			}
		}
		if (UnityEngine.Random.Range(0f, 100f) > num)
		{
			return;
		}
		List<ulong> list = new List<ulong>();
		OccupationWant[] allOccupationsWants = occupations.AllOccupationsWants;
		foreach (OccupationWant occupationWant in allOccupationsWants)
		{
			ContextData data2 = new ContextData
			{
				CharacterGUID = character.GUID,
				OccupationIndex = occupationIndex
			};
			bool flag = ContextEvaluationManager.Instance.Evaluate(occupationWant.Requirements, data2);
			foreach (AssetCharacterWantData want in character.Data.Wants)
			{
				if (want.WantGUID == occupationWant.Want)
				{
					flag = false;
				}
			}
			if (flag)
			{
				list.Add(occupationWant.Want);
			}
		}
		ContextRequirement[] chanceOfGettingASecondTaskPerDayModifiers = occupations.ChanceOfGettingASecondTaskPerDayModifiers;
		float num2 = 0f;
		if (chanceOfGettingASecondTaskPerDayModifiers != null)
		{
			ContextRequirement[] chanceOfGettingATaskPerDayModifiers = chanceOfGettingASecondTaskPerDayModifiers;
			foreach (ContextRequirement contextRequirement2 in chanceOfGettingATaskPerDayModifiers)
			{
				ContextData data3 = new ContextData
				{
					CharacterGUID = character.GUID,
					OccupationIndex = occupationIndex
				};
				if (ContextEvaluationManager.Instance.Evaluate(contextRequirement2, data3))
				{
					num2 += contextRequirement2.Score;
				}
			}
		}
		int num3 = ((!(UnityEngine.Random.Range(0f, 100f) < num2)) ? 1 : 2);
		for (int j = 0; j < num3; j++)
		{
			if (list.Count == 0)
			{
				break;
			}
			int index = UnityEngine.Random.Range(0, list.Count);
			ulong num4 = list[index];
			AssetCharacterWantData item = new AssetCharacterWantData
			{
				WantGUID = num4,
				Timestamp = ParaTime.TotalMinutes,
				OccupationGUID = occupationByIndex.GUID
			};
			character.Data.Wants.Add(item);
			list.Remove(num4);
			UI.Get<UIOccupations>(0).AnimateNewTask(num4);
		}
		NotificationManager.Instance.ShowNotification(new NotificationData
		{
			CharacterGUIDs = new ulong[1] { character.GUID },
			NotificationGUID = occupations.NotificationHomeworkGained
		});
	}

	public void RemovePastOccupationWants(AssetCharacter character)
	{
		Occupations occupations = Settings.Get<Occupations>();
		List<AssetCharacterWantData> list = new List<AssetCharacterWantData>();
		foreach (AssetCharacterWantData want in character.Data.Wants)
		{
			if (want.OccupationGUID != 0L && occupations.GetOccupationByGUID(want.OccupationGUID) != null && want.Timestamp + occupations.TimeToFinishTasks < ParaTime.TotalMinutes)
			{
				list.Add(want);
			}
		}
		foreach (AssetCharacterWantData item in list)
		{
			character.Data.Wants.Remove(item);
		}
	}

	public void SetWantStatus(AssetCharacter characterAsset, AssetCharacterWantData wantData, AssetCharacterWantStatus status)
	{
		wantData.Status = status;
		wantData.ClearTimestamp = Time.unscaledTime + ((status == AssetCharacterWantStatus.Completed) ? 2f : 0.5f);
		if (status == AssetCharacterWantStatus.Cancelled || status == AssetCharacterWantStatus.Failed)
		{
			MemoryManager.Instance.SetMemoryAsCancelled(characterAsset, MemoryLogType.Want, new MemoryData
			{
				WantGUID = wantData.WantGUID
			});
		}
	}

	public void FailWant(AssetCharacter characterAsset, int wantIndex)
	{
		Wants wants = Settings.Get<Wants>();
		AssetCharacterWantData assetCharacterWantData = characterAsset.Data.Wants[wantIndex];
		MemoryManager.Instance.WriteMemory(characterAsset, MemoryLogType.WantFailed, new MemoryData
		{
			WantGUID = assetCharacterWantData.WantGUID
		});
		ulong wantFailedNotification = wants.WantFailedNotification;
		NotificationData notificationData = new NotificationData
		{
			NotificationGUID = wantFailedNotification,
			WantGUID = assetCharacterWantData.WantGUID
		};
		notificationData.CharacterGUIDs = new ulong[1] { characterAsset.GUID };
		NotificationManager.Instance.ShowNotification(notificationData);
		Settings.Get<Audio>().LiveMode.AudioWantFail.Play();
		SetWantStatus(characterAsset, assetCharacterWantData, AssetCharacterWantStatus.Failed);
	}

	public void CompleteWant(AssetCharacter characterAsset, int wantIndex)
	{
		Wants wants = Settings.Get<Wants>();
		AssetCharacterWantData assetCharacterWantData = characterAsset.Data.Wants[wantIndex];
		Want wantByGUID = wants.GetWantByGUID(assetCharacterWantData.WantGUID);
		if (wantByGUID == null)
		{
			return;
		}
		ulong notificationGUID = wants.WantCompletedNotification;
		Occupations occupations = Settings.Get<Occupations>();
		Occupation occupationByGUID = occupations.GetOccupationByGUID(assetCharacterWantData.OccupationGUID);
		ulong unlockableGUID = 0uL;
		if (occupationByGUID != null)
		{
			notificationGUID = ((occupationByGUID.Type == SchoolJobTypes.Job) ? occupations.WorkTaskCompletedNotification : occupations.HomeworkCompletedNotification);
			if (wantByGUID.OutcomesAfterFulfillment != null)
			{
				Outcome[] outcomesAfterFulfillment = wantByGUID.OutcomesAfterFulfillment;
				foreach (Outcome outcome in outcomesAfterFulfillment)
				{
					if (outcome.Unlockable != 0L)
					{
						unlockableGUID = outcome.Unlockable;
					}
				}
			}
		}
		if (wantByGUID.WantType != WantTypes.Reaction)
		{
			int personalityExperienceForWant = wants.GetPersonalityExperienceForWant(wantByGUID);
			PersonalityManager.Instance.AddPersonalityExperience(characterAsset, personalityExperienceForWant);
			NotificationData notificationData = new NotificationData
			{
				NotificationGUID = notificationGUID,
				WantGUID = assetCharacterWantData.WantGUID,
				UnlockableGUID = unlockableGUID,
				SkillGUID = assetCharacterWantData.SkillGUID,
				SkinGUID = assetCharacterWantData.SkinGUID,
				CatalogueGUID = assetCharacterWantData.CatalogueGUID
			};
			notificationData.CharacterGUIDs = new ulong[2] { characterAsset.GUID, assetCharacterWantData.CharacterTargetGUID };
			NotificationManager.Instance.ShowNotification(notificationData);
			Settings.Get<Audio>().LiveMode.AudioWantComplete.Play();
		}
		else
		{
			bool flag = false;
			foreach (AssetCharacterWantCooldowns wantCooldown in characterAsset.Data.WantCooldowns)
			{
				if (wantCooldown.WantGUID == assetCharacterWantData.WantGUID)
				{
					wantCooldown.Timestamp = ParaTime.TotalMinutes;
					flag = true;
				}
			}
			if (!flag)
			{
				characterAsset.Data.WantCooldowns.Add(new AssetCharacterWantCooldowns
				{
					WantGUID = assetCharacterWantData.WantGUID,
					Timestamp = ParaTime.TotalMinutes
				});
			}
		}
		if (wantByGUID.OutcomesAfterFulfillment != null && wantByGUID.OutcomesAfterFulfillment.Length != 0)
		{
			Outcome[] outcomesAfterFulfillment = wantByGUID.OutcomesAfterFulfillment;
			foreach (Outcome outcome2 in outcomesAfterFulfillment)
			{
				OutcomeManager.Instance.ProcessOutcome(outcome2, new OutcomeData
				{
					CharacterGUID = characterAsset.GUID,
					WantGUID = assetCharacterWantData.WantGUID,
					BrainLogicGUID = assetCharacterWantData.BrainLogicGUID,
					OtherCharacterGUID = assetCharacterWantData.CharacterTargetGUID
				});
			}
		}
		SetWantStatus(characterAsset, assetCharacterWantData, AssetCharacterWantStatus.Completed);
	}

	public void TogglePinWant(AssetCharacter character, ulong wantGUID)
	{
		List<AssetCharacterWantData> wants = character.Data.Wants;
		bool flag = false;
		int index = -1;
		for (int i = 0; i < wants.Count; i++)
		{
			AssetCharacterWantData assetCharacterWantData = wants[i];
			if (assetCharacterWantData.WantGUID == wantGUID)
			{
				flag = assetCharacterWantData.IsPinned;
				index = i;
			}
		}
		foreach (AssetCharacterWantData item in wants)
		{
			if (item.WantGUID == wantGUID)
			{
				flag = item.IsPinned;
			}
		}
		foreach (AssetCharacterWantData item2 in wants)
		{
			item2.IsPinned = false;
		}
		wants[index].IsPinned = !flag;
	}

	public void DeleteWant(AssetCharacter character, AssetCharacterWantData wantData)
	{
		Settings.Get<Audio>().LiveMode.AudioWantDelete.Play();
		SetWantStatus(character, wantData, AssetCharacterWantStatus.Cancelled);
	}

	public bool CheckIfWantCanBeOffered(AssetCharacter character, ulong wantOfferedGUID, ulong brainLogicGUID, ulong emotionGUID, bool checkForRefresh = false)
	{
		if (!character.IsInHousehold)
		{
			return false;
		}
		if (wantOfferedGUID == 0L)
		{
			return false;
		}
		Wants wants = Settings.Get<Wants>();
		Want wantByGUID = wants.GetWantByGUID(wantOfferedGUID);
		if (wantByGUID == null)
		{
			return false;
		}
		if (AlwaysShowAllAvailableWants)
		{
			return true;
		}
		if (wantByGUID.ChainQuestTag != 0L)
		{
			(bool, float) ifAllWantsInChainAreCompletedAndTimeOfLastCompletion = GetIfAllWantsInChainAreCompletedAndTimeOfLastCompletion(wants, character, wantByGUID.ChainQuestTag);
			if (ifAllWantsInChainAreCompletedAndTimeOfLastCompletion.Item1)
			{
				ChainQuestTag chainQuestTagByGUID = wants.GetChainQuestTagByGUID(wantByGUID.ChainQuestTag);
				if (!chainQuestTagByGUID.CanResetUponCompletion)
				{
					return false;
				}
				if (ParaTime.TotalMinutes - ifAllWantsInChainAreCompletedAndTimeOfLastCompletion.Item2 < chainQuestTagByGUID.ResetAfterTime)
				{
					return false;
				}
			}
		}
		if (wantByGUID.WantType == WantTypes.Reaction)
		{
			foreach (AssetCharacterWantCooldowns wantCooldown in character.Data.WantCooldowns)
			{
				if (wantCooldown.WantGUID == wantOfferedGUID && wantCooldown.Timestamp + wantByGUID.UseCooldown > ParaTime.TotalMinutes)
				{
					return false;
				}
			}
			if (!wantByGUID.AbilityUsesBrainLogicCooldown)
			{
				return true;
			}
			foreach (ulong item in character.Data.BrainLogicForWantsUsedToday)
			{
				if (item == brainLogicGUID)
				{
					return false;
				}
			}
			return true;
		}
		if (!checkForRefresh)
		{
			foreach (AssetCharacterOfferedWant offeredWant in character.Data.OfferedWants)
			{
				if (offeredWant.WantGUID == wantOfferedGUID)
				{
					return false;
				}
			}
		}
		foreach (AssetCharacterWantData want in character.Data.Wants)
		{
			if (want.WantGUID == wantOfferedGUID)
			{
				return false;
			}
		}
		foreach (ulong item2 in character.Data.BrainLogicForWantsUsedToday)
		{
			if (item2 == brainLogicGUID)
			{
				return false;
			}
		}
		if (emotionGUID != 0L)
		{
			Emotions emotions = Settings.Get<Emotions>();
			Emotion emotionByGUID = emotions.GetEmotionByGUID(emotionGUID);
			if (emotionByGUID == null)
			{
				return false;
			}
			float num = emotions.DefaultEmotionBasedWantOfferCooldown;
			if (emotionByGUID.OverridesEmotionBasedWantOfferCooldown)
			{
				num = emotionByGUID.EmotionBasedWantOfferCooldown;
			}
			foreach (LastTimePickedWantForEmotion lastTimePickedWantForEmotion in character.Data.LastTimePickedWantForEmotions)
			{
				if (lastTimePickedWantForEmotion.EmotionGUID == emotionGUID && lastTimePickedWantForEmotion.Timestamp + num > ParaTime.TotalMinutes)
				{
					return false;
				}
			}
		}
		return true;
	}

	public ulong GetEmotionForGenericWant(ulong characterGUID)
	{
		Wants wants = Settings.Get<Wants>();
		ContextData data = new ContextData
		{
			CharacterGUID = characterGUID
		};
		for (int i = 0; i < wants.GenericEmotionRequirements.Length; i++)
		{
			if (ContextEvaluationManager.Instance.Evaluate(wants.GenericEmotionRequirements[i], data))
			{
				return wants.GenericEmotions[i];
			}
		}
		return wants.GenericEmotion;
	}

	public void AddOfferedWant(AssetCharacter character, ulong wantGUID, ulong statusEffectGUID, ulong brainLogicGUID, ulong emotionGUID, ulong needGUID, ulong skillGUID, ulong skinGUID, ulong catalogueGUID, ulong otherCharacter)
	{
		Wants wants = Settings.Get<Wants>();
		Want wantByGUID = wants.GetWantByGUID(wantGUID);
		if (wantByGUID == null)
		{
			return;
		}
		if (wantByGUID.ChainQuestTag != 0L)
		{
			Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
			foreach (ulong item in wants.WantsInChainQuests[wantByGUID.ChainQuestTag])
			{
				dictionary.Add(item, 0);
			}
			float num = float.PositiveInfinity;
			for (int i = 0; i < character.Data.MemoryLogSaveData.Count; i++)
			{
				AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[i];
				if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Want && assetCharacterMemoryLogSaveData.EndTime != ParaTime.TotalMinutes && !assetCharacterMemoryLogSaveData.WasCancelled && dictionary.ContainsKey(assetCharacterMemoryLogSaveData.Data.WantGUID))
				{
					dictionary[assetCharacterMemoryLogSaveData.Data.WantGUID]++;
				}
			}
			foreach (KeyValuePair<ulong, int> item2 in dictionary)
			{
				if ((float)item2.Value < num)
				{
					num = item2.Value;
				}
			}
			foreach (KeyValuePair<ulong, int> item3 in dictionary)
			{
				if ((float)item3.Value == num)
				{
					wantGUID = item3.Key;
					break;
				}
			}
		}
		character.Data.OfferedWants.Add(new AssetCharacterOfferedWant
		{
			WantGUID = wantGUID,
			StatusEffectGUID = statusEffectGUID,
			BrainLogicGUID = brainLogicGUID,
			EmotionGUID = emotionGUID,
			NeedGUID = needGUID,
			SkillGUID = skillGUID,
			SkinGUID = skinGUID,
			CatalogueGUID = catalogueGUID,
			OtherCharacterGUID = otherCharacter
		});
	}

	private (bool allWantsAreCompleted, float timeOfLastCompletion) GetIfAllWantsInChainAreCompletedAndTimeOfLastCompletion(Wants setting, AssetCharacter character, ulong chainQuestTag)
	{
		List<ulong> list = setting.WantsInChainQuests[chainQuestTag].Copy();
		float num = 0f;
		for (int i = 0; i < character.Data.MemoryLogSaveData.Count; i++)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[i];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Want && assetCharacterMemoryLogSaveData.EndTime != ParaTime.TotalMinutes && !assetCharacterMemoryLogSaveData.WasCancelled)
			{
				if (num < assetCharacterMemoryLogSaveData.EndTime)
				{
					num = assetCharacterMemoryLogSaveData.EndTime;
				}
				list.Remove(assetCharacterMemoryLogSaveData.Data.WantGUID);
			}
		}
		return (allWantsAreCompleted: list.Count == 0, timeOfLastCompletion: num);
	}

	public void CleanupOfferedWants(AssetCharacter character)
	{
		for (int num = character.Data.OfferedWants.Count - 1; num >= 0; num--)
		{
			AssetCharacterOfferedWant assetCharacterOfferedWant = character.Data.OfferedWants[num];
			if (!CheckIfWantCanBeOffered(character, assetCharacterOfferedWant.WantGUID, assetCharacterOfferedWant.BrainLogicGUID, assetCharacterOfferedWant.EmotionGUID, checkForRefresh: true))
			{
				character.Data.OfferedWants.RemoveAt(num);
			}
		}
	}

	public string GetWantFullName(Want want, ulong skillGUID, ulong skinGUID, ulong catalogueGUID, ulong otherCharacterGUID)
	{
		string key = "Want_" + want.DisplayName;
		float4 displayNameParameters = want.DisplayNameParameters;
		string text = "";
		string text2 = "";
		string text3 = "";
		if (skillGUID != 0L)
		{
			Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(skillGUID);
			text = ((skillByGUID == null) ? skillGUID.ToString() : TranslationManager.Get("SkillName_" + skillByGUID.DisplayName));
		}
		if (skinGUID != 0L)
		{
			Skins skins = Settings.Get<Skins>();
			Skin skinByGUID = skins.GetSkinByGUID(skinGUID);
			text2 = ((skinByGUID == null) ? skinGUID.ToString() : TranslationManager.Get("Skin_" + skinByGUID.GetProperty(skins.SkinSelectionUITitlePropertyTag).StringValue));
		}
		else if (catalogueGUID != 0L)
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(catalogueGUID);
			text2 = ((itemByGUID == null) ? catalogueGUID.ToString() : TranslationManager.Get("Item_" + itemByGUID.DisplayName));
		}
		if (otherCharacterGUID != 0L)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(otherCharacterGUID);
			text3 = ((character == null) ? otherCharacterGUID.ToString() : character.Data.FullName);
		}
		return TranslationManager.Get(key, displayNameParameters, text, text2, text3);
	}

	public string GetWantFullName(Want want, AssetCharacterOfferedWant data)
	{
		return GetWantFullName(want, data.SkillGUID, data.SkinGUID, data.CatalogueGUID, data.OtherCharacterGUID);
	}

	public string GetWantFullName(Want want, AssetCharacterWantData data)
	{
		return GetWantFullName(want, data.SkillGUID, data.SkinGUID, data.CatalogueGUID, data.CharacterTargetGUID);
	}
}
