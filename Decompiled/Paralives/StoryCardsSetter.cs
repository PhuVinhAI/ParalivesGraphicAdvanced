using System.Collections.Generic;
using Setting;

public class StoryCardsSetter : SetterBase
{
	public StoryCardsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<StoryCards>();
		Type = typeof(StoryCards);
	}

	public void SetEnableStoryCards(bool enableStoryCards)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableStoryCards", typeof(bool), -1, 0uL));
		SetFieldValue(enableStoryCards);
	}

	public StoryCardSetter AllStoryCards_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCards", typeof(StoryCard[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCards", typeof(StoryCard), index, guid));
		return new StoryCardSetter
		{
			Setter = this
		};
	}

	public void AllStoryCards_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCards", typeof(StoryCard[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllStoryCards_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCards", typeof(StoryCard[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public StoryCardHandSetter AllStoryCardHands_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCardHands", typeof(StoryCardHand[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCardHands", typeof(StoryCardHand), index, guid));
		return new StoryCardHandSetter
		{
			Setter = this
		};
	}

	public void AllStoryCardHands_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCardHands", typeof(StoryCardHand[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllStoryCardHands_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCardHands", typeof(StoryCardHand[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public StoryCardPackSetter AllStoryCardPacks_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCardPacks", typeof(StoryCardPack[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCardPacks", typeof(StoryCardPack), index, guid));
		return new StoryCardPackSetter
		{
			Setter = this
		};
	}

	public void AllStoryCardPacks_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCardPacks", typeof(StoryCardPack[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllStoryCardPacks_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCardPacks", typeof(StoryCardPack[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public StoryCardRaritySetter AllStoryCardRarities_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCardRarities", typeof(StoryCardRarity[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCardRarities", typeof(StoryCardRarity), index, guid));
		return new StoryCardRaritySetter
		{
			Setter = this
		};
	}

	public void AllStoryCardRarities_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCardRarities", typeof(StoryCardRarity[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllStoryCardRarities_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryCardRarities", typeof(StoryCardRarity[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetStoryCardPage(ulong storyCardPage)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("StoryCardPage", typeof(ulong), -1, 0uL));
		SetFieldValue(storyCardPage);
	}

	public void SetStartOfTimeToGiveDailyStoryCard(float startOfTimeToGiveDailyStoryCard)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("StartOfTimeToGiveDailyStoryCard", typeof(float), -1, 0uL));
		SetFieldValue(startOfTimeToGiveDailyStoryCard);
	}

	public void SetEndOfTimeToGiveDailyStoryCard(float endOfTimeToGiveDailyStoryCard)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EndOfTimeToGiveDailyStoryCard", typeof(float), -1, 0uL));
		SetFieldValue(endOfTimeToGiveDailyStoryCard);
	}

	public void SetGiveStoryCardAutomaticallyAfterTimePeriod(bool giveStoryCardAutomaticallyAfterTimePeriod)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GiveStoryCardAutomaticallyAfterTimePeriod", typeof(bool), -1, 0uL));
		SetFieldValue(giveStoryCardAutomaticallyAfterTimePeriod);
	}

	public ContextRequirementSetter RequirementsToGetDailyStoryCards_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsToGetDailyStoryCards", typeof(ContextRequirement[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsToGetDailyStoryCards", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = this
		};
	}

	public void RequirementsToGetDailyStoryCards_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsToGetDailyStoryCards", typeof(ContextRequirement[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void RequirementsToGetDailyStoryCards_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementsToGetDailyStoryCards", typeof(ContextRequirement[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetGlobalRequirements(ulong globalRequirements)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalRequirements", typeof(ulong), -1, 0uL));
		SetFieldValue(globalRequirements);
	}

	public void SetStoryCardNotificationWhenAsleep(ulong storyCardNotificationWhenAsleep)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("StoryCardNotificationWhenAsleep", typeof(ulong), -1, 0uL));
		SetFieldValue(storyCardNotificationWhenAsleep);
	}

	public void SetStoryCardNotificationWhen5am(ulong storyCardNotificationWhen5am)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("StoryCardNotificationWhen5am", typeof(ulong), -1, 0uL));
		SetFieldValue(storyCardNotificationWhen5am);
	}

	public void SetStoryCardRequirementConsiderationPeriodInMinutes(float storyCardRequirementConsiderationPeriodInMinutes)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("StoryCardRequirementConsiderationPeriodInMinutes", typeof(float), -1, 0uL));
		SetFieldValue(storyCardRequirementConsiderationPeriodInMinutes);
	}

	public void SetForcedFirstStorycardHand(ulong forcedFirstStorycardHand)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ForcedFirstStorycardHand", typeof(ulong), -1, 0uL));
		SetFieldValue(forcedFirstStorycardHand);
	}

	public void SetForceStoryCard(ulong forceStoryCard)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ForceStoryCard", typeof(ulong), -1, 0uL));
		SetFieldValue(forceStoryCard);
	}

	public StoryCardsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
