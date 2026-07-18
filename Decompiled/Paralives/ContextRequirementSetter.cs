using Setting;

public class ContextRequirementSetter : SetterAdHoc
{
	public ContextRequirementSetter Requirement
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirement", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
			{
				Setter = Setter
			};
		}
	}

	public ContextRequirementSetter RandomValueMinDynamicRequirement
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomValueMinDynamicRequirement", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
			{
				Setter = Setter
			};
		}
	}

	public ContextRequirementSetter RandomValueMaxDynamicRequirement
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomValueMaxDynamicRequirement", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
			{
				Setter = Setter
			};
		}
	}

	public ContextRequirementSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetType(ContextRequirementType type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(ContextRequirementType), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public ContextRequirementSetter MultipleRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MultipleRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MultipleRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void MultipleRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MultipleRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void MultipleRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MultipleRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetIgnoringSelf(bool ignoringSelf)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoringSelf", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoringSelf);
	}

	public void SetOneSideOfPairMustBeInHousehold(bool oneSideOfPairMustBeInHousehold)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OneSideOfPairMustBeInHousehold", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(oneSideOfPairMustBeInHousehold);
	}

	public void SetRecentAction(ulong recentAction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RecentAction", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(recentAction);
	}

	public UlongAndGuidSetter RecentActions_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RecentActions", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RecentActions", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void RecentActions_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RecentActions", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RecentActions_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RecentActions", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetRelationshipLabel(ulong relationshipLabel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RelationshipLabel", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(relationshipLabel);
	}

	public void SetRelationshipLabelUseEquivalences(bool relationshipLabelUseEquivalences)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RelationshipLabelUseEquivalences", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(relationshipLabelUseEquivalences);
	}

	public void SetWithRelationshipLabel(ulong withRelationshipLabel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithRelationshipLabel", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(withRelationshipLabel);
	}

	public void SetOtherCharacterMustBeInHousehold(bool otherCharacterMustBeInHousehold)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherCharacterMustBeInHousehold", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(otherCharacterMustBeInHousehold);
	}

	public void SetOtherCharacterMustNotBeInHousehold(bool otherCharacterMustNotBeInHousehold)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherCharacterMustNotBeInHousehold", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(otherCharacterMustNotBeInHousehold);
	}

	public UlongAndGuidSetter MustHaveAtLeastOneOfTheseLabels_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustHaveAtLeastOneOfTheseLabels", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustHaveAtLeastOneOfTheseLabels", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void MustHaveAtLeastOneOfTheseLabels_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustHaveAtLeastOneOfTheseLabels", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void MustHaveAtLeastOneOfTheseLabels_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustHaveAtLeastOneOfTheseLabels", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetSkill(ulong skill)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Skill", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skill);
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

	public void SetInteractionSkin(ulong interactionSkin)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionSkin", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(interactionSkin);
	}

	public void SetIgnoreKnowledgeSkills(bool ignoreKnowledgeSkills)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoreKnowledgeSkills", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoreKnowledgeSkills);
	}

	public void SetWithLevelRequirement(bool withLevelRequirement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithLevelRequirement", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(withLevelRequirement);
	}

	public void SetSkillLevelingRequirementRule(ComparaisonOperator skillLevelingRequirementRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkillLevelingRequirementRule", typeof(ComparaisonOperator), -1, 0uL));
		Setter.SetFieldValue(skillLevelingRequirementRule);
	}

	public void SetSkillLevelingRequirementValue(float skillLevelingRequirementValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkillLevelingRequirementValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(skillLevelingRequirementValue);
	}

	public void SetWant(ulong want)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Want", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(want);
	}

	public void SetAura(ulong aura)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Aura", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(aura);
	}

	public void SetOccupation(ulong occupation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Occupation", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(occupation);
	}

	public void SetOccupationType(SchoolJobTypes occupationType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OccupationType", typeof(SchoolJobTypes), -1, 0uL));
		Setter.SetFieldValue(occupationType);
	}

	public void SetOccupationUnlockable(ulong occupationUnlockable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OccupationUnlockable", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(occupationUnlockable);
	}

	public void SetIsUnlockableFromPresentOccupation(bool isUnlockableFromPresentOccupation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsUnlockableFromPresentOccupation", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isUnlockableFromPresentOccupation);
	}

	public void SetOccupationFrom(OccupationFrom occupationFrom)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OccupationFrom", typeof(OccupationFrom), -1, 0uL));
		Setter.SetFieldValue(occupationFrom);
	}

	public void SetMinLevel(int minLevel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinLevel", typeof(int), -1, 0uL));
		Setter.SetFieldValue(minLevel);
	}

	public void SetCompanyTag(ulong companyTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CompanyTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(companyTag);
	}

	public void SetCompany(ulong company)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Company", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(company);
	}

	public void SetDomain(ulong domain)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Domain", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(domain);
	}

	public void SetInteraction(ulong interaction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Interaction", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(interaction);
	}

	public UlongAndGuidSetter MultipleInteractions_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MultipleInteractions", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MultipleInteractions", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void MultipleInteractions_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MultipleInteractions", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void MultipleInteractions_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MultipleInteractions", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetInteractionGroup(ulong interactionGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(interactionGroup);
	}

	public void SetInteractionGroupToIgnore(ulong interactionGroupToIgnore)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionGroupToIgnore", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(interactionGroupToIgnore);
	}

	public void SetItemState(ulong itemState)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemState", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemState);
	}

	public void SetPersonalityTrait(ulong personalityTrait)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PersonalityTrait", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(personalityTrait);
	}

	public void SetOtherPersonalityTrait(ulong otherPersonalityTrait)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherPersonalityTrait", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(otherPersonalityTrait);
	}

	public void SetPersonalityTraitCategory(ulong personalityTraitCategory)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PersonalityTraitCategory", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(personalityTraitCategory);
	}

	public void SetLotType(ulong lotType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LotType", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(lotType);
	}

	public void SetIsLotTypeForbidden(bool isLotTypeForbidden)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsLotTypeForbidden", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isLotTypeForbidden);
	}

	public void SetNeed(ulong need)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Need", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(need);
	}

	public void SetRandomSeedType(PickSeedType randomSeedType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomSeedType", typeof(PickSeedType), -1, 0uL));
		Setter.SetFieldValue(randomSeedType);
	}

	public void SetValueFrom(int valueFrom)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ValueFrom", typeof(int), -1, 0uL));
		Setter.SetFieldValue(valueFrom);
	}

	public void SetNumberOfSkillsToHaveLeveled(int numberOfSkillsToHaveLeveled)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfSkillsToHaveLeveled", typeof(int), -1, 0uL));
		Setter.SetFieldValue(numberOfSkillsToHaveLeveled);
	}

	public void SetEmotion(ulong emotion)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Emotion", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(emotion);
	}

	public void SetPositiveEmotion(bool positiveEmotion)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PositiveEmotion", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(positiveEmotion);
	}

	public void SetBrainLogicGUID(ulong brainLogicGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BrainLogicGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(brainLogicGUID);
	}

	public void SetEmotionsInControl(EmotionsInControl emotionsInControl)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EmotionsInControl", typeof(EmotionsInControl), -1, 0uL));
		Setter.SetFieldValue(emotionsInControl);
	}

	public UlongAndGuidSetter StatusEffectsToIgnore_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StatusEffectsToIgnore", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StatusEffectsToIgnore", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void StatusEffectsToIgnore_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StatusEffectsToIgnore", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void StatusEffectsToIgnore_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StatusEffectsToIgnore", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetBodySlider(ulong bodySlider)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BodySlider", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(bodySlider);
	}

	public void SetTogetherCard(ulong togetherCard)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TogetherCard", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(togetherCard);
	}

	public void SetTogetherCardCategory(ulong togetherCardCategory)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TogetherCardCategory", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(togetherCardCategory);
	}

	public void SetCheckLevelValue(bool checkLevelValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CheckLevelValue", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(checkLevelValue);
	}

	public void SetRule(ComparaisonOperator rule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Rule", typeof(ComparaisonOperator), -1, 0uL));
		Setter.SetFieldValue(rule);
	}

	public void SetValue(float value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(float), -1, 0uL));
		Setter.SetFieldValue(value);
	}

	public void SetNumberOfItemsRule(ComparaisonOperator numberOfItemsRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfItemsRule", typeof(ComparaisonOperator), -1, 0uL));
		Setter.SetFieldValue(numberOfItemsRule);
	}

	public void SetNumberOfItemsValue(float numberOfItemsValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfItemsValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(numberOfItemsValue);
	}

	public void SetMinutesValue(float minutesValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinutesValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(minutesValue);
	}

	public void SetTimeOfDayMinimum(float timeOfDayMinimum)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeOfDayMinimum", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timeOfDayMinimum);
	}

	public void SetTimeOfDayMaximum(float timeOfDayMaximum)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeOfDayMaximum", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timeOfDayMaximum);
	}

	public void SetMemoryType(MemoryLogType memoryType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MemoryType", typeof(MemoryLogType), -1, 0uL));
		Setter.SetFieldValue(memoryType);
	}

	public void SetInterval(float interval)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Interval", typeof(float), -1, 0uL));
		Setter.SetFieldValue(interval);
	}

	public void SetCheckInside(bool checkInside)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CheckInside", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(checkInside);
	}

	public void SetTargettingSpecificItemTag(bool targettingSpecificItemTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargettingSpecificItemTag", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(targettingSpecificItemTag);
	}

	public void SetCatalogueItem(ulong catalogueItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueItem", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(catalogueItem);
	}

	public void SetCatalogueItemTag(ulong catalogueItemTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueItemTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(catalogueItemTag);
	}

	public void SetTargettingSpecificItemSkin(bool targettingSpecificItemSkin)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargettingSpecificItemSkin", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(targettingSpecificItemSkin);
	}

	public void SetItemSkin(ulong itemSkin)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSkin", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemSkin);
	}

	public UlongAndGuidSetter ItemSkins_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSkins", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSkins", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ItemSkins_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSkins", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ItemSkins_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSkins", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetTargettingSpecificItemSkinProperty(bool targettingSpecificItemSkinProperty)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargettingSpecificItemSkinProperty", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(targettingSpecificItemSkinProperty);
	}

	public void SetSkinPropertyTag(ulong skinPropertyTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinPropertyTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinPropertyTag);
	}

	public void SetPrice(int price)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Price", typeof(int), -1, 0uL));
		Setter.SetFieldValue(price);
	}

	public void SetEquipment(ulong equipment)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Equipment", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(equipment);
	}

	public void SetEquipmentTag(ulong equipmentTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(equipmentTag);
	}

	public void SetNewspaperArticle(ulong newspaperArticle)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NewspaperArticle", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(newspaperArticle);
	}

	public void SetNumberOfIssuesSinceLastPublished(int numberOfIssuesSinceLastPublished)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfIssuesSinceLastPublished", typeof(int), -1, 0uL));
		Setter.SetFieldValue(numberOfIssuesSinceLastPublished);
	}

	public void SetTimePeriodSinceInMinutes(float timePeriodSinceInMinutes)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimePeriodSinceInMinutes", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timePeriodSinceInMinutes);
	}

	public void SetOnlyCheckActiveOccupations(bool onlyCheckActiveOccupations)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnlyCheckActiveOccupations", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(onlyCheckActiveOccupations);
	}

	public ContextRequirementSetter WithOccupationRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithOccupationRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithOccupationRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void WithOccupationRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithOccupationRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void WithOccupationRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithOccupationRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetKnownInformation(KnownInformationOnCharacter knownInformation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("KnownInformation", typeof(KnownInformationOnCharacter), -1, 0uL));
		Setter.SetFieldValue(knownInformation);
	}

	public void SetLetter(ulong letter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Letter", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(letter);
	}

	public void SetSocialActivityCharacterState(SocialGroupActivity.CharacterState socialActivityCharacterState)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialActivityCharacterState", typeof(SocialGroupActivity.CharacterState), -1, 0uL));
		Setter.SetFieldValue(socialActivityCharacterState);
	}

	public void SetSocialClusterCharacterStatus(SocialGroup.SocialGroupCluster.CharacterStatus socialClusterCharacterStatus)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialClusterCharacterStatus", typeof(SocialGroup.SocialGroupCluster.CharacterStatus), -1, 0uL));
		Setter.SetFieldValue(socialClusterCharacterStatus);
	}

	public void SetSocialClusterStatus(SocialGroup.ClusterStatus socialClusterStatus)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialClusterStatus", typeof(SocialGroup.ClusterStatus), -1, 0uL));
		Setter.SetFieldValue(socialClusterStatus);
	}

	public void SetSecret(ulong secret)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Secret", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(secret);
	}

	public void SetStatusEffect(ulong statusEffect)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StatusEffect", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(statusEffect);
	}

	public void SetOutcomeType(OutcomeType outcomeType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutcomeType", typeof(OutcomeType), -1, 0uL));
		Setter.SetFieldValue(outcomeType);
	}

	public void SetItemTarget(ItemTargetType itemTarget)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemTarget", typeof(ItemTargetType), -1, 0uL));
		Setter.SetFieldValue(itemTarget);
	}

	public void SetGoal(ulong goal)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Goal", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(goal);
	}

	public void SetCheckForAnyCharacterInHousehold(bool checkForAnyCharacterInHousehold)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CheckForAnyCharacterInHousehold", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(checkForAnyCharacterInHousehold);
	}

	public void SetScore(float score)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Score", typeof(float), -1, 0uL));
		Setter.SetFieldValue(score);
	}

	public void SetMaximumScoreValue(float maximumScoreValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaximumScoreValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(maximumScoreValue);
	}

	public void SetCharacterRequirement(ulong characterRequirement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterRequirement", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterRequirement);
	}

	public void SetModelType(ulong modelType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ModelType", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(modelType);
	}

	public void SetLocatorTag(ulong locatorTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LocatorTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(locatorTag);
	}

	public void SetLifeStage(ulong lifeStage)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LifeStage", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(lifeStage);
	}

	public void SetEmotionToIgnore(ulong emotionToIgnore)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EmotionToIgnore", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(emotionToIgnore);
	}

	public void SetDays(ScheduleDaysOfWeek days)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Days", typeof(ScheduleDaysOfWeek), -1, 0uL));
		Setter.SetFieldValue(days);
	}

	public void SetSuccessRateBaseLevel(float successRateBaseLevel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessRateBaseLevel", typeof(float), -1, 0uL));
		Setter.SetFieldValue(successRateBaseLevel);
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

	public void SetCharacterConversationRole(CharacterConversationRole characterConversationRole)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterConversationRole", typeof(CharacterConversationRole), -1, 0uL));
		Setter.SetFieldValue(characterConversationRole);
	}

	public void SetConversationTag(ulong conversationTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConversationTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(conversationTag);
	}

	public void SetCheckOnlyIdleCharacters(bool checkOnlyIdleCharacters)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CheckOnlyIdleCharacters", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(checkOnlyIdleCharacters);
	}

	public void SetMustBeDifferentActions(bool mustBeDifferentActions)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustBeDifferentActions", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(mustBeDifferentActions);
	}

	public void SetMultipleRequirementConditionType(ConditionEvaluation multipleRequirementConditionType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MultipleRequirementConditionType", typeof(ConditionEvaluation), -1, 0uL));
		Setter.SetFieldValue(multipleRequirementConditionType);
	}

	public void SetRandomValueMinIsDynamic(bool randomValueMinIsDynamic)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomValueMinIsDynamic", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(randomValueMinIsDynamic);
	}

	public void SetRandomValueMaxIsDynamic(bool randomValueMaxIsDynamic)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomValueMaxIsDynamic", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(randomValueMaxIsDynamic);
	}

	public void SetRandomValueMin(float randomValueMin)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomValueMin", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomValueMin);
	}

	public void SetRandomValueMax(float randomValueMax)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomValueMax", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomValueMax);
	}

	public void SetRandomValueWeighted(bool randomValueWeighted)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomValueWeighted", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(randomValueWeighted);
	}

	public void SetRoundToInt(bool roundToInt)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RoundToInt", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(roundToInt);
	}

	public void SetTogetherCardMustSucceed(bool togetherCardMustSucceed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TogetherCardMustSucceed", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(togetherCardMustSucceed);
	}

	public void SetSpecialLot(ulong specialLot)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SpecialLot", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(specialLot);
	}

	public void SetGender(ulong gender)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Gender", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gender);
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

	public void SetCommunityBundle(ulong communityBundle)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CommunityBundle", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(communityBundle);
	}

	public void SetStorytellerBool(StorytellerBools storytellerBool)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StorytellerBool", typeof(StorytellerBools), -1, 0uL));
		Setter.SetFieldValue(storytellerBool);
	}

	public void SetLevel(int level)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Level", typeof(int), -1, 0uL));
		Setter.SetFieldValue(level);
	}

	public void SetDoNotUseForTargetting(bool doNotUseForTargetting)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DoNotUseForTargetting", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(doNotUseForTargetting);
	}

	public void SetTownAutonomyRule(ulong townAutonomyRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyRule", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(townAutonomyRule);
	}

	public void SetTownAutonomyDestinationState(TownAutonomyDestinationState townAutonomyDestinationState)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyDestinationState", typeof(TownAutonomyDestinationState), -1, 0uL));
		Setter.SetFieldValue(townAutonomyDestinationState);
	}

	public void SetLotItemLayer(ulong lotItemLayer)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LotItemLayer", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(lotItemLayer);
	}

	public void SetFastTravelMethod(ulong fastTravelMethod)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FastTravelMethod", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(fastTravelMethod);
	}

	public void SetItemFinderRule(ulong itemFinderRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemFinderRule", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemFinderRule);
	}

	public void SetItemSlotType(ulong itemSlotType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSlotType", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemSlotType);
	}

	public void SetAllSlotMustBeAvailable(bool allSlotMustBeAvailable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AllSlotMustBeAvailable", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(allSlotMustBeAvailable);
	}

	public void SetCharacterGUID(ulong characterGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterGUID);
	}

	public void SetMustBeTrue(bool mustBeTrue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustBeTrue", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(mustBeTrue);
	}

	public void SetItemSpawnerGroup(ulong itemSpawnerGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSpawnerGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemSpawnerGroup);
	}

	public void SetFromCollection(ulong fromCollection)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FromCollection", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(fromCollection);
	}

	public void SetDistanceFromLot(float distanceFromLot)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DistanceFromLot", typeof(float), -1, 0uL));
		Setter.SetFieldValue(distanceFromLot);
	}

	public void SetWithCurrentGroup(bool withCurrentGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithCurrentGroup", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(withCurrentGroup);
	}

	public void SetWithAnyCharacter(bool withAnyCharacter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithAnyCharacter", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(withAnyCharacter);
	}
}
