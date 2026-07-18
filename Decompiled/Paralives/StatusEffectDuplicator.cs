using Setting;

public class StatusEffectDuplicator
{
	public static void Duplicate(StatusEffect item)
	{
		int num = Settings.Get<StatusEffects>().AllStatusEffects.Length;
		Settings.StatusEffectsSetterAPI.AllStatusEffects_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.Description != 0L)
		{
			Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).SetDescription(item.Description);
		}
		if (item.HasSpecificDuration)
		{
			Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).SetHasSpecificDuration(item.HasSpecificDuration);
		}
		if (item.DurationInMinutes != 0f)
		{
			Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).SetDurationInMinutes(item.DurationInMinutes);
		}
		if (item.UsesTogetherCardInterval)
		{
			Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).SetUsesTogetherCardInterval(item.UsesTogetherCardInterval);
		}
		if (item.EmotionDisplay != EmotionDisplays.NotDisplayed)
		{
			Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).SetEmotionDisplay(item.EmotionDisplay);
		}
		if (item.Icon != 0L)
		{
			Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).SetIcon(item.Icon);
		}
		_ = item.BackgroundColor;
		Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).SetBackgroundColor(item.BackgroundColor);
		if (item.IsShownAsMainEmotion)
		{
			Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).SetIsShownAsMainEmotion(item.IsShownAsMainEmotion);
		}
		if (item.Effects != null)
		{
			Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_SetArraySize(item.Effects.Length);
			for (int i = 0; i < item.Effects.Length; i++)
			{
				StatusEffectEffect statusEffectEffect = item.Effects[i];
				ulong gUID = statusEffectEffect.GUID;
				if (statusEffectEffect.GUID != 0L)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetGUID(statusEffectEffect.GUID);
				}
				if (statusEffectEffect.EffectType != StatusEffectEffectTypes.IsLearningSkill)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetEffectType(statusEffectEffect.EffectType);
				}
				if (statusEffectEffect.SkillGUID != 0L)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetSkillGUID(statusEffectEffect.SkillGUID);
				}
				if (statusEffectEffect.NeedGUID != 0L)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetNeedGUID(statusEffectEffect.NeedGUID);
				}
				if (statusEffectEffect.EmotionGUID != 0L)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetEmotionGUID(statusEffectEffect.EmotionGUID);
				}
				if (statusEffectEffect.PersonalityTraitGUID != 0L)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetPersonalityTraitGUID(statusEffectEffect.PersonalityTraitGUID);
				}
				if (statusEffectEffect.StatusEffectGUID != 0L)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetStatusEffectGUID(statusEffectEffect.StatusEffectGUID);
				}
				if (statusEffectEffect.Aura != 0L)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetAura(statusEffectEffect.Aura);
				}
				if (statusEffectEffect.MaskingType != StatusEffectMaskingTypes.DisableAndHide)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetMaskingType(statusEffectEffect.MaskingType);
				}
				if (statusEffectEffect.BasedOnVariable)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetBasedOnVariable(statusEffectEffect.BasedOnVariable);
				}
				if (statusEffectEffect.ContextVariable != null)
				{
					if (statusEffectEffect.ContextVariable.GUID != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetGUID(statusEffectEffect.ContextVariable.GUID);
					}
					if (statusEffectEffect.ContextVariable.Type != ContextRequirementType.Undefined)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetType(statusEffectEffect.ContextVariable.Type);
					}
					if (statusEffectEffect.ContextVariable.IgnoringSelf)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetIgnoringSelf(statusEffectEffect.ContextVariable.IgnoringSelf);
					}
					if (statusEffectEffect.ContextVariable.OneSideOfPairMustBeInHousehold)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetOneSideOfPairMustBeInHousehold(statusEffectEffect.ContextVariable.OneSideOfPairMustBeInHousehold);
					}
					if (statusEffectEffect.ContextVariable.RecentAction != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetRecentAction(statusEffectEffect.ContextVariable.RecentAction);
					}
					if (statusEffectEffect.ContextVariable.RelationshipLabel != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetRelationshipLabel(statusEffectEffect.ContextVariable.RelationshipLabel);
					}
					if (statusEffectEffect.ContextVariable.RelationshipLabelUseEquivalences)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetRelationshipLabelUseEquivalences(statusEffectEffect.ContextVariable.RelationshipLabelUseEquivalences);
					}
					if (statusEffectEffect.ContextVariable.WithRelationshipLabel != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetWithRelationshipLabel(statusEffectEffect.ContextVariable.WithRelationshipLabel);
					}
					if (statusEffectEffect.ContextVariable.OtherCharacterMustBeInHousehold)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetOtherCharacterMustBeInHousehold(statusEffectEffect.ContextVariable.OtherCharacterMustBeInHousehold);
					}
					if (statusEffectEffect.ContextVariable.OtherCharacterMustNotBeInHousehold)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetOtherCharacterMustNotBeInHousehold(statusEffectEffect.ContextVariable.OtherCharacterMustNotBeInHousehold);
					}
					if (statusEffectEffect.ContextVariable.Skill != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetSkill(statusEffectEffect.ContextVariable.Skill);
					}
					if (statusEffectEffect.ContextVariable.ItemSkinType != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetItemSkinType(statusEffectEffect.ContextVariable.ItemSkinType);
					}
					if (statusEffectEffect.ContextVariable.SkinSkillRequirementProperty != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetSkinSkillRequirementProperty(statusEffectEffect.ContextVariable.SkinSkillRequirementProperty);
					}
					if (statusEffectEffect.ContextVariable.InteractionSkin != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetInteractionSkin(statusEffectEffect.ContextVariable.InteractionSkin);
					}
					if (statusEffectEffect.ContextVariable.IgnoreKnowledgeSkills)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetIgnoreKnowledgeSkills(statusEffectEffect.ContextVariable.IgnoreKnowledgeSkills);
					}
					if (statusEffectEffect.ContextVariable.WithLevelRequirement)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetWithLevelRequirement(statusEffectEffect.ContextVariable.WithLevelRequirement);
					}
					if (statusEffectEffect.ContextVariable.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetSkillLevelingRequirementRule(statusEffectEffect.ContextVariable.SkillLevelingRequirementRule);
					}
					if (statusEffectEffect.ContextVariable.SkillLevelingRequirementValue != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetSkillLevelingRequirementValue(statusEffectEffect.ContextVariable.SkillLevelingRequirementValue);
					}
					if (statusEffectEffect.ContextVariable.Want != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetWant(statusEffectEffect.ContextVariable.Want);
					}
					if (statusEffectEffect.ContextVariable.Aura != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetAura(statusEffectEffect.ContextVariable.Aura);
					}
					if (statusEffectEffect.ContextVariable.Occupation != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetOccupation(statusEffectEffect.ContextVariable.Occupation);
					}
					if (statusEffectEffect.ContextVariable.OccupationType != SchoolJobTypes.Job)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetOccupationType(statusEffectEffect.ContextVariable.OccupationType);
					}
					if (statusEffectEffect.ContextVariable.OccupationUnlockable != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetOccupationUnlockable(statusEffectEffect.ContextVariable.OccupationUnlockable);
					}
					if (statusEffectEffect.ContextVariable.IsUnlockableFromPresentOccupation)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetIsUnlockableFromPresentOccupation(statusEffectEffect.ContextVariable.IsUnlockableFromPresentOccupation);
					}
					if (statusEffectEffect.ContextVariable.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetOccupationFrom(statusEffectEffect.ContextVariable.OccupationFrom);
					}
					if (statusEffectEffect.ContextVariable.MinLevel != 0)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetMinLevel(statusEffectEffect.ContextVariable.MinLevel);
					}
					if (statusEffectEffect.ContextVariable.CompanyTag != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetCompanyTag(statusEffectEffect.ContextVariable.CompanyTag);
					}
					if (statusEffectEffect.ContextVariable.Company != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetCompany(statusEffectEffect.ContextVariable.Company);
					}
					if (statusEffectEffect.ContextVariable.Domain != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetDomain(statusEffectEffect.ContextVariable.Domain);
					}
					if (statusEffectEffect.ContextVariable.Interaction != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetInteraction(statusEffectEffect.ContextVariable.Interaction);
					}
					if (statusEffectEffect.ContextVariable.InteractionGroup != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetInteractionGroup(statusEffectEffect.ContextVariable.InteractionGroup);
					}
					if (statusEffectEffect.ContextVariable.InteractionGroupToIgnore != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetInteractionGroupToIgnore(statusEffectEffect.ContextVariable.InteractionGroupToIgnore);
					}
					if (statusEffectEffect.ContextVariable.ItemState != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetItemState(statusEffectEffect.ContextVariable.ItemState);
					}
					if (statusEffectEffect.ContextVariable.PersonalityTrait != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetPersonalityTrait(statusEffectEffect.ContextVariable.PersonalityTrait);
					}
					if (statusEffectEffect.ContextVariable.OtherPersonalityTrait != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetOtherPersonalityTrait(statusEffectEffect.ContextVariable.OtherPersonalityTrait);
					}
					if (statusEffectEffect.ContextVariable.PersonalityTraitCategory != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetPersonalityTraitCategory(statusEffectEffect.ContextVariable.PersonalityTraitCategory);
					}
					if (statusEffectEffect.ContextVariable.LotType != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetLotType(statusEffectEffect.ContextVariable.LotType);
					}
					if (statusEffectEffect.ContextVariable.IsLotTypeForbidden)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetIsLotTypeForbidden(statusEffectEffect.ContextVariable.IsLotTypeForbidden);
					}
					if (statusEffectEffect.ContextVariable.Need != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetNeed(statusEffectEffect.ContextVariable.Need);
					}
					if (statusEffectEffect.ContextVariable.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetRandomSeedType(statusEffectEffect.ContextVariable.RandomSeedType);
					}
					if (statusEffectEffect.ContextVariable.ValueFrom != 0)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetValueFrom(statusEffectEffect.ContextVariable.ValueFrom);
					}
					if (statusEffectEffect.ContextVariable.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetNumberOfSkillsToHaveLeveled(statusEffectEffect.ContextVariable.NumberOfSkillsToHaveLeveled);
					}
					if (statusEffectEffect.ContextVariable.Emotion != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetEmotion(statusEffectEffect.ContextVariable.Emotion);
					}
					if (statusEffectEffect.ContextVariable.PositiveEmotion)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetPositiveEmotion(statusEffectEffect.ContextVariable.PositiveEmotion);
					}
					if (statusEffectEffect.ContextVariable.BrainLogicGUID != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetBrainLogicGUID(statusEffectEffect.ContextVariable.BrainLogicGUID);
					}
					if (statusEffectEffect.ContextVariable.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetEmotionsInControl(statusEffectEffect.ContextVariable.EmotionsInControl);
					}
					if (statusEffectEffect.ContextVariable.BodySlider != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetBodySlider(statusEffectEffect.ContextVariable.BodySlider);
					}
					if (statusEffectEffect.ContextVariable.TogetherCard != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetTogetherCard(statusEffectEffect.ContextVariable.TogetherCard);
					}
					if (statusEffectEffect.ContextVariable.TogetherCardCategory != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetTogetherCardCategory(statusEffectEffect.ContextVariable.TogetherCardCategory);
					}
					if (statusEffectEffect.ContextVariable.CheckLevelValue)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetCheckLevelValue(statusEffectEffect.ContextVariable.CheckLevelValue);
					}
					if (statusEffectEffect.ContextVariable.Rule != ComparaisonOperator.LessThan)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetRule(statusEffectEffect.ContextVariable.Rule);
					}
					if (statusEffectEffect.ContextVariable.Value != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetValue(statusEffectEffect.ContextVariable.Value);
					}
					if (statusEffectEffect.ContextVariable.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetNumberOfItemsRule(statusEffectEffect.ContextVariable.NumberOfItemsRule);
					}
					if (statusEffectEffect.ContextVariable.NumberOfItemsValue != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetNumberOfItemsValue(statusEffectEffect.ContextVariable.NumberOfItemsValue);
					}
					if (statusEffectEffect.ContextVariable.MinutesValue != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetMinutesValue(statusEffectEffect.ContextVariable.MinutesValue);
					}
					if (statusEffectEffect.ContextVariable.TimeOfDayMinimum != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetTimeOfDayMinimum(statusEffectEffect.ContextVariable.TimeOfDayMinimum);
					}
					if (statusEffectEffect.ContextVariable.TimeOfDayMaximum != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetTimeOfDayMaximum(statusEffectEffect.ContextVariable.TimeOfDayMaximum);
					}
					if (statusEffectEffect.ContextVariable.MemoryType != MemoryLogType.Action)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetMemoryType(statusEffectEffect.ContextVariable.MemoryType);
					}
					if (statusEffectEffect.ContextVariable.Interval != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetInterval(statusEffectEffect.ContextVariable.Interval);
					}
					if (statusEffectEffect.ContextVariable.CheckInside)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetCheckInside(statusEffectEffect.ContextVariable.CheckInside);
					}
					if (statusEffectEffect.ContextVariable.TargettingSpecificItemTag)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetTargettingSpecificItemTag(statusEffectEffect.ContextVariable.TargettingSpecificItemTag);
					}
					if (statusEffectEffect.ContextVariable.CatalogueItem != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetCatalogueItem(statusEffectEffect.ContextVariable.CatalogueItem);
					}
					if (statusEffectEffect.ContextVariable.CatalogueItemTag != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetCatalogueItemTag(statusEffectEffect.ContextVariable.CatalogueItemTag);
					}
					if (statusEffectEffect.ContextVariable.TargettingSpecificItemSkin)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetTargettingSpecificItemSkin(statusEffectEffect.ContextVariable.TargettingSpecificItemSkin);
					}
					if (statusEffectEffect.ContextVariable.ItemSkin != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetItemSkin(statusEffectEffect.ContextVariable.ItemSkin);
					}
					if (statusEffectEffect.ContextVariable.TargettingSpecificItemSkinProperty)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetTargettingSpecificItemSkinProperty(statusEffectEffect.ContextVariable.TargettingSpecificItemSkinProperty);
					}
					if (statusEffectEffect.ContextVariable.SkinPropertyTag != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetSkinPropertyTag(statusEffectEffect.ContextVariable.SkinPropertyTag);
					}
					if (statusEffectEffect.ContextVariable.Price != 0)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetPrice(statusEffectEffect.ContextVariable.Price);
					}
					if (statusEffectEffect.ContextVariable.Equipment != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetEquipment(statusEffectEffect.ContextVariable.Equipment);
					}
					if (statusEffectEffect.ContextVariable.EquipmentTag != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetEquipmentTag(statusEffectEffect.ContextVariable.EquipmentTag);
					}
					if (statusEffectEffect.ContextVariable.NewspaperArticle != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetNewspaperArticle(statusEffectEffect.ContextVariable.NewspaperArticle);
					}
					if (statusEffectEffect.ContextVariable.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetNumberOfIssuesSinceLastPublished(statusEffectEffect.ContextVariable.NumberOfIssuesSinceLastPublished);
					}
					if (statusEffectEffect.ContextVariable.TimePeriodSinceInMinutes != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetTimePeriodSinceInMinutes(statusEffectEffect.ContextVariable.TimePeriodSinceInMinutes);
					}
					if (statusEffectEffect.ContextVariable.OnlyCheckActiveOccupations)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetOnlyCheckActiveOccupations(statusEffectEffect.ContextVariable.OnlyCheckActiveOccupations);
					}
					if (statusEffectEffect.ContextVariable.KnownInformation != 0)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetKnownInformation(statusEffectEffect.ContextVariable.KnownInformation);
					}
					if (statusEffectEffect.ContextVariable.Letter != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetLetter(statusEffectEffect.ContextVariable.Letter);
					}
					if (statusEffectEffect.ContextVariable.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetSocialActivityCharacterState(statusEffectEffect.ContextVariable.SocialActivityCharacterState);
					}
					if (statusEffectEffect.ContextVariable.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetSocialClusterCharacterStatus(statusEffectEffect.ContextVariable.SocialClusterCharacterStatus);
					}
					if (statusEffectEffect.ContextVariable.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetSocialClusterStatus(statusEffectEffect.ContextVariable.SocialClusterStatus);
					}
					if (statusEffectEffect.ContextVariable.Secret != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetSecret(statusEffectEffect.ContextVariable.Secret);
					}
					if (statusEffectEffect.ContextVariable.StatusEffect != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetStatusEffect(statusEffectEffect.ContextVariable.StatusEffect);
					}
					if (statusEffectEffect.ContextVariable.OutcomeType != OutcomeType.None)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetOutcomeType(statusEffectEffect.ContextVariable.OutcomeType);
					}
					if (statusEffectEffect.ContextVariable.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetItemTarget(statusEffectEffect.ContextVariable.ItemTarget);
					}
					if (statusEffectEffect.ContextVariable.Goal != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetGoal(statusEffectEffect.ContextVariable.Goal);
					}
					if (statusEffectEffect.ContextVariable.CheckForAnyCharacterInHousehold)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetCheckForAnyCharacterInHousehold(statusEffectEffect.ContextVariable.CheckForAnyCharacterInHousehold);
					}
					if (statusEffectEffect.ContextVariable.Score != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetScore(statusEffectEffect.ContextVariable.Score);
					}
					if (statusEffectEffect.ContextVariable.MaximumScoreValue != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetMaximumScoreValue(statusEffectEffect.ContextVariable.MaximumScoreValue);
					}
					if (statusEffectEffect.ContextVariable.CharacterRequirement != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetCharacterRequirement(statusEffectEffect.ContextVariable.CharacterRequirement);
					}
					if (statusEffectEffect.ContextVariable.ModelType != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetModelType(statusEffectEffect.ContextVariable.ModelType);
					}
					if (statusEffectEffect.ContextVariable.LocatorTag != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetLocatorTag(statusEffectEffect.ContextVariable.LocatorTag);
					}
					if (statusEffectEffect.ContextVariable.LifeStage != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetLifeStage(statusEffectEffect.ContextVariable.LifeStage);
					}
					if (statusEffectEffect.ContextVariable.EmotionToIgnore != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetEmotionToIgnore(statusEffectEffect.ContextVariable.EmotionToIgnore);
					}
					if (statusEffectEffect.ContextVariable.Days != ScheduleDaysOfWeek.None)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetDays(statusEffectEffect.ContextVariable.Days);
					}
					if (statusEffectEffect.ContextVariable.SuccessRateBaseLevel != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetSuccessRateBaseLevel(statusEffectEffect.ContextVariable.SuccessRateBaseLevel);
					}
					if (statusEffectEffect.ContextVariable.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetCharacterConversationRole(statusEffectEffect.ContextVariable.CharacterConversationRole);
					}
					if (statusEffectEffect.ContextVariable.ConversationTag != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetConversationTag(statusEffectEffect.ContextVariable.ConversationTag);
					}
					if (statusEffectEffect.ContextVariable.CheckOnlyIdleCharacters)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetCheckOnlyIdleCharacters(statusEffectEffect.ContextVariable.CheckOnlyIdleCharacters);
					}
					if (statusEffectEffect.ContextVariable.MustBeDifferentActions)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetMustBeDifferentActions(statusEffectEffect.ContextVariable.MustBeDifferentActions);
					}
					if (statusEffectEffect.ContextVariable.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetMultipleRequirementConditionType(statusEffectEffect.ContextVariable.MultipleRequirementConditionType);
					}
					if (statusEffectEffect.ContextVariable.RandomValueMinIsDynamic)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetRandomValueMinIsDynamic(statusEffectEffect.ContextVariable.RandomValueMinIsDynamic);
					}
					if (statusEffectEffect.ContextVariable.RandomValueMaxIsDynamic)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetRandomValueMaxIsDynamic(statusEffectEffect.ContextVariable.RandomValueMaxIsDynamic);
					}
					if (statusEffectEffect.ContextVariable.RandomValueMin != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetRandomValueMin(statusEffectEffect.ContextVariable.RandomValueMin);
					}
					if (statusEffectEffect.ContextVariable.RandomValueMax != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetRandomValueMax(statusEffectEffect.ContextVariable.RandomValueMax);
					}
					if (statusEffectEffect.ContextVariable.RandomValueWeighted)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetRandomValueWeighted(statusEffectEffect.ContextVariable.RandomValueWeighted);
					}
					if (statusEffectEffect.ContextVariable.RoundToInt)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetRoundToInt(statusEffectEffect.ContextVariable.RoundToInt);
					}
					if (statusEffectEffect.ContextVariable.TogetherCardMustSucceed)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetTogetherCardMustSucceed(statusEffectEffect.ContextVariable.TogetherCardMustSucceed);
					}
					if (statusEffectEffect.ContextVariable.SpecialLot != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetSpecialLot(statusEffectEffect.ContextVariable.SpecialLot);
					}
					if (statusEffectEffect.ContextVariable.Gender != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetGender(statusEffectEffect.ContextVariable.Gender);
					}
					if (statusEffectEffect.ContextVariable.CommunityBundle != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetCommunityBundle(statusEffectEffect.ContextVariable.CommunityBundle);
					}
					if (statusEffectEffect.ContextVariable.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetStorytellerBool(statusEffectEffect.ContextVariable.StorytellerBool);
					}
					if (statusEffectEffect.ContextVariable.Level != 0)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetLevel(statusEffectEffect.ContextVariable.Level);
					}
					if (statusEffectEffect.ContextVariable.DoNotUseForTargetting)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetDoNotUseForTargetting(statusEffectEffect.ContextVariable.DoNotUseForTargetting);
					}
					if (statusEffectEffect.ContextVariable.TownAutonomyRule != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetTownAutonomyRule(statusEffectEffect.ContextVariable.TownAutonomyRule);
					}
					if (statusEffectEffect.ContextVariable.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetTownAutonomyDestinationState(statusEffectEffect.ContextVariable.TownAutonomyDestinationState);
					}
					if (statusEffectEffect.ContextVariable.LotItemLayer != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetLotItemLayer(statusEffectEffect.ContextVariable.LotItemLayer);
					}
					if (statusEffectEffect.ContextVariable.FastTravelMethod != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetFastTravelMethod(statusEffectEffect.ContextVariable.FastTravelMethod);
					}
					if (statusEffectEffect.ContextVariable.ItemFinderRule != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetItemFinderRule(statusEffectEffect.ContextVariable.ItemFinderRule);
					}
					if (statusEffectEffect.ContextVariable.ItemSlotType != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetItemSlotType(statusEffectEffect.ContextVariable.ItemSlotType);
					}
					if (statusEffectEffect.ContextVariable.AllSlotMustBeAvailable)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetAllSlotMustBeAvailable(statusEffectEffect.ContextVariable.AllSlotMustBeAvailable);
					}
					if (statusEffectEffect.ContextVariable.CharacterGUID != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetCharacterGUID(statusEffectEffect.ContextVariable.CharacterGUID);
					}
					if (statusEffectEffect.ContextVariable.MustBeTrue)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetMustBeTrue(statusEffectEffect.ContextVariable.MustBeTrue);
					}
					if (statusEffectEffect.ContextVariable.ItemSpawnerGroup != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetItemSpawnerGroup(statusEffectEffect.ContextVariable.ItemSpawnerGroup);
					}
					if (statusEffectEffect.ContextVariable.FromCollection != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetFromCollection(statusEffectEffect.ContextVariable.FromCollection);
					}
					if (statusEffectEffect.ContextVariable.DistanceFromLot != 0f)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetDistanceFromLot(statusEffectEffect.ContextVariable.DistanceFromLot);
					}
					if (statusEffectEffect.ContextVariable.WithCurrentGroup)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetWithCurrentGroup(statusEffectEffect.ContextVariable.WithCurrentGroup);
					}
					if (statusEffectEffect.ContextVariable.WithAnyCharacter)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).ContextVariable.SetWithAnyCharacter(statusEffectEffect.ContextVariable.WithAnyCharacter);
					}
				}
				if (statusEffectEffect.Multiplier != 0f)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetMultiplier(statusEffectEffect.Multiplier);
				}
				if (statusEffectEffect.Value != 0f)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetValue(statusEffectEffect.Value);
				}
				if (statusEffectEffect.BodySliderToChange != 0L)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetBodySliderToChange(statusEffectEffect.BodySliderToChange);
				}
				if (statusEffectEffect.SliderRatioIncrementPerHour != 0f)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetSliderRatioIncrementPerHour(statusEffectEffect.SliderRatioIncrementPerHour);
				}
				if (statusEffectEffect.StateToAdd != 0L)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).SetStateToAdd(statusEffectEffect.StateToAdd);
				}
				if (statusEffectEffect.AffectedItems != null)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).AffectedItems_SetArraySize(statusEffectEffect.AffectedItems.Length);
					for (int j = 0; j < statusEffectEffect.AffectedItems.Length; j++)
					{
						UlongAndGuid ulongAndGuid = statusEffectEffect.AffectedItems[j];
						ulong gUID2 = ulongAndGuid.GUID;
						if (ulongAndGuid.GUID != 0L)
						{
							Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).AffectedItems_GetArrayElement(j, gUID2)
								.SetGUID(ulongAndGuid.GUID);
						}
						if (ulongAndGuid.Value != 0L)
						{
							Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).AffectedItems_GetArrayElement(j, gUID2)
								.SetValue(ulongAndGuid.Value);
						}
					}
				}
				if (statusEffectEffect.TagsToHide != null)
				{
					Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).TagsToHide_SetArraySize(statusEffectEffect.TagsToHide.Length);
					for (int k = 0; k < statusEffectEffect.TagsToHide.Length; k++)
					{
						UlongAndGuid ulongAndGuid2 = statusEffectEffect.TagsToHide[k];
						ulong gUID3 = ulongAndGuid2.GUID;
						if (ulongAndGuid2.GUID != 0L)
						{
							Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).TagsToHide_GetArrayElement(k, gUID3)
								.SetGUID(ulongAndGuid2.GUID);
						}
						if (ulongAndGuid2.Value != 0L)
						{
							Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).TagsToHide_GetArrayElement(k, gUID3)
								.SetValue(ulongAndGuid2.Value);
						}
					}
				}
				if (statusEffectEffect.CensoredRectangleOverlay != null)
				{
					if (statusEffectEffect.CensoredRectangleOverlay.UseDefaultCensoredRendering)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).CensoredRectangleOverlay.SetUseDefaultCensoredRendering(statusEffectEffect.CensoredRectangleOverlay.UseDefaultCensoredRendering);
					}
					if (statusEffectEffect.CensoredRectangleOverlay.RenderingEffect != 0L)
					{
						Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).Effects_GetArrayElement(i, gUID).CensoredRectangleOverlay.SetRenderingEffect(statusEffectEffect.CensoredRectangleOverlay.RenderingEffect);
					}
				}
			}
		}
		if (item.Stackable)
		{
			Settings.StatusEffectsSetterAPI.AllStatusEffects_GetArrayElement(num, newGUID).SetStackable(item.Stackable);
		}
	}
}
