using System.Collections.Generic;
using Setting;
using UnityEngine;

public class OccupationsSetter : SetterBase
{
	public OccupationsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Occupations>();
		Type = typeof(Occupations);
	}

	public OccupationSetter AllOccupations_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOccupations", typeof(Occupation[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOccupations", typeof(Occupation), index, guid));
		return new OccupationSetter
		{
			Setter = this
		};
	}

	public void AllOccupations_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOccupations", typeof(Occupation[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllOccupations_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOccupations", typeof(Occupation[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public OccupationDomainSetter AllDomains_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllDomains", typeof(OccupationDomain[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllDomains", typeof(OccupationDomain), index, guid));
		return new OccupationDomainSetter
		{
			Setter = this
		};
	}

	public void AllDomains_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllDomains", typeof(OccupationDomain[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllDomains_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllDomains", typeof(OccupationDomain[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public OccupationProgressionLevelSetter AllLevels_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllLevels", typeof(OccupationProgressionLevel[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllLevels", typeof(OccupationProgressionLevel), index, guid));
		return new OccupationProgressionLevelSetter
		{
			Setter = this
		};
	}

	public void AllLevels_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllLevels", typeof(OccupationProgressionLevel[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllLevels_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllLevels", typeof(OccupationProgressionLevel[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public OccupationScheduleTypeSetter AllScheduleTypes_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllScheduleTypes", typeof(OccupationScheduleType[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllScheduleTypes", typeof(OccupationScheduleType), index, guid));
		return new OccupationScheduleTypeSetter
		{
			Setter = this
		};
	}

	public void AllScheduleTypes_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllScheduleTypes", typeof(OccupationScheduleType[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllScheduleTypes_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllScheduleTypes", typeof(OccupationScheduleType[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public CompanySetter AllCompanies_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCompanies", typeof(Company[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCompanies", typeof(Company), index, guid));
		return new CompanySetter
		{
			Setter = this
		};
	}

	public void AllCompanies_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCompanies", typeof(Company[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllCompanies_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCompanies", typeof(Company[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public CompanyTagSetter AllCompanyTags_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCompanyTags", typeof(CompanyTag[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCompanyTags", typeof(CompanyTag), index, guid));
		return new CompanyTagSetter
		{
			Setter = this
		};
	}

	public void AllCompanyTags_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCompanyTags", typeof(CompanyTag[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllCompanyTags_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCompanyTags", typeof(CompanyTag[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetMinimumLifestageForOccupation(ulong minimumLifestageForOccupation)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MinimumLifestageForOccupation", typeof(ulong), -1, 0uL));
		SetFieldValue(minimumLifestageForOccupation);
	}

	public void SetPourcentageOfApplicationPointsGivenForInternApplication(float pourcentageOfApplicationPointsGivenForInternApplication)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("PourcentageOfApplicationPointsGivenForInternApplication", typeof(float), -1, 0uL));
		SetFieldValue(pourcentageOfApplicationPointsGivenForInternApplication);
	}

	public OccupationUnlockableSetter AllUnlockables_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllUnlockables", typeof(OccupationUnlockable[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllUnlockables", typeof(OccupationUnlockable), index, guid));
		return new OccupationUnlockableSetter
		{
			Setter = this
		};
	}

	public void AllUnlockables_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllUnlockables", typeof(OccupationUnlockable[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllUnlockables_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllUnlockables", typeof(OccupationUnlockable[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ContextRequirementSetter ExtraOccupationUpgradePointOdds_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraOccupationUpgradePointOdds", typeof(ContextRequirement[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraOccupationUpgradePointOdds", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = this
		};
	}

	public void ExtraOccupationUpgradePointOdds_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraOccupationUpgradePointOdds", typeof(ContextRequirement[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void ExtraOccupationUpgradePointOdds_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraOccupationUpgradePointOdds", typeof(ContextRequirement[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter ExtrasThatAllowUpgradePointsWhenOnVacation_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExtrasThatAllowUpgradePointsWhenOnVacation", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExtrasThatAllowUpgradePointsWhenOnVacation", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void ExtrasThatAllowUpgradePointsWhenOnVacation_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExtrasThatAllowUpgradePointsWhenOnVacation", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void ExtrasThatAllowUpgradePointsWhenOnVacation_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExtrasThatAllowUpgradePointsWhenOnVacation", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetBaseJobPerformance(int baseJobPerformance)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BaseJobPerformance", typeof(int), -1, 0uL));
		SetFieldValue(baseJobPerformance);
	}

	public ContextRequirementSetter JobPerformanceThresholdForStrikeModifiers_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("JobPerformanceThresholdForStrikeModifiers", typeof(ContextRequirement[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("JobPerformanceThresholdForStrikeModifiers", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = this
		};
	}

	public void JobPerformanceThresholdForStrikeModifiers_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("JobPerformanceThresholdForStrikeModifiers", typeof(ContextRequirement[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void JobPerformanceThresholdForStrikeModifiers_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("JobPerformanceThresholdForStrikeModifiers", typeof(ContextRequirement[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetMaxNumberOfStrikesToGetFired(int maxNumberOfStrikesToGetFired)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MaxNumberOfStrikesToGetFired", typeof(int), -1, 0uL));
		SetFieldValue(maxNumberOfStrikesToGetFired);
	}

	public void SetCleanStrikesAfter(float cleanStrikesAfter)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CleanStrikesAfter", typeof(float), -1, 0uL));
		SetFieldValue(cleanStrikesAfter);
	}

	public void SetNotificationFiredFromStrikes(ulong notificationFiredFromStrikes)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationFiredFromStrikes", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationFiredFromStrikes);
	}

	public void SetNumberOfAdditionalSkillLevelRequiredPerSpentUpgradePoint(int numberOfAdditionalSkillLevelRequiredPerSpentUpgradePoint)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfAdditionalSkillLevelRequiredPerSpentUpgradePoint", typeof(int), -1, 0uL));
		SetFieldValue(numberOfAdditionalSkillLevelRequiredPerSpentUpgradePoint);
	}

	public void SetNumberOfAdditionalSkillLevelRequiredPerSpentUpgradePointWhenOverQualified(int numberOfAdditionalSkillLevelRequiredPerSpentUpgradePointWhenOverQualified)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfAdditionalSkillLevelRequiredPerSpentUpgradePointWhenOverQualified", typeof(int), -1, 0uL));
		SetFieldValue(numberOfAdditionalSkillLevelRequiredPerSpentUpgradePointWhenOverQualified);
	}

	public void SetDifferenceBetweenSkillLevelAndJobRankToBeConsideredOverQualified(int differenceBetweenSkillLevelAndJobRankToBeConsideredOverQualified)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DifferenceBetweenSkillLevelAndJobRankToBeConsideredOverQualified", typeof(int), -1, 0uL));
		SetFieldValue(differenceBetweenSkillLevelAndJobRankToBeConsideredOverQualified);
	}

	public void SetBonusSkillAppropriateSuperior(int bonusSkillAppropriateSuperior)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BonusSkillAppropriateSuperior", typeof(int), -1, 0uL));
		SetFieldValue(bonusSkillAppropriateSuperior);
	}

	public void SetBonusSkillAppropriateEqual(int bonusSkillAppropriateEqual)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BonusSkillAppropriateEqual", typeof(int), -1, 0uL));
		SetFieldValue(bonusSkillAppropriateEqual);
	}

	public void SetBonusSkillAppropriateTwoLevelsInferior(int bonusSkillAppropriateTwoLevelsInferior)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BonusSkillAppropriateTwoLevelsInferior", typeof(int), -1, 0uL));
		SetFieldValue(bonusSkillAppropriateTwoLevelsInferior);
	}

	public void SetBonusSkillReallyInferior(int bonusSkillReallyInferior)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BonusSkillReallyInferior", typeof(int), -1, 0uL));
		SetFieldValue(bonusSkillReallyInferior);
	}

	public void SetBonusForOnePointPositiveEmotion(int bonusForOnePointPositiveEmotion)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BonusForOnePointPositiveEmotion", typeof(int), -1, 0uL));
		SetFieldValue(bonusForOnePointPositiveEmotion);
	}

	public void SetBonusCapPositiveEmotion(int bonusCapPositiveEmotion)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BonusCapPositiveEmotion", typeof(int), -1, 0uL));
		SetFieldValue(bonusCapPositiveEmotion);
	}

	public void SetBonusForOnePointNegativeEmotion(int bonusForOnePointNegativeEmotion)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BonusForOnePointNegativeEmotion", typeof(int), -1, 0uL));
		SetFieldValue(bonusForOnePointNegativeEmotion);
	}

	public void SetBonusCapNegativeEmotion(int bonusCapNegativeEmotion)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BonusCapNegativeEmotion", typeof(int), -1, 0uL));
		SetFieldValue(bonusCapNegativeEmotion);
	}

	public void SetCooldownTimeToChangeSchedule(float cooldownTimeToChangeSchedule)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CooldownTimeToChangeSchedule", typeof(float), -1, 0uL));
		SetFieldValue(cooldownTimeToChangeSchedule);
	}

	public UlongAndGuidSetter SchoolIsMandatoryForLifestages_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SchoolIsMandatoryForLifestages", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("SchoolIsMandatoryForLifestages", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void SchoolIsMandatoryForLifestages_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SchoolIsMandatoryForLifestages", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void SchoolIsMandatoryForLifestages_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SchoolIsMandatoryForLifestages", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter GraduatedLifestages_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GraduatedLifestages", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("GraduatedLifestages", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void GraduatedLifestages_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GraduatedLifestages", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void GraduatedLifestages_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GraduatedLifestages", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetTimeToFinishTasks(float timeToFinishTasks)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TimeToFinishTasks", typeof(float), -1, 0uL));
		SetFieldValue(timeToFinishTasks);
	}

	public OccupationWantSetter AllOccupationsWants_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOccupationsWants", typeof(OccupationWant[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOccupationsWants", typeof(OccupationWant), index, guid));
		return new OccupationWantSetter
		{
			Setter = this
		};
	}

	public void AllOccupationsWants_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOccupationsWants", typeof(OccupationWant[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllOccupationsWants_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOccupationsWants", typeof(OccupationWant[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetChanceOfGettingATaskPerDay(float chanceOfGettingATaskPerDay)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfGettingATaskPerDay", typeof(float), -1, 0uL));
		SetFieldValue(chanceOfGettingATaskPerDay);
	}

	public ContextRequirementSetter ChanceOfGettingATaskPerDayModifiers_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfGettingATaskPerDayModifiers", typeof(ContextRequirement[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfGettingATaskPerDayModifiers", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = this
		};
	}

	public void ChanceOfGettingATaskPerDayModifiers_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfGettingATaskPerDayModifiers", typeof(ContextRequirement[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void ChanceOfGettingATaskPerDayModifiers_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfGettingATaskPerDayModifiers", typeof(ContextRequirement[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ContextRequirementSetter ChanceOfGettingASecondTaskPerDayModifiers_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfGettingASecondTaskPerDayModifiers", typeof(ContextRequirement[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfGettingASecondTaskPerDayModifiers", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = this
		};
	}

	public void ChanceOfGettingASecondTaskPerDayModifiers_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfGettingASecondTaskPerDayModifiers", typeof(ContextRequirement[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void ChanceOfGettingASecondTaskPerDayModifiers_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfGettingASecondTaskPerDayModifiers", typeof(ContextRequirement[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ContextRequirementSetter ChanceOfFulfillingTaskDuringOccupationModifiers_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfFulfillingTaskDuringOccupationModifiers", typeof(ContextRequirement[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfFulfillingTaskDuringOccupationModifiers", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = this
		};
	}

	public void ChanceOfFulfillingTaskDuringOccupationModifiers_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfFulfillingTaskDuringOccupationModifiers", typeof(ContextRequirement[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void ChanceOfFulfillingTaskDuringOccupationModifiers_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ChanceOfFulfillingTaskDuringOccupationModifiers", typeof(ContextRequirement[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public OccupationOfferSetter AllOccupationOffers_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOccupationOffers", typeof(OccupationOffer[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOccupationOffers", typeof(OccupationOffer), index, guid));
		return new OccupationOfferSetter
		{
			Setter = this
		};
	}

	public void AllOccupationOffers_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOccupationOffers", typeof(OccupationOffer[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllOccupationOffers_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOccupationOffers", typeof(OccupationOffer[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetGoToWorkRabbitholeInteraction(ulong goToWorkRabbitholeInteraction)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GoToWorkRabbitholeInteraction", typeof(ulong), -1, 0uL));
		SetFieldValue(goToWorkRabbitholeInteraction);
	}

	public void SetGoToWorkActiveInteraction(ulong goToWorkActiveInteraction)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GoToWorkActiveInteraction", typeof(ulong), -1, 0uL));
		SetFieldValue(goToWorkActiveInteraction);
	}

	public void SetGoToSchoolRabbitholeInteraction(ulong goToSchoolRabbitholeInteraction)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GoToSchoolRabbitholeInteraction", typeof(ulong), -1, 0uL));
		SetFieldValue(goToSchoolRabbitholeInteraction);
	}

	public void SetIconWork(ulong iconWork)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("IconWork", typeof(ulong), -1, 0uL));
		SetFieldValue(iconWork);
	}

	public void SetIconSchool(ulong iconSchool)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("IconSchool", typeof(ulong), -1, 0uL));
		SetFieldValue(iconSchool);
	}

	public void SetUITextColorDayWorked(Color uITextColorDayWorked)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("UITextColorDayWorked", typeof(Color), -1, 0uL));
		SetFieldValue(uITextColorDayWorked);
	}

	public void SetUITextColorDayFree(Color uITextColorDayFree)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("UITextColorDayFree", typeof(Color), -1, 0uL));
		SetFieldValue(uITextColorDayFree);
	}

	public void SetUITextColorScheduleConflict(Color uITextColorScheduleConflict)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("UITextColorScheduleConflict", typeof(Color), -1, 0uL));
		SetFieldValue(uITextColorScheduleConflict);
	}

	public void SetLetterWarningFired(ulong letterWarningFired)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LetterWarningFired", typeof(ulong), -1, 0uL));
		SetFieldValue(letterWarningFired);
	}

	public void SetLetterWarningSchoolTwoSubjects(ulong letterWarningSchoolTwoSubjects)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LetterWarningSchoolTwoSubjects", typeof(ulong), -1, 0uL));
		SetFieldValue(letterWarningSchoolTwoSubjects);
	}

	public void SetNumberOfSubjectsInDangerToSendMail(int numberOfSubjectsInDangerToSendMail)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfSubjectsInDangerToSendMail", typeof(int), -1, 0uL));
		SetFieldValue(numberOfSubjectsInDangerToSendMail);
	}

	public void SetNotificationEnrollJob(ulong notificationEnrollJob)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationEnrollJob", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationEnrollJob);
	}

	public void SetNotificationEnrollSchool(ulong notificationEnrollSchool)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationEnrollSchool", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationEnrollSchool);
	}

	public void SetNotificationEndWorkDay(ulong notificationEndWorkDay)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationEndWorkDay", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationEndWorkDay);
	}

	public void SetNotificationEndWorkDayWithUpgradePoints(ulong notificationEndWorkDayWithUpgradePoints)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationEndWorkDayWithUpgradePoints", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationEndWorkDayWithUpgradePoints);
	}

	public void SetNotificationEndSchoolDay(ulong notificationEndSchoolDay)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationEndSchoolDay", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationEndSchoolDay);
	}

	public void SetNotificationEndSchoolDayWithUpgradePoints(ulong notificationEndSchoolDayWithUpgradePoints)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationEndSchoolDayWithUpgradePoints", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationEndSchoolDayWithUpgradePoints);
	}

	public void SetNotificationGradeDecrease(ulong notificationGradeDecrease)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationGradeDecrease", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationGradeDecrease);
	}

	public void SetNotificationHomeworkGained(ulong notificationHomeworkGained)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationHomeworkGained", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationHomeworkGained);
	}

	public void SetWorkTaskCompletedNotification(ulong workTaskCompletedNotification)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("WorkTaskCompletedNotification", typeof(ulong), -1, 0uL));
		SetFieldValue(workTaskCompletedNotification);
	}

	public void SetHomeworkCompletedNotification(ulong homeworkCompletedNotification)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("HomeworkCompletedNotification", typeof(ulong), -1, 0uL));
		SetFieldValue(homeworkCompletedNotification);
	}

	public void SetNotificationEndVacationDayWithPay(ulong notificationEndVacationDayWithPay)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationEndVacationDayWithPay", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationEndVacationDayWithPay);
	}

	public void SetNotificationGotAStrikeAtWork(ulong notificationGotAStrikeAtWork)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationGotAStrikeAtWork", typeof(ulong), -1, 0uL));
		SetFieldValue(notificationGotAStrikeAtWork);
	}

	public void SetCoworkerLabel(ulong coworkerLabel)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CoworkerLabel", typeof(ulong), -1, 0uL));
		SetFieldValue(coworkerLabel);
	}

	public void SetSchoolmateLabel(ulong schoolmateLabel)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SchoolmateLabel", typeof(ulong), -1, 0uL));
		SetFieldValue(schoolmateLabel);
	}

	public void SetShowPastOccupations(bool showPastOccupations)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ShowPastOccupations", typeof(bool), -1, 0uL));
		SetFieldValue(showPastOccupations);
	}

	public OccupationsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
