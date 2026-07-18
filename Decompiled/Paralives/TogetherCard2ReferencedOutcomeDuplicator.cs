using Setting;

public class TogetherCard2ReferencedOutcomeDuplicator
{
	public static void Duplicate(TogetherCardReferencedOutcome item)
	{
		int num = Settings.Get<Together>().AllReferencedOutcomes.Length;
		Settings.Together2SetterAPI.AllReferencedOutcomes_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.OutcomesLogic == null)
		{
			return;
		}
		Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_SetArraySize(item.OutcomesLogic.Length);
		for (int i = 0; i < item.OutcomesLogic.Length; i++)
		{
			BrainLogicLine brainLogicLine = item.OutcomesLogic[i];
			ulong gUID = brainLogicLine.GUID;
			if (brainLogicLine.GUID != 0L)
			{
				Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).SetGUID(brainLogicLine.GUID);
			}
			if (brainLogicLine.LogicType != BrainLogicType.DO)
			{
				Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).SetLogicType(brainLogicLine.LogicType);
			}
			if (brainLogicLine.ContextRequirement != null)
			{
				Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_SetArraySize(brainLogicLine.ContextRequirement.Length);
				for (int j = 0; j < brainLogicLine.ContextRequirement.Length; j++)
				{
					ContextRequirement contextRequirement = brainLogicLine.ContextRequirement[j];
					ulong gUID2 = contextRequirement.GUID;
					if (contextRequirement.GUID != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetGUID(contextRequirement.GUID);
					}
					if (contextRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetType(contextRequirement.Type);
					}
					if (contextRequirement.IgnoringSelf)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetIgnoringSelf(contextRequirement.IgnoringSelf);
					}
					if (contextRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetOneSideOfPairMustBeInHousehold(contextRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement.RecentAction != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetRecentAction(contextRequirement.RecentAction);
					}
					if (contextRequirement.RelationshipLabel != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetRelationshipLabel(contextRequirement.RelationshipLabel);
					}
					if (contextRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetRelationshipLabelUseEquivalences(contextRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement.WithRelationshipLabel != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetWithRelationshipLabel(contextRequirement.WithRelationshipLabel);
					}
					if (contextRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetOtherCharacterMustBeInHousehold(contextRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetOtherCharacterMustNotBeInHousehold(contextRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement.Skill != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetSkill(contextRequirement.Skill);
					}
					if (contextRequirement.ItemSkinType != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetItemSkinType(contextRequirement.ItemSkinType);
					}
					if (contextRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetSkinSkillRequirementProperty(contextRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement.InteractionSkin != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetInteractionSkin(contextRequirement.InteractionSkin);
					}
					if (contextRequirement.IgnoreKnowledgeSkills)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetIgnoreKnowledgeSkills(contextRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement.WithLevelRequirement)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetWithLevelRequirement(contextRequirement.WithLevelRequirement);
					}
					if (contextRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetSkillLevelingRequirementRule(contextRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetSkillLevelingRequirementValue(contextRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement.Want != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetWant(contextRequirement.Want);
					}
					if (contextRequirement.Aura != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetAura(contextRequirement.Aura);
					}
					if (contextRequirement.Occupation != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetOccupation(contextRequirement.Occupation);
					}
					if (contextRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetOccupationType(contextRequirement.OccupationType);
					}
					if (contextRequirement.OccupationUnlockable != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetOccupationUnlockable(contextRequirement.OccupationUnlockable);
					}
					if (contextRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetIsUnlockableFromPresentOccupation(contextRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetOccupationFrom(contextRequirement.OccupationFrom);
					}
					if (contextRequirement.MinLevel != 0)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetMinLevel(contextRequirement.MinLevel);
					}
					if (contextRequirement.CompanyTag != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetCompanyTag(contextRequirement.CompanyTag);
					}
					if (contextRequirement.Company != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetCompany(contextRequirement.Company);
					}
					if (contextRequirement.Domain != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetDomain(contextRequirement.Domain);
					}
					if (contextRequirement.Interaction != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetInteraction(contextRequirement.Interaction);
					}
					if (contextRequirement.InteractionGroup != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetInteractionGroup(contextRequirement.InteractionGroup);
					}
					if (contextRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetInteractionGroupToIgnore(contextRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement.ItemState != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetItemState(contextRequirement.ItemState);
					}
					if (contextRequirement.PersonalityTrait != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetPersonalityTrait(contextRequirement.PersonalityTrait);
					}
					if (contextRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetOtherPersonalityTrait(contextRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetPersonalityTraitCategory(contextRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement.LotType != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetLotType(contextRequirement.LotType);
					}
					if (contextRequirement.IsLotTypeForbidden)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetIsLotTypeForbidden(contextRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement.Need != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetNeed(contextRequirement.Need);
					}
					if (contextRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetRandomSeedType(contextRequirement.RandomSeedType);
					}
					if (contextRequirement.ValueFrom != 0)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetValueFrom(contextRequirement.ValueFrom);
					}
					if (contextRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetNumberOfSkillsToHaveLeveled(contextRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement.Emotion != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetEmotion(contextRequirement.Emotion);
					}
					if (contextRequirement.PositiveEmotion)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetPositiveEmotion(contextRequirement.PositiveEmotion);
					}
					if (contextRequirement.BrainLogicGUID != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetBrainLogicGUID(contextRequirement.BrainLogicGUID);
					}
					if (contextRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetEmotionsInControl(contextRequirement.EmotionsInControl);
					}
					if (contextRequirement.BodySlider != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetBodySlider(contextRequirement.BodySlider);
					}
					if (contextRequirement.TogetherCard != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetTogetherCard(contextRequirement.TogetherCard);
					}
					if (contextRequirement.TogetherCardCategory != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetTogetherCardCategory(contextRequirement.TogetherCardCategory);
					}
					if (contextRequirement.CheckLevelValue)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetCheckLevelValue(contextRequirement.CheckLevelValue);
					}
					if (contextRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetRule(contextRequirement.Rule);
					}
					if (contextRequirement.Value != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetValue(contextRequirement.Value);
					}
					if (contextRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetNumberOfItemsRule(contextRequirement.NumberOfItemsRule);
					}
					if (contextRequirement.NumberOfItemsValue != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetNumberOfItemsValue(contextRequirement.NumberOfItemsValue);
					}
					if (contextRequirement.MinutesValue != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetMinutesValue(contextRequirement.MinutesValue);
					}
					if (contextRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetTimeOfDayMinimum(contextRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetTimeOfDayMaximum(contextRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetMemoryType(contextRequirement.MemoryType);
					}
					if (contextRequirement.Interval != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetInterval(contextRequirement.Interval);
					}
					if (contextRequirement.CheckInside)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetCheckInside(contextRequirement.CheckInside);
					}
					if (contextRequirement.TargettingSpecificItemTag)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetTargettingSpecificItemTag(contextRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement.CatalogueItem != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetCatalogueItem(contextRequirement.CatalogueItem);
					}
					if (contextRequirement.CatalogueItemTag != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetCatalogueItemTag(contextRequirement.CatalogueItemTag);
					}
					if (contextRequirement.TargettingSpecificItemSkin)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetTargettingSpecificItemSkin(contextRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement.ItemSkin != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetItemSkin(contextRequirement.ItemSkin);
					}
					if (contextRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetTargettingSpecificItemSkinProperty(contextRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement.SkinPropertyTag != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetSkinPropertyTag(contextRequirement.SkinPropertyTag);
					}
					if (contextRequirement.Price != 0)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetPrice(contextRequirement.Price);
					}
					if (contextRequirement.Equipment != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetEquipment(contextRequirement.Equipment);
					}
					if (contextRequirement.EquipmentTag != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetEquipmentTag(contextRequirement.EquipmentTag);
					}
					if (contextRequirement.NewspaperArticle != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetNewspaperArticle(contextRequirement.NewspaperArticle);
					}
					if (contextRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetNumberOfIssuesSinceLastPublished(contextRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetTimePeriodSinceInMinutes(contextRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement.OnlyCheckActiveOccupations)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetOnlyCheckActiveOccupations(contextRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement.KnownInformation != 0)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetKnownInformation(contextRequirement.KnownInformation);
					}
					if (contextRequirement.Letter != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetLetter(contextRequirement.Letter);
					}
					if (contextRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetSocialActivityCharacterState(contextRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetSocialClusterCharacterStatus(contextRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetSocialClusterStatus(contextRequirement.SocialClusterStatus);
					}
					if (contextRequirement.Secret != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetSecret(contextRequirement.Secret);
					}
					if (contextRequirement.StatusEffect != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetStatusEffect(contextRequirement.StatusEffect);
					}
					if (contextRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetOutcomeType(contextRequirement.OutcomeType);
					}
					if (contextRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetItemTarget(contextRequirement.ItemTarget);
					}
					if (contextRequirement.Goal != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetGoal(contextRequirement.Goal);
					}
					if (contextRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetCheckForAnyCharacterInHousehold(contextRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement.Score != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetScore(contextRequirement.Score);
					}
					if (contextRequirement.MaximumScoreValue != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetMaximumScoreValue(contextRequirement.MaximumScoreValue);
					}
					if (contextRequirement.CharacterRequirement != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetCharacterRequirement(contextRequirement.CharacterRequirement);
					}
					if (contextRequirement.ModelType != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetModelType(contextRequirement.ModelType);
					}
					if (contextRequirement.LocatorTag != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetLocatorTag(contextRequirement.LocatorTag);
					}
					if (contextRequirement.LifeStage != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetLifeStage(contextRequirement.LifeStage);
					}
					if (contextRequirement.EmotionToIgnore != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetEmotionToIgnore(contextRequirement.EmotionToIgnore);
					}
					if (contextRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetDays(contextRequirement.Days);
					}
					if (contextRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetSuccessRateBaseLevel(contextRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetCharacterConversationRole(contextRequirement.CharacterConversationRole);
					}
					if (contextRequirement.ConversationTag != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetConversationTag(contextRequirement.ConversationTag);
					}
					if (contextRequirement.CheckOnlyIdleCharacters)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetCheckOnlyIdleCharacters(contextRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement.MustBeDifferentActions)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetMustBeDifferentActions(contextRequirement.MustBeDifferentActions);
					}
					if (contextRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetMultipleRequirementConditionType(contextRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement.RandomValueMinIsDynamic)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetRandomValueMinIsDynamic(contextRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement.RandomValueMaxIsDynamic)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement.RandomValueMin != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetRandomValueMin(contextRequirement.RandomValueMin);
					}
					if (contextRequirement.RandomValueMax != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetRandomValueMax(contextRequirement.RandomValueMax);
					}
					if (contextRequirement.RandomValueWeighted)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetRandomValueWeighted(contextRequirement.RandomValueWeighted);
					}
					if (contextRequirement.RoundToInt)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetRoundToInt(contextRequirement.RoundToInt);
					}
					if (contextRequirement.TogetherCardMustSucceed)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetTogetherCardMustSucceed(contextRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement.SpecialLot != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetSpecialLot(contextRequirement.SpecialLot);
					}
					if (contextRequirement.Gender != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetGender(contextRequirement.Gender);
					}
					if (contextRequirement.CommunityBundle != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetCommunityBundle(contextRequirement.CommunityBundle);
					}
					if (contextRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetStorytellerBool(contextRequirement.StorytellerBool);
					}
					if (contextRequirement.Level != 0)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetLevel(contextRequirement.Level);
					}
					if (contextRequirement.DoNotUseForTargetting)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetDoNotUseForTargetting(contextRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement.TownAutonomyRule != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetTownAutonomyRule(contextRequirement.TownAutonomyRule);
					}
					if (contextRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetTownAutonomyDestinationState(contextRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement.LotItemLayer != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetLotItemLayer(contextRequirement.LotItemLayer);
					}
					if (contextRequirement.FastTravelMethod != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetFastTravelMethod(contextRequirement.FastTravelMethod);
					}
					if (contextRequirement.ItemFinderRule != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetItemFinderRule(contextRequirement.ItemFinderRule);
					}
					if (contextRequirement.ItemSlotType != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetItemSlotType(contextRequirement.ItemSlotType);
					}
					if (contextRequirement.AllSlotMustBeAvailable)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetAllSlotMustBeAvailable(contextRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement.CharacterGUID != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetCharacterGUID(contextRequirement.CharacterGUID);
					}
					if (contextRequirement.MustBeTrue)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetMustBeTrue(contextRequirement.MustBeTrue);
					}
					if (contextRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetItemSpawnerGroup(contextRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement.FromCollection != 0L)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetFromCollection(contextRequirement.FromCollection);
					}
					if (contextRequirement.DistanceFromLot != 0f)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetDistanceFromLot(contextRequirement.DistanceFromLot);
					}
					if (contextRequirement.WithCurrentGroup)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetWithCurrentGroup(contextRequirement.WithCurrentGroup);
					}
					if (contextRequirement.WithAnyCharacter)
					{
						Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).ContextRequirement_GetArrayElement(j, gUID2)
							.SetWithAnyCharacter(contextRequirement.WithAnyCharacter);
					}
				}
			}
			if (brainLogicLine.ContextRequirementEvaluation != ConditionEvaluation.All)
			{
				Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).SetContextRequirementEvaluation(brainLogicLine.ContextRequirementEvaluation);
			}
			if (brainLogicLine.Outcome != null)
			{
				if (brainLogicLine.Outcome.GUID != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetGUID(brainLogicLine.Outcome.GUID);
				}
				if (brainLogicLine.Outcome.Type != OutcomeType.None)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetType(brainLogicLine.Outcome.Type);
				}
				if (brainLogicLine.Outcome.Timing != ActionTiming.Start)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetTiming(brainLogicLine.Outcome.Timing);
				}
				if (brainLogicLine.Outcome.Skill != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSkill(brainLogicLine.Outcome.Skill);
				}
				if (brainLogicLine.Outcome.SkillLevelToSet != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSkillLevelToSet(brainLogicLine.Outcome.SkillLevelToSet);
				}
				if (brainLogicLine.Outcome.SkillExperienceGained != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSkillExperienceGained(brainLogicLine.Outcome.SkillExperienceGained);
				}
				if (brainLogicLine.Outcome.AmongSkillsAlreadyPractised)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetAmongSkillsAlreadyPractised(brainLogicLine.Outcome.AmongSkillsAlreadyPractised);
				}
				if (brainLogicLine.Outcome.AmongSkillsUsefulForOccupation)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetAmongSkillsUsefulForOccupation(brainLogicLine.Outcome.AmongSkillsUsefulForOccupation);
				}
				if (brainLogicLine.Outcome.AmongSkillsWorkedOnToday)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetAmongSkillsWorkedOnToday(brainLogicLine.Outcome.AmongSkillsWorkedOnToday);
				}
				if (brainLogicLine.Outcome.PreventSkillLevelUp)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetPreventSkillLevelUp(brainLogicLine.Outcome.PreventSkillLevelUp);
				}
				if (brainLogicLine.Outcome.MessageToCall != null)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetMessageToCall(brainLogicLine.Outcome.MessageToCall);
				}
				if (brainLogicLine.Outcome.CheatToCall != null)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCheatToCall(brainLogicLine.Outcome.CheatToCall);
				}
				if (brainLogicLine.Outcome.LabelToAffect != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetLabelToAffect(brainLogicLine.Outcome.LabelToAffect);
				}
				if (brainLogicLine.Outcome.LabelToImprove != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetLabelToImprove(brainLogicLine.Outcome.LabelToImprove);
				}
				if (brainLogicLine.Outcome.InformationToGet != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetInformationToGet(brainLogicLine.Outcome.InformationToGet);
				}
				if (brainLogicLine.Outcome.Occupation != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetOccupation(brainLogicLine.Outcome.Occupation);
				}
				if (brainLogicLine.Outcome.TargetsSpecificCharacter)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetTargetsSpecificCharacter(brainLogicLine.Outcome.TargetsSpecificCharacter);
				}
				if (brainLogicLine.Outcome.CharacterIndex != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCharacterIndex(brainLogicLine.Outcome.CharacterIndex);
				}
				if (brainLogicLine.Outcome.BillableElement != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetBillableElement(brainLogicLine.Outcome.BillableElement);
				}
				if (brainLogicLine.Outcome.UsageAmount != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetUsageAmount(brainLogicLine.Outcome.UsageAmount);
				}
				if (brainLogicLine.Outcome.MoneyAmount != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetMoneyAmount(brainLogicLine.Outcome.MoneyAmount);
				}
				if (brainLogicLine.Outcome.SkinMoneyProperty != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSkinMoneyProperty(brainLogicLine.Outcome.SkinMoneyProperty);
				}
				if (brainLogicLine.Outcome.StanceChangeValue != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetStanceChangeValue(brainLogicLine.Outcome.StanceChangeValue);
				}
				if (brainLogicLine.Outcome.UsesStaticSuccessRate)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetUsesStaticSuccessRate(brainLogicLine.Outcome.UsesStaticSuccessRate);
				}
				if (brainLogicLine.Outcome.IgnoreGlobalModifiers)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetIgnoreGlobalModifiers(brainLogicLine.Outcome.IgnoreGlobalModifiers);
				}
				if (brainLogicLine.Outcome.SuccessRateBaseLevel != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSuccessRateBaseLevel(brainLogicLine.Outcome.SuccessRateBaseLevel);
				}
				if (brainLogicLine.Outcome.SuccessRate != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSuccessRate(brainLogicLine.Outcome.SuccessRate);
				}
				if (brainLogicLine.Outcome.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetRandomSeedType(brainLogicLine.Outcome.RandomSeedType);
				}
				if (brainLogicLine.Outcome.InteractionSkinGUID != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetInteractionSkinGUID(brainLogicLine.Outcome.InteractionSkinGUID);
				}
				if (brainLogicLine.Outcome.Notification != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetNotification(brainLogicLine.Outcome.Notification);
				}
				if (brainLogicLine.Outcome.IgnoreNonHouseholdCharacters)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetIgnoreNonHouseholdCharacters(brainLogicLine.Outcome.IgnoreNonHouseholdCharacters);
				}
				if (brainLogicLine.Outcome.NotificationNoMoreSkins != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetNotificationNoMoreSkins(brainLogicLine.Outcome.NotificationNoMoreSkins);
				}
				if (brainLogicLine.Outcome.NotificationAlreadyKnown != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetNotificationAlreadyKnown(brainLogicLine.Outcome.NotificationAlreadyKnown);
				}
				if (brainLogicLine.Outcome.PrefabGUID != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetPrefabGUID(brainLogicLine.Outcome.PrefabGUID);
				}
				if (brainLogicLine.Outcome.CatalogueItemGUID != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCatalogueItemGUID(brainLogicLine.Outcome.CatalogueItemGUID);
				}
				if (brainLogicLine.Outcome.DoNotAttemptToAddDataItem)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetDoNotAttemptToAddDataItem(brainLogicLine.Outcome.DoNotAttemptToAddDataItem);
				}
				if (brainLogicLine.Outcome.ShowNotification)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetShowNotification(brainLogicLine.Outcome.ShowNotification);
				}
				if (brainLogicLine.Outcome.CatalogueItemSkinnedByTag != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCatalogueItemSkinnedByTag(brainLogicLine.Outcome.CatalogueItemSkinnedByTag);
				}
				if (brainLogicLine.Outcome.CatalogueItemSkinnedByTagHasSteps)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCatalogueItemSkinnedByTagHasSteps(brainLogicLine.Outcome.CatalogueItemSkinnedByTagHasSteps);
				}
				if (brainLogicLine.Outcome.CatalogueItemSkinnedByTagStepState != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCatalogueItemSkinnedByTagStepState(brainLogicLine.Outcome.CatalogueItemSkinnedByTagStepState);
				}
				if (brainLogicLine.Outcome.CatalogueItemFurtherSkinned)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCatalogueItemFurtherSkinned(brainLogicLine.Outcome.CatalogueItemFurtherSkinned);
				}
				if (brainLogicLine.Outcome.CatalogueItemFurtherSkinnedByTagStepState != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCatalogueItemFurtherSkinnedByTagStepState(brainLogicLine.Outcome.CatalogueItemFurtherSkinnedByTagStepState);
				}
				if (brainLogicLine.Outcome.CatalogueItemTag != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCatalogueItemTag(brainLogicLine.Outcome.CatalogueItemTag);
				}
				if (brainLogicLine.Outcome.CopyItemStates)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCopyItemStates(brainLogicLine.Outcome.CopyItemStates);
				}
				if (brainLogicLine.Outcome.WholeNumberOnly)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetWholeNumberOnly(brainLogicLine.Outcome.WholeNumberOnly);
				}
				if (brainLogicLine.Outcome.CollectibleElement != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCollectibleElement(brainLogicLine.Outcome.CollectibleElement);
				}
				if (brainLogicLine.Outcome.ItemLocatorTagGUID != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetItemLocatorTagGUID(brainLogicLine.Outcome.ItemLocatorTagGUID);
				}
				if (brainLogicLine.Outcome.Want != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetWant(brainLogicLine.Outcome.Want);
				}
				if (brainLogicLine.Outcome.WantIgnoresLimit)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetWantIgnoresLimit(brainLogicLine.Outcome.WantIgnoresLimit);
				}
				if (brainLogicLine.Outcome.IsGenericEmotion)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetIsGenericEmotion(brainLogicLine.Outcome.IsGenericEmotion);
				}
				if (brainLogicLine.Outcome.Emotion != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetEmotion(brainLogicLine.Outcome.Emotion);
				}
				if (brainLogicLine.Outcome.ExperienceToLevelUpPercentage != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetExperienceToLevelUpPercentage(brainLogicLine.Outcome.ExperienceToLevelUpPercentage);
				}
				if (brainLogicLine.Outcome.IsSkillRangeValues)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetIsSkillRangeValues(brainLogicLine.Outcome.IsSkillRangeValues);
				}
				if (brainLogicLine.Outcome.SkillLevelRule != ComparaisonOperator.LessThan)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSkillLevelRule(brainLogicLine.Outcome.SkillLevelRule);
				}
				if (brainLogicLine.Outcome.SkillLevelValue != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSkillLevelValue(brainLogicLine.Outcome.SkillLevelValue);
				}
				if (brainLogicLine.Outcome.StartSkillLevelValue != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetStartSkillLevelValue(brainLogicLine.Outcome.StartSkillLevelValue);
				}
				if (brainLogicLine.Outcome.EndSkillLevelValue != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetEndSkillLevelValue(brainLogicLine.Outcome.EndSkillLevelValue);
				}
				if (brainLogicLine.Outcome.EmotionType != EmotionsInControl.None)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetEmotionType(brainLogicLine.Outcome.EmotionType);
				}
				if (brainLogicLine.Outcome.ConsumeEmotionHasRules)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetConsumeEmotionHasRules(brainLogicLine.Outcome.ConsumeEmotionHasRules);
				}
				if (brainLogicLine.Outcome.ConsumeEmotionRule != ComparaisonOperator.LessThan)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetConsumeEmotionRule(brainLogicLine.Outcome.ConsumeEmotionRule);
				}
				if (brainLogicLine.Outcome.ConsumeEmotionRuleValue != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetConsumeEmotionRuleValue(brainLogicLine.Outcome.ConsumeEmotionRuleValue);
				}
				if (brainLogicLine.Outcome.Secret != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSecret(brainLogicLine.Outcome.Secret);
				}
				if (brainLogicLine.Outcome.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetAffectedOccupation(brainLogicLine.Outcome.AffectedOccupation);
				}
				if (brainLogicLine.Outcome.Company != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCompany(brainLogicLine.Outcome.Company);
				}
				if (brainLogicLine.Outcome.Unlockable != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetUnlockable(brainLogicLine.Outcome.Unlockable);
				}
				if (brainLogicLine.Outcome.NumberOfVacationDays != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetNumberOfVacationDays(brainLogicLine.Outcome.NumberOfVacationDays);
				}
				if (brainLogicLine.Outcome.StayInCurrentInteraction)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetStayInCurrentInteraction(brainLogicLine.Outcome.StayInCurrentInteraction);
				}
				if (brainLogicLine.Outcome.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetItemTarget(brainLogicLine.Outcome.ItemTarget);
				}
				if (brainLogicLine.Outcome.GiveMoney)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetGiveMoney(brainLogicLine.Outcome.GiveMoney);
				}
				if (brainLogicLine.Outcome.BodyLocatorGUID != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetBodyLocatorGUID(brainLogicLine.Outcome.BodyLocatorGUID);
				}
				if (brainLogicLine.Outcome.MakeTakenItemCreatedItem)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetMakeTakenItemCreatedItem(brainLogicLine.Outcome.MakeTakenItemCreatedItem);
				}
				if (brainLogicLine.Outcome.InjectSkinFromItemIntoInteraction)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetInjectSkinFromItemIntoInteraction(brainLogicLine.Outcome.InjectSkinFromItemIntoInteraction);
				}
				if (brainLogicLine.Outcome.MakeItemPlacedOnClickedItem)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetMakeItemPlacedOnClickedItem(brainLogicLine.Outcome.MakeItemPlacedOnClickedItem);
				}
				if (brainLogicLine.Outcome.InjectSkinnedSkin)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetInjectSkinnedSkin(brainLogicLine.Outcome.InjectSkinnedSkin);
				}
				if (brainLogicLine.Outcome.SkinPropertyTagToGrabSkinFrom != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSkinPropertyTagToGrabSkinFrom(brainLogicLine.Outcome.SkinPropertyTagToGrabSkinFrom);
				}
				if (brainLogicLine.Outcome.Duration != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetDuration(brainLogicLine.Outcome.Duration);
				}
				if (brainLogicLine.Outcome.PullCovers)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetPullCovers(brainLogicLine.Outcome.PullCovers);
				}
				if (brainLogicLine.Outcome.RemoveFromDeformation)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetRemoveFromDeformation(brainLogicLine.Outcome.RemoveFromDeformation);
				}
				if (brainLogicLine.Outcome.ItemDirtinessLogic != ActionTiming.Start)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetItemDirtinessLogic(brainLogicLine.Outcome.ItemDirtinessLogic);
				}
				if (brainLogicLine.Outcome.SkinToInject != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSkinToInject(brainLogicLine.Outcome.SkinToInject);
				}
				if (brainLogicLine.Outcome.ItemSkinType != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetItemSkinType(brainLogicLine.Outcome.ItemSkinType);
				}
				if (brainLogicLine.Outcome.SkinSkillRequirementProperty != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSkinSkillRequirementProperty(brainLogicLine.Outcome.SkinSkillRequirementProperty);
				}
				if (brainLogicLine.Outcome.AudioContainerSkinTag != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetAudioContainerSkinTag(brainLogicLine.Outcome.AudioContainerSkinTag);
				}
				if (brainLogicLine.Outcome.Equipment != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetEquipment(brainLogicLine.Outcome.Equipment);
				}
				if (brainLogicLine.Outcome.NeedToAffect != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetNeedToAffect(brainLogicLine.Outcome.NeedToAffect);
				}
				if (brainLogicLine.Outcome.StatusEffectGUID != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetStatusEffectGUID(brainLogicLine.Outcome.StatusEffectGUID);
				}
				if (brainLogicLine.Outcome.StatusEffectHasOverrideDuration)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetStatusEffectHasOverrideDuration(brainLogicLine.Outcome.StatusEffectHasOverrideDuration);
				}
				if (brainLogicLine.Outcome.StatusEffectOverrideDuration != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetStatusEffectOverrideDuration(brainLogicLine.Outcome.StatusEffectOverrideDuration);
				}
				if (brainLogicLine.Outcome.ShowStatusEffectAdded)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetShowStatusEffectAdded(brainLogicLine.Outcome.ShowStatusEffectAdded);
				}
				if (brainLogicLine.Outcome.PersonalityExperienceGained != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetPersonalityExperienceGained(brainLogicLine.Outcome.PersonalityExperienceGained);
				}
				if (brainLogicLine.Outcome.BasedOnVariable)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetBasedOnVariable(brainLogicLine.Outcome.BasedOnVariable);
				}
				if (brainLogicLine.Outcome.Multiplier != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetMultiplier(brainLogicLine.Outcome.Multiplier);
				}
				if (brainLogicLine.Outcome.NeedDecayValue != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetNeedDecayValue(brainLogicLine.Outcome.NeedDecayValue);
				}
				if (brainLogicLine.Outcome.NeedReliefValue != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetNeedReliefValue(brainLogicLine.Outcome.NeedReliefValue);
				}
				if (brainLogicLine.Outcome.NeedValue != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetNeedValue(brainLogicLine.Outcome.NeedValue);
				}
				if (brainLogicLine.Outcome.SkillPercentageValueToLevelUp != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSkillPercentageValueToLevelUp(brainLogicLine.Outcome.SkillPercentageValueToLevelUp);
				}
				if (brainLogicLine.Outcome.FloatingTextProfile != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetFloatingTextProfile(brainLogicLine.Outcome.FloatingTextProfile);
				}
				if (brainLogicLine.Outcome.FloatingTextTranslationKey != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetFloatingTextTranslationKey(brainLogicLine.Outcome.FloatingTextTranslationKey);
				}
				if (brainLogicLine.Outcome.NumberOfPoints != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetNumberOfPoints(brainLogicLine.Outcome.NumberOfPoints);
				}
				if (brainLogicLine.Outcome.Domain != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetDomain(brainLogicLine.Outcome.Domain);
				}
				if (brainLogicLine.Outcome.Increment != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetIncrement(brainLogicLine.Outcome.Increment);
				}
				if (brainLogicLine.Outcome.UnlockableValue != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetUnlockableValue(brainLogicLine.Outcome.UnlockableValue);
				}
				if (brainLogicLine.Outcome.MakeTargetMainCharacter)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetMakeTargetMainCharacter(brainLogicLine.Outcome.MakeTargetMainCharacter);
				}
				if (brainLogicLine.Outcome.IgnoringSelf)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetIgnoringSelf(brainLogicLine.Outcome.IgnoringSelf);
				}
				if (brainLogicLine.Outcome.MinutesValue != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetMinutesValue(brainLogicLine.Outcome.MinutesValue);
				}
				if (brainLogicLine.Outcome.AngleOffset != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetAngleOffset(brainLogicLine.Outcome.AngleOffset);
				}
				if (brainLogicLine.Outcome.SpecialLot != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSpecialLot(brainLogicLine.Outcome.SpecialLot);
				}
				if (brainLogicLine.Outcome.ScrollingEnvironmentSquence != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetScrollingEnvironmentSquence(brainLogicLine.Outcome.ScrollingEnvironmentSquence);
				}
				if (brainLogicLine.Outcome.AchievementToTrigger != null)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetAchievementToTrigger(brainLogicLine.Outcome.AchievementToTrigger);
				}
				if (brainLogicLine.Outcome.Name != null)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetName(brainLogicLine.Outcome.Name);
				}
				if (brainLogicLine.Outcome.NormalizedPosition != 0f)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetNormalizedPosition(brainLogicLine.Outcome.NormalizedPosition);
				}
				if (brainLogicLine.Outcome.Storyboard != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetStoryboard(brainLogicLine.Outcome.Storyboard);
				}
				if (brainLogicLine.Outcome.OutfitType != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetOutfitType(brainLogicLine.Outcome.OutfitType);
				}
				if (brainLogicLine.Outcome.SpecificOutfit != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetSpecificOutfit(brainLogicLine.Outcome.SpecificOutfit);
				}
				if (brainLogicLine.Outcome.LimitedCharacterCreatorAccess != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetLimitedCharacterCreatorAccess(brainLogicLine.Outcome.LimitedCharacterCreatorAccess);
				}
				if (brainLogicLine.Outcome.Value != 0)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetValue(brainLogicLine.Outcome.Value);
				}
				if (brainLogicLine.Outcome.CalendarEvent != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCalendarEvent(brainLogicLine.Outcome.CalendarEvent);
				}
				if (brainLogicLine.Outcome.Goal != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetGoal(brainLogicLine.Outcome.Goal);
				}
				if (brainLogicLine.Outcome.Letter != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetLetter(brainLogicLine.Outcome.Letter);
				}
				if (brainLogicLine.Outcome.Aura != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetAura(brainLogicLine.Outcome.Aura);
				}
				if (brainLogicLine.Outcome.AlsoUpdateInteraction)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetAlsoUpdateInteraction(brainLogicLine.Outcome.AlsoUpdateInteraction);
				}
				if (brainLogicLine.Outcome.ItemPlacementSlotsTypeGUID != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetItemPlacementSlotsTypeGUID(brainLogicLine.Outcome.ItemPlacementSlotsTypeGUID);
				}
				if (brainLogicLine.Outcome.PlaceItemOnTargetedItemPlacementSlot)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetPlaceItemOnTargetedItemPlacementSlot(brainLogicLine.Outcome.PlaceItemOnTargetedItemPlacementSlot);
				}
				if (brainLogicLine.Outcome.PageToOpen != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetPageToOpen(brainLogicLine.Outcome.PageToOpen);
				}
				if (brainLogicLine.Outcome.AudioContainer != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetAudioContainer(brainLogicLine.Outcome.AudioContainer);
				}
				if (brainLogicLine.Outcome.TownAutonomyRule != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetTownAutonomyRule(brainLogicLine.Outcome.TownAutonomyRule);
				}
				if (brainLogicLine.Outcome.NotificationOnUserSelectedCharacter != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetNotificationOnUserSelectedCharacter(brainLogicLine.Outcome.NotificationOnUserSelectedCharacter);
				}
				if (brainLogicLine.Outcome.DropOnFloor)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetDropOnFloor(brainLogicLine.Outcome.DropOnFloor);
				}
				if (brainLogicLine.Outcome.FastTravelMethod != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetFastTravelMethod(brainLogicLine.Outcome.FastTravelMethod);
				}
				if (brainLogicLine.Outcome.LotTypeToZoom != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetLotTypeToZoom(brainLogicLine.Outcome.LotTypeToZoom);
				}
				if (brainLogicLine.Outcome.CompanyLotToZoom != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCompanyLotToZoom(brainLogicLine.Outcome.CompanyLotToZoom);
				}
				if (brainLogicLine.Outcome.LotGUIDToZoom != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetLotGUIDToZoom(brainLogicLine.Outcome.LotGUIDToZoom);
				}
				if (brainLogicLine.Outcome.CameraShakeProfile != 0L)
				{
					Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).Outcome.SetCameraShakeProfile(brainLogicLine.Outcome.CameraShakeProfile);
				}
			}
			if (brainLogicLine.SeedType != PickSeedType.DailyFixedCharacterBasedSeed)
			{
				Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).SetSeedType(brainLogicLine.SeedType);
			}
			if (brainLogicLine.PickAmount != 0)
			{
				Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).SetPickAmount(brainLogicLine.PickAmount);
			}
			if (brainLogicLine.Indentation != 0)
			{
				Settings.Together2SetterAPI.AllReferencedOutcomes_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(i, gUID).SetIndentation(brainLogicLine.Indentation);
			}
		}
	}
}
