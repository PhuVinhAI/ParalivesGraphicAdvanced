using Setting;

public class OutcomeSetter : SetterAdHoc
{
	public InteractionToInjectSetter InjectedInteraction
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InjectedInteraction", typeof(InteractionToInject), -1, 0uL));
			return new InteractionToInjectSetter
			{
				Setter = Setter
			};
		}
	}

	public ItemEffectsSetter ChangeStateEffect
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChangeStateEffect", typeof(ItemEffects), -1, 0uL));
			return new ItemEffectsSetter
			{
				Setter = Setter
			};
		}
	}

	public ContextRequirementSetter TargettedCharacterRequirement
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargettedCharacterRequirement", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
			{
				Setter = Setter
			};
		}
	}

	public ContextRequirementSetter VariableRequirement
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VariableRequirement", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
			{
				Setter = Setter
			};
		}
	}

	public OutcomeSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetType(OutcomeType type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(OutcomeType), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public void SetTiming(ActionTiming timing)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Timing", typeof(ActionTiming), -1, 0uL));
		Setter.SetFieldValue(timing);
	}

	public void SetSkill(ulong skill)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Skill", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skill);
	}

	public void SetSkillLevelToSet(int skillLevelToSet)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkillLevelToSet", typeof(int), -1, 0uL));
		Setter.SetFieldValue(skillLevelToSet);
	}

	public void SetSkillExperienceGained(int skillExperienceGained)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkillExperienceGained", typeof(int), -1, 0uL));
		Setter.SetFieldValue(skillExperienceGained);
	}

	public void SetAmongSkillsAlreadyPractised(bool amongSkillsAlreadyPractised)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AmongSkillsAlreadyPractised", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(amongSkillsAlreadyPractised);
	}

	public void SetAmongSkillsUsefulForOccupation(bool amongSkillsUsefulForOccupation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AmongSkillsUsefulForOccupation", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(amongSkillsUsefulForOccupation);
	}

	public void SetAmongSkillsWorkedOnToday(bool amongSkillsWorkedOnToday)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AmongSkillsWorkedOnToday", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(amongSkillsWorkedOnToday);
	}

	public void SetPreventSkillLevelUp(bool preventSkillLevelUp)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PreventSkillLevelUp", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(preventSkillLevelUp);
	}

	public void SetMessageToCall(string messageToCall)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MessageToCall", typeof(string), -1, 0uL));
		Setter.SetFieldValue(messageToCall);
	}

	public void SetCheatToCall(string cheatToCall)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CheatToCall", typeof(string), -1, 0uL));
		Setter.SetFieldValue(cheatToCall);
	}

	public void SetLabelToAffect(ulong labelToAffect)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LabelToAffect", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(labelToAffect);
	}

	public void SetLabelToImprove(ulong labelToImprove)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LabelToImprove", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(labelToImprove);
	}

	public void SetInformationToGet(KnownInformationOnCharacter informationToGet)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InformationToGet", typeof(KnownInformationOnCharacter), -1, 0uL));
		Setter.SetFieldValue(informationToGet);
	}

	public void SetOccupation(ulong occupation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Occupation", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(occupation);
	}

	public void SetTargetsSpecificCharacter(bool targetsSpecificCharacter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetsSpecificCharacter", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(targetsSpecificCharacter);
	}

	public void SetCharacterIndex(int characterIndex)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterIndex", typeof(int), -1, 0uL));
		Setter.SetFieldValue(characterIndex);
	}

	public void SetBillableElement(ulong billableElement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BillableElement", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(billableElement);
	}

	public void SetUsageAmount(float usageAmount)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsageAmount", typeof(float), -1, 0uL));
		Setter.SetFieldValue(usageAmount);
	}

	public void SetMoneyAmount(int moneyAmount)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyAmount", typeof(int), -1, 0uL));
		Setter.SetFieldValue(moneyAmount);
	}

	public IntAndGuidSetter MoneyAmounts_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyAmounts", typeof(IntAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyAmounts", typeof(IntAndGuid), index, guid));
		return new IntAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void MoneyAmounts_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyAmounts", typeof(IntAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void MoneyAmounts_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyAmounts", typeof(IntAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public IntAndGuidSetter MoneyOdds_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyOdds", typeof(IntAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyOdds", typeof(IntAndGuid), index, guid));
		return new IntAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void MoneyOdds_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyOdds", typeof(IntAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void MoneyOdds_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MoneyOdds", typeof(IntAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetSkinMoneyProperty(ulong skinMoneyProperty)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinMoneyProperty", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinMoneyProperty);
	}

	public void SetStanceChangeValue(int stanceChangeValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StanceChangeValue", typeof(int), -1, 0uL));
		Setter.SetFieldValue(stanceChangeValue);
	}

	public OutcomeSetter OutcomesSuccess_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesSuccess", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesSuccess", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void OutcomesSuccess_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesSuccess", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OutcomesSuccess_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesSuccess", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public OutcomeSetter OutcomesFailure_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesFailure", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesFailure", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void OutcomesFailure_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesFailure", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OutcomesFailure_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesFailure", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetUsesStaticSuccessRate(bool usesStaticSuccessRate)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsesStaticSuccessRate", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(usesStaticSuccessRate);
	}

	public void SetIgnoreGlobalModifiers(bool ignoreGlobalModifiers)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoreGlobalModifiers", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoreGlobalModifiers);
	}

	public void SetSuccessRateBaseLevel(float successRateBaseLevel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessRateBaseLevel", typeof(float), -1, 0uL));
		Setter.SetFieldValue(successRateBaseLevel);
	}

	public void SetSuccessRate(ulong successRate)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessRate", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(successRate);
	}

	public void SetRandomSeedType(PickSeedType randomSeedType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomSeedType", typeof(PickSeedType), -1, 0uL));
		Setter.SetFieldValue(randomSeedType);
	}

	public UlongAndGuidSetter SuccessRateModifiers_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessRateModifiers", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessRateModifiers", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void SuccessRateModifiers_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessRateModifiers", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SuccessRateModifiers_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessRateModifiers", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetInteractionSkinGUID(ulong interactionSkinGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionSkinGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(interactionSkinGUID);
	}

	public void SetNotification(ulong notification)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Notification", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(notification);
	}

	public void SetIgnoreNonHouseholdCharacters(bool ignoreNonHouseholdCharacters)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoreNonHouseholdCharacters", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoreNonHouseholdCharacters);
	}

	public void SetNotificationNoMoreSkins(ulong notificationNoMoreSkins)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationNoMoreSkins", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(notificationNoMoreSkins);
	}

	public void SetNotificationAlreadyKnown(ulong notificationAlreadyKnown)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationAlreadyKnown", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(notificationAlreadyKnown);
	}

	public void SetPrefabGUID(ulong prefabGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PrefabGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(prefabGUID);
	}

	public void SetCatalogueItemGUID(ulong catalogueItemGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueItemGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(catalogueItemGUID);
	}

	public void SetDoNotAttemptToAddDataItem(bool doNotAttemptToAddDataItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DoNotAttemptToAddDataItem", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(doNotAttemptToAddDataItem);
	}

	public void SetShowNotification(bool showNotification)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShowNotification", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(showNotification);
	}

	public void SetCatalogueItemSkinnedByTag(ulong catalogueItemSkinnedByTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueItemSkinnedByTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(catalogueItemSkinnedByTag);
	}

	public void SetCatalogueItemSkinnedByTagHasSteps(bool catalogueItemSkinnedByTagHasSteps)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueItemSkinnedByTagHasSteps", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(catalogueItemSkinnedByTagHasSteps);
	}

	public void SetCatalogueItemSkinnedByTagStepState(ulong catalogueItemSkinnedByTagStepState)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueItemSkinnedByTagStepState", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(catalogueItemSkinnedByTagStepState);
	}

	public void SetCatalogueItemFurtherSkinned(bool catalogueItemFurtherSkinned)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueItemFurtherSkinned", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(catalogueItemFurtherSkinned);
	}

	public void SetCatalogueItemFurtherSkinnedByTagStepState(ulong catalogueItemFurtherSkinnedByTagStepState)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueItemFurtherSkinnedByTagStepState", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(catalogueItemFurtherSkinnedByTagStepState);
	}

	public void SetCatalogueItemTag(ulong catalogueItemTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueItemTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(catalogueItemTag);
	}

	public void SetCopyItemStates(bool copyItemStates)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CopyItemStates", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(copyItemStates);
	}

	public void SetWholeNumberOnly(bool wholeNumberOnly)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WholeNumberOnly", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(wholeNumberOnly);
	}

	public void SetCollectibleElement(ulong collectibleElement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CollectibleElement", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(collectibleElement);
	}

	public void SetItemLocatorTagGUID(ulong itemLocatorTagGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemLocatorTagGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemLocatorTagGUID);
	}

	public UlongAndGuidSetter PriorityLocatorTag_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PriorityLocatorTag", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PriorityLocatorTag", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void PriorityLocatorTag_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PriorityLocatorTag", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void PriorityLocatorTag_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PriorityLocatorTag", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetWant(ulong want)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Want", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(want);
	}

	public void SetWantIgnoresLimit(bool wantIgnoresLimit)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WantIgnoresLimit", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(wantIgnoresLimit);
	}

	public void SetIsGenericEmotion(bool isGenericEmotion)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsGenericEmotion", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isGenericEmotion);
	}

	public void SetEmotion(ulong emotion)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Emotion", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(emotion);
	}

	public void SetExperienceToLevelUpPercentage(float experienceToLevelUpPercentage)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExperienceToLevelUpPercentage", typeof(float), -1, 0uL));
		Setter.SetFieldValue(experienceToLevelUpPercentage);
	}

	public void SetIsSkillRangeValues(bool isSkillRangeValues)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsSkillRangeValues", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isSkillRangeValues);
	}

	public void SetSkillLevelRule(ComparaisonOperator skillLevelRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkillLevelRule", typeof(ComparaisonOperator), -1, 0uL));
		Setter.SetFieldValue(skillLevelRule);
	}

	public void SetSkillLevelValue(int skillLevelValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkillLevelValue", typeof(int), -1, 0uL));
		Setter.SetFieldValue(skillLevelValue);
	}

	public void SetStartSkillLevelValue(int startSkillLevelValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartSkillLevelValue", typeof(int), -1, 0uL));
		Setter.SetFieldValue(startSkillLevelValue);
	}

	public void SetEndSkillLevelValue(int endSkillLevelValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndSkillLevelValue", typeof(int), -1, 0uL));
		Setter.SetFieldValue(endSkillLevelValue);
	}

	public void SetEmotionType(EmotionsInControl emotionType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EmotionType", typeof(EmotionsInControl), -1, 0uL));
		Setter.SetFieldValue(emotionType);
	}

	public void SetConsumeEmotionHasRules(bool consumeEmotionHasRules)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConsumeEmotionHasRules", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(consumeEmotionHasRules);
	}

	public void SetConsumeEmotionRule(ComparaisonOperator consumeEmotionRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConsumeEmotionRule", typeof(ComparaisonOperator), -1, 0uL));
		Setter.SetFieldValue(consumeEmotionRule);
	}

	public void SetConsumeEmotionRuleValue(float consumeEmotionRuleValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConsumeEmotionRuleValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(consumeEmotionRuleValue);
	}

	public void SetSecret(ulong secret)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Secret", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(secret);
	}

	public void SetAffectedOccupation(OccupationFrom affectedOccupation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AffectedOccupation", typeof(OccupationFrom), -1, 0uL));
		Setter.SetFieldValue(affectedOccupation);
	}

	public ContextRequirementSetter AffectedOccupationRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AffectedOccupationRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AffectedOccupationRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void AffectedOccupationRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AffectedOccupationRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void AffectedOccupationRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AffectedOccupationRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter OccupationOffers_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OccupationOffers", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OccupationOffers", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void OccupationOffers_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OccupationOffers", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OccupationOffers_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OccupationOffers", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCompany(ulong company)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Company", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(company);
	}

	public void SetUnlockable(ulong unlockable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Unlockable", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(unlockable);
	}

	public void SetNumberOfVacationDays(int numberOfVacationDays)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfVacationDays", typeof(int), -1, 0uL));
		Setter.SetFieldValue(numberOfVacationDays);
	}

	public void SetStayInCurrentInteraction(bool stayInCurrentInteraction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StayInCurrentInteraction", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(stayInCurrentInteraction);
	}

	public void SetItemTarget(ItemTargetType itemTarget)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemTarget", typeof(ItemTargetType), -1, 0uL));
		Setter.SetFieldValue(itemTarget);
	}

	public void SetGiveMoney(bool giveMoney)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GiveMoney", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(giveMoney);
	}

	public void SetBodyLocatorGUID(ulong bodyLocatorGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BodyLocatorGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(bodyLocatorGUID);
	}

	public void SetMakeTakenItemCreatedItem(bool makeTakenItemCreatedItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MakeTakenItemCreatedItem", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(makeTakenItemCreatedItem);
	}

	public void SetInjectSkinFromItemIntoInteraction(bool injectSkinFromItemIntoInteraction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InjectSkinFromItemIntoInteraction", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(injectSkinFromItemIntoInteraction);
	}

	public void SetMakeItemPlacedOnClickedItem(bool makeItemPlacedOnClickedItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MakeItemPlacedOnClickedItem", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(makeItemPlacedOnClickedItem);
	}

	public void SetInjectSkinnedSkin(bool injectSkinnedSkin)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InjectSkinnedSkin", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(injectSkinnedSkin);
	}

	public void SetSkinPropertyTagToGrabSkinFrom(ulong skinPropertyTagToGrabSkinFrom)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinPropertyTagToGrabSkinFrom", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinPropertyTagToGrabSkinFrom);
	}

	public void SetDuration(float duration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Duration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(duration);
	}

	public void SetPullCovers(bool pullCovers)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PullCovers", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(pullCovers);
	}

	public void SetRemoveFromDeformation(bool removeFromDeformation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RemoveFromDeformation", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(removeFromDeformation);
	}

	public void SetItemDirtinessLogic(ActionTiming itemDirtinessLogic)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemDirtinessLogic", typeof(ActionTiming), -1, 0uL));
		Setter.SetFieldValue(itemDirtinessLogic);
	}

	public void SetSkinToInject(ulong skinToInject)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinToInject", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinToInject);
	}

	public void SetItemSkinType(ulong itemSkinType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSkinType", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemSkinType);
	}

	public void SetSkinSkillRequirementProperty(ulong skinSkillRequirementProperty)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinSkillRequirementProperty", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinSkillRequirementProperty);
	}

	public void SetAudioContainerSkinTag(ulong audioContainerSkinTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioContainerSkinTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(audioContainerSkinTag);
	}

	public void SetEquipment(ulong equipment)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Equipment", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(equipment);
	}

	public void SetNeedToAffect(ulong needToAffect)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NeedToAffect", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(needToAffect);
	}

	public UlongAndGuidSetter NeedsToAffect_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NeedsToAffect", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NeedsToAffect", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void NeedsToAffect_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NeedsToAffect", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void NeedsToAffect_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NeedsToAffect", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetStatusEffectGUID(ulong statusEffectGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StatusEffectGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(statusEffectGUID);
	}

	public void SetStatusEffectHasOverrideDuration(bool statusEffectHasOverrideDuration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StatusEffectHasOverrideDuration", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(statusEffectHasOverrideDuration);
	}

	public void SetStatusEffectOverrideDuration(float statusEffectOverrideDuration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StatusEffectOverrideDuration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(statusEffectOverrideDuration);
	}

	public void SetShowStatusEffectAdded(bool showStatusEffectAdded)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShowStatusEffectAdded", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(showStatusEffectAdded);
	}

	public void SetPersonalityExperienceGained(float personalityExperienceGained)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PersonalityExperienceGained", typeof(float), -1, 0uL));
		Setter.SetFieldValue(personalityExperienceGained);
	}

	public void SetBasedOnVariable(bool basedOnVariable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BasedOnVariable", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(basedOnVariable);
	}

	public void SetMultiplier(float multiplier)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Multiplier", typeof(float), -1, 0uL));
		Setter.SetFieldValue(multiplier);
	}

	public void SetNeedDecayValue(float needDecayValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NeedDecayValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(needDecayValue);
	}

	public void SetNeedReliefValue(float needReliefValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NeedReliefValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(needReliefValue);
	}

	public void SetNeedValue(float needValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NeedValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(needValue);
	}

	public void SetSkillPercentageValueToLevelUp(float skillPercentageValueToLevelUp)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkillPercentageValueToLevelUp", typeof(float), -1, 0uL));
		Setter.SetFieldValue(skillPercentageValueToLevelUp);
	}

	public void SetFloatingTextProfile(ulong floatingTextProfile)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FloatingTextProfile", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(floatingTextProfile);
	}

	public void SetFloatingTextTranslationKey(ulong floatingTextTranslationKey)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FloatingTextTranslationKey", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(floatingTextTranslationKey);
	}

	public void SetNumberOfPoints(int numberOfPoints)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfPoints", typeof(int), -1, 0uL));
		Setter.SetFieldValue(numberOfPoints);
	}

	public void SetDomain(ulong domain)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Domain", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(domain);
	}

	public void SetIncrement(int increment)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Increment", typeof(int), -1, 0uL));
		Setter.SetFieldValue(increment);
	}

	public void SetUnlockableValue(int unlockableValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UnlockableValue", typeof(int), -1, 0uL));
		Setter.SetFieldValue(unlockableValue);
	}

	public OutcomeSetter OutcomesToPerformOnTargetCharacter_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesToPerformOnTargetCharacter", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesToPerformOnTargetCharacter", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void OutcomesToPerformOnTargetCharacter_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesToPerformOnTargetCharacter", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OutcomesToPerformOnTargetCharacter_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesToPerformOnTargetCharacter", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetMakeTargetMainCharacter(bool makeTargetMainCharacter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MakeTargetMainCharacter", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(makeTargetMainCharacter);
	}

	public OutcomeSetter OutcomesToPerform_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesToPerform", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesToPerform", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void OutcomesToPerform_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesToPerform", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OutcomesToPerform_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomesToPerform", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetIgnoringSelf(bool ignoringSelf)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoringSelf", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoringSelf);
	}

	public void SetMinutesValue(float minutesValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinutesValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(minutesValue);
	}

	public void SetAngleOffset(float angleOffset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AngleOffset", typeof(float), -1, 0uL));
		Setter.SetFieldValue(angleOffset);
	}

	public void SetSpecialLot(ulong specialLot)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SpecialLot", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(specialLot);
	}

	public void SetScrollingEnvironmentSquence(ulong scrollingEnvironmentSquence)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScrollingEnvironmentSquence", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(scrollingEnvironmentSquence);
	}

	public void SetAchievementToTrigger(string achievementToTrigger)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AchievementToTrigger", typeof(string), -1, 0uL));
		Setter.SetFieldValue(achievementToTrigger);
	}

	public void SetName(string name)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Name", typeof(string), -1, 0uL));
		Setter.SetFieldValue(name);
	}

	public void SetNormalizedPosition(float normalizedPosition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NormalizedPosition", typeof(float), -1, 0uL));
		Setter.SetFieldValue(normalizedPosition);
	}

	public void SetStoryboard(ulong storyboard)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Storyboard", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(storyboard);
	}

	public void SetOutfitType(ulong outfitType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitType", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(outfitType);
	}

	public void SetSpecificOutfit(ulong specificOutfit)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SpecificOutfit", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(specificOutfit);
	}

	public void SetLimitedCharacterCreatorAccess(ulong limitedCharacterCreatorAccess)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LimitedCharacterCreatorAccess", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(limitedCharacterCreatorAccess);
	}

	public void SetValue(int value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(int), -1, 0uL));
		Setter.SetFieldValue(value);
	}

	public void SetCalendarEvent(ulong calendarEvent)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CalendarEvent", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(calendarEvent);
	}

	public void SetGoal(ulong goal)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Goal", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(goal);
	}

	public void SetLetter(ulong letter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Letter", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(letter);
	}

	public void SetAura(ulong aura)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Aura", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(aura);
	}

	public void SetAlsoUpdateInteraction(bool alsoUpdateInteraction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AlsoUpdateInteraction", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(alsoUpdateInteraction);
	}

	public void SetItemPlacementSlotsTypeGUID(ulong itemPlacementSlotsTypeGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemPlacementSlotsTypeGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemPlacementSlotsTypeGUID);
	}

	public void SetPlaceItemOnTargetedItemPlacementSlot(bool placeItemOnTargetedItemPlacementSlot)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PlaceItemOnTargetedItemPlacementSlot", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(placeItemOnTargetedItemPlacementSlot);
	}

	public void SetPageToOpen(ulong pageToOpen)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PageToOpen", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(pageToOpen);
	}

	public void SetAudioContainer(ulong audioContainer)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioContainer", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(audioContainer);
	}

	public void SetTownAutonomyRule(ulong townAutonomyRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyRule", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(townAutonomyRule);
	}

	public void SetNotificationOnUserSelectedCharacter(ulong notificationOnUserSelectedCharacter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationOnUserSelectedCharacter", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(notificationOnUserSelectedCharacter);
	}

	public void SetDropOnFloor(bool dropOnFloor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DropOnFloor", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(dropOnFloor);
	}

	public void SetFastTravelMethod(ulong fastTravelMethod)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FastTravelMethod", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(fastTravelMethod);
	}

	public void SetLotTypeToZoom(ulong lotTypeToZoom)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LotTypeToZoom", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(lotTypeToZoom);
	}

	public void SetCompanyLotToZoom(ulong companyLotToZoom)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CompanyLotToZoom", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(companyLotToZoom);
	}

	public void SetLotGUIDToZoom(ulong lotGUIDToZoom)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LotGUIDToZoom", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(lotGUIDToZoom);
	}

	public void SetCameraShakeProfile(ulong cameraShakeProfile)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CameraShakeProfile", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(cameraShakeProfile);
	}
}
