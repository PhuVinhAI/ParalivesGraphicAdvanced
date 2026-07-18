using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public sealed class OccupationsManager
{
	private static readonly Lazy<OccupationsManager> _lazy = new Lazy<OccupationsManager>(() => new OccupationsManager());

	public static OccupationsManager Instance => _lazy.Value;

	private OccupationsManager()
	{
	}

	public void SetOccupationToGoTo(AssetCharacter character)
	{
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			if (ShouldBeWorkingNow(character, i))
			{
				character.Data.OccupationIndexToGoTo = i;
			}
		}
	}

	public int GetNextDayOfOccupation(AssetCharacterOccupationData occupationData)
	{
		int num = (ParaTime.DayOfWeek + 1) % 7;
		ScheduleDaysOfWeek chosenScheduledDays = occupationData.ChosenScheduledDays;
		for (int i = num; i < num + 7; i++)
		{
			if (chosenScheduledDays.HasFlag((ScheduleDaysOfWeek)(1 << i % 7)))
			{
				return i % 7;
			}
		}
		return 0;
	}

	public (ScheduleDaysOfWeek scheduleDays, OccupiedHours scheduleHours) GetScheduleModifiedWithExtras(AssetCharacter character, int occupationIndex, bool ignoreRecentlyAddedOvertimeExtras = false)
	{
		Occupations occupations = Settings.Get<Occupations>();
		AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[occupationIndex];
		Occupation occupationByGUID = occupations.GetOccupationByGUID(assetCharacterOccupationData.Occupation);
		if (occupationByGUID == null)
		{
			return (scheduleDays: ScheduleDaysOfWeek.None, scheduleHours: new OccupiedHours());
		}
		OccupiedHours chosenScheduleHours = assetCharacterOccupationData.ChosenScheduleHours;
		float num = chosenScheduleHours.StartTime - occupationByGUID.TravelDuration;
		float num2 = chosenScheduleHours.Duration;
		foreach (AssetCharacterOccupationUnlockableData extra in assetCharacterOccupationData.Extras)
		{
			OccupationUnlockable occupationUnlockableByGUID = occupations.GetOccupationUnlockableByGUID(extra.OccupationUnlockable);
			if (occupationUnlockableByGUID == null)
			{
				continue;
			}
			bool flag = ParaTime.Day == Mathf.FloorToInt(extra.TimeAdded / 1440f);
			if (!(ignoreRecentlyAddedOvertimeExtras && flag) || extra.UnlockableWasAdded != UnlockableWasAdded.AfterWorkSchedule)
			{
				if (occupationUnlockableByGUID.TimeDifferenceType == OccupationUnlockableScheduleExtra.StartEarly)
				{
					num -= occupationUnlockableByGUID.TimeDifference;
				}
				else if (occupationUnlockableByGUID.TimeDifferenceType == OccupationUnlockableScheduleExtra.StartLate)
				{
					num += occupationUnlockableByGUID.TimeDifference;
				}
				num2 += ((occupationUnlockableByGUID.TimeDifferenceType == OccupationUnlockableScheduleExtra.StartEarly || occupationUnlockableByGUID.TimeDifferenceType == OccupationUnlockableScheduleExtra.EndLate) ? occupationUnlockableByGUID.TimeDifference : (0f - occupationUnlockableByGUID.TimeDifference));
			}
		}
		(bool, float) statusEffectValueForEffectType = StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.FinishWorkEarlier, 0uL, character);
		if (statusEffectValueForEffectType.Item1)
		{
			num2 -= statusEffectValueForEffectType.Item2;
		}
		return (scheduleDays: assetCharacterOccupationData.ChosenScheduledDays, scheduleHours: new OccupiedHours
		{
			Duration = num2,
			StartTime = num
		});
	}

	public bool IsOccupationLotInImpostorMode(AssetCharacter character, int occupationIndex)
	{
		AssetLot lotOfOccupation = GetLotOfOccupation(GetOccupationByIndex(character, occupationIndex));
		if (lotOfOccupation == null)
		{
			return false;
		}
		return lotOfOccupation.ImpostorObject != null;
	}

	public bool IsOccupationRabbitHole(AssetCharacter character, int occupationIndex)
	{
		Occupations occupations = Settings.Get<Occupations>();
		Occupation occupationByIndex = GetOccupationByIndex(character, occupationIndex);
		if (occupationByIndex == null)
		{
			return false;
		}
		bool result = true;
		if (occupationByIndex.OverridesCompanyRabbithole)
		{
			result = occupationByIndex.IsRabbithole;
		}
		else
		{
			Company companyByGUID = occupations.GetCompanyByGUID(occupationByIndex.Company);
			if (companyByGUID != null)
			{
				result = companyByGUID.IsRabbitHole;
			}
		}
		return result;
	}

	public void SetScheduledOccupation(AssetCharacter character)
	{
		character.Data.CurrentOccupationIndex = character.Data.OccupationIndexToGoTo;
		if (character.Data.OccupationIndexToGoTo != -1)
		{
			character.Data.CurrentlyAffectedOccupationIndex = character.Data.OccupationIndexToGoTo;
		}
	}

	public bool ShouldBeWorkingNow(AssetCharacter character, int occupationIndex)
	{
		(bool, bool) tuple = CheckIfInSchedule(character, occupationIndex, ParaTime.DayOfWeek, ParaTime.MinutesOfDay, checkSkippedDaysToo: false, ignoreRecentlyAddedOvertimeExtras: true);
		if (tuple.Item1)
		{
			return tuple.Item2;
		}
		return false;
	}

	public (bool IsInScheduledDay, bool IsInScheduledHours) CheckIfInSchedule(AssetCharacter character, int occupationIndex, int dayOfWeek, float minutesOfDay, bool checkSkippedDaysToo = false, bool ignoreRecentlyAddedOvertimeExtras = false)
	{
		AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[occupationIndex];
		bool item = false;
		bool item2 = false;
		if (!assetCharacterOccupationData.IsActive)
		{
			return (IsInScheduledDay: item, IsInScheduledHours: item2);
		}
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(assetCharacterOccupationData.Occupation);
		if (occupationByGUID == null)
		{
			return (IsInScheduledDay: false, IsInScheduledHours: false);
		}
		(ScheduleDaysOfWeek, OccupiedHours) scheduleModifiedWithExtras = GetScheduleModifiedWithExtras(character, occupationIndex, ignoreRecentlyAddedOvertimeExtras);
		item = ((!checkSkippedDaysToo) ? (scheduleModifiedWithExtras.Item1.HasFlag((ScheduleDaysOfWeek)(1 << dayOfWeek)) && !NextSkippedDaysContains(assetCharacterOccupationData, ParaTime.DayOfWeek - dayOfWeek)) : scheduleModifiedWithExtras.Item1.HasFlag((ScheduleDaysOfWeek)(1 << dayOfWeek)));
		float num = scheduleModifiedWithExtras.Item2.StartTime - occupationByGUID.TravelDuration;
		float num2 = scheduleModifiedWithExtras.Item2.StartTime + scheduleModifiedWithExtras.Item2.Duration + occupationByGUID.TravelDuration;
		if (minutesOfDay >= num && minutesOfDay < num2)
		{
			item2 = true;
		}
		return (IsInScheduledDay: item, IsInScheduledHours: item2);
	}

	public OccupationOffer[] GenerateOccupationOffersFromCompany(Company company)
	{
		Occupations occupations = Settings.Get<Occupations>();
		System.Random random = new System.Random(int.Parse(company.GUID.ToString().Substring(company.GUID.ToString().Length - 7)) + ParaTime.Day);
		int num = random.Next(company.NumberOfOffersToRandomizeRange.x, company.NumberOfOffersToRandomizeRange.y + 1);
		List<Occupation> list = new List<Occupation>();
		Occupation[] allOccupations = occupations.AllOccupations;
		foreach (Occupation occupation in allOccupations)
		{
			if (occupation.Type == SchoolJobTypes.Job && occupation.Company == company.GUID)
			{
				for (int j = 0; j < occupation.RarityWeight; j++)
				{
					list.Add(occupation);
				}
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		Dictionary<Occupation, int> dictionary = new Dictionary<Occupation, int>();
		for (int k = 0; k < num; k++)
		{
			int index = random.Next(0, list.Count);
			Occupation key = list[index];
			if (dictionary.ContainsKey(key))
			{
				dictionary[key]++;
			}
			else
			{
				dictionary.Add(key, 1);
			}
		}
		allOccupations = occupations.AllOccupations;
		foreach (Occupation occupation2 in allOccupations)
		{
			if (occupation2.ForcedToAppearEveryday && occupation2.Company == company.GUID && occupation2.Type == SchoolJobTypes.Job && !dictionary.ContainsKey(occupation2))
			{
				dictionary.Add(occupation2, 1);
			}
		}
		List<OccupationOffer> list2 = new List<OccupationOffer>();
		foreach (KeyValuePair<Occupation, int> item in dictionary)
		{
			Occupation key2 = item.Key;
			OccupationProgressionLevel occupationProgressionLevelByGUID = occupations.GetOccupationProgressionLevelByGUID(key2.ProgressionLevel);
			int x = occupationProgressionLevelByGUID.RankRangeToRandomizeOfferFrom.x;
			int y = occupationProgressionLevelByGUID.RankRangeToRandomizeOfferFrom.y;
			int num2 = ((x > y) ? y : x);
			int num3 = ((x > y) ? x : y);
			int x2 = occupationProgressionLevelByGUID.ApplicationPointRangeToRandomizeOfferFrom.x;
			int y2 = occupationProgressionLevelByGUID.ApplicationPointRangeToRandomizeOfferFrom.y;
			int num4 = ((x2 > y2) ? y2 : x2);
			int num5 = ((x2 > y2) ? x2 : y2);
			if (item.Value == 1)
			{
				int num6 = random.Next(num2, num3 + 1);
				float num7 = ((num3 == num2) ? 0f : ((float)(num6 - num2) / (float)(num3 - num2)));
				int requiredApplicationPoints = Mathf.CeilToInt((float)num4 + num7 * (float)(num5 - num4));
				list2.Add(new OccupationOffer
				{
					Occupation = key2.GUID,
					StartingRank = num6,
					RequiredApplicationPoints = requiredApplicationPoints
				});
				continue;
			}
			int num8 = Mathf.RoundToInt((num3 - num2) / item.Value);
			int num9 = 1;
			for (int l = 0; l < item.Value; l++)
			{
				if (num8 >= item.Value)
				{
					int num10 = num2 + l * num8;
					int maxValue = ((l == item.Value - 1) ? num3 : (num10 + num8));
					num9 = ((num2 == num3) ? num2 : random.Next(num10, maxValue));
				}
				else
				{
					num9 = random.Next(num2, num3 + 1);
				}
				float num11 = ((num2 == num3) ? 0f : ((float)(num9 - num2) / (float)(num3 - num2)));
				int requiredApplicationPoints2 = Mathf.CeilToInt((float)num4 + num11 * (float)(num5 - num4));
				list2.Add(new OccupationOffer
				{
					Occupation = key2.GUID,
					StartingRank = num9,
					RequiredApplicationPoints = requiredApplicationPoints2
				});
			}
		}
		return list2.ToArray();
	}

	public void TryEnrollToOccupationWithoutConflictingSchedule(ulong occupationGUID, AssetCharacter character, int playerIndex, UIOccupationOffers uiOccupationOffers = null, int startingRank = 1)
	{
		Occupations occupations = Settings.Get<Occupations>();
		Occupation occupation = occupations.GetOccupationByGUID(occupationGUID);
		OccupationScheduleType scheduleTypeByGUID = occupations.GetScheduleTypeByGUID(occupation.Schedule);
		bool flag = false;
		(int daysIndex, int hoursIndex) firstPossibleSchedule = (daysIndex: -1, hoursIndex: -1);
		int firstQuittableOccupationIndex = -1;
		for (int i = 0; i < scheduleTypeByGUID.PossibleOccupiedDays.Length; i++)
		{
			EnumAndGuid<ScheduleDaysOfWeek> enumAndGuid = scheduleTypeByGUID.PossibleOccupiedDays[i];
			for (int j = 0; j < scheduleTypeByGUID.PossibleOccupiedHours.Length; j++)
			{
				OccupiedHours occupiedHours = scheduleTypeByGUID.PossibleOccupiedHours[j];
				int[] indexesOfOccupationsConflictingWithGivenSchedule = Instance.GetIndexesOfOccupationsConflictingWithGivenSchedule(character, enumAndGuid, occupiedHours);
				if (firstQuittableOccupationIndex == -1)
				{
					int[] array = indexesOfOccupationsConflictingWithGivenSchedule;
					foreach (int num in array)
					{
						Occupation occupationByIndex = Instance.GetOccupationByIndex(character, num);
						if (occupationByIndex.Type == SchoolJobTypes.Job || occupations.SchoolIsMandatoryForLifestages == null)
						{
							firstQuittableOccupationIndex = num;
						}
						else if (occupationByIndex.Type == SchoolJobTypes.School)
						{
							bool flag2 = false;
							LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
							UlongAndGuid[] schoolIsMandatoryForLifestages = occupations.SchoolIsMandatoryForLifestages;
							foreach (UlongAndGuid ulongAndGuid in schoolIsMandatoryForLifestages)
							{
								if (currentLifeStageOfCharacter.GUID == ulongAndGuid)
								{
									flag2 = true;
								}
							}
							if (!flag2)
							{
								firstQuittableOccupationIndex = num;
							}
						}
						if (firstQuittableOccupationIndex != -1)
						{
							break;
						}
					}
				}
				if (indexesOfOccupationsConflictingWithGivenSchedule.Length == 0)
				{
					flag = true;
					(int, int) tuple = firstPossibleSchedule;
					if ((tuple.Item1 == -1 && tuple.Item2 == -1) || occupiedHours.IsDefault)
					{
						firstPossibleSchedule = (daysIndex: i, hoursIndex: j);
					}
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (flag)
		{
			QuitAndApply(firstPossibleSchedule, -1);
			return;
		}
		if (firstQuittableOccupationIndex == -1)
		{
			UIPrompt uiPrompt = UI.Get<UIPrompt>();
			uiPrompt.ShowOk("", "UIPrompt_JobConflictsWithMandatoryOccupationSchedule", delegate
			{
				uiPrompt.Hide();
			}, 0uL);
			return;
		}
		UIPrompt uiPrompt2 = UI.Get<UIPrompt>();
		Occupation occupationByIndex2 = GetOccupationByIndex(character, firstQuittableOccupationIndex);
		uiPrompt2.ShowYesNo("", "UIPrompt_SchedulingConflictQuitOccupationToApply", delegate
		{
			QuitAndApply(firstPossibleSchedule, firstQuittableOccupationIndex);
		}, defaultIsYes: true, delegate
		{
			uiPrompt2.Hide();
		}, 0uL, 0uL);
		uiPrompt2.AddMessageParameters(new string[1] { TranslationManager.Get("OccupationName_" + occupationByIndex2.DisplayName, character.Data.Gender) });
		void QuitAndApply((int, int) defaultDropdownIndexes, int occupationIndexToQuit)
		{
			if (occupationIndexToQuit != -1)
			{
				UnenrollToOccupation(character, occupationIndexToQuit);
			}
			UIOccupationsChangeSchedule uIOccupationsChangeSchedule = UI.Get<UIOccupationsChangeSchedule>(playerIndex);
			uIOccupationsChangeSchedule.InitFromChooseScheduleFirstTime(uiOccupationOffers, character, occupation, defaultDropdownIndexes, startingRank);
			uIOccupationsChangeSchedule.Show();
		}
	}

	public void EnrollToOccupation(AssetCharacter character, ulong occupationGUID, ScheduleDaysOfWeek selectedWorkedDays = ScheduleDaysOfWeek.None, OccupiedHours selectedWorkHours = null, int startingRank = 1)
	{
		Occupations occupations = Settings.Get<Occupations>();
		Occupation occupationByGUID = occupations.GetOccupationByGUID(occupationGUID);
		if (occupationByGUID == null)
		{
			return;
		}
		OccupationScheduleType scheduleTypeByGUID = occupations.GetScheduleTypeByGUID(occupationByGUID.Schedule);
		if (scheduleTypeByGUID.PossibleOccupiedDays == null || scheduleTypeByGUID.PossibleOccupiedDays.Length == 0 || scheduleTypeByGUID.PossibleOccupiedHours == null || scheduleTypeByGUID.PossibleOccupiedHours.Length == 0)
		{
			return;
		}
		if (selectedWorkedDays == ScheduleDaysOfWeek.None)
		{
			selectedWorkedDays = scheduleTypeByGUID.PossibleOccupiedDays[0];
		}
		if (selectedWorkHours == null)
		{
			selectedWorkHours = scheduleTypeByGUID.PossibleOccupiedHours[0];
		}
		AssetCharacterOccupationData assetCharacterOccupationData = new AssetCharacterOccupationData
		{
			Occupation = occupationGUID,
			Level = startingRank,
			StartTimestamp = ParaTime.TotalMinutes,
			ChosenScheduledDays = selectedWorkedDays,
			ChosenScheduleHours = selectedWorkHours,
			JobPerformance = occupations.BaseJobPerformance
		};
		character.Data.Occupations.Add(assetCharacterOccupationData);
		OccupationUnlockable[] allUnlockables = occupations.AllUnlockables;
		foreach (OccupationUnlockable occupationUnlockable in allUnlockables)
		{
			if (!occupationUnlockable.IsAutoAddedBasedOnRequirements || occupationByGUID.Type != occupationUnlockable.TypeRequirementForThisExtraToAppearInUpgradeMode || !occupationUnlockable.Enabled)
			{
				continue;
			}
			int occupationIndex = character.Data.Occupations.Count - 1;
			if (occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode != null)
			{
				ContextData data = new ContextData
				{
					CharacterGUID = character.GUID,
					OccupationIndex = occupationIndex,
					UnlockableGUID = occupationUnlockable.GUID
				};
				if (!ContextEvaluationManager.Instance.Evaluate(occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode, data))
				{
					continue;
				}
			}
			AddOrLevelUpUnlockable(character, assetCharacterOccupationData.Extras, occupationUnlockable.GUID, occupationIndex);
		}
		if (occupationByGUID.Unlockables != null)
		{
			PossibleUnlockable[] unlockables = occupationByGUID.Unlockables;
			foreach (PossibleUnlockable possibleUnlockable in unlockables)
			{
				if (!possibleUnlockable.IsAutoAddedWhenEnrolled)
				{
					continue;
				}
				bool flag = false;
				foreach (AssetCharacterOccupationUnlockableData occupationExpertise in character.Data.OccupationExpertises)
				{
					if (occupationExpertise.OccupationUnlockable == possibleUnlockable.Unlockable)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					OccupationUnlockable occupationUnlockableByGUID = occupations.GetOccupationUnlockableByGUID(possibleUnlockable.Unlockable);
					if (occupationUnlockableByGUID.Type == OccupationUnlockableTypes.Expertise)
					{
						character.Data.OccupationExpertises.Add(new AssetCharacterOccupationUnlockableData
						{
							Level = possibleUnlockable.StartingLevel,
							OccupationUnlockable = possibleUnlockable.Unlockable,
							TimeAdded = ParaTime.TotalMinutes
						});
					}
					else if (occupationUnlockableByGUID.Type == OccupationUnlockableTypes.Extra || occupationUnlockableByGUID.Type == OccupationUnlockableTypes.Instant)
					{
						assetCharacterOccupationData.Extras.Add(new AssetCharacterOccupationUnlockableData
						{
							OccupationUnlockable = possibleUnlockable.Unlockable,
							TimeAdded = ParaTime.TotalMinutes
						});
					}
				}
			}
		}
		ulong notificationGUID = 0uL;
		if (occupationByGUID.Type == SchoolJobTypes.Job)
		{
			notificationGUID = occupations.NotificationEnrollJob;
		}
		else if (occupationByGUID.Type == SchoolJobTypes.School)
		{
			notificationGUID = occupations.NotificationEnrollSchool;
		}
		NotificationData notificationData = new NotificationData
		{
			NotificationGUID = notificationGUID,
			OccupationIndex = character.Data.Occupations.Count - 1
		};
		notificationData.CharacterGUIDs = new ulong[1] { character.GUID };
		notificationData.OccupationGUID = occupationGUID;
		NotificationManager.Instance.ShowNotification(notificationData);
		MemoryManager.Instance.WriteMemory(character, MemoryLogType.GainedOccupation, new MemoryData
		{
			OccupationGUID = occupationGUID,
			OccupationIndex = character.Data.Occupations.Count - 1
		});
		ulong labelGUID = ((occupationByGUID.Type == SchoolJobTypes.Job) ? occupations.CoworkerLabel : occupations.SchoolmateLabel);
		foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
		{
			if (character2 != character && HasCharacterOccupationInCompany(character2, occupationByGUID.Company, occupationByGUID.Type))
			{
				RelationshipManager.Instance.UnlockLabel(character.GUID, character2.GUID, labelGUID, canAddInverseLabels: true);
				RelationshipManager.Instance.RemoveRelationshipLabel(character.GUID, character2.GUID, Settings.Get<RelationshipLabels>().StrangerLabel, canRemoveSymmetricalLabel: true);
			}
		}
		assetCharacterOccupationData.NumberOfVacationDaysAvailable = StorytellerManager.Instance.CurrentStoryteller.NumberOfStartingVacationDays;
		assetCharacterOccupationData.VacationDaysAccruedIn = ((StorytellerManager.Instance.CurrentStoryteller.NumberOfWorkDaysNeededToAccrueAVacationDay == 0) ? (-1) : StorytellerManager.Instance.CurrentStoryteller.NumberOfWorkDaysNeededToAccrueAVacationDay);
		int dayOfWeek = ParaTime.DayOfWeek;
		if (selectedWorkedDays.HasFlag((ScheduleDaysOfWeek)(1 << dayOfWeek % 7)) && ParaTime.MinutesOfDay < selectedWorkHours.StartTime + selectedWorkHours.Duration)
		{
			assetCharacterOccupationData.NextSkippedDays.Add(new NextSkippedDay
			{
				IsPaid = false,
				NextDay = 0
			});
		}
		if (occupationByGUID.UsefulSkills != null)
		{
			List<StartingSkillLevelForOccupation> list = new List<StartingSkillLevelForOccupation>();
			UsefulSkill[] usefulSkills = occupationByGUID.UsefulSkills;
			foreach (UsefulSkill usefulSkill in usefulSkills)
			{
				int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, usefulSkill.Skill);
				list.Add(new StartingSkillLevelForOccupation
				{
					Level = characterSkillLevel,
					SkillGUID = usefulSkill.Skill
				});
			}
			assetCharacterOccupationData.StartingUsefulSkillsLevels = list.ToArray();
			character.IsSaveDirty = true;
		}
	}

	public bool IsSkillUsefulForAnyActiveJobOfCharacter(AssetCharacter character, ulong skillGUID)
	{
		Occupations occupations = Settings.Get<Occupations>();
		foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
		{
			if (!occupation.IsActive)
			{
				continue;
			}
			Occupation occupationByGUID = occupations.GetOccupationByGUID(occupation.Occupation);
			if (occupationByGUID == null || occupationByGUID.UsefulSkills == null)
			{
				continue;
			}
			UsefulSkill[] usefulSkills = occupationByGUID.UsefulSkills;
			for (int i = 0; i < usefulSkills.Length; i++)
			{
				if (usefulSkills[i].Skill == skillGUID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void RemoveExtra(AssetCharacter character, int occupationIndex, ulong extraUnlockableGUID)
	{
		if (character.Data.Occupations.Count <= occupationIndex)
		{
			return;
		}
		AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[occupationIndex];
		if (assetCharacterOccupationData.Extras == null)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < assetCharacterOccupationData.Extras.Count; i++)
		{
			if (assetCharacterOccupationData.Extras[i].OccupationUnlockable == extraUnlockableGUID)
			{
				num = i;
			}
		}
		if (num != -1)
		{
			assetCharacterOccupationData.Extras.RemoveAt(num);
		}
		Settings.Get<Audio>().LiveMode.AudioOccupationUpgradePerkDelete.Play();
		character.IsSaveDirty = true;
	}

	public int GetAverageGrade(AssetCharacter character, Occupation occupation)
	{
		Occupations occupations = Settings.Get<Occupations>();
		int num = 0;
		int num2 = 0;
		PossibleUnlockable[] unlockables = occupation.Unlockables;
		foreach (PossibleUnlockable possibleUnlockable in unlockables)
		{
			OccupationUnlockable occupationUnlockableByGUID = occupations.GetOccupationUnlockableByGUID(possibleUnlockable.Unlockable);
			if (occupationUnlockableByGUID.Type != OccupationUnlockableTypes.Expertise)
			{
				continue;
			}
			foreach (AssetCharacterOccupationUnlockableData occupationExpertise in character.Data.OccupationExpertises)
			{
				if (occupationExpertise.OccupationUnlockable == occupationUnlockableByGUID.GUID)
				{
					num2++;
					num += occupationExpertise.Level;
				}
			}
		}
		if (num2 != 0)
		{
			return Mathf.RoundToInt(num / num2);
		}
		return 0;
	}

	public void UnenrollToOccupation(AssetCharacter character, int occupationToRemoveIndex, bool wasFired = true)
	{
		Occupations occupations = Settings.Get<Occupations>();
		Occupation occupationByIndex = GetOccupationByIndex(character, occupationToRemoveIndex);
		if (occupationByIndex == null)
		{
			return;
		}
		character.Data.Occupations[occupationToRemoveIndex].EndTimestamp = ParaTime.TotalMinutes;
		if (character.Data.CurrentOccupationIndex == occupationToRemoveIndex)
		{
			character.Data.OccupationIndexToGoTo = -1;
			character.Data.CurrentOccupationIndex = -1;
			character.Data.TimeLeftCurrentlyAffectedOccupation = 0f;
			character.Data.CurrentlyAffectedOccupationIndex = -1;
		}
		List<AssetCharacterWantData> list = new List<AssetCharacterWantData>();
		foreach (AssetCharacterWantData want in character.Data.Wants)
		{
			if (occupationByIndex.GUID == want.OccupationGUID)
			{
				list.Add(want);
			}
		}
		foreach (AssetCharacterWantData item in list)
		{
			character.Data.Wants.Remove(item);
		}
		foreach (AssetCharacterRelationshipData relationship in character.Data.Relationships)
		{
			AssetCharacter character2 = AssetManager.Instance.GetCharacter(relationship.With);
			if (character2 != null && HasCharacterOccupationInCompany(character2, occupationByIndex.Company, occupationByIndex.Type))
			{
				ulong labelGUID = ((occupationByIndex.Type == SchoolJobTypes.Job) ? occupations.CoworkerLabel : occupations.SchoolmateLabel);
				RelationshipManager.Instance.RemoveRelationshipLabel(character.GUID, character2.GUID, labelGUID, canRemoveSymmetricalLabel: true);
			}
		}
		MemoryManager.Instance.WriteMemory(character, MemoryLogType.QuitOccupation, new MemoryData
		{
			OccupationGUID = occupationByIndex.GUID
		});
		if (wasFired)
		{
			MemoryManager.Instance.SetMemoryAsCancelled(character, MemoryLogType.QuitOccupation, new MemoryData
			{
				OccupationGUID = occupationByIndex.GUID
			});
		}
	}

	public bool HasCharacterOccupationInCompany(AssetCharacter character, ulong companyGUID, SchoolJobTypes type)
	{
		Occupations occupations = Settings.Get<Occupations>();
		foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
		{
			if (occupation.IsActive)
			{
				Occupation occupationByGUID = occupations.GetOccupationByGUID(occupation.Occupation);
				if (occupationByGUID.Type == type && occupationByGUID.Company == companyGUID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public int[] GetIndexesOfOccupationsConflictingWithGivenSchedule(AssetCharacter character, ScheduleDaysOfWeek scheduleWeek, OccupiedHours scheduleHours, int indexToIgnore = -1)
	{
		List<AssetCharacterOccupationData> occupations = character.Data.Occupations;
		List<int> list = new List<int>();
		for (int i = 0; i < occupations.Count; i++)
		{
			if (i == indexToIgnore)
			{
				continue;
			}
			AssetCharacterOccupationData assetCharacterOccupationData = occupations[i];
			if (!assetCharacterOccupationData.IsActive)
			{
				continue;
			}
			ScheduleDaysOfWeek chosenScheduledDays = assetCharacterOccupationData.ChosenScheduledDays;
			OccupiedHours chosenScheduleHours = assetCharacterOccupationData.ChosenScheduleHours;
			bool flag = false;
			foreach (object value in Enum.GetValues(typeof(ScheduleDaysOfWeek)))
			{
				if ((ScheduleDaysOfWeek)value != ScheduleDaysOfWeek.None && scheduleWeek.HasFlag((ScheduleDaysOfWeek)value) && chosenScheduledDays.HasFlag((ScheduleDaysOfWeek)value))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				float num = scheduleHours.StartTime + scheduleHours.Duration;
				float num2 = chosenScheduleHours.StartTime + chosenScheduleHours.Duration;
				if (!(num <= chosenScheduleHours.StartTime) && !(scheduleHours.StartTime >= num2))
				{
					list.Add(i);
				}
			}
		}
		return list.ToArray();
	}

	public Occupation GetOccupationByIndex(AssetCharacter assetCharacter, int index)
	{
		if (assetCharacter == null)
		{
			return null;
		}
		List<AssetCharacterOccupationData> occupations = assetCharacter.Data.Occupations;
		if (occupations == null || occupations.Count == 0 || index < 0 || index >= occupations.Count)
		{
			return null;
		}
		return Settings.Get<Occupations>().GetOccupationByGUID(occupations[index].Occupation);
	}

	public AssetCharacterOccupationData GetCharacterOccupationDataByIndex(AssetCharacter assetCharacter, int index)
	{
		if (GetOccupationByIndex(assetCharacter, index) == null)
		{
			return null;
		}
		return assetCharacter.Data.Occupations[index];
	}

	public (bool hasPassedJobPerformanceCheck, int numberOfUpgrades) GrantOccupationUpgradeToCharacter(AssetCharacter assetCharacter, int occupationIndex, bool forceUpgrade = false)
	{
		if (occupationIndex < 0 || occupationIndex >= assetCharacter.Data.Occupations.Count)
		{
			return (hasPassedJobPerformanceCheck: false, numberOfUpgrades: 0);
		}
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(assetCharacter, occupationIndex);
		bool flag = false;
		ContextRequirement[] extraOccupationUpgradePointOdds = Settings.Get<Occupations>().ExtraOccupationUpgradePointOdds;
		float num = 0f;
		if (!forceUpgrade)
		{
			ContextRequirement[] array = extraOccupationUpgradePointOdds;
			foreach (ContextRequirement contextRequirement in array)
			{
				ContextData data = new ContextData
				{
					CharacterGUID = assetCharacter.GUID,
					OccupationIndex = occupationIndex
				};
				if (ContextEvaluationManager.Instance.Evaluate(contextRequirement, data))
				{
					num += contextRequirement.Score;
				}
			}
		}
		int num2 = (forceUpgrade ? 1 : ((!((float)UnityEngine.Random.Range(0, 100) <= num)) ? 1 : 2));
		bool flag2 = true;
		if (!forceUpgrade)
		{
			flag = UnityEngine.Random.Range(0, 100) <= characterOccupationDataByIndex.JobPerformance;
			flag2 = flag;
		}
		if (!flag2)
		{
			num2 = 0;
		}
		if (!forceUpgrade)
		{
			foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in assetCharacter.Data.StatusEffectSaveData)
			{
				if (statusEffectSaveDatum.OccupationIndex != -1 && statusEffectSaveDatum.OccupationIndex != occupationIndex)
				{
					continue;
				}
				StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
				if (statusEffectByGUID == null || statusEffectByGUID.Effects == null)
				{
					continue;
				}
				StatusEffectEffect[] effects = statusEffectByGUID.Effects;
				foreach (StatusEffectEffect statusEffectEffect in effects)
				{
					if (statusEffectEffect.EffectType == StatusEffectEffectTypes.MoreUpgradePoints)
					{
						num2 += (int)statusEffectEffect.Value;
					}
				}
			}
		}
		MemoryManager.Instance.WriteMemory(assetCharacter, MemoryLogType.AwardedOccupationUpgradePoints, new MemoryData
		{
			OccupationGUID = characterOccupationDataByIndex.Occupation,
			Value = num2
		});
		characterOccupationDataByIndex.PendingUpgradeCount += num2;
		assetCharacter.IsSaveDirty = true;
		return (hasPassedJobPerformanceCheck: flag, numberOfUpgrades: num2);
	}

	public OccupationUnlockable GetOccupationUnlockableByGUID(ulong occupationUnlockableGUID)
	{
		OccupationUnlockable[] allUnlockables = Settings.Get<Occupations>().AllUnlockables;
		foreach (OccupationUnlockable occupationUnlockable in allUnlockables)
		{
			if (occupationUnlockable.GUID == occupationUnlockableGUID)
			{
				return occupationUnlockable;
			}
		}
		return null;
	}

	public ulong[] GetOccupationsOfLot(ulong lotGUID)
	{
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (!allZone.IsGlobal && allZone.SegmentType == SegmentTypes.LotPerimeter)
			{
				LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
				if (lotPerimeterZoneObject.RealLotGUID == lotGUID)
				{
					return LotManager.Instance.GetLotByGUID(lotPerimeterZoneObject.RealLotGUID).Data.Companies;
				}
			}
		}
		return null;
	}

	public AssetLot GetLotOfOccupation(Occupation occupation)
	{
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (!allZone.IsGlobal && allZone.SegmentType == SegmentTypes.LotPerimeter)
			{
				LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
				AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotPerimeterZoneObject.RealLotGUID);
				if (lotByGUID != null && lotByGUID.Data.Companies != null && Enumerable.Contains(lotByGUID.Data.Companies, occupation.Company))
				{
					return lotByGUID;
				}
			}
		}
		return null;
	}

	public List<ulong> GetAllOccupationUpgrades(AssetCharacter assetCharacter, int occupationIndex)
	{
		List<ulong> list = new List<ulong>();
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(assetCharacter, occupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return list;
		}
		Occupation occupationByIndex = GetOccupationByIndex(assetCharacter, occupationIndex);
		Occupations occupations = Settings.Get<Occupations>();
		Company companyByGUID = occupations.GetCompanyByGUID(occupationByIndex.Company);
		if (occupationByIndex.Unlockables == null && companyByGUID == null)
		{
			return list;
		}
		if (occupationByIndex.Unlockables != null)
		{
			PossibleUnlockable[] unlockables = occupationByIndex.Unlockables;
			foreach (PossibleUnlockable possibleUnlockable in unlockables)
			{
				OccupationUnlockable occupationUnlockableByGUID = occupations.GetOccupationUnlockableByGUID(possibleUnlockable.Unlockable);
				if (occupationUnlockableByGUID.Type != OccupationUnlockableTypes.Expertise)
				{
					continue;
				}
				bool flag = false;
				foreach (AssetCharacterOccupationUnlockableData occupationExpertise in assetCharacter.Data.OccupationExpertises)
				{
					if (occupationExpertise.OccupationUnlockable == occupationUnlockableByGUID.GUID)
					{
						flag = true;
						if (occupationExpertise.Level < possibleUnlockable.MaxLevel)
						{
							list.Add(occupationUnlockableByGUID.GUID);
						}
						break;
					}
				}
				if (!flag)
				{
					list.Add(occupationUnlockableByGUID.GUID);
				}
			}
		}
		OccupationUnlockable[] allUnlockables = occupations.AllUnlockables;
		foreach (OccupationUnlockable occupationUnlockable in allUnlockables)
		{
			if ((occupationUnlockable.Type != OccupationUnlockableTypes.Extra && occupationUnlockable.Type != OccupationUnlockableTypes.Instant) || !occupationUnlockable.Enabled)
			{
				continue;
			}
			bool flag2 = false;
			foreach (AssetCharacterOccupationUnlockableData extra in characterOccupationDataByIndex.Extras)
			{
				if (extra.OccupationUnlockable == occupationUnlockable.GUID)
				{
					flag2 = true;
				}
			}
			if (occupationUnlockable.Type == OccupationUnlockableTypes.Instant && assetCharacter.Data.Wants != null && occupationUnlockable.InstantExtraEffects != null)
			{
				Outcome[] instantExtraEffects = occupationUnlockable.InstantExtraEffects;
				foreach (Outcome outcome in instantExtraEffects)
				{
					if (outcome.Type != OutcomeType.AddSingleWant)
					{
						continue;
					}
					foreach (AssetCharacterWantData want in assetCharacter.Data.Wants)
					{
						if (want.WantGUID == outcome.Want)
						{
							flag2 = true;
						}
					}
				}
			}
			if (flag2)
			{
				continue;
			}
			bool flag3 = occupationUnlockable.TypeRequirementForThisExtraToAppearInUpgradeMode == occupationByIndex.Type;
			if (flag3 && occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode != null)
			{
				ContextRequirement[] requirementsForThisExtraToAppearInUpgradeMode = occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode;
				foreach (ContextRequirement requirement in requirementsForThisExtraToAppearInUpgradeMode)
				{
					if (!ContextEvaluationManager.Instance.Evaluate(requirement, new ContextData
					{
						CharacterGUID = assetCharacter.GUID,
						OccupationIndex = occupationIndex
					}))
					{
						flag3 = false;
						break;
					}
				}
			}
			if (flag3)
			{
				list.Add(occupationUnlockable.GUID);
			}
		}
		return list;
	}

	public (ulong expertise, ulong expertise2, ulong extra1, ulong extra2) GetGeneratedRandomExpertiseAndExtraForOccupationUpgrade(AssetCharacter assetCharacter, int occupationIndex)
	{
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(assetCharacter, occupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return (expertise: 0uL, expertise2: 0uL, extra1: 0uL, extra2: 0uL);
		}
		if (characterOccupationDataByIndex.CurrentPendingUpgradeLastGeneratedAtCount <= characterOccupationDataByIndex.UpgradesCompletedCount)
		{
			if (characterOccupationDataByIndex.PendingRandomizedUpgrades.Count == 0)
			{
				Occupation occupationByIndex = GetOccupationByIndex(assetCharacter, occupationIndex);
				Occupations occupations = Settings.Get<Occupations>();
				List<ulong> list = new List<ulong>();
				List<ulong> list2 = new List<ulong>();
				Company companyByGUID = occupations.GetCompanyByGUID(occupationByIndex.Company);
				if (occupationByIndex.Unlockables == null && companyByGUID == null)
				{
					return (expertise: 0uL, expertise2: 0uL, extra1: 0uL, extra2: 0uL);
				}
				if (occupationByIndex.Unlockables != null)
				{
					PossibleUnlockable[] unlockables = occupationByIndex.Unlockables;
					foreach (PossibleUnlockable possibleUnlockable in unlockables)
					{
						OccupationUnlockable occupationUnlockableByGUID = occupations.GetOccupationUnlockableByGUID(possibleUnlockable.Unlockable);
						if (occupationUnlockableByGUID.Type != OccupationUnlockableTypes.Expertise)
						{
							continue;
						}
						bool flag = false;
						foreach (AssetCharacterOccupationUnlockableData occupationExpertise in assetCharacter.Data.OccupationExpertises)
						{
							if (occupationExpertise.OccupationUnlockable == occupationUnlockableByGUID.GUID)
							{
								flag = true;
								if (occupationExpertise.Level < possibleUnlockable.MaxLevel)
								{
									list.Add(occupationUnlockableByGUID.GUID);
								}
								break;
							}
						}
						if (!flag)
						{
							list.Add(occupationUnlockableByGUID.GUID);
						}
					}
				}
				OccupationUnlockable[] allUnlockables = occupations.AllUnlockables;
				foreach (OccupationUnlockable occupationUnlockable in allUnlockables)
				{
					if ((occupationUnlockable.Type != OccupationUnlockableTypes.Extra && occupationUnlockable.Type != OccupationUnlockableTypes.Instant) || !occupationUnlockable.Enabled)
					{
						continue;
					}
					bool flag2 = false;
					foreach (AssetCharacterOccupationUnlockableData extra in characterOccupationDataByIndex.Extras)
					{
						if (extra.OccupationUnlockable == occupationUnlockable.GUID)
						{
							flag2 = true;
						}
					}
					if (occupationUnlockable.Type == OccupationUnlockableTypes.Instant && assetCharacter.Data.Wants != null && occupationUnlockable.InstantExtraEffects != null)
					{
						Outcome[] instantExtraEffects = occupationUnlockable.InstantExtraEffects;
						foreach (Outcome outcome in instantExtraEffects)
						{
							if (outcome.Type != OutcomeType.AddSingleWant)
							{
								continue;
							}
							foreach (AssetCharacterWantData want in assetCharacter.Data.Wants)
							{
								if (want.WantGUID == outcome.Want)
								{
									flag2 = true;
								}
							}
						}
					}
					if (flag2)
					{
						continue;
					}
					bool flag3 = false;
					if (occupationUnlockable.TypeRequirementForThisExtraToAppearInUpgradeMode == occupationByIndex.Type)
					{
						if (occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode == null)
						{
							flag3 = true;
						}
						else
						{
							flag3 = true;
							ContextRequirement[] requirementsForThisExtraToAppearInUpgradeMode = occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode;
							foreach (ContextRequirement requirement in requirementsForThisExtraToAppearInUpgradeMode)
							{
								if (!ContextEvaluationManager.Instance.Evaluate(requirement, new ContextData
								{
									CharacterGUID = assetCharacter.GUID,
									OccupationIndex = occupationIndex
								}))
								{
									flag3 = false;
									break;
								}
							}
						}
					}
					if (flag3)
					{
						list2.Add(occupationUnlockable.GUID);
					}
				}
				ulong item = 0uL;
				if (list.Count != 0)
				{
					int index = UnityEngine.Random.Range(0, list.Count);
					item = list[index];
					list.RemoveAt(index);
				}
				ulong item2 = ((list.Count == 0) ? 0 : list[UnityEngine.Random.Range(0, list.Count)]);
				ulong item3 = 0uL;
				if (list2.Count != 0)
				{
					int index2 = UnityEngine.Random.Range(0, list2.Count);
					item3 = list2[index2];
					list2.RemoveAt(index2);
				}
				ulong item4 = ((list2.Count == 0) ? 0 : list2[UnityEngine.Random.Range(0, list2.Count)]);
				characterOccupationDataByIndex.PendingRandomizedUpgrades.Add(item);
				characterOccupationDataByIndex.PendingRandomizedUpgrades.Add(item2);
				if (occupations.ForcedOfferedExtra != 0L)
				{
					characterOccupationDataByIndex.PendingRandomizedUpgrades.Add(occupations.ForcedOfferedExtra);
				}
				else
				{
					characterOccupationDataByIndex.PendingRandomizedUpgrades.Add(item3);
				}
				characterOccupationDataByIndex.PendingRandomizedUpgrades.Add(item4);
			}
			characterOccupationDataByIndex.CurrentPendingUpgradeLastGeneratedAtCount++;
			assetCharacter.IsSaveDirty = true;
		}
		return (expertise: characterOccupationDataByIndex.PendingRandomizedUpgrades[0], expertise2: characterOccupationDataByIndex.PendingRandomizedUpgrades[1], extra1: characterOccupationDataByIndex.PendingRandomizedUpgrades[2], extra2: characterOccupationDataByIndex.PendingRandomizedUpgrades[3]);
	}

	public ulong GetRandomOccupationExtra(AssetCharacter assetCharacter, int occupationIndex)
	{
		Occupations occupations = Settings.Get<Occupations>();
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(assetCharacter, occupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return 0uL;
		}
		Occupation occupationByIndex = GetOccupationByIndex(assetCharacter, occupationIndex);
		List<ulong> list = new List<ulong>();
		OccupationUnlockable[] allUnlockables = occupations.AllUnlockables;
		foreach (OccupationUnlockable occupationUnlockable in allUnlockables)
		{
			if (occupationUnlockable.Type != OccupationUnlockableTypes.Extra || !occupationUnlockable.Enabled)
			{
				continue;
			}
			bool flag = false;
			foreach (AssetCharacterOccupationUnlockableData extra in characterOccupationDataByIndex.Extras)
			{
				if (extra.OccupationUnlockable == occupationUnlockable.GUID)
				{
					flag = true;
				}
			}
			if (flag)
			{
				continue;
			}
			bool flag2 = false;
			if (occupationUnlockable.TypeRequirementForThisExtraToAppearInUpgradeMode == occupationByIndex.Type)
			{
				if (occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode == null)
				{
					flag2 = true;
				}
				else
				{
					flag2 = true;
					ContextRequirement[] requirementsForThisExtraToAppearInUpgradeMode = occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode;
					foreach (ContextRequirement requirement in requirementsForThisExtraToAppearInUpgradeMode)
					{
						if (!ContextEvaluationManager.Instance.Evaluate(requirement, new ContextData
						{
							CharacterGUID = assetCharacter.GUID,
							OccupationIndex = occupationIndex
						}))
						{
							flag2 = false;
							break;
						}
					}
				}
			}
			if (flag2)
			{
				list.Add(occupationUnlockable.GUID);
			}
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}

	public void CompleteUpgrade(AssetCharacter assetCharacter, int occupationIndex, OccupationUnlockable unlockable)
	{
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(assetCharacter, occupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return;
		}
		characterOccupationDataByIndex.PendingRandomizedUpgrades.Clear();
		if (unlockable == null)
		{
			characterOccupationDataByIndex.Level++;
			Settings.Get<Audio>().LiveMode.AudioOccupationUpgradeRank.Play();
			MemoryManager.Instance.WriteMemory(assetCharacter, MemoryLogType.OccupationLevelUp, new MemoryData
			{
				OccupationGUID = characterOccupationDataByIndex.Occupation,
				OccupationIndex = occupationIndex
			});
		}
		else if (unlockable.Type == OccupationUnlockableTypes.Expertise)
		{
			Settings.Get<Audio>().LiveMode.AudioOccupationUpgradePerk.Play();
			AddOrLevelUpUnlockable(assetCharacter, assetCharacter.Data.OccupationExpertises, unlockable.GUID, occupationIndex);
		}
		else if (unlockable.Type == OccupationUnlockableTypes.Instant)
		{
			Settings.Get<Audio>().LiveMode.AudioOccupationUpgradeInstantBonus.Play();
			Outcome[] instantExtraEffects = unlockable.InstantExtraEffects;
			foreach (Outcome outcome in instantExtraEffects)
			{
				OutcomeManager.Instance.ProcessOutcome(outcome, new OutcomeData
				{
					CharacterGUID = assetCharacter.GUID,
					OccupationIndex = occupationIndex,
					OccupationUnlockable = unlockable.GUID
				});
			}
		}
		else if (unlockable.Type == OccupationUnlockableTypes.Extra)
		{
			Settings.Get<Audio>().LiveMode.AudioOccupationUpgradePerk.Play();
			AddOrLevelUpUnlockable(assetCharacter, characterOccupationDataByIndex.Extras, unlockable.GUID, occupationIndex);
		}
		characterOccupationDataByIndex.UpgradesCompletedCount++;
		characterOccupationDataByIndex.PendingUpgradeCount--;
		assetCharacter.IsSaveDirty = true;
	}

	public int GetAppropriateLevelForSkill(AssetCharacter character, int occupationIndex, ulong skillGUID)
	{
		Occupations occupations = Settings.Get<Occupations>();
		int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, skillGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(character, occupationIndex);
		if (characterOccupationDataByIndex == null || characterOccupationDataByIndex.StartingUsefulSkillsLevels == null)
		{
			return 0;
		}
		StartingSkillLevelForOccupation[] startingUsefulSkillsLevels = characterOccupationDataByIndex.StartingUsefulSkillsLevels;
		for (int i = 0; i < startingUsefulSkillsLevels.Length; i++)
		{
			StartingSkillLevelForOccupation startingSkillLevelForOccupation = startingUsefulSkillsLevels[i];
			if (startingSkillLevelForOccupation.SkillGUID == skillGUID)
			{
				int num = occupations.NumberOfAdditionalSkillLevelRequiredPerSpentUpgradePoint;
				if (characterSkillLevel > characterOccupationDataByIndex.Level + occupations.DifferenceBetweenSkillLevelAndJobRankToBeConsideredOverQualified)
				{
					num = occupations.NumberOfAdditionalSkillLevelRequiredPerSpentUpgradePointWhenOverQualified;
				}
				int num2 = startingSkillLevelForOccupation.Level + Mathf.FloorToInt(characterOccupationDataByIndex.UpgradesCompletedCount / num);
				if (num2 > 20)
				{
					num2 = 20;
				}
				return num2;
			}
		}
		return 0;
	}

	public (int score, ulong skillGUID) GetMinimumScoreForAppropriateSkillLevel(AssetCharacter character, int occupationIndex)
	{
		Occupations occupations = Settings.Get<Occupations>();
		ulong item = 0uL;
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(character, occupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return (score: 0, skillGUID: 0uL);
		}
		Occupation occupationByGUID = occupations.GetOccupationByGUID(characterOccupationDataByIndex.Occupation);
		if (occupationByGUID.UsefulSkills == null || occupationByGUID.UsefulSkills.Length == 0)
		{
			return (score: 0, skillGUID: 0uL);
		}
		int num = int.MaxValue;
		UsefulSkill[] usefulSkills = occupationByGUID.UsefulSkills;
		foreach (UsefulSkill usefulSkill in usefulSkills)
		{
			int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, usefulSkill.Skill);
			int appropriateLevelForSkill = GetAppropriateLevelForSkill(character, occupationIndex, usefulSkill.Skill);
			int num2 = occupations.BonusSkillReallyInferior;
			if (characterSkillLevel > appropriateLevelForSkill)
			{
				num2 = occupations.BonusSkillAppropriateSuperior;
			}
			else if (characterSkillLevel == appropriateLevelForSkill)
			{
				num2 = occupations.BonusSkillAppropriateEqual;
			}
			else if (characterSkillLevel >= appropriateLevelForSkill - 2)
			{
				num2 = occupations.BonusSkillAppropriateTwoLevelsInferior;
			}
			if (num2 < num)
			{
				num = num2;
				item = usefulSkill.Skill;
			}
		}
		return (score: num, skillGUID: item);
	}

	public void AddOrLevelUpUnlockable(AssetCharacter assetCharacter, List<AssetCharacterOccupationUnlockableData> previouslyAcquiredUnlockables, ulong unlockableGUID, int occupationIndex)
	{
		OccupationUnlockable occupationUnlockableByGUID = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(unlockableGUID);
		Occupation occupationByIndex = GetOccupationByIndex(assetCharacter, occupationIndex);
		int maxLevel = 0;
		if (occupationByIndex.Unlockables != null)
		{
			PossibleUnlockable[] unlockables = occupationByIndex.Unlockables;
			foreach (PossibleUnlockable possibleUnlockable in unlockables)
			{
				if (possibleUnlockable.Unlockable == unlockableGUID)
				{
					maxLevel = possibleUnlockable.MaxLevel;
				}
			}
		}
		bool flag = false;
		foreach (AssetCharacterOccupationUnlockableData previouslyAcquiredUnlockable in previouslyAcquiredUnlockables)
		{
			if (previouslyAcquiredUnlockable.OccupationUnlockable == unlockableGUID)
			{
				LevelUpUnlockable(assetCharacter, previouslyAcquiredUnlockable, maxLevel);
				flag = true;
			}
		}
		if (flag)
		{
			return;
		}
		(ScheduleDaysOfWeek, OccupiedHours) scheduleModifiedWithExtras = GetScheduleModifiedWithExtras(assetCharacter, occupationIndex);
		(bool, bool) tuple = CheckIfInSchedule(assetCharacter, occupationIndex, ParaTime.DayOfWeek, ParaTime.MinutesOfDay);
		UnlockableWasAdded unlockableWasAdded = UnlockableWasAdded.BeforeWorkSchedule;
		if (tuple.Item1)
		{
			if (tuple.Item2)
			{
				unlockableWasAdded = UnlockableWasAdded.DuringWorkSchedule;
			}
			else
			{
				float num = scheduleModifiedWithExtras.Item2.StartTime + scheduleModifiedWithExtras.Item2.Duration;
				if (ParaTime.MinutesOfDay > num)
				{
					unlockableWasAdded = UnlockableWasAdded.AfterWorkSchedule;
				}
			}
		}
		previouslyAcquiredUnlockables.Add(new AssetCharacterOccupationUnlockableData
		{
			OccupationUnlockable = unlockableGUID,
			Level = GetStartingLevelOfUnlockableForOccupation(unlockableGUID, occupationByIndex),
			Value = occupationUnlockableByGUID.StartingValue,
			TimeAdded = ParaTime.TotalMinutes,
			UnlockableWasAdded = unlockableWasAdded
		});
	}

	public void LevelUpUnlockable(AssetCharacter character, AssetCharacterOccupationUnlockableData item, int maxLevel)
	{
		if (item.Level < maxLevel)
		{
			item.Level++;
		}
		item.TimeOfLastLeveledUp = ParaTime.TotalMinutes;
	}

	public int GetStartingLevelOfUnlockableForOccupation(ulong unlockableGUID, Occupation occupation)
	{
		if (occupation == null)
		{
			return 1;
		}
		OccupationUnlockable occupationUnlockableByGUID = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(unlockableGUID);
		if (occupationUnlockableByGUID.Type == OccupationUnlockableTypes.Extra || occupationUnlockableByGUID.Type == OccupationUnlockableTypes.Instant)
		{
			return 1;
		}
		if (occupation.Unlockables != null)
		{
			PossibleUnlockable[] unlockables = occupation.Unlockables;
			foreach (PossibleUnlockable possibleUnlockable in unlockables)
			{
				if (possibleUnlockable.Unlockable == unlockableGUID)
				{
					return possibleUnlockable.StartingLevel;
				}
			}
		}
		return 1;
	}

	public int GetCurrentRankOfExpertise(AssetCharacter assetCharacter, ulong unlockableGUID)
	{
		foreach (AssetCharacterOccupationUnlockableData occupationExpertise in assetCharacter.Data.OccupationExpertises)
		{
			if (occupationExpertise.OccupationUnlockable == unlockableGUID)
			{
				return occupationExpertise.Level;
			}
		}
		return 0;
	}

	public int GetTotalMoneyGainForUnlockable(AssetCharacter assetCharacter, ulong unlockableGUID, int occupationIndex = 0)
	{
		OccupationUnlockable occupationUnlockableByGUID = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(unlockableGUID);
		int num = occupationUnlockableByGUID.MoneyBonus;
		if (occupationUnlockableByGUID.IsMoneyBonusMultipliedByVariable)
		{
			ContextData data = new ContextData
			{
				CharacterGUID = assetCharacter.GUID,
				OccupationIndex = occupationIndex,
				UnlockableGUID = unlockableGUID
			};
			num *= (int)ContextEvaluationManager.Instance.EvaluateFloat(occupationUnlockableByGUID.MoneyBonusVariable, data);
		}
		return num;
	}

	public void EndWorkDay(AssetCharacter character, int occupationIndex, bool isVacationDay = false, bool isPaid = true)
	{
		Occupations occupations = Settings.Get<Occupations>();
		Occupation occupationByIndex = GetOccupationByIndex(character, occupationIndex);
		if (character.IsInHousehold && isPaid)
		{
			MoneyManager.Instance.ChangeMoney(GetTotalSalaryForOccupation(character, occupationIndex), 0, "EndWorkDay", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\OccupationsManager.cs", 1269);
		}
		AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[occupationIndex];
		assetCharacterOccupationData.HasEndedWorkedDay = true;
		if (assetCharacterOccupationData.VacationDaysAccruedIn != -1 && isPaid)
		{
			assetCharacterOccupationData.VacationDaysAccruedIn--;
			if (assetCharacterOccupationData.VacationDaysAccruedIn == 0)
			{
				assetCharacterOccupationData.NumberOfVacationDaysAvailable++;
				assetCharacterOccupationData.VacationDaysAccruedIn = StorytellerManager.Instance.CurrentStoryteller.NumberOfWorkDaysNeededToAccrueAVacationDay;
				NotificationManager.Instance.ShowNotification(new NotificationData
				{
					CharacterGUIDs = new ulong[1] { character.GUID },
					NotificationGUID = occupations.NotificationAccruedANewVacationDay
				});
			}
		}
		NotificationData notificationData;
		if (isVacationDay)
		{
			if (occupations.ExtrasThatAllowUpgradePointsWhenOnVacation != null && isPaid)
			{
				UlongAndGuid[] extrasThatAllowUpgradePointsWhenOnVacation = occupations.ExtrasThatAllowUpgradePointsWhenOnVacation;
				foreach (UlongAndGuid ulongAndGuid in extrasThatAllowUpgradePointsWhenOnVacation)
				{
					foreach (AssetCharacterOccupationUnlockableData extra in assetCharacterOccupationData.Extras)
					{
						if (extra.OccupationUnlockable == ulongAndGuid)
						{
							GrantOccupationUpgradeToCharacter(character, occupationIndex);
						}
					}
				}
			}
			if (occupationByIndex.Type == SchoolJobTypes.Job)
			{
				ulong notificationEndVacationDayWithPay = occupations.NotificationEndVacationDayWithPay;
				notificationData = new NotificationData();
				notificationData.NotificationGUID = notificationEndVacationDayWithPay;
				notificationData.CharacterGUIDs = new ulong[1] { character.GUID };
				notificationData.OccupationIndex = occupationIndex;
				NotificationData notificationData2 = notificationData;
				NotificationManager.Instance.ShowNotification(notificationData2);
			}
			return;
		}
		character.Data.OccupationIndexToGoTo = -1;
		character.Data.CurrentOccupationIndex = -1;
		character.Data.TimeLeftCurrentlyAffectedOccupation = ParaTime.TotalMinutes;
		float num = 0f;
		ContextRequirement[] chanceOfFulfillingTaskDuringOccupationModifiers = Settings.Get<Occupations>().ChanceOfFulfillingTaskDuringOccupationModifiers;
		foreach (ContextRequirement requirement in chanceOfFulfillingTaskDuringOccupationModifiers)
		{
			num += ContextEvaluationManager.Instance.EvaluateFloat(requirement, new ContextData
			{
				CharacterGUID = character.GUID,
				OccupationIndex = character.Data.CurrentlyAffectedOccupationIndex
			});
		}
		if ((float)UnityEngine.Random.Range(0, 100) < num)
		{
			List<int> list = new List<int>();
			for (int j = 0; j < character.Data.Wants.Count; j++)
			{
				if (character.Data.Wants[j].OccupationGUID == occupationByIndex.GUID)
				{
					list.Add(j);
				}
			}
			if (list.Count != 0)
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				WantsManager.Instance.CompleteWant(character, list[index]);
			}
		}
		(bool, int) tuple = GrantOccupationUpgradeToCharacter(character, occupationIndex);
		ulong unlockableGUID = 0uL;
		if (occupationByIndex.Type == SchoolJobTypes.School && !tuple.Item1)
		{
			unlockableGUID = DecreaseARandomGrade(character, occupationIndex);
		}
		if ((float)assetCharacterOccupationData.JobPerformance < GetJobPerformanceThresholdForStrike(character.GUID, occupationIndex))
		{
			IncrementNumberOfStrikes(character, occupationIndex);
		}
		ulong notificationGUID = ((occupationByIndex.Type != SchoolJobTypes.Job) ? ((tuple.Item2 == 0) ? occupations.NotificationEndSchoolDay : occupations.NotificationEndSchoolDayWithUpgradePoints) : ((tuple.Item2 == 0) ? occupations.NotificationEndWorkDay : occupations.NotificationEndWorkDayWithUpgradePoints));
		notificationData = new NotificationData();
		notificationData.NotificationGUID = notificationGUID;
		notificationData.CharacterGUIDs = new ulong[1] { character.GUID };
		notificationData.OccupationIndex = occupationIndex;
		notificationData.UnlockableGUID = unlockableGUID;
		NotificationData notificationData3 = notificationData;
		NotificationManager.Instance.ShowNotification(notificationData3);
		if (occupationByIndex.Type == SchoolJobTypes.School && !tuple.Item1)
		{
			notificationData = new NotificationData();
			notificationData.NotificationGUID = occupations.NotificationGradeDecrease;
			notificationData.CharacterGUIDs = new ulong[1] { character.GUID };
			notificationData.OccupationIndex = occupationIndex;
			notificationData.UnlockableGUID = unlockableGUID;
			NotificationData notificationData4 = notificationData;
			NotificationManager.Instance.ShowNotification(notificationData4);
		}
		WantsManager.Instance.AddRandomOccupationWant(character, occupationIndex);
		int maxNumberOfStrikesToGetFired = occupations.GetMaxNumberOfStrikesToGetFired(character, occupationIndex);
		if (occupationByIndex.Type == SchoolJobTypes.Job && assetCharacterOccupationData.NumberOfStrikes >= maxNumberOfStrikesToGetFired)
		{
			UnenrollToOccupation(character, occupationIndex);
			ulong notificationFiredFromStrikes = occupations.NotificationFiredFromStrikes;
			notificationData = new NotificationData();
			notificationData.NotificationGUID = notificationFiredFromStrikes;
			notificationData.CharacterGUIDs = new ulong[1] { character.GUID };
			NotificationData notificationData5 = notificationData;
			NotificationManager.Instance.ShowNotification(notificationData5);
		}
	}

	public float GetJobPerformanceThresholdForStrike(ulong characterGUID, int occupationIndex)
	{
		Occupations occupations = Settings.Get<Occupations>();
		float num = StorytellerManager.Instance.CurrentStoryteller.JobPerformanceThresholdForStrike;
		if (occupations.JobPerformanceThresholdForStrikeModifiers != null)
		{
			ContextData data = new ContextData
			{
				CharacterGUID = characterGUID,
				OccupationIndex = occupationIndex
			};
			ContextRequirement[] jobPerformanceThresholdForStrikeModifiers = occupations.JobPerformanceThresholdForStrikeModifiers;
			foreach (ContextRequirement contextRequirement in jobPerformanceThresholdForStrikeModifiers)
			{
				if (ContextEvaluationManager.Instance.Evaluate(contextRequirement, data))
				{
					num += contextRequirement.Score;
				}
			}
		}
		return Mathf.Clamp(num, 0f, 100f);
	}

	public int GetTotalExtraSchedulePay(AssetCharacter assetCharacter, int occupationIndex)
	{
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(assetCharacter, occupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return 0;
		}
		int num = 0;
		Occupations occupations = Settings.Get<Occupations>();
		foreach (AssetCharacterOccupationUnlockableData extra in characterOccupationDataByIndex.Extras)
		{
			OccupationUnlockable occupationUnlockableByGUID = occupations.GetOccupationUnlockableByGUID(extra.OccupationUnlockable);
			if (occupationUnlockableByGUID != null && occupationUnlockableByGUID.TimeDifferenceType != OccupationUnlockableScheduleExtra.None && occupationUnlockableByGUID.TimeDifference != 0f && occupationUnlockableByGUID.ImpactsSalary)
			{
				num += GetExtraSchedulePayForUnlockable(assetCharacter, occupationIndex, occupationUnlockableByGUID);
			}
		}
		return num;
	}

	public int GetExtraSchedulePayForUnlockable(AssetCharacter assetCharacter, int occupationIndex, OccupationUnlockable unlockable)
	{
		Occupation occupationByIndex = GetOccupationByIndex(assetCharacter, occupationIndex);
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(assetCharacter, occupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return 0;
		}
		float duration = characterOccupationDataByIndex.ChosenScheduleHours.Duration;
		float num = (float)Settings.Get<Occupations>().GetOccupationProgressionLevelByGUID(occupationByIndex.ProgressionLevel).BasePayPerDay / duration;
		return ((unlockable.TimeDifferenceType == OccupationUnlockableScheduleExtra.StartEarly || unlockable.TimeDifferenceType == OccupationUnlockableScheduleExtra.EndLate) ? 1 : (-1)) * Mathf.CeilToInt(unlockable.TimeDifference * num);
	}

	public int GetTotalPayWithoutExtras(AssetCharacter assetCharacter, int occupationIndex)
	{
		Occupation occupationByIndex = GetOccupationByIndex(assetCharacter, occupationIndex);
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(assetCharacter, occupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return 0;
		}
		OccupationProgressionLevel occupationProgressionLevelByGUID = Settings.Get<Occupations>().GetOccupationProgressionLevelByGUID(occupationByIndex.ProgressionLevel);
		return occupationProgressionLevelByGUID.BasePayPerDay + (characterOccupationDataByIndex.Level - 1) * occupationProgressionLevelByGUID.SalaryBonusPerAdditionalRank;
	}

	public int GetTotalSalaryForOccupation(AssetCharacter assetCharacter, int occupationIndex)
	{
		Occupation occupationByIndex = GetOccupationByIndex(assetCharacter, occupationIndex);
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(assetCharacter, occupationIndex);
		int num = ((occupationByIndex.Type != SchoolJobTypes.School) ? GetTotalPayWithoutExtras(assetCharacter, occupationIndex) : 0);
		foreach (AssetCharacterOccupationUnlockableData extra in characterOccupationDataByIndex.Extras)
		{
			num += GetTotalMoneyGainForUnlockable(assetCharacter, extra.OccupationUnlockable, occupationIndex);
		}
		return num + GetTotalExtraSchedulePay(assetCharacter, occupationIndex);
	}

	public int GetStartingSalary(AssetCharacter assetCharacter, Occupation occupation, int startingRank = 1)
	{
		OccupationProgressionLevel occupationProgressionLevelByGUID = Settings.Get<Occupations>().GetOccupationProgressionLevelByGUID(occupation.ProgressionLevel);
		return occupationProgressionLevelByGUID.BasePayPerDay + (startingRank - 1) * occupationProgressionLevelByGUID.SalaryBonusPerAdditionalRank;
	}

	public (bool hasAtLeastOneActivePaidJob, int difference) GetDifferenceWithBestCurrentSalary(AssetCharacter assetCharacter, int salaryToCompare)
	{
		if (assetCharacter.Data.Occupations == null)
		{
			return (hasAtLeastOneActivePaidJob: false, difference: 0);
		}
		int num = 0;
		bool item = false;
		int item2 = 0;
		for (int i = 0; i < assetCharacter.Data.Occupations.Count; i++)
		{
			if (assetCharacter.Data.Occupations[i].IsActive)
			{
				item = true;
				int totalSalaryForOccupation = GetTotalSalaryForOccupation(assetCharacter, i);
				if (totalSalaryForOccupation > num)
				{
					num = totalSalaryForOccupation;
					item2 = salaryToCompare - num;
				}
			}
		}
		return (hasAtLeastOneActivePaidJob: item, difference: item2);
	}

	public int GetCharacterTotalApplicationPoints(AssetCharacter assetCharacter, Occupation occupation, OccupationOffer offer)
	{
		List<(string applicationBonus, string[] parameters, int points)> applicationPointsBreakdown = GetApplicationPointsBreakdown(assetCharacter, occupation, offer);
		int num = 0;
		foreach (var item in applicationPointsBreakdown)
		{
			num += item.points;
		}
		return num;
	}

	public List<(string applicationBonus, string[] parameters, int points)> GetApplicationPointsBreakdown(AssetCharacter assetCharacter, Occupation occupation, OccupationOffer offer)
	{
		List<(string, string[], int)> usefulSkillsBreakdown = GetUsefulSkillsBreakdown(assetCharacter, occupation);
		usefulSkillsBreakdown.AddRange(GetUsefulUnlockablesBreakdown(assetCharacter, occupation));
		usefulSkillsBreakdown.AddRange(GetUsefulDomainsBreakdown(assetCharacter, occupation));
		usefulSkillsBreakdown.AddRange(GetUsefulExpertisesBreakdown(assetCharacter, occupation));
		usefulSkillsBreakdown.AddRange(GetStatusEffectsBreakdown(assetCharacter));
		if (IsInternalApplication(assetCharacter, occupation))
		{
			usefulSkillsBreakdown.Add(("UIOccupationOffers_ApplicationPointsForInternApplication", null, Mathf.CeilToInt(Settings.Get<Occupations>().PourcentageOfApplicationPointsGivenForInternApplication * 0.01f * (float)offer.RequiredApplicationPoints)));
		}
		return usefulSkillsBreakdown;
	}

	public List<(string applicationBonus, string[] parameters, int points)> GetUsefulExpertisesBreakdown(AssetCharacter character, Occupation occupation)
	{
		List<(string, string[], int)> list = new List<(string, string[], int)>();
		Occupations occupations = Settings.Get<Occupations>();
		if (occupation.Domains == null)
		{
			return list;
		}
		UlongAndGuid[] domains = occupation.Domains;
		foreach (UlongAndGuid ulongAndGuid in domains)
		{
			OccupationDomain domainByGUID = occupations.GetDomainByGUID(ulongAndGuid);
			if (domainByGUID.UsefulClassesForApplication == null || character.Data.OccupationExpertises == null)
			{
				continue;
			}
			UsefulExpertise[] usefulClassesForApplication = domainByGUID.UsefulClassesForApplication;
			foreach (UsefulExpertise usefulExpertise in usefulClassesForApplication)
			{
				foreach (AssetCharacterOccupationUnlockableData occupationExpertise in character.Data.OccupationExpertises)
				{
					if (occupationExpertise.OccupationUnlockable == usefulExpertise.UnlockableGUID && occupationExpertise.Level >= usefulExpertise.MinimumLevelToBeConsidered)
					{
						OccupationUnlockable occupationUnlockableByGUID = occupations.GetOccupationUnlockableByGUID(usefulExpertise.UnlockableGUID);
						string item = TranslationManager.Get("OccupationUnlockableName_" + occupationUnlockableByGUID.DisplayName) + " (" + TranslationManager.Get("UIOccupations_GradeLevel" + occupationExpertise.Level) + ")";
						int item2 = Mathf.RoundToInt((float)occupationExpertise.Level * usefulExpertise.ApplicationPointMultiplier);
						list.Add((item, null, item2));
					}
				}
			}
		}
		return list;
	}

	public List<(string applicationBonus, string[] parameters, int points)> GetStatusEffectsBreakdown(AssetCharacter assetCharacter)
	{
		List<(string, string[], int)> list = new List<(string, string[], int)>();
		BrainLogic brainLogic = Settings.Get<BrainLogic>();
		StoryCards storyCards = Settings.Get<StoryCards>();
		foreach (StatusEffectReturnValues item in StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.ApplicationPoints, 0uL, assetCharacter))
		{
			BrainTriggerAndLogic brainTriggerAndLogicByGUID = brainLogic.GetBrainTriggerAndLogicByGUID(item.BrainLogic);
			StoryCard storyCardByGUID = storyCards.GetStoryCardByGUID(item.StoryCard);
			if (brainTriggerAndLogicByGUID != null)
			{
				list.Add((TranslationManager.Get("BrainLogic_" + brainTriggerAndLogicByGUID.DisplayName), null, Mathf.RoundToInt(item.Value)));
			}
			else if (storyCardByGUID != null)
			{
				list.Add((TranslationManager.Get("StoryCard_" + storyCardByGUID.DisplayName), null, Mathf.RoundToInt(item.Value)));
			}
		}
		return list;
	}

	public bool IsInternalApplication(AssetCharacter assetCharacter, Occupation occupation)
	{
		Occupations occupations = Settings.Get<Occupations>();
		foreach (AssetCharacterOccupationData occupation2 in assetCharacter.Data.Occupations)
		{
			if (occupation2.IsActive && occupations.GetOccupationByGUID(occupation2.Occupation).Company == occupation.Company)
			{
				return true;
			}
		}
		return false;
	}

	public List<(string applicationBonus, string[] parameters, int points)> GetUsefulDomainsBreakdown(AssetCharacter assetCharacter, Occupation occupation)
	{
		List<(string, string[], int)> list = new List<(string, string[], int)>();
		Occupations occupations = Settings.Get<Occupations>();
		if (occupation.Domains == null)
		{
			return list;
		}
		UlongAndGuid[] domains = occupation.Domains;
		foreach (UlongAndGuid ulongAndGuid in domains)
		{
			OccupationDomain domainByGUID = occupations.GetDomainByGUID(ulongAndGuid);
			int num = 0;
			foreach (AssetCharacterOccupationData occupation2 in assetCharacter.Data.Occupations)
			{
				Occupation occupationByGUID = occupations.GetOccupationByGUID(occupation2.Occupation);
				if (occupationByGUID.Domains == null)
				{
					continue;
				}
				UlongAndGuid[] domains2 = occupationByGUID.Domains;
				for (int j = 0; j < domains2.Length; j++)
				{
					if (domains2[j] == ulongAndGuid && occupation2.Level > num)
					{
						num = occupation2.Level;
					}
				}
			}
			list.Add(("UIJobOffers_ApplicationTooltip_WorkExperience", new string[1] { TranslationManager.Get("OccupationDomain_" + domainByGUID.DisplayName) }, num));
		}
		return list;
	}

	public List<(string applicationBonus, string[] parameters, int points)> GetUsefulSkillsBreakdown(AssetCharacter assetCharacter, Occupation occupation)
	{
		List<(string, string[], int)> list = new List<(string, string[], int)>();
		if (occupation.UsefulSkills == null)
		{
			return list;
		}
		Skills skills = Settings.Get<Skills>();
		UsefulSkill[] usefulSkills = occupation.UsefulSkills;
		foreach (UsefulSkill usefulSkill in usefulSkills)
		{
			Skill skillByGUID = skills.GetSkillByGUID(usefulSkill.Skill);
			if (skillByGUID == null)
			{
				Debug.LogError("A usefukl skill in occupation " + occupation.DisplayName + " is missing");
				continue;
			}
			int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(assetCharacter, usefulSkill.Skill);
			int item = ((characterSkillLevel > usefulSkill.MaxSkillLevelCapForApplicationsPoints && usefulSkill.MaxSkillLevelCapForApplicationsPoints != 0) ? usefulSkill.MaxSkillLevelCapForApplicationsPoints : characterSkillLevel);
			list.Add(("SkillName_" + skillByGUID.DisplayName, null, item));
		}
		return list;
	}

	public List<(string applicationBonus, string[] parameters, int points)> GetUsefulUnlockablesBreakdown(AssetCharacter assetCharacter, Occupation occupation)
	{
		List<(string, string[], int)> list = new List<(string, string[], int)>();
		if (occupation.Unlockables == null)
		{
			return list;
		}
		Occupations occupations = Settings.Get<Occupations>();
		PossibleUnlockable[] unlockables = occupation.Unlockables;
		foreach (PossibleUnlockable possibleUnlockable in unlockables)
		{
			OccupationUnlockable occupationUnlockableByGUID = occupations.GetOccupationUnlockableByGUID(possibleUnlockable.Unlockable);
			if (occupationUnlockableByGUID.Type != OccupationUnlockableTypes.Expertise)
			{
				continue;
			}
			bool flag = false;
			foreach (AssetCharacterOccupationUnlockableData occupationExpertise in assetCharacter.Data.OccupationExpertises)
			{
				if (occupationExpertise.OccupationUnlockable == occupationUnlockableByGUID.GUID)
				{
					list.Add(("OccupationUnlockableName_" + occupationUnlockableByGUID.DisplayName, null, occupationExpertise.Level));
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(("OccupationUnlockableName_" + occupationUnlockableByGUID.DisplayName, null, 0));
			}
		}
		return list;
	}

	public bool HasBeenHiredToday(AssetCharacterOccupationData occupationData)
	{
		return ParaTime.Day == Mathf.FloorToInt(occupationData.StartTimestamp / 1440f);
	}

	public bool HasOccupationScheduledToday(AssetCharacter character, int occupationIndex)
	{
		return CheckIfInSchedule(character, occupationIndex, ParaTime.DayOfWeek, ParaTime.MinutesOfDay, checkSkippedDaysToo: false, ignoreRecentlyAddedOvertimeExtras: true).IsInScheduledDay;
	}

	public int GetMinutesUntilStart(AssetCharacter character, int occupationIndex)
	{
		int dayOfWeek = ParaTime.DayOfWeek;
		(ScheduleDaysOfWeek, OccupiedHours) scheduleModifiedWithExtras = GetScheduleModifiedWithExtras(character, occupationIndex);
		(bool, bool) tuple = CheckIfInSchedule(character, occupationIndex, ParaTime.DayOfWeek, ParaTime.MinutesOfDay, checkSkippedDaysToo: false, ignoreRecentlyAddedOvertimeExtras: true);
		int num = 0;
		if (tuple.Item1)
		{
			if (tuple.Item2)
			{
				return Mathf.RoundToInt(scheduleModifiedWithExtras.Item2.StartTime - ParaTime.MinutesOfDay);
			}
			if (ParaTime.MinutesOfDay < scheduleModifiedWithExtras.Item2.StartTime)
			{
				return Mathf.RoundToInt(scheduleModifiedWithExtras.Item2.StartTime - ParaTime.MinutesOfDay);
			}
			num++;
		}
		AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[occupationIndex];
		bool flag = false;
		while (!flag)
		{
			bool flag2 = false;
			foreach (NextSkippedDay nextSkippedDay in assetCharacterOccupationData.NextSkippedDays)
			{
				if (nextSkippedDay.NextDay == num)
				{
					flag2 = true;
				}
			}
			if (!flag2 && scheduleModifiedWithExtras.Item1.HasFlag((ScheduleDaysOfWeek)(1 << (dayOfWeek + num) % 7)))
			{
				flag = true;
			}
			else
			{
				num++;
			}
		}
		int num2 = ((num != 0) ? (num - 1) : 0) * 1440;
		float num3 = 1440f - ParaTime.MinutesOfDay;
		float startTime = scheduleModifiedWithExtras.Item2.StartTime;
		return Mathf.RoundToInt((float)num2 + num3 + startTime);
	}

	public void RequestVacationDay(AssetCharacter character, int occupationIndex, bool isPaid = true)
	{
		AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[occupationIndex];
		Occupation occupationByIndex = GetOccupationByIndex(character, occupationIndex);
		int num = ParaTime.DayOfWeek;
		int num2 = 0;
		bool flag = false;
		(ScheduleDaysOfWeek, OccupiedHours) scheduleModifiedWithExtras = GetScheduleModifiedWithExtras(character, occupationIndex);
		while (!flag)
		{
			bool item = CheckIfInSchedule(character, occupationIndex, num % 7, ParaTime.MinutesOfDay, checkSkippedDaysToo: true).IsInScheduledDay;
			if ((num2 != 0 || !(ParaTime.MinutesOfDay > scheduleModifiedWithExtras.Item2.StartTime - occupationByIndex.TravelDuration)) && !NextSkippedDaysContains(assetCharacterOccupationData, num2) && item)
			{
				assetCharacterOccupationData.NextSkippedDays.Add(new NextSkippedDay
				{
					NextDay = num2,
					IsPaid = isPaid
				});
				flag = true;
			}
			num++;
			num2++;
		}
		if (assetCharacterOccupationData.NumberOfVacationDaysAvailable > 0)
		{
			assetCharacterOccupationData.NumberOfVacationDaysAvailable--;
		}
		MemoryManager.Instance.WriteMemory(character, MemoryLogType.RequestVacation, new MemoryData
		{
			OccupationGUID = assetCharacterOccupationData.Occupation,
			OccupationIndex = occupationIndex
		});
		character.IsSaveDirty = true;
	}

	public (List<string> dropdownHoursString, List<string> dropdownDaysString) GetStringsListsOfSchedule(AssetCharacter character, Occupation occupation, int valueDays, int valueHours, int indexCurrentOccupation = -1)
	{
		OccupationScheduleType scheduleTypeByGUID = Settings.Get<Occupations>().GetScheduleTypeByGUID(occupation.Schedule);
		EnumAndGuid<ScheduleDaysOfWeek>[] possibleOccupiedDays = scheduleTypeByGUID.PossibleOccupiedDays;
		OccupiedHours[] possibleOccupiedHours = scheduleTypeByGUID.PossibleOccupiedHours;
		List<string> list = new List<string>();
		OccupiedHours[] array = possibleOccupiedHours;
		foreach (OccupiedHours occupiedHours in array)
		{
			bool isConflict = false;
			if (valueDays < possibleOccupiedDays.Length)
			{
				isConflict = GetIndexesOfOccupationsConflictingWithGivenSchedule(character, possibleOccupiedDays[valueDays], occupiedHours, indexCurrentOccupation).Length != 0;
			}
			list.Add(GetFormattedHoursString(occupiedHours, isConflict));
		}
		List<string> list2 = new List<string>();
		EnumAndGuid<ScheduleDaysOfWeek>[] possibleOccupiedDays2 = scheduleTypeByGUID.PossibleOccupiedDays;
		foreach (EnumAndGuid<ScheduleDaysOfWeek> enumAndGuid in possibleOccupiedDays2)
		{
			bool isConflict2 = false;
			if (valueHours < possibleOccupiedHours.Length)
			{
				isConflict2 = GetIndexesOfOccupationsConflictingWithGivenSchedule(character, enumAndGuid, possibleOccupiedHours[valueHours], indexCurrentOccupation).Length != 0;
			}
			list2.Add(GetFormattedWeekString(enumAndGuid, isConflict2));
		}
		return (dropdownHoursString: list, dropdownDaysString: list2);
	}

	public ulong DecreaseARandomGrade(AssetCharacter character, int occupationIndex)
	{
		Occupation occupationByIndex = GetOccupationByIndex(character, occupationIndex);
		ulong num = 0uL;
		List<ulong> list = new List<ulong>();
		float num2 = float.PositiveInfinity;
		bool flag = false;
		foreach (AssetCharacterOccupationUnlockableData occupationExpertise in character.Data.OccupationExpertises)
		{
			PossibleUnlockable[] unlockables = occupationByIndex.Unlockables;
			foreach (PossibleUnlockable possibleUnlockable in unlockables)
			{
				if (occupationExpertise.OccupationUnlockable != possibleUnlockable.Unlockable || occupationExpertise.Level == 1)
				{
					continue;
				}
				if (!flag && occupationExpertise.TimeOfLastLeveledUp == 0f)
				{
					flag = true;
					list = new List<ulong>();
					list.Add(occupationExpertise.OccupationUnlockable);
				}
				else if ((flag && occupationExpertise.TimeOfLastLeveledUp == 0f) || !flag)
				{
					list.Add(occupationExpertise.OccupationUnlockable);
					if (occupationExpertise.TimeOfLastLeveledUp != 0f && occupationExpertise.TimeOfLastLeveledUp < num2)
					{
						num2 = occupationExpertise.TimeOfLastLeveledUp;
						list = new List<ulong> { occupationExpertise.OccupationUnlockable };
					}
				}
			}
		}
		if (list.Count != 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			num = list[index];
			foreach (AssetCharacterOccupationUnlockableData occupationExpertise2 in character.Data.OccupationExpertises)
			{
				if (occupationExpertise2.OccupationUnlockable != num)
				{
					continue;
				}
				if (occupationExpertise2.Level <= 1)
				{
					occupationExpertise2.Level = 0;
				}
				else
				{
					occupationExpertise2.Level--;
				}
				if (occupationExpertise2.Level > 1)
				{
					continue;
				}
				int num3 = 0;
				foreach (AssetCharacterOccupationUnlockableData occupationExpertise3 in character.Data.OccupationExpertises)
				{
					if (occupationExpertise3.Level <= 1)
					{
						num3++;
					}
				}
				if (num3 == Settings.Get<Occupations>().NumberOfSubjectsInDangerToSendMail)
				{
					MailboxManager.Instance.AddMailToQueue(Settings.Get<Occupations>().LetterWarningSchoolTwoSubjects, character);
				}
			}
		}
		character.IsSaveDirty = true;
		return num;
	}

	public bool HasExtra(AssetCharacterOccupationData occupationData, ulong unlockable)
	{
		if (occupationData.Extras == null)
		{
			return false;
		}
		foreach (AssetCharacterOccupationUnlockableData extra in occupationData.Extras)
		{
			if (extra.OccupationUnlockable == unlockable)
			{
				return true;
			}
		}
		return false;
	}

	public void IncrementNumberOfStrikes(AssetCharacter assetCharacter, int occupationIndex, int increment = 1, bool skippingWork = false)
	{
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(assetCharacter, occupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return;
		}
		Occupations occupations = Settings.Get<Occupations>();
		if (occupations.GetOccupationByGUID(characterOccupationDataByIndex.Occupation).Type != SchoolJobTypes.Job)
		{
			return;
		}
		int maxNumberOfStrikesToGetFired = occupations.GetMaxNumberOfStrikesToGetFired(assetCharacter, occupationIndex);
		for (int i = 0; i < increment; i++)
		{
			if (characterOccupationDataByIndex.NumberOfStrikes < maxNumberOfStrikesToGetFired)
			{
				MemoryManager.Instance.WriteMemory(assetCharacter, MemoryLogType.OccupationStrike, new MemoryData
				{
					OccupationGUID = characterOccupationDataByIndex.Occupation
				});
				characterOccupationDataByIndex.TimestampsOfStrikes.Add(ParaTime.TotalMinutes);
				if (characterOccupationDataByIndex.NumberOfStrikes < maxNumberOfStrikesToGetFired)
				{
					ulong notificationGUID = (skippingWork ? occupations.NotificationSkippingWork : occupations.NotificationGotAStrikeAtWork);
					NotificationData notificationData = new NotificationData();
					notificationData.CharacterGUIDs = new ulong[1] { assetCharacter.GUID };
					notificationData.NotificationGUID = notificationGUID;
					NotificationData notificationData2 = notificationData;
					NotificationManager.Instance.ShowNotification(notificationData2);
				}
			}
		}
		if (characterOccupationDataByIndex.NumberOfStrikes == maxNumberOfStrikesToGetFired - 1)
		{
			MailboxManager.Instance.AddMailToQueue(occupations.LetterWarningFired, assetCharacter);
		}
		assetCharacter.IsSaveDirty = true;
	}

	public int[] GetOccupationsIndexesFromTheRightOccupations(AssetCharacter character, OccupationFrom affectedOccupationType, int dataOccupationIndex, ContextRequirement[] contextRequirements)
	{
		List<int> list = new List<int>();
		switch (affectedOccupationType)
		{
		case OccupationFrom.AnyActiveOccupation:
		{
			for (int j = 0; j < character.Data.Occupations.Count; j++)
			{
				if (character.Data.Occupations[j].IsActive)
				{
					list.Add(j);
				}
			}
			break;
		}
		case OccupationFrom.ContextDataOccupationIndex:
			if (GetCharacterOccupationDataByIndex(character, dataOccupationIndex) != null)
			{
				list.Add(dataOccupationIndex);
			}
			break;
		case OccupationFrom.CurrentlyAffectedOccupation:
			if (GetCharacterOccupationDataByIndex(character, character.Data.CurrentlyAffectedOccupationIndex) != null)
			{
				list.Add(character.Data.CurrentlyAffectedOccupationIndex);
			}
			break;
		case OccupationFrom.OccupationWithRequirements:
		{
			if (contextRequirements == null)
			{
				break;
			}
			for (int i = 0; i < character.Data.Occupations.Count; i++)
			{
				if (character.Data.Occupations[i].IsActive)
				{
					ContextData data = new ContextData
					{
						CharacterGUID = character.GUID,
						OccupationIndex = i
					};
					if (ContextEvaluationManager.Instance.Evaluate(contextRequirements, data))
					{
						list.Add(i);
					}
				}
			}
			break;
		}
		}
		return list.ToArray();
	}

	public void DecreaseNumberOfStrikes(AssetCharacter assetCharacter, int occupationIndex, int decrement = 1)
	{
		AssetCharacterOccupationData characterOccupationDataByIndex = GetCharacterOccupationDataByIndex(assetCharacter, occupationIndex);
		if (characterOccupationDataByIndex == null || Settings.Get<Occupations>().GetOccupationByGUID(characterOccupationDataByIndex.Occupation).Type != SchoolJobTypes.Job)
		{
			return;
		}
		for (int i = 0; i < decrement; i++)
		{
			if (characterOccupationDataByIndex.NumberOfStrikes > 0)
			{
				characterOccupationDataByIndex.TimestampsOfStrikes.RemoveAt(characterOccupationDataByIndex.NumberOfStrikes - 1);
			}
		}
	}

	public void UpdateJobPerformance(AssetCharacter character)
	{
		Occupations occupations = Settings.Get<Occupations>();
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[i];
			if (!assetCharacterOccupationData.IsActive)
			{
				continue;
			}
			ContextData data = new ContextData
			{
				CharacterGUID = character.GUID,
				OccupationIndex = i
			};
			int num = occupations.BaseJobPerformance;
			foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
			{
				if (statusEffectSaveDatum.OccupationIndex != -1 && statusEffectSaveDatum.OccupationIndex != i)
				{
					continue;
				}
				StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
				if (statusEffectByGUID == null || statusEffectByGUID.Effects == null)
				{
					continue;
				}
				StatusEffectEffect[] effects = statusEffectByGUID.Effects;
				foreach (StatusEffectEffect statusEffectEffect in effects)
				{
					if (statusEffectEffect.EffectType == StatusEffectEffectTypes.ChangeJobPerformance)
					{
						num = ((!statusEffectEffect.BasedOnVariable) ? (num + Mathf.RoundToInt(statusEffectEffect.Value)) : (num + Mathf.RoundToInt(statusEffectEffect.Multiplier * ContextEvaluationManager.Instance.EvaluateFloat(statusEffectEffect.ContextVariable, data))));
					}
				}
			}
			assetCharacterOccupationData.JobPerformance = Mathf.Clamp(num, 0, 100);
			List<float> list = new List<float>();
			foreach (float timestampsOfStrike in assetCharacterOccupationData.TimestampsOfStrikes)
			{
				if (timestampsOfStrike >= ParaTime.TotalMinutes - occupations.CleanStrikesAfter)
				{
					list.Add(timestampsOfStrike);
				}
			}
			if (list.Count != assetCharacterOccupationData.TimestampsOfStrikes.Count)
			{
				assetCharacterOccupationData.TimestampsOfStrikes = list;
			}
		}
	}

	public bool HasAnyOccupation(AssetCharacter character, bool activeOnly = false, bool jobOnly = false)
	{
		if (character.Data.Occupations == null || character.Data.Occupations.Count == 0)
		{
			return false;
		}
		Occupations occupations = Settings.Get<Occupations>();
		foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
		{
			bool flag = true;
			Occupation occupationByGUID = occupations.GetOccupationByGUID(occupation.Occupation);
			if (activeOnly && !occupation.IsActive)
			{
				flag = false;
			}
			if (jobOnly && occupationByGUID.Type != SchoolJobTypes.Job)
			{
				flag = false;
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	public void ResetOccupationData(AssetCharacter character)
	{
		foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
		{
			if (occupation.IsActive)
			{
				occupation.PendingUpgradeCount = 0;
				occupation.UpgradesCompletedCount = 0;
				occupation.CurrentPendingUpgradeLastGeneratedAtCount = 0;
				occupation.LastDayUpdated = -1;
				occupation.StartTimestamp = 0f;
			}
		}
		character.IsSaveDirty = true;
	}

	private string GetFormattedHoursString(OccupiedHours occupiedHours, bool isConflict)
	{
		Occupations occupations = Settings.Get<Occupations>();
		Color color = (isConflict ? occupations.UITextColorScheduleConflict : occupations.UITextColorDayWorked);
		string text = "<color=#" + ColorUtility.ToHtmlStringRGBA(color) + ">" + ParaTime.GetFormattedTime(occupiedHours.StartTime);
		string text2 = ParaTime.GetFormattedTime(occupiedHours.StartTime + occupiedHours.Duration) + "</color> ";
		return TranslationManager.Get("UIOccupations_ScheduleHours", text, text2);
	}

	private string GetFormattedWeekString(ScheduleDaysOfWeek scheduleDays, bool isConflict)
	{
		Occupations occupations = Settings.Get<Occupations>();
		string text = "";
		for (int i = 0; i < 7; i++)
		{
			ScheduleDaysOfWeek scheduleDaysOfWeek = (ScheduleDaysOfWeek)(1 << i);
			bool flag = scheduleDays.HasFlag(scheduleDaysOfWeek);
			string text2 = TranslationManager.Get($"UIOccupations_ScheduleDay_{i + 1}");
			Color color = (isConflict ? occupations.UITextColorScheduleConflict : (flag ? occupations.UITextColorDayWorked : occupations.UITextColorDayFree));
			text = text + "<color=#" + ColorUtility.ToHtmlStringRGBA(color) + ">" + text2 + "</color>   ";
		}
		return text;
	}

	public void GiveVacationDay(AssetCharacter characterAsset, bool isPaid = true)
	{
		for (int i = 0; i < characterAsset.Data.Occupations.Count; i++)
		{
			AssetCharacterOccupationData assetCharacterOccupationData = characterAsset.Data.Occupations[i];
			Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(assetCharacterOccupationData.Occupation);
			if (assetCharacterOccupationData.IsActive && occupationByGUID.Type == SchoolJobTypes.Job && HasOccupationScheduledToday(characterAsset, i) && !NextSkippedDaysContains(assetCharacterOccupationData, 0))
			{
				assetCharacterOccupationData.NextSkippedDays.Add(new NextSkippedDay
				{
					IsPaid = isPaid,
					NextDay = 0
				});
				characterAsset.IsSaveDirty = true;
			}
		}
	}

	public void ChangeToWorkOutfit(AssetCharacter character, ulong occupationGUID)
	{
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(occupationGUID);
		if (occupationByGUID.OutfitType != 0L)
		{
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
			OutfitLifeStage outfitLigeStageByLifeStage = Settings.Get<CharacterOutfits>().GetOutfitLigeStageByLifeStage(currentLifeStageOfCharacter.GUID);
			SaveDataCharacterOutfit saveDataCharacterOutfit = OutfitManager.Instance.GetRandomOutfitOfType(character, outfitLigeStageByLifeStage.GUID, occupationByGUID.OutfitType);
			if (saveDataCharacterOutfit == null)
			{
				saveDataCharacterOutfit = OutfitManager.Instance.GetRandomOutfitOfTypeFromPremadeOutfits(character, outfitLigeStageByLifeStage.GUID, occupationByGUID.OutfitType, 0uL);
				character.GetCurrentCharacterModel().Outfits.Add(saveDataCharacterOutfit);
			}
			OutfitManager.Instance.ChangeCurrentOutfit(character, saveDataCharacterOutfit.GUID);
		}
		else if (occupationByGUID.WorkOutfit != 0L)
		{
			AssetOutfit assetOfType = AssetManager.Instance.GetAssetOfType<AssetOutfit>(occupationByGUID.WorkOutfit);
			OutfitManager.Instance.EquipPremadeOutfitTemporary(character, assetOfType);
		}
	}

	private bool NextSkippedDaysContains(AssetCharacterOccupationData data, int day)
	{
		foreach (NextSkippedDay nextSkippedDay in data.NextSkippedDays)
		{
			if (nextSkippedDay.NextDay == day)
			{
				return true;
			}
		}
		return false;
	}
}
