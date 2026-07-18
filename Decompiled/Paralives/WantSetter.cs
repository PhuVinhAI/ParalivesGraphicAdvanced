using System;
using Setting;
using Unity.Mathematics;

public class WantSetter : SetterAdHoc
{
	public ContextRequirementSetter FailRequirement
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FailRequirement", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter ActionDuplicate
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionDuplicate", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter ActionInjectToSelectedCharacter
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionInjectToSelectedCharacter", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public WantSetter Reset()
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

	public void SetDisplayNameParameters(float4 displayNameParameters)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayNameParameters", typeof(float4), -1, 0uL));
		Setter.SetFieldValue(displayNameParameters);
	}

	public void SetIcon(ulong icon)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Icon", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(icon);
	}

	public void SetWantType(WantTypes wantType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WantType", typeof(WantTypes), -1, 0uL));
		Setter.SetFieldValue(wantType);
	}

	public void SetTarget(WantTarget target)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Target", typeof(WantTarget), -1, 0uL));
		Setter.SetFieldValue(target);
	}

	public void SetChainQuestTag(ulong chainQuestTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChainQuestTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(chainQuestTag);
	}

	public void SetCanBeFailed(bool canBeFailed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanBeFailed", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canBeFailed);
	}

	public void SetOverrideCooldown(bool overrideCooldown)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideCooldown", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideCooldown);
	}

	public void SetUseCooldown(float useCooldown)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UseCooldown", typeof(float), -1, 0uL));
		Setter.SetFieldValue(useCooldown);
	}

	public void SetAbilityUsesBrainLogicCooldown(bool abilityUsesBrainLogicCooldown)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AbilityUsesBrainLogicCooldown", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(abilityUsesBrainLogicCooldown);
	}

	public ContextRequirementSetter FulfillmentRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FulfillmentRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FulfillmentRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void FulfillmentRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FulfillmentRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void FulfillmentRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FulfillmentRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetRequirementsCondition(ConditionEvaluation requirementsCondition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsCondition", typeof(ConditionEvaluation), -1, 0uL));
		Setter.SetFieldValue(requirementsCondition);
	}

	public OutcomeSetter OutcomesAfterFulfillment_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesAfterFulfillment", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesAfterFulfillment", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void OutcomesAfterFulfillment_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesAfterFulfillment", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OutcomesAfterFulfillment_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesAfterFulfillment", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetPersonalityExperienceTier(ulong personalityExperienceTier)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PersonalityExperienceTier", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(personalityExperienceTier);
	}
}
