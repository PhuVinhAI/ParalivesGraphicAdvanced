using Setting;

public class InteractionUnitDuplicator
{
	public static void Duplicate(InteractionUnit item)
	{
		int num = Settings.Get<Interactions>().AllInteractions.Length;
		Settings.InteractionsSetterAPI.AllInteractions_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.DisplayNameIsSkinnable)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetDisplayNameIsSkinnable(item.DisplayNameIsSkinnable);
		}
		if (item.CharacterRequirement != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetCharacterRequirement(item.CharacterRequirement);
		}
		if (item.SkinTagGUID != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetSkinTagGUID(item.SkinTagGUID);
		}
		if (item.InteractionMenuIcon != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetInteractionMenuIcon(item.InteractionMenuIcon);
		}
		if (item.InteractionQueueIcon != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetInteractionQueueIcon(item.InteractionQueueIcon);
		}
		if (item.ActionGUID != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetActionGUID(item.ActionGUID);
		}
		if (item.InteractionIsSkinned)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetInteractionIsSkinned(item.InteractionIsSkinned);
		}
		if (item.SkinnedInteractionType != SkinnedInteractionTypes.InjectSkin)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetSkinnedInteractionType(item.SkinnedInteractionType);
		}
		if (item.ItemSkinGUID != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetItemSkinGUID(item.ItemSkinGUID);
		}
		if (item.ItemSkinType != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetItemSkinType(item.ItemSkinType);
		}
		if (item.SkinSkillRequirementProperty != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetSkinSkillRequirementProperty(item.SkinSkillRequirementProperty);
		}
		if (item.InteractionUsesItemFromInventory)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetInteractionUsesItemFromInventory(item.InteractionUsesItemFromInventory);
		}
		if (item.ForceInteractionDoneSolo)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetForceInteractionDoneSolo(item.ForceInteractionDoneSolo);
		}
		if (item.InjectToAllEvenIfTargetted)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetInjectToAllEvenIfTargetted(item.InjectToAllEvenIfTargetted);
		}
		if (item.IsInstant)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetIsInstant(item.IsInstant);
		}
		if (item.InstantIsDoneByOnlyOneCharacter)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetInstantIsDoneByOnlyOneCharacter(item.InstantIsDoneByOnlyOneCharacter);
		}
		if (item.OutfitType != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetOutfitType(item.OutfitType);
		}
		if (item.GlobalUsabilityRulesToIgnore != null)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).GlobalUsabilityRulesToIgnore_SetArraySize(item.GlobalUsabilityRulesToIgnore.Length);
			for (int i = 0; i < item.GlobalUsabilityRulesToIgnore.Length; i++)
			{
				UlongAndGuid ulongAndGuid = item.GlobalUsabilityRulesToIgnore[i];
				ulong gUID = ulongAndGuid.GUID;
				if (ulongAndGuid.GUID != 0L)
				{
					Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).GlobalUsabilityRulesToIgnore_GetArrayElement(i, gUID).SetGUID(ulongAndGuid.GUID);
				}
				if (ulongAndGuid.Value != 0L)
				{
					Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).GlobalUsabilityRulesToIgnore_GetArrayElement(i, gUID).SetValue(ulongAndGuid.Value);
				}
			}
		}
		if (item.InteractionUsabilityRules != null)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_SetArraySize(item.InteractionUsabilityRules.Length);
			for (int j = 0; j < item.InteractionUsabilityRules.Length; j++)
			{
				InteractionUsabilityRule interactionUsabilityRule = item.InteractionUsabilityRules[j];
				ulong gUID2 = interactionUsabilityRule.GUID;
				if (interactionUsabilityRule.GUID != 0L)
				{
					Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).SetGUID(interactionUsabilityRule.GUID);
				}
				if (interactionUsabilityRule.Requirement != null)
				{
					if (interactionUsabilityRule.Requirement.GUID != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetGUID(interactionUsabilityRule.Requirement.GUID);
					}
					if (interactionUsabilityRule.Requirement.Type != ContextRequirementType.Undefined)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetType(interactionUsabilityRule.Requirement.Type);
					}
					if (interactionUsabilityRule.Requirement.IgnoringSelf)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetIgnoringSelf(interactionUsabilityRule.Requirement.IgnoringSelf);
					}
					if (interactionUsabilityRule.Requirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetOneSideOfPairMustBeInHousehold(interactionUsabilityRule.Requirement.OneSideOfPairMustBeInHousehold);
					}
					if (interactionUsabilityRule.Requirement.RecentAction != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetRecentAction(interactionUsabilityRule.Requirement.RecentAction);
					}
					if (interactionUsabilityRule.Requirement.RelationshipLabel != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetRelationshipLabel(interactionUsabilityRule.Requirement.RelationshipLabel);
					}
					if (interactionUsabilityRule.Requirement.RelationshipLabelUseEquivalences)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetRelationshipLabelUseEquivalences(interactionUsabilityRule.Requirement.RelationshipLabelUseEquivalences);
					}
					if (interactionUsabilityRule.Requirement.WithRelationshipLabel != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetWithRelationshipLabel(interactionUsabilityRule.Requirement.WithRelationshipLabel);
					}
					if (interactionUsabilityRule.Requirement.OtherCharacterMustBeInHousehold)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetOtherCharacterMustBeInHousehold(interactionUsabilityRule.Requirement.OtherCharacterMustBeInHousehold);
					}
					if (interactionUsabilityRule.Requirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetOtherCharacterMustNotBeInHousehold(interactionUsabilityRule.Requirement.OtherCharacterMustNotBeInHousehold);
					}
					if (interactionUsabilityRule.Requirement.Skill != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetSkill(interactionUsabilityRule.Requirement.Skill);
					}
					if (interactionUsabilityRule.Requirement.ItemSkinType != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetItemSkinType(interactionUsabilityRule.Requirement.ItemSkinType);
					}
					if (interactionUsabilityRule.Requirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetSkinSkillRequirementProperty(interactionUsabilityRule.Requirement.SkinSkillRequirementProperty);
					}
					if (interactionUsabilityRule.Requirement.InteractionSkin != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetInteractionSkin(interactionUsabilityRule.Requirement.InteractionSkin);
					}
					if (interactionUsabilityRule.Requirement.IgnoreKnowledgeSkills)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetIgnoreKnowledgeSkills(interactionUsabilityRule.Requirement.IgnoreKnowledgeSkills);
					}
					if (interactionUsabilityRule.Requirement.WithLevelRequirement)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetWithLevelRequirement(interactionUsabilityRule.Requirement.WithLevelRequirement);
					}
					if (interactionUsabilityRule.Requirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetSkillLevelingRequirementRule(interactionUsabilityRule.Requirement.SkillLevelingRequirementRule);
					}
					if (interactionUsabilityRule.Requirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetSkillLevelingRequirementValue(interactionUsabilityRule.Requirement.SkillLevelingRequirementValue);
					}
					if (interactionUsabilityRule.Requirement.Want != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetWant(interactionUsabilityRule.Requirement.Want);
					}
					if (interactionUsabilityRule.Requirement.Aura != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetAura(interactionUsabilityRule.Requirement.Aura);
					}
					if (interactionUsabilityRule.Requirement.Occupation != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetOccupation(interactionUsabilityRule.Requirement.Occupation);
					}
					if (interactionUsabilityRule.Requirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetOccupationType(interactionUsabilityRule.Requirement.OccupationType);
					}
					if (interactionUsabilityRule.Requirement.OccupationUnlockable != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetOccupationUnlockable(interactionUsabilityRule.Requirement.OccupationUnlockable);
					}
					if (interactionUsabilityRule.Requirement.IsUnlockableFromPresentOccupation)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetIsUnlockableFromPresentOccupation(interactionUsabilityRule.Requirement.IsUnlockableFromPresentOccupation);
					}
					if (interactionUsabilityRule.Requirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetOccupationFrom(interactionUsabilityRule.Requirement.OccupationFrom);
					}
					if (interactionUsabilityRule.Requirement.MinLevel != 0)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetMinLevel(interactionUsabilityRule.Requirement.MinLevel);
					}
					if (interactionUsabilityRule.Requirement.CompanyTag != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetCompanyTag(interactionUsabilityRule.Requirement.CompanyTag);
					}
					if (interactionUsabilityRule.Requirement.Company != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetCompany(interactionUsabilityRule.Requirement.Company);
					}
					if (interactionUsabilityRule.Requirement.Domain != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetDomain(interactionUsabilityRule.Requirement.Domain);
					}
					if (interactionUsabilityRule.Requirement.Interaction != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetInteraction(interactionUsabilityRule.Requirement.Interaction);
					}
					if (interactionUsabilityRule.Requirement.InteractionGroup != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetInteractionGroup(interactionUsabilityRule.Requirement.InteractionGroup);
					}
					if (interactionUsabilityRule.Requirement.InteractionGroupToIgnore != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetInteractionGroupToIgnore(interactionUsabilityRule.Requirement.InteractionGroupToIgnore);
					}
					if (interactionUsabilityRule.Requirement.ItemState != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetItemState(interactionUsabilityRule.Requirement.ItemState);
					}
					if (interactionUsabilityRule.Requirement.PersonalityTrait != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetPersonalityTrait(interactionUsabilityRule.Requirement.PersonalityTrait);
					}
					if (interactionUsabilityRule.Requirement.OtherPersonalityTrait != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetOtherPersonalityTrait(interactionUsabilityRule.Requirement.OtherPersonalityTrait);
					}
					if (interactionUsabilityRule.Requirement.PersonalityTraitCategory != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetPersonalityTraitCategory(interactionUsabilityRule.Requirement.PersonalityTraitCategory);
					}
					if (interactionUsabilityRule.Requirement.LotType != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetLotType(interactionUsabilityRule.Requirement.LotType);
					}
					if (interactionUsabilityRule.Requirement.IsLotTypeForbidden)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetIsLotTypeForbidden(interactionUsabilityRule.Requirement.IsLotTypeForbidden);
					}
					if (interactionUsabilityRule.Requirement.Need != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetNeed(interactionUsabilityRule.Requirement.Need);
					}
					if (interactionUsabilityRule.Requirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetRandomSeedType(interactionUsabilityRule.Requirement.RandomSeedType);
					}
					if (interactionUsabilityRule.Requirement.ValueFrom != 0)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetValueFrom(interactionUsabilityRule.Requirement.ValueFrom);
					}
					if (interactionUsabilityRule.Requirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetNumberOfSkillsToHaveLeveled(interactionUsabilityRule.Requirement.NumberOfSkillsToHaveLeveled);
					}
					if (interactionUsabilityRule.Requirement.Emotion != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetEmotion(interactionUsabilityRule.Requirement.Emotion);
					}
					if (interactionUsabilityRule.Requirement.PositiveEmotion)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetPositiveEmotion(interactionUsabilityRule.Requirement.PositiveEmotion);
					}
					if (interactionUsabilityRule.Requirement.BrainLogicGUID != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetBrainLogicGUID(interactionUsabilityRule.Requirement.BrainLogicGUID);
					}
					if (interactionUsabilityRule.Requirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetEmotionsInControl(interactionUsabilityRule.Requirement.EmotionsInControl);
					}
					if (interactionUsabilityRule.Requirement.BodySlider != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetBodySlider(interactionUsabilityRule.Requirement.BodySlider);
					}
					if (interactionUsabilityRule.Requirement.TogetherCard != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetTogetherCard(interactionUsabilityRule.Requirement.TogetherCard);
					}
					if (interactionUsabilityRule.Requirement.TogetherCardCategory != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetTogetherCardCategory(interactionUsabilityRule.Requirement.TogetherCardCategory);
					}
					if (interactionUsabilityRule.Requirement.CheckLevelValue)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetCheckLevelValue(interactionUsabilityRule.Requirement.CheckLevelValue);
					}
					if (interactionUsabilityRule.Requirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetRule(interactionUsabilityRule.Requirement.Rule);
					}
					if (interactionUsabilityRule.Requirement.Value != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetValue(interactionUsabilityRule.Requirement.Value);
					}
					if (interactionUsabilityRule.Requirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetNumberOfItemsRule(interactionUsabilityRule.Requirement.NumberOfItemsRule);
					}
					if (interactionUsabilityRule.Requirement.NumberOfItemsValue != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetNumberOfItemsValue(interactionUsabilityRule.Requirement.NumberOfItemsValue);
					}
					if (interactionUsabilityRule.Requirement.MinutesValue != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetMinutesValue(interactionUsabilityRule.Requirement.MinutesValue);
					}
					if (interactionUsabilityRule.Requirement.TimeOfDayMinimum != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetTimeOfDayMinimum(interactionUsabilityRule.Requirement.TimeOfDayMinimum);
					}
					if (interactionUsabilityRule.Requirement.TimeOfDayMaximum != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetTimeOfDayMaximum(interactionUsabilityRule.Requirement.TimeOfDayMaximum);
					}
					if (interactionUsabilityRule.Requirement.MemoryType != MemoryLogType.Action)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetMemoryType(interactionUsabilityRule.Requirement.MemoryType);
					}
					if (interactionUsabilityRule.Requirement.Interval != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetInterval(interactionUsabilityRule.Requirement.Interval);
					}
					if (interactionUsabilityRule.Requirement.CheckInside)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetCheckInside(interactionUsabilityRule.Requirement.CheckInside);
					}
					if (interactionUsabilityRule.Requirement.TargettingSpecificItemTag)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetTargettingSpecificItemTag(interactionUsabilityRule.Requirement.TargettingSpecificItemTag);
					}
					if (interactionUsabilityRule.Requirement.CatalogueItem != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetCatalogueItem(interactionUsabilityRule.Requirement.CatalogueItem);
					}
					if (interactionUsabilityRule.Requirement.CatalogueItemTag != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetCatalogueItemTag(interactionUsabilityRule.Requirement.CatalogueItemTag);
					}
					if (interactionUsabilityRule.Requirement.TargettingSpecificItemSkin)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetTargettingSpecificItemSkin(interactionUsabilityRule.Requirement.TargettingSpecificItemSkin);
					}
					if (interactionUsabilityRule.Requirement.ItemSkin != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetItemSkin(interactionUsabilityRule.Requirement.ItemSkin);
					}
					if (interactionUsabilityRule.Requirement.TargettingSpecificItemSkinProperty)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetTargettingSpecificItemSkinProperty(interactionUsabilityRule.Requirement.TargettingSpecificItemSkinProperty);
					}
					if (interactionUsabilityRule.Requirement.SkinPropertyTag != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetSkinPropertyTag(interactionUsabilityRule.Requirement.SkinPropertyTag);
					}
					if (interactionUsabilityRule.Requirement.Price != 0)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetPrice(interactionUsabilityRule.Requirement.Price);
					}
					if (interactionUsabilityRule.Requirement.Equipment != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetEquipment(interactionUsabilityRule.Requirement.Equipment);
					}
					if (interactionUsabilityRule.Requirement.EquipmentTag != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetEquipmentTag(interactionUsabilityRule.Requirement.EquipmentTag);
					}
					if (interactionUsabilityRule.Requirement.NewspaperArticle != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetNewspaperArticle(interactionUsabilityRule.Requirement.NewspaperArticle);
					}
					if (interactionUsabilityRule.Requirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetNumberOfIssuesSinceLastPublished(interactionUsabilityRule.Requirement.NumberOfIssuesSinceLastPublished);
					}
					if (interactionUsabilityRule.Requirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetTimePeriodSinceInMinutes(interactionUsabilityRule.Requirement.TimePeriodSinceInMinutes);
					}
					if (interactionUsabilityRule.Requirement.OnlyCheckActiveOccupations)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetOnlyCheckActiveOccupations(interactionUsabilityRule.Requirement.OnlyCheckActiveOccupations);
					}
					if (interactionUsabilityRule.Requirement.KnownInformation != 0)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetKnownInformation(interactionUsabilityRule.Requirement.KnownInformation);
					}
					if (interactionUsabilityRule.Requirement.Letter != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetLetter(interactionUsabilityRule.Requirement.Letter);
					}
					if (interactionUsabilityRule.Requirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetSocialActivityCharacterState(interactionUsabilityRule.Requirement.SocialActivityCharacterState);
					}
					if (interactionUsabilityRule.Requirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetSocialClusterCharacterStatus(interactionUsabilityRule.Requirement.SocialClusterCharacterStatus);
					}
					if (interactionUsabilityRule.Requirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetSocialClusterStatus(interactionUsabilityRule.Requirement.SocialClusterStatus);
					}
					if (interactionUsabilityRule.Requirement.Secret != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetSecret(interactionUsabilityRule.Requirement.Secret);
					}
					if (interactionUsabilityRule.Requirement.StatusEffect != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetStatusEffect(interactionUsabilityRule.Requirement.StatusEffect);
					}
					if (interactionUsabilityRule.Requirement.OutcomeType != OutcomeType.None)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetOutcomeType(interactionUsabilityRule.Requirement.OutcomeType);
					}
					if (interactionUsabilityRule.Requirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetItemTarget(interactionUsabilityRule.Requirement.ItemTarget);
					}
					if (interactionUsabilityRule.Requirement.Goal != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetGoal(interactionUsabilityRule.Requirement.Goal);
					}
					if (interactionUsabilityRule.Requirement.CheckForAnyCharacterInHousehold)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetCheckForAnyCharacterInHousehold(interactionUsabilityRule.Requirement.CheckForAnyCharacterInHousehold);
					}
					if (interactionUsabilityRule.Requirement.Score != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetScore(interactionUsabilityRule.Requirement.Score);
					}
					if (interactionUsabilityRule.Requirement.MaximumScoreValue != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetMaximumScoreValue(interactionUsabilityRule.Requirement.MaximumScoreValue);
					}
					if (interactionUsabilityRule.Requirement.CharacterRequirement != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetCharacterRequirement(interactionUsabilityRule.Requirement.CharacterRequirement);
					}
					if (interactionUsabilityRule.Requirement.ModelType != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetModelType(interactionUsabilityRule.Requirement.ModelType);
					}
					if (interactionUsabilityRule.Requirement.LocatorTag != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetLocatorTag(interactionUsabilityRule.Requirement.LocatorTag);
					}
					if (interactionUsabilityRule.Requirement.LifeStage != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetLifeStage(interactionUsabilityRule.Requirement.LifeStage);
					}
					if (interactionUsabilityRule.Requirement.EmotionToIgnore != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetEmotionToIgnore(interactionUsabilityRule.Requirement.EmotionToIgnore);
					}
					if (interactionUsabilityRule.Requirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetDays(interactionUsabilityRule.Requirement.Days);
					}
					if (interactionUsabilityRule.Requirement.SuccessRateBaseLevel != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetSuccessRateBaseLevel(interactionUsabilityRule.Requirement.SuccessRateBaseLevel);
					}
					if (interactionUsabilityRule.Requirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetCharacterConversationRole(interactionUsabilityRule.Requirement.CharacterConversationRole);
					}
					if (interactionUsabilityRule.Requirement.ConversationTag != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetConversationTag(interactionUsabilityRule.Requirement.ConversationTag);
					}
					if (interactionUsabilityRule.Requirement.CheckOnlyIdleCharacters)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetCheckOnlyIdleCharacters(interactionUsabilityRule.Requirement.CheckOnlyIdleCharacters);
					}
					if (interactionUsabilityRule.Requirement.MustBeDifferentActions)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetMustBeDifferentActions(interactionUsabilityRule.Requirement.MustBeDifferentActions);
					}
					if (interactionUsabilityRule.Requirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetMultipleRequirementConditionType(interactionUsabilityRule.Requirement.MultipleRequirementConditionType);
					}
					if (interactionUsabilityRule.Requirement.RandomValueMinIsDynamic)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetRandomValueMinIsDynamic(interactionUsabilityRule.Requirement.RandomValueMinIsDynamic);
					}
					if (interactionUsabilityRule.Requirement.RandomValueMaxIsDynamic)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetRandomValueMaxIsDynamic(interactionUsabilityRule.Requirement.RandomValueMaxIsDynamic);
					}
					if (interactionUsabilityRule.Requirement.RandomValueMin != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetRandomValueMin(interactionUsabilityRule.Requirement.RandomValueMin);
					}
					if (interactionUsabilityRule.Requirement.RandomValueMax != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetRandomValueMax(interactionUsabilityRule.Requirement.RandomValueMax);
					}
					if (interactionUsabilityRule.Requirement.RandomValueWeighted)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetRandomValueWeighted(interactionUsabilityRule.Requirement.RandomValueWeighted);
					}
					if (interactionUsabilityRule.Requirement.RoundToInt)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetRoundToInt(interactionUsabilityRule.Requirement.RoundToInt);
					}
					if (interactionUsabilityRule.Requirement.TogetherCardMustSucceed)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetTogetherCardMustSucceed(interactionUsabilityRule.Requirement.TogetherCardMustSucceed);
					}
					if (interactionUsabilityRule.Requirement.SpecialLot != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetSpecialLot(interactionUsabilityRule.Requirement.SpecialLot);
					}
					if (interactionUsabilityRule.Requirement.Gender != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetGender(interactionUsabilityRule.Requirement.Gender);
					}
					if (interactionUsabilityRule.Requirement.CommunityBundle != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetCommunityBundle(interactionUsabilityRule.Requirement.CommunityBundle);
					}
					if (interactionUsabilityRule.Requirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetStorytellerBool(interactionUsabilityRule.Requirement.StorytellerBool);
					}
					if (interactionUsabilityRule.Requirement.Level != 0)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetLevel(interactionUsabilityRule.Requirement.Level);
					}
					if (interactionUsabilityRule.Requirement.DoNotUseForTargetting)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetDoNotUseForTargetting(interactionUsabilityRule.Requirement.DoNotUseForTargetting);
					}
					if (interactionUsabilityRule.Requirement.TownAutonomyRule != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetTownAutonomyRule(interactionUsabilityRule.Requirement.TownAutonomyRule);
					}
					if (interactionUsabilityRule.Requirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetTownAutonomyDestinationState(interactionUsabilityRule.Requirement.TownAutonomyDestinationState);
					}
					if (interactionUsabilityRule.Requirement.LotItemLayer != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetLotItemLayer(interactionUsabilityRule.Requirement.LotItemLayer);
					}
					if (interactionUsabilityRule.Requirement.FastTravelMethod != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetFastTravelMethod(interactionUsabilityRule.Requirement.FastTravelMethod);
					}
					if (interactionUsabilityRule.Requirement.ItemFinderRule != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetItemFinderRule(interactionUsabilityRule.Requirement.ItemFinderRule);
					}
					if (interactionUsabilityRule.Requirement.ItemSlotType != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetItemSlotType(interactionUsabilityRule.Requirement.ItemSlotType);
					}
					if (interactionUsabilityRule.Requirement.AllSlotMustBeAvailable)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetAllSlotMustBeAvailable(interactionUsabilityRule.Requirement.AllSlotMustBeAvailable);
					}
					if (interactionUsabilityRule.Requirement.CharacterGUID != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetCharacterGUID(interactionUsabilityRule.Requirement.CharacterGUID);
					}
					if (interactionUsabilityRule.Requirement.MustBeTrue)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetMustBeTrue(interactionUsabilityRule.Requirement.MustBeTrue);
					}
					if (interactionUsabilityRule.Requirement.ItemSpawnerGroup != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetItemSpawnerGroup(interactionUsabilityRule.Requirement.ItemSpawnerGroup);
					}
					if (interactionUsabilityRule.Requirement.FromCollection != 0L)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetFromCollection(interactionUsabilityRule.Requirement.FromCollection);
					}
					if (interactionUsabilityRule.Requirement.DistanceFromLot != 0f)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetDistanceFromLot(interactionUsabilityRule.Requirement.DistanceFromLot);
					}
					if (interactionUsabilityRule.Requirement.WithCurrentGroup)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetWithCurrentGroup(interactionUsabilityRule.Requirement.WithCurrentGroup);
					}
					if (interactionUsabilityRule.Requirement.WithAnyCharacter)
					{
						Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).Requirement.SetWithAnyCharacter(interactionUsabilityRule.Requirement.WithAnyCharacter);
					}
				}
				if (interactionUsabilityRule.DisplayRule != HowToDisplayIfNotMet.Hide)
				{
					Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).SetDisplayRule(interactionUsabilityRule.DisplayRule);
				}
				if (interactionUsabilityRule.GreyedOutTooltip != null)
				{
					Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).SetGreyedOutTooltip(interactionUsabilityRule.GreyedOutTooltip);
				}
				if (interactionUsabilityRule.ShowCostFromRequirements)
				{
					Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).SetShowCostFromRequirements(interactionUsabilityRule.ShowCostFromRequirements);
				}
				if (interactionUsabilityRule.ShowCooldownFromRequirements)
				{
					Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).InteractionUsabilityRules_GetArrayElement(j, gUID2).SetShowCooldownFromRequirements(interactionUsabilityRule.ShowCooldownFromRequirements);
				}
			}
		}
		if (item.CanPerformIfNeedsAreCritical)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetCanPerformIfNeedsAreCritical(item.CanPerformIfNeedsAreCritical);
		}
		if (item.SocialGroupRule != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetSocialGroupRule(item.SocialGroupRule);
		}
		if (item.StartingRequirementChecks != RequirementChecks.None)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetStartingRequirementChecks(item.StartingRequirementChecks);
		}
		if (item.RunningRequirementChecks != RequirementChecks.None)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetRunningRequirementChecks(item.RunningRequirementChecks);
		}
		if (item.OverrideHangoutInteraction)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetOverrideHangoutInteraction(item.OverrideHangoutInteraction);
		}
		if (item.HangoutInteraction != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetHangoutInteraction(item.HangoutInteraction);
		}
		if (item.OnlyOverrideWithTwoCharactersInGroup)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetOnlyOverrideWithTwoCharactersInGroup(item.OnlyOverrideWithTwoCharactersInGroup);
		}
		if (item.IsPlayerCancellable)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetIsPlayerCancellable(item.IsPlayerCancellable);
		}
		if (item.IsCancellableByForcedAutonomy)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetIsCancellableByForcedAutonomy(item.IsCancellableByForcedAutonomy);
		}
		if (item.ErrorNotCancellable != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetErrorNotCancellable(item.ErrorNotCancellable);
		}
		if (item.CancelledByPendingInteractions)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetCancelledByPendingInteractions(item.CancelledByPendingInteractions);
		}
		if (item.PendingInteractionsThatCanCancel != null)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).PendingInteractionsThatCanCancel_SetArraySize(item.PendingInteractionsThatCanCancel.Length);
			for (int k = 0; k < item.PendingInteractionsThatCanCancel.Length; k++)
			{
				UlongAndGuid ulongAndGuid2 = item.PendingInteractionsThatCanCancel[k];
				ulong gUID3 = ulongAndGuid2.GUID;
				if (ulongAndGuid2.GUID != 0L)
				{
					Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).PendingInteractionsThatCanCancel_GetArrayElement(k, gUID3).SetGUID(ulongAndGuid2.GUID);
				}
				if (ulongAndGuid2.Value != 0L)
				{
					Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).PendingInteractionsThatCanCancel_GetArrayElement(k, gUID3).SetValue(ulongAndGuid2.Value);
				}
			}
		}
		if (item.OtherCharacterRequirement != 0L)
		{
			Settings.InteractionsSetterAPI.AllInteractions_GetArrayElement(num, newGUID).SetOtherCharacterRequirement(item.OtherCharacterRequirement);
		}
	}
}
