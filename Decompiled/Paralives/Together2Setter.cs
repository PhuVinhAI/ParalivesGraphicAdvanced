using System.Collections.Generic;
using Setting;

public class Together2Setter : SetterBase
{
	public Together2Setter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Together>();
		Type = typeof(Together);
	}

	public TogetherCard2Setter AllTogetherCards_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllTogetherCards", typeof(TogetherCard[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllTogetherCards", typeof(TogetherCard), index, guid));
		return new TogetherCard2Setter
		{
			Setter = this
		};
	}

	public void AllTogetherCards_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllTogetherCards", typeof(TogetherCard[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllTogetherCards_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllTogetherCards", typeof(TogetherCard[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public TogetherCard2ReferencedRequirementSetter AllReferencedRequirements_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllReferencedRequirements", typeof(TogetherCardReferencedRequirement[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllReferencedRequirements", typeof(TogetherCardReferencedRequirement), index, guid));
		return new TogetherCard2ReferencedRequirementSetter
		{
			Setter = this
		};
	}

	public void AllReferencedRequirements_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllReferencedRequirements", typeof(TogetherCardReferencedRequirement[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllReferencedRequirements_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllReferencedRequirements", typeof(TogetherCardReferencedRequirement[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public TogetherCard2ReferencedOutcomeSetter AllReferencedOutcomes_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllReferencedOutcomes", typeof(TogetherCardReferencedOutcome[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllReferencedOutcomes", typeof(TogetherCardReferencedOutcome), index, guid));
		return new TogetherCard2ReferencedOutcomeSetter
		{
			Setter = this
		};
	}

	public void AllReferencedOutcomes_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllReferencedOutcomes", typeof(TogetherCardReferencedOutcome[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllReferencedOutcomes_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllReferencedOutcomes", typeof(TogetherCardReferencedOutcome[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ConversationTagSetter ConversationTags_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ConversationTags", typeof(ConversationTag[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("ConversationTags", typeof(ConversationTag), index, guid));
		return new ConversationTagSetter
		{
			Setter = this
		};
	}

	public void ConversationTags_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ConversationTags", typeof(ConversationTag[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void ConversationTags_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ConversationTags", typeof(ConversationTag[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetDefaultConversationTag(ulong defaultConversationTag)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultConversationTag", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultConversationTag);
	}

	public void SetConversationTalkerAndListenerChangeDelayMin(int conversationTalkerAndListenerChangeDelayMin)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ConversationTalkerAndListenerChangeDelayMin", typeof(int), -1, 0uL));
		SetFieldValue(conversationTalkerAndListenerChangeDelayMin);
	}

	public void SetConversationTalkerAndListenerChangeDelayMax(int conversationTalkerAndListenerChangeDelayMax)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ConversationTalkerAndListenerChangeDelayMax", typeof(int), -1, 0uL));
		SetFieldValue(conversationTalkerAndListenerChangeDelayMax);
	}

	public void SetForcedDebugCard(ulong forcedDebugCard)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ForcedDebugCard", typeof(ulong), -1, 0uL));
		SetFieldValue(forcedDebugCard);
	}

	public void SetForcedDebugCardAlwaysSucceeds(bool forcedDebugCardAlwaysSucceeds)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ForcedDebugCardAlwaysSucceeds", typeof(bool), -1, 0uL));
		SetFieldValue(forcedDebugCardAlwaysSucceeds);
	}

	public void SetShowAllAvailableCards(bool showAllAvailableCards)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ShowAllAvailableCards", typeof(bool), -1, 0uL));
		SetFieldValue(showAllAvailableCards);
	}

	public void SetTogetherCardsInstant(bool togetherCardsInstant)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TogetherCardsInstant", typeof(bool), -1, 0uL));
		SetFieldValue(togetherCardsInstant);
	}

	public Together2Setter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
