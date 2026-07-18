using System;
using Setting;

public class TogetherCard2Setter : SetterAdHoc
{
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

	public TogetherCard2Setter Reset()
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

	public void SetCardType(TogetherCardType cardType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CardType", typeof(TogetherCardType), -1, 0uL));
		Setter.SetFieldValue(cardType);
	}

	public void SetVariantOfCard(ulong variantOfCard)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VariantOfCard", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(variantOfCard);
	}

	public ContextRequirementSetter RequirementsForPickingThisCard_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsForPickingThisCard", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsForPickingThisCard", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void RequirementsForPickingThisCard_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsForPickingThisCard", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RequirementsForPickingThisCard_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsForPickingThisCard", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter ReferencedRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ReferencedRequirements", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ReferencedRequirements", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ReferencedRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ReferencedRequirements", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ReferencedRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ReferencedRequirements", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCanBeUsedByLifestage(ulong canBeUsedByLifestage)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanBeUsedByLifestage", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(canBeUsedByLifestage);
	}

	public void SetCanAffectLifestage(ulong canAffectLifestage)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanAffectLifestage", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(canAffectLifestage);
	}

	public UlongAndGuidSetter Replies_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Replies", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Replies", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void Replies_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Replies", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Replies_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Replies", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetForceAppearing(bool forceAppearing)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ForceAppearing", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(forceAppearing);
	}

	public void SetCardWeight(ulong cardWeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CardWeight", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(cardWeight);
	}

	public void SetCanBeOfferedToManyCharactersAtATime(bool canBeOfferedToManyCharactersAtATime)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanBeOfferedToManyCharactersAtATime", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canBeOfferedToManyCharactersAtATime);
	}

	public void SetOverridesCooldown(bool overridesCooldown)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverridesCooldown", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overridesCooldown);
	}

	public void SetOverridenCooldown(float overridenCooldown)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverridenCooldown", typeof(float), -1, 0uL));
		Setter.SetFieldValue(overridenCooldown);
	}

	public BrainLogicLineSetter OutcomesLogic_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesLogic", typeof(BrainLogicLine[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesLogic", typeof(BrainLogicLine), index, guid));
		return new BrainLogicLineSetter
		{
			Setter = Setter
		};
	}

	public void OutcomesLogic_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesLogic", typeof(BrainLogicLine[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OutcomesLogic_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesLogic", typeof(BrainLogicLine[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter ReferencedOutcomes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ReferencedOutcomes", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ReferencedOutcomes", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ReferencedOutcomes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ReferencedOutcomes", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ReferencedOutcomes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ReferencedOutcomes", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetIgnoreGlobalOutcomes(bool ignoreGlobalOutcomes)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoreGlobalOutcomes", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoreGlobalOutcomes);
	}

	public void SetHasSuccessChance(bool hasSuccessChance)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasSuccessChance", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasSuccessChance);
	}

	public void SetSuccessChance(ulong successChance)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessChance", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(successChance);
	}

	public UlongAndGuidSetter SuccessChanceModifiers_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessChanceModifiers", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessChanceModifiers", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void SuccessChanceModifiers_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessChanceModifiers", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SuccessChanceModifiers_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessChanceModifiers", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetIsImportant(bool isImportant)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsImportant", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isImportant);
	}

	public void SetOverrideConversationTag(ulong overrideConversationTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideConversationTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(overrideConversationTag);
	}

	public void SetOverrideConversationTagIfFailed(ulong overrideConversationTagIfFailed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideConversationTagIfFailed", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(overrideConversationTagIfFailed);
	}

	public void SetInjectSkinIntoCard(bool injectSkinIntoCard)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InjectSkinIntoCard", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(injectSkinIntoCard);
	}

	public void SetInjectRequestIntoCard(bool injectRequestIntoCard)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InjectRequestIntoCard", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(injectRequestIntoCard);
	}

	public void SetTargetsAnotherCharacter(bool targetsAnotherCharacter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetsAnotherCharacter", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(targetsAnotherCharacter);
	}

	public void SetTargetsRandomPairOfCharactersMeetingRequirements(bool targetsRandomPairOfCharactersMeetingRequirements)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetsRandomPairOfCharactersMeetingRequirements", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(targetsRandomPairOfCharactersMeetingRequirements);
	}

	public void SetCategory(ulong category)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Category", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(category);
	}
}
