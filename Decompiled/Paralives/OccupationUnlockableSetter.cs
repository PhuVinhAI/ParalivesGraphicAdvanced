using System;
using Setting;
using Unity.Mathematics;

public class OccupationUnlockableSetter : SetterAdHoc
{
	public ContextRequirementSetter MoneyBonusVariable
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyBonusVariable", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter AddExtraToCharacter
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AddExtraToCharacter", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public OccupationUnlockableSetter Reset()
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

	public void SetType(OccupationUnlockableTypes type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(OccupationUnlockableTypes), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public void SetDescription(ulong description)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Description", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(description);
	}

	public void SetDescriptionParameters(float4 descriptionParameters)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DescriptionParameters", typeof(float4), -1, 0uL));
		Setter.SetFieldValue(descriptionParameters);
	}

	public void SetIsAutoAddedBasedOnRequirements(bool isAutoAddedBasedOnRequirements)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsAutoAddedBasedOnRequirements", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isAutoAddedBasedOnRequirements);
	}

	public ContextRequirementSetter RequirementsForThisExtraToAppearInUpgradeMode_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsForThisExtraToAppearInUpgradeMode", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsForThisExtraToAppearInUpgradeMode", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void RequirementsForThisExtraToAppearInUpgradeMode_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsForThisExtraToAppearInUpgradeMode", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RequirementsForThisExtraToAppearInUpgradeMode_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsForThisExtraToAppearInUpgradeMode", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetTypeRequirementForThisExtraToAppearInUpgradeMode(SchoolJobTypes typeRequirementForThisExtraToAppearInUpgradeMode)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TypeRequirementForThisExtraToAppearInUpgradeMode", typeof(SchoolJobTypes), -1, 0uL));
		Setter.SetFieldValue(typeRequirementForThisExtraToAppearInUpgradeMode);
	}

	public OutcomeSetter InstantExtraEffects_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InstantExtraEffects", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InstantExtraEffects", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void InstantExtraEffects_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InstantExtraEffects", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void InstantExtraEffects_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InstantExtraEffects", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetTimeDifferenceType(OccupationUnlockableScheduleExtra timeDifferenceType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeDifferenceType", typeof(OccupationUnlockableScheduleExtra), -1, 0uL));
		Setter.SetFieldValue(timeDifferenceType);
	}

	public void SetTimeDifference(float timeDifference)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeDifference", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timeDifference);
	}

	public void SetImpactsSalary(bool impactsSalary)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ImpactsSalary", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(impactsSalary);
	}

	public void SetMoneyBonus(int moneyBonus)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyBonus", typeof(int), -1, 0uL));
		Setter.SetFieldValue(moneyBonus);
	}

	public void SetIsMoneyBonusMultipliedByVariable(bool isMoneyBonusMultipliedByVariable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsMoneyBonusMultipliedByVariable", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isMoneyBonusMultipliedByVariable);
	}

	public void SetStartingValue(int startingValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartingValue", typeof(int), -1, 0uL));
		Setter.SetFieldValue(startingValue);
	}
}
