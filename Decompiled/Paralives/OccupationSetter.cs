using System;
using Setting;

public class OccupationSetter : SetterAdHoc
{
	public ActionSetter EnrollSelectedCharacterToOccupation
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EnrollSelectedCharacterToOccupation", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter SetWorkOutfitToSelectedCharacter
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SetWorkOutfitToSelectedCharacter", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public OccupationSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetType(SchoolJobTypes type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(SchoolJobTypes), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public void SetCompany(ulong company)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Company", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(company);
	}

	public void SetMaxNumberOfExtraSlots(int maxNumberOfExtraSlots)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxNumberOfExtraSlots", typeof(int), -1, 0uL));
		Setter.SetFieldValue(maxNumberOfExtraSlots);
	}

	public PossibleUnlockableSetter Unlockables_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Unlockables", typeof(PossibleUnlockable[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Unlockables", typeof(PossibleUnlockable), index, guid));
		return new PossibleUnlockableSetter
		{
			Setter = Setter
		};
	}

	public void Unlockables_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Unlockables", typeof(PossibleUnlockable[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Unlockables_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Unlockables", typeof(PossibleUnlockable[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter AppropriateLifestages_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AppropriateLifestages", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AppropriateLifestages", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void AppropriateLifestages_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AppropriateLifestages", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void AppropriateLifestages_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AppropriateLifestages", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetProgressionLevel(ulong progressionLevel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ProgressionLevel", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(progressionLevel);
	}

	public UlongAndGuidSetter Domains_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Domains", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Domains", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void Domains_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Domains", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Domains_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Domains", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetSchedule(ulong schedule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Schedule", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(schedule);
	}

	public void SetTravelDuration(float travelDuration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TravelDuration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(travelDuration);
	}

	public UlongAndGuidSetter AutonomyTags_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void AutonomyTags_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void AutonomyTags_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetOverridesCompanyRabbithole(bool overridesCompanyRabbithole)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverridesCompanyRabbithole", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overridesCompanyRabbithole);
	}

	public void SetIsRabbithole(bool isRabbithole)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsRabbithole", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isRabbithole);
	}

	public void SetRarityWeight(int rarityWeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RarityWeight", typeof(int), -1, 0uL));
		Setter.SetFieldValue(rarityWeight);
	}

	public UsefulSkillSetter UsefulSkills_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsefulSkills", typeof(UsefulSkill[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsefulSkills", typeof(UsefulSkill), index, guid));
		return new UsefulSkillSetter
		{
			Setter = Setter
		};
	}

	public void UsefulSkills_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsefulSkills", typeof(UsefulSkill[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void UsefulSkills_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsefulSkills", typeof(UsefulSkill[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetGenerateTaskType(GenerateOccupationTask generateTaskType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GenerateTaskType", typeof(GenerateOccupationTask), -1, 0uL));
		Setter.SetFieldValue(generateTaskType);
	}

	public void SetSpecificDays(ScheduleDaysOfWeek specificDays)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SpecificDays", typeof(ScheduleDaysOfWeek), -1, 0uL));
		Setter.SetFieldValue(specificDays);
	}

	public void SetOutfitType(ulong outfitType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitType", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(outfitType);
	}

	public void SetWorkOutfit(ulong workOutfit)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WorkOutfit", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(workOutfit);
	}

	public void SetForcedToAppearEveryday(bool forcedToAppearEveryday)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ForcedToAppearEveryday", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(forcedToAppearEveryday);
	}
}
