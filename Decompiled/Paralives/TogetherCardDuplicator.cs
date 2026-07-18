using Setting;

public class TogetherCardDuplicator
{
	public static void Duplicate(TogetherCard item)
	{
		int num = Settings.Get<Together>().AllTogetherCards.Length;
		Settings.Together2SetterAPI.AllTogetherCards_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.CardType != TogetherCardType.Character)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetCardType(item.CardType);
		}
		if (item.VariantOfCard != 0L)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetVariantOfCard(item.VariantOfCard);
		}
		if (item.RequirementsForPickingThisCard != null)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_SetArraySize(item.RequirementsForPickingThisCard.Length);
			for (int i = 0; i < item.RequirementsForPickingThisCard.Length; i++)
			{
				ContextRequirement contextRequirement = item.RequirementsForPickingThisCard[i];
				ulong gUID = contextRequirement.GUID;
				if (contextRequirement.GUID != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetGUID(contextRequirement.GUID);
				}
				if (contextRequirement.Type != ContextRequirementType.Undefined)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetType(contextRequirement.Type);
				}
				if (contextRequirement.MultipleRequirements != null)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_SetArraySize(contextRequirement.MultipleRequirements.Length);
					for (int j = 0; j < contextRequirement.MultipleRequirements.Length; j++)
					{
						ContextRequirement contextRequirement2 = contextRequirement.MultipleRequirements[j];
						ulong gUID2 = contextRequirement2.GUID;
						if (contextRequirement2.GUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetGUID(contextRequirement2.GUID);
						}
						if (contextRequirement2.Type != ContextRequirementType.Undefined)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetType(contextRequirement2.Type);
						}
						if (contextRequirement2.IgnoringSelf)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetIgnoringSelf(contextRequirement2.IgnoringSelf);
						}
						if (contextRequirement2.OneSideOfPairMustBeInHousehold)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement2.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement2.RecentAction != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetRecentAction(contextRequirement2.RecentAction);
						}
						if (contextRequirement2.RelationshipLabel != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetRelationshipLabel(contextRequirement2.RelationshipLabel);
						}
						if (contextRequirement2.RelationshipLabelUseEquivalences)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetRelationshipLabelUseEquivalences(contextRequirement2.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement2.WithRelationshipLabel != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetWithRelationshipLabel(contextRequirement2.WithRelationshipLabel);
						}
						if (contextRequirement2.OtherCharacterMustBeInHousehold)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetOtherCharacterMustBeInHousehold(contextRequirement2.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement2.OtherCharacterMustNotBeInHousehold)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement2.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement2.Skill != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetSkill(contextRequirement2.Skill);
						}
						if (contextRequirement2.ItemSkinType != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetItemSkinType(contextRequirement2.ItemSkinType);
						}
						if (contextRequirement2.SkinSkillRequirementProperty != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetSkinSkillRequirementProperty(contextRequirement2.SkinSkillRequirementProperty);
						}
						if (contextRequirement2.InteractionSkin != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetInteractionSkin(contextRequirement2.InteractionSkin);
						}
						if (contextRequirement2.IgnoreKnowledgeSkills)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetIgnoreKnowledgeSkills(contextRequirement2.IgnoreKnowledgeSkills);
						}
						if (contextRequirement2.WithLevelRequirement)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetWithLevelRequirement(contextRequirement2.WithLevelRequirement);
						}
						if (contextRequirement2.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetSkillLevelingRequirementRule(contextRequirement2.SkillLevelingRequirementRule);
						}
						if (contextRequirement2.SkillLevelingRequirementValue != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetSkillLevelingRequirementValue(contextRequirement2.SkillLevelingRequirementValue);
						}
						if (contextRequirement2.Want != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetWant(contextRequirement2.Want);
						}
						if (contextRequirement2.Aura != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetAura(contextRequirement2.Aura);
						}
						if (contextRequirement2.Occupation != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetOccupation(contextRequirement2.Occupation);
						}
						if (contextRequirement2.OccupationType != SchoolJobTypes.Job)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetOccupationType(contextRequirement2.OccupationType);
						}
						if (contextRequirement2.OccupationUnlockable != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetOccupationUnlockable(contextRequirement2.OccupationUnlockable);
						}
						if (contextRequirement2.IsUnlockableFromPresentOccupation)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetIsUnlockableFromPresentOccupation(contextRequirement2.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement2.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetOccupationFrom(contextRequirement2.OccupationFrom);
						}
						if (contextRequirement2.MinLevel != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetMinLevel(contextRequirement2.MinLevel);
						}
						if (contextRequirement2.CompanyTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetCompanyTag(contextRequirement2.CompanyTag);
						}
						if (contextRequirement2.Company != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetCompany(contextRequirement2.Company);
						}
						if (contextRequirement2.Domain != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetDomain(contextRequirement2.Domain);
						}
						if (contextRequirement2.Interaction != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetInteraction(contextRequirement2.Interaction);
						}
						if (contextRequirement2.InteractionGroup != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetInteractionGroup(contextRequirement2.InteractionGroup);
						}
						if (contextRequirement2.InteractionGroupToIgnore != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetInteractionGroupToIgnore(contextRequirement2.InteractionGroupToIgnore);
						}
						if (contextRequirement2.ItemState != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetItemState(contextRequirement2.ItemState);
						}
						if (contextRequirement2.PersonalityTrait != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetPersonalityTrait(contextRequirement2.PersonalityTrait);
						}
						if (contextRequirement2.OtherPersonalityTrait != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetOtherPersonalityTrait(contextRequirement2.OtherPersonalityTrait);
						}
						if (contextRequirement2.PersonalityTraitCategory != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetPersonalityTraitCategory(contextRequirement2.PersonalityTraitCategory);
						}
						if (contextRequirement2.LotType != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetLotType(contextRequirement2.LotType);
						}
						if (contextRequirement2.IsLotTypeForbidden)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetIsLotTypeForbidden(contextRequirement2.IsLotTypeForbidden);
						}
						if (contextRequirement2.Need != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetNeed(contextRequirement2.Need);
						}
						if (contextRequirement2.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetRandomSeedType(contextRequirement2.RandomSeedType);
						}
						if (contextRequirement2.ValueFrom != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetValueFrom(contextRequirement2.ValueFrom);
						}
						if (contextRequirement2.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement2.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement2.Emotion != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetEmotion(contextRequirement2.Emotion);
						}
						if (contextRequirement2.PositiveEmotion)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetPositiveEmotion(contextRequirement2.PositiveEmotion);
						}
						if (contextRequirement2.BrainLogicGUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetBrainLogicGUID(contextRequirement2.BrainLogicGUID);
						}
						if (contextRequirement2.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetEmotionsInControl(contextRequirement2.EmotionsInControl);
						}
						if (contextRequirement2.BodySlider != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetBodySlider(contextRequirement2.BodySlider);
						}
						if (contextRequirement2.TogetherCard != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetTogetherCard(contextRequirement2.TogetherCard);
						}
						if (contextRequirement2.TogetherCardCategory != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetTogetherCardCategory(contextRequirement2.TogetherCardCategory);
						}
						if (contextRequirement2.CheckLevelValue)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetCheckLevelValue(contextRequirement2.CheckLevelValue);
						}
						if (contextRequirement2.Rule != ComparaisonOperator.LessThan)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetRule(contextRequirement2.Rule);
						}
						if (contextRequirement2.Value != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetValue(contextRequirement2.Value);
						}
						if (contextRequirement2.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetNumberOfItemsRule(contextRequirement2.NumberOfItemsRule);
						}
						if (contextRequirement2.NumberOfItemsValue != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetNumberOfItemsValue(contextRequirement2.NumberOfItemsValue);
						}
						if (contextRequirement2.MinutesValue != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetMinutesValue(contextRequirement2.MinutesValue);
						}
						if (contextRequirement2.TimeOfDayMinimum != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetTimeOfDayMinimum(contextRequirement2.TimeOfDayMinimum);
						}
						if (contextRequirement2.TimeOfDayMaximum != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetTimeOfDayMaximum(contextRequirement2.TimeOfDayMaximum);
						}
						if (contextRequirement2.MemoryType != MemoryLogType.Action)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetMemoryType(contextRequirement2.MemoryType);
						}
						if (contextRequirement2.Interval != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetInterval(contextRequirement2.Interval);
						}
						if (contextRequirement2.CheckInside)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetCheckInside(contextRequirement2.CheckInside);
						}
						if (contextRequirement2.TargettingSpecificItemTag)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetTargettingSpecificItemTag(contextRequirement2.TargettingSpecificItemTag);
						}
						if (contextRequirement2.CatalogueItem != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetCatalogueItem(contextRequirement2.CatalogueItem);
						}
						if (contextRequirement2.CatalogueItemTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetCatalogueItemTag(contextRequirement2.CatalogueItemTag);
						}
						if (contextRequirement2.TargettingSpecificItemSkin)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetTargettingSpecificItemSkin(contextRequirement2.TargettingSpecificItemSkin);
						}
						if (contextRequirement2.ItemSkin != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetItemSkin(contextRequirement2.ItemSkin);
						}
						if (contextRequirement2.TargettingSpecificItemSkinProperty)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetTargettingSpecificItemSkinProperty(contextRequirement2.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement2.SkinPropertyTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetSkinPropertyTag(contextRequirement2.SkinPropertyTag);
						}
						if (contextRequirement2.Price != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetPrice(contextRequirement2.Price);
						}
						if (contextRequirement2.Equipment != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetEquipment(contextRequirement2.Equipment);
						}
						if (contextRequirement2.EquipmentTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetEquipmentTag(contextRequirement2.EquipmentTag);
						}
						if (contextRequirement2.NewspaperArticle != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetNewspaperArticle(contextRequirement2.NewspaperArticle);
						}
						if (contextRequirement2.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement2.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement2.TimePeriodSinceInMinutes != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetTimePeriodSinceInMinutes(contextRequirement2.TimePeriodSinceInMinutes);
						}
						if (contextRequirement2.OnlyCheckActiveOccupations)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetOnlyCheckActiveOccupations(contextRequirement2.OnlyCheckActiveOccupations);
						}
						if (contextRequirement2.KnownInformation != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetKnownInformation(contextRequirement2.KnownInformation);
						}
						if (contextRequirement2.Letter != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetLetter(contextRequirement2.Letter);
						}
						if (contextRequirement2.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetSocialActivityCharacterState(contextRequirement2.SocialActivityCharacterState);
						}
						if (contextRequirement2.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetSocialClusterCharacterStatus(contextRequirement2.SocialClusterCharacterStatus);
						}
						if (contextRequirement2.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetSocialClusterStatus(contextRequirement2.SocialClusterStatus);
						}
						if (contextRequirement2.Secret != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetSecret(contextRequirement2.Secret);
						}
						if (contextRequirement2.StatusEffect != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetStatusEffect(contextRequirement2.StatusEffect);
						}
						if (contextRequirement2.OutcomeType != OutcomeType.None)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetOutcomeType(contextRequirement2.OutcomeType);
						}
						if (contextRequirement2.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetItemTarget(contextRequirement2.ItemTarget);
						}
						if (contextRequirement2.Goal != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetGoal(contextRequirement2.Goal);
						}
						if (contextRequirement2.CheckForAnyCharacterInHousehold)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetCheckForAnyCharacterInHousehold(contextRequirement2.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement2.Score != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetScore(contextRequirement2.Score);
						}
						if (contextRequirement2.MaximumScoreValue != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetMaximumScoreValue(contextRequirement2.MaximumScoreValue);
						}
						if (contextRequirement2.CharacterRequirement != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetCharacterRequirement(contextRequirement2.CharacterRequirement);
						}
						if (contextRequirement2.ModelType != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetModelType(contextRequirement2.ModelType);
						}
						if (contextRequirement2.LocatorTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetLocatorTag(contextRequirement2.LocatorTag);
						}
						if (contextRequirement2.LifeStage != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetLifeStage(contextRequirement2.LifeStage);
						}
						if (contextRequirement2.EmotionToIgnore != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetEmotionToIgnore(contextRequirement2.EmotionToIgnore);
						}
						if (contextRequirement2.Days != ScheduleDaysOfWeek.None)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetDays(contextRequirement2.Days);
						}
						if (contextRequirement2.SuccessRateBaseLevel != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetSuccessRateBaseLevel(contextRequirement2.SuccessRateBaseLevel);
						}
						if (contextRequirement2.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetCharacterConversationRole(contextRequirement2.CharacterConversationRole);
						}
						if (contextRequirement2.ConversationTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetConversationTag(contextRequirement2.ConversationTag);
						}
						if (contextRequirement2.CheckOnlyIdleCharacters)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetCheckOnlyIdleCharacters(contextRequirement2.CheckOnlyIdleCharacters);
						}
						if (contextRequirement2.MustBeDifferentActions)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetMustBeDifferentActions(contextRequirement2.MustBeDifferentActions);
						}
						if (contextRequirement2.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetMultipleRequirementConditionType(contextRequirement2.MultipleRequirementConditionType);
						}
						if (contextRequirement2.RandomValueMinIsDynamic)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetRandomValueMinIsDynamic(contextRequirement2.RandomValueMinIsDynamic);
						}
						if (contextRequirement2.RandomValueMaxIsDynamic)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetRandomValueMaxIsDynamic(contextRequirement2.RandomValueMaxIsDynamic);
						}
						if (contextRequirement2.RandomValueMin != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetRandomValueMin(contextRequirement2.RandomValueMin);
						}
						if (contextRequirement2.RandomValueMax != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetRandomValueMax(contextRequirement2.RandomValueMax);
						}
						if (contextRequirement2.RandomValueWeighted)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetRandomValueWeighted(contextRequirement2.RandomValueWeighted);
						}
						if (contextRequirement2.RoundToInt)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetRoundToInt(contextRequirement2.RoundToInt);
						}
						if (contextRequirement2.TogetherCardMustSucceed)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetTogetherCardMustSucceed(contextRequirement2.TogetherCardMustSucceed);
						}
						if (contextRequirement2.SpecialLot != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetSpecialLot(contextRequirement2.SpecialLot);
						}
						if (contextRequirement2.Gender != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetGender(contextRequirement2.Gender);
						}
						if (contextRequirement2.CommunityBundle != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetCommunityBundle(contextRequirement2.CommunityBundle);
						}
						if (contextRequirement2.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetStorytellerBool(contextRequirement2.StorytellerBool);
						}
						if (contextRequirement2.Level != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetLevel(contextRequirement2.Level);
						}
						if (contextRequirement2.DoNotUseForTargetting)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetDoNotUseForTargetting(contextRequirement2.DoNotUseForTargetting);
						}
						if (contextRequirement2.TownAutonomyRule != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetTownAutonomyRule(contextRequirement2.TownAutonomyRule);
						}
						if (contextRequirement2.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetTownAutonomyDestinationState(contextRequirement2.TownAutonomyDestinationState);
						}
						if (contextRequirement2.LotItemLayer != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetLotItemLayer(contextRequirement2.LotItemLayer);
						}
						if (contextRequirement2.FastTravelMethod != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetFastTravelMethod(contextRequirement2.FastTravelMethod);
						}
						if (contextRequirement2.ItemFinderRule != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetItemFinderRule(contextRequirement2.ItemFinderRule);
						}
						if (contextRequirement2.ItemSlotType != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetItemSlotType(contextRequirement2.ItemSlotType);
						}
						if (contextRequirement2.AllSlotMustBeAvailable)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetAllSlotMustBeAvailable(contextRequirement2.AllSlotMustBeAvailable);
						}
						if (contextRequirement2.CharacterGUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetCharacterGUID(contextRequirement2.CharacterGUID);
						}
						if (contextRequirement2.MustBeTrue)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetMustBeTrue(contextRequirement2.MustBeTrue);
						}
						if (contextRequirement2.ItemSpawnerGroup != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetItemSpawnerGroup(contextRequirement2.ItemSpawnerGroup);
						}
						if (contextRequirement2.FromCollection != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetFromCollection(contextRequirement2.FromCollection);
						}
						if (contextRequirement2.DistanceFromLot != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetDistanceFromLot(contextRequirement2.DistanceFromLot);
						}
						if (contextRequirement2.WithCurrentGroup)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetWithCurrentGroup(contextRequirement2.WithCurrentGroup);
						}
						if (contextRequirement2.WithAnyCharacter)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleRequirements_GetArrayElement(j, gUID2)
								.SetWithAnyCharacter(contextRequirement2.WithAnyCharacter);
						}
					}
				}
				if (contextRequirement.Requirement != null)
				{
					if (contextRequirement.Requirement.GUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetGUID(contextRequirement.Requirement.GUID);
					}
					if (contextRequirement.Requirement.Type != ContextRequirementType.Undefined)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetType(contextRequirement.Requirement.Type);
					}
					if (contextRequirement.Requirement.IgnoringSelf)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetIgnoringSelf(contextRequirement.Requirement.IgnoringSelf);
					}
					if (contextRequirement.Requirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetOneSideOfPairMustBeInHousehold(contextRequirement.Requirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement.Requirement.RecentAction != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetRecentAction(contextRequirement.Requirement.RecentAction);
					}
					if (contextRequirement.Requirement.RelationshipLabel != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetRelationshipLabel(contextRequirement.Requirement.RelationshipLabel);
					}
					if (contextRequirement.Requirement.RelationshipLabelUseEquivalences)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetRelationshipLabelUseEquivalences(contextRequirement.Requirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement.Requirement.WithRelationshipLabel != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetWithRelationshipLabel(contextRequirement.Requirement.WithRelationshipLabel);
					}
					if (contextRequirement.Requirement.OtherCharacterMustBeInHousehold)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetOtherCharacterMustBeInHousehold(contextRequirement.Requirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement.Requirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement.Requirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement.Requirement.Skill != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetSkill(contextRequirement.Requirement.Skill);
					}
					if (contextRequirement.Requirement.ItemSkinType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetItemSkinType(contextRequirement.Requirement.ItemSkinType);
					}
					if (contextRequirement.Requirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetSkinSkillRequirementProperty(contextRequirement.Requirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement.Requirement.InteractionSkin != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetInteractionSkin(contextRequirement.Requirement.InteractionSkin);
					}
					if (contextRequirement.Requirement.IgnoreKnowledgeSkills)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetIgnoreKnowledgeSkills(contextRequirement.Requirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement.Requirement.WithLevelRequirement)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetWithLevelRequirement(contextRequirement.Requirement.WithLevelRequirement);
					}
					if (contextRequirement.Requirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetSkillLevelingRequirementRule(contextRequirement.Requirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement.Requirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetSkillLevelingRequirementValue(contextRequirement.Requirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement.Requirement.Want != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetWant(contextRequirement.Requirement.Want);
					}
					if (contextRequirement.Requirement.Aura != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetAura(contextRequirement.Requirement.Aura);
					}
					if (contextRequirement.Requirement.Occupation != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetOccupation(contextRequirement.Requirement.Occupation);
					}
					if (contextRequirement.Requirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetOccupationType(contextRequirement.Requirement.OccupationType);
					}
					if (contextRequirement.Requirement.OccupationUnlockable != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetOccupationUnlockable(contextRequirement.Requirement.OccupationUnlockable);
					}
					if (contextRequirement.Requirement.IsUnlockableFromPresentOccupation)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetIsUnlockableFromPresentOccupation(contextRequirement.Requirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement.Requirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetOccupationFrom(contextRequirement.Requirement.OccupationFrom);
					}
					if (contextRequirement.Requirement.MinLevel != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetMinLevel(contextRequirement.Requirement.MinLevel);
					}
					if (contextRequirement.Requirement.CompanyTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetCompanyTag(contextRequirement.Requirement.CompanyTag);
					}
					if (contextRequirement.Requirement.Company != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetCompany(contextRequirement.Requirement.Company);
					}
					if (contextRequirement.Requirement.Domain != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetDomain(contextRequirement.Requirement.Domain);
					}
					if (contextRequirement.Requirement.Interaction != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetInteraction(contextRequirement.Requirement.Interaction);
					}
					if (contextRequirement.Requirement.InteractionGroup != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetInteractionGroup(contextRequirement.Requirement.InteractionGroup);
					}
					if (contextRequirement.Requirement.InteractionGroupToIgnore != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetInteractionGroupToIgnore(contextRequirement.Requirement.InteractionGroupToIgnore);
					}
					if (contextRequirement.Requirement.ItemState != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetItemState(contextRequirement.Requirement.ItemState);
					}
					if (contextRequirement.Requirement.PersonalityTrait != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetPersonalityTrait(contextRequirement.Requirement.PersonalityTrait);
					}
					if (contextRequirement.Requirement.OtherPersonalityTrait != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetOtherPersonalityTrait(contextRequirement.Requirement.OtherPersonalityTrait);
					}
					if (contextRequirement.Requirement.PersonalityTraitCategory != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetPersonalityTraitCategory(contextRequirement.Requirement.PersonalityTraitCategory);
					}
					if (contextRequirement.Requirement.LotType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetLotType(contextRequirement.Requirement.LotType);
					}
					if (contextRequirement.Requirement.IsLotTypeForbidden)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetIsLotTypeForbidden(contextRequirement.Requirement.IsLotTypeForbidden);
					}
					if (contextRequirement.Requirement.Need != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetNeed(contextRequirement.Requirement.Need);
					}
					if (contextRequirement.Requirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetRandomSeedType(contextRequirement.Requirement.RandomSeedType);
					}
					if (contextRequirement.Requirement.ValueFrom != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetValueFrom(contextRequirement.Requirement.ValueFrom);
					}
					if (contextRequirement.Requirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetNumberOfSkillsToHaveLeveled(contextRequirement.Requirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement.Requirement.Emotion != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetEmotion(contextRequirement.Requirement.Emotion);
					}
					if (contextRequirement.Requirement.PositiveEmotion)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetPositiveEmotion(contextRequirement.Requirement.PositiveEmotion);
					}
					if (contextRequirement.Requirement.BrainLogicGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetBrainLogicGUID(contextRequirement.Requirement.BrainLogicGUID);
					}
					if (contextRequirement.Requirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetEmotionsInControl(contextRequirement.Requirement.EmotionsInControl);
					}
					if (contextRequirement.Requirement.BodySlider != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetBodySlider(contextRequirement.Requirement.BodySlider);
					}
					if (contextRequirement.Requirement.TogetherCard != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetTogetherCard(contextRequirement.Requirement.TogetherCard);
					}
					if (contextRequirement.Requirement.TogetherCardCategory != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetTogetherCardCategory(contextRequirement.Requirement.TogetherCardCategory);
					}
					if (contextRequirement.Requirement.CheckLevelValue)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetCheckLevelValue(contextRequirement.Requirement.CheckLevelValue);
					}
					if (contextRequirement.Requirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetRule(contextRequirement.Requirement.Rule);
					}
					if (contextRequirement.Requirement.Value != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetValue(contextRequirement.Requirement.Value);
					}
					if (contextRequirement.Requirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetNumberOfItemsRule(contextRequirement.Requirement.NumberOfItemsRule);
					}
					if (contextRequirement.Requirement.NumberOfItemsValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetNumberOfItemsValue(contextRequirement.Requirement.NumberOfItemsValue);
					}
					if (contextRequirement.Requirement.MinutesValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetMinutesValue(contextRequirement.Requirement.MinutesValue);
					}
					if (contextRequirement.Requirement.TimeOfDayMinimum != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetTimeOfDayMinimum(contextRequirement.Requirement.TimeOfDayMinimum);
					}
					if (contextRequirement.Requirement.TimeOfDayMaximum != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetTimeOfDayMaximum(contextRequirement.Requirement.TimeOfDayMaximum);
					}
					if (contextRequirement.Requirement.MemoryType != MemoryLogType.Action)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetMemoryType(contextRequirement.Requirement.MemoryType);
					}
					if (contextRequirement.Requirement.Interval != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetInterval(contextRequirement.Requirement.Interval);
					}
					if (contextRequirement.Requirement.CheckInside)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetCheckInside(contextRequirement.Requirement.CheckInside);
					}
					if (contextRequirement.Requirement.TargettingSpecificItemTag)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetTargettingSpecificItemTag(contextRequirement.Requirement.TargettingSpecificItemTag);
					}
					if (contextRequirement.Requirement.CatalogueItem != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetCatalogueItem(contextRequirement.Requirement.CatalogueItem);
					}
					if (contextRequirement.Requirement.CatalogueItemTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetCatalogueItemTag(contextRequirement.Requirement.CatalogueItemTag);
					}
					if (contextRequirement.Requirement.TargettingSpecificItemSkin)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetTargettingSpecificItemSkin(contextRequirement.Requirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement.Requirement.ItemSkin != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetItemSkin(contextRequirement.Requirement.ItemSkin);
					}
					if (contextRequirement.Requirement.TargettingSpecificItemSkinProperty)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetTargettingSpecificItemSkinProperty(contextRequirement.Requirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement.Requirement.SkinPropertyTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetSkinPropertyTag(contextRequirement.Requirement.SkinPropertyTag);
					}
					if (contextRequirement.Requirement.Price != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetPrice(contextRequirement.Requirement.Price);
					}
					if (contextRequirement.Requirement.Equipment != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetEquipment(contextRequirement.Requirement.Equipment);
					}
					if (contextRequirement.Requirement.EquipmentTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetEquipmentTag(contextRequirement.Requirement.EquipmentTag);
					}
					if (contextRequirement.Requirement.NewspaperArticle != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetNewspaperArticle(contextRequirement.Requirement.NewspaperArticle);
					}
					if (contextRequirement.Requirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetNumberOfIssuesSinceLastPublished(contextRequirement.Requirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement.Requirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetTimePeriodSinceInMinutes(contextRequirement.Requirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement.Requirement.OnlyCheckActiveOccupations)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetOnlyCheckActiveOccupations(contextRequirement.Requirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement.Requirement.KnownInformation != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetKnownInformation(contextRequirement.Requirement.KnownInformation);
					}
					if (contextRequirement.Requirement.Letter != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetLetter(contextRequirement.Requirement.Letter);
					}
					if (contextRequirement.Requirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetSocialActivityCharacterState(contextRequirement.Requirement.SocialActivityCharacterState);
					}
					if (contextRequirement.Requirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetSocialClusterCharacterStatus(contextRequirement.Requirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement.Requirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetSocialClusterStatus(contextRequirement.Requirement.SocialClusterStatus);
					}
					if (contextRequirement.Requirement.Secret != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetSecret(contextRequirement.Requirement.Secret);
					}
					if (contextRequirement.Requirement.StatusEffect != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetStatusEffect(contextRequirement.Requirement.StatusEffect);
					}
					if (contextRequirement.Requirement.OutcomeType != OutcomeType.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetOutcomeType(contextRequirement.Requirement.OutcomeType);
					}
					if (contextRequirement.Requirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetItemTarget(contextRequirement.Requirement.ItemTarget);
					}
					if (contextRequirement.Requirement.Goal != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetGoal(contextRequirement.Requirement.Goal);
					}
					if (contextRequirement.Requirement.CheckForAnyCharacterInHousehold)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetCheckForAnyCharacterInHousehold(contextRequirement.Requirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement.Requirement.Score != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetScore(contextRequirement.Requirement.Score);
					}
					if (contextRequirement.Requirement.MaximumScoreValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetMaximumScoreValue(contextRequirement.Requirement.MaximumScoreValue);
					}
					if (contextRequirement.Requirement.CharacterRequirement != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetCharacterRequirement(contextRequirement.Requirement.CharacterRequirement);
					}
					if (contextRequirement.Requirement.ModelType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetModelType(contextRequirement.Requirement.ModelType);
					}
					if (contextRequirement.Requirement.LocatorTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetLocatorTag(contextRequirement.Requirement.LocatorTag);
					}
					if (contextRequirement.Requirement.LifeStage != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetLifeStage(contextRequirement.Requirement.LifeStage);
					}
					if (contextRequirement.Requirement.EmotionToIgnore != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetEmotionToIgnore(contextRequirement.Requirement.EmotionToIgnore);
					}
					if (contextRequirement.Requirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetDays(contextRequirement.Requirement.Days);
					}
					if (contextRequirement.Requirement.SuccessRateBaseLevel != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetSuccessRateBaseLevel(contextRequirement.Requirement.SuccessRateBaseLevel);
					}
					if (contextRequirement.Requirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetCharacterConversationRole(contextRequirement.Requirement.CharacterConversationRole);
					}
					if (contextRequirement.Requirement.ConversationTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetConversationTag(contextRequirement.Requirement.ConversationTag);
					}
					if (contextRequirement.Requirement.CheckOnlyIdleCharacters)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetCheckOnlyIdleCharacters(contextRequirement.Requirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement.Requirement.MustBeDifferentActions)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetMustBeDifferentActions(contextRequirement.Requirement.MustBeDifferentActions);
					}
					if (contextRequirement.Requirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetMultipleRequirementConditionType(contextRequirement.Requirement.MultipleRequirementConditionType);
					}
					if (contextRequirement.Requirement.RandomValueMinIsDynamic)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetRandomValueMinIsDynamic(contextRequirement.Requirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement.Requirement.RandomValueMaxIsDynamic)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetRandomValueMaxIsDynamic(contextRequirement.Requirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement.Requirement.RandomValueMin != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetRandomValueMin(contextRequirement.Requirement.RandomValueMin);
					}
					if (contextRequirement.Requirement.RandomValueMax != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetRandomValueMax(contextRequirement.Requirement.RandomValueMax);
					}
					if (contextRequirement.Requirement.RandomValueWeighted)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetRandomValueWeighted(contextRequirement.Requirement.RandomValueWeighted);
					}
					if (contextRequirement.Requirement.RoundToInt)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetRoundToInt(contextRequirement.Requirement.RoundToInt);
					}
					if (contextRequirement.Requirement.TogetherCardMustSucceed)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetTogetherCardMustSucceed(contextRequirement.Requirement.TogetherCardMustSucceed);
					}
					if (contextRequirement.Requirement.SpecialLot != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetSpecialLot(contextRequirement.Requirement.SpecialLot);
					}
					if (contextRequirement.Requirement.Gender != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetGender(contextRequirement.Requirement.Gender);
					}
					if (contextRequirement.Requirement.CommunityBundle != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetCommunityBundle(contextRequirement.Requirement.CommunityBundle);
					}
					if (contextRequirement.Requirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetStorytellerBool(contextRequirement.Requirement.StorytellerBool);
					}
					if (contextRequirement.Requirement.Level != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetLevel(contextRequirement.Requirement.Level);
					}
					if (contextRequirement.Requirement.DoNotUseForTargetting)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetDoNotUseForTargetting(contextRequirement.Requirement.DoNotUseForTargetting);
					}
					if (contextRequirement.Requirement.TownAutonomyRule != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetTownAutonomyRule(contextRequirement.Requirement.TownAutonomyRule);
					}
					if (contextRequirement.Requirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetTownAutonomyDestinationState(contextRequirement.Requirement.TownAutonomyDestinationState);
					}
					if (contextRequirement.Requirement.LotItemLayer != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetLotItemLayer(contextRequirement.Requirement.LotItemLayer);
					}
					if (contextRequirement.Requirement.FastTravelMethod != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetFastTravelMethod(contextRequirement.Requirement.FastTravelMethod);
					}
					if (contextRequirement.Requirement.ItemFinderRule != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetItemFinderRule(contextRequirement.Requirement.ItemFinderRule);
					}
					if (contextRequirement.Requirement.ItemSlotType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetItemSlotType(contextRequirement.Requirement.ItemSlotType);
					}
					if (contextRequirement.Requirement.AllSlotMustBeAvailable)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetAllSlotMustBeAvailable(contextRequirement.Requirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement.Requirement.CharacterGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetCharacterGUID(contextRequirement.Requirement.CharacterGUID);
					}
					if (contextRequirement.Requirement.MustBeTrue)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetMustBeTrue(contextRequirement.Requirement.MustBeTrue);
					}
					if (contextRequirement.Requirement.ItemSpawnerGroup != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetItemSpawnerGroup(contextRequirement.Requirement.ItemSpawnerGroup);
					}
					if (contextRequirement.Requirement.FromCollection != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetFromCollection(contextRequirement.Requirement.FromCollection);
					}
					if (contextRequirement.Requirement.DistanceFromLot != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetDistanceFromLot(contextRequirement.Requirement.DistanceFromLot);
					}
					if (contextRequirement.Requirement.WithCurrentGroup)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetWithCurrentGroup(contextRequirement.Requirement.WithCurrentGroup);
					}
					if (contextRequirement.Requirement.WithAnyCharacter)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).Requirement.SetWithAnyCharacter(contextRequirement.Requirement.WithAnyCharacter);
					}
				}
				if (contextRequirement.IgnoringSelf)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetIgnoringSelf(contextRequirement.IgnoringSelf);
				}
				if (contextRequirement.OneSideOfPairMustBeInHousehold)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetOneSideOfPairMustBeInHousehold(contextRequirement.OneSideOfPairMustBeInHousehold);
				}
				if (contextRequirement.RecentAction != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetRecentAction(contextRequirement.RecentAction);
				}
				if (contextRequirement.RecentActions != null)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RecentActions_SetArraySize(contextRequirement.RecentActions.Length);
					for (int k = 0; k < contextRequirement.RecentActions.Length; k++)
					{
						UlongAndGuid ulongAndGuid = contextRequirement.RecentActions[k];
						ulong gUID3 = ulongAndGuid.GUID;
						if (ulongAndGuid.GUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RecentActions_GetArrayElement(k, gUID3)
								.SetGUID(ulongAndGuid.GUID);
						}
						if (ulongAndGuid.Value != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RecentActions_GetArrayElement(k, gUID3)
								.SetValue(ulongAndGuid.Value);
						}
					}
				}
				if (contextRequirement.RelationshipLabel != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetRelationshipLabel(contextRequirement.RelationshipLabel);
				}
				if (contextRequirement.RelationshipLabelUseEquivalences)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetRelationshipLabelUseEquivalences(contextRequirement.RelationshipLabelUseEquivalences);
				}
				if (contextRequirement.WithRelationshipLabel != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetWithRelationshipLabel(contextRequirement.WithRelationshipLabel);
				}
				if (contextRequirement.OtherCharacterMustBeInHousehold)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetOtherCharacterMustBeInHousehold(contextRequirement.OtherCharacterMustBeInHousehold);
				}
				if (contextRequirement.OtherCharacterMustNotBeInHousehold)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetOtherCharacterMustNotBeInHousehold(contextRequirement.OtherCharacterMustNotBeInHousehold);
				}
				if (contextRequirement.MustHaveAtLeastOneOfTheseLabels != null)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MustHaveAtLeastOneOfTheseLabels_SetArraySize(contextRequirement.MustHaveAtLeastOneOfTheseLabels.Length);
					for (int l = 0; l < contextRequirement.MustHaveAtLeastOneOfTheseLabels.Length; l++)
					{
						UlongAndGuid ulongAndGuid2 = contextRequirement.MustHaveAtLeastOneOfTheseLabels[l];
						ulong gUID4 = ulongAndGuid2.GUID;
						if (ulongAndGuid2.GUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MustHaveAtLeastOneOfTheseLabels_GetArrayElement(l, gUID4)
								.SetGUID(ulongAndGuid2.GUID);
						}
						if (ulongAndGuid2.Value != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MustHaveAtLeastOneOfTheseLabels_GetArrayElement(l, gUID4)
								.SetValue(ulongAndGuid2.Value);
						}
					}
				}
				if (contextRequirement.Skill != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetSkill(contextRequirement.Skill);
				}
				if (contextRequirement.ItemSkinType != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetItemSkinType(contextRequirement.ItemSkinType);
				}
				if (contextRequirement.SkinSkillRequirementProperty != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetSkinSkillRequirementProperty(contextRequirement.SkinSkillRequirementProperty);
				}
				if (contextRequirement.InteractionSkin != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetInteractionSkin(contextRequirement.InteractionSkin);
				}
				if (contextRequirement.IgnoreKnowledgeSkills)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetIgnoreKnowledgeSkills(contextRequirement.IgnoreKnowledgeSkills);
				}
				if (contextRequirement.WithLevelRequirement)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetWithLevelRequirement(contextRequirement.WithLevelRequirement);
				}
				if (contextRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetSkillLevelingRequirementRule(contextRequirement.SkillLevelingRequirementRule);
				}
				if (contextRequirement.SkillLevelingRequirementValue != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetSkillLevelingRequirementValue(contextRequirement.SkillLevelingRequirementValue);
				}
				if (contextRequirement.Want != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetWant(contextRequirement.Want);
				}
				if (contextRequirement.Aura != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetAura(contextRequirement.Aura);
				}
				if (contextRequirement.Occupation != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetOccupation(contextRequirement.Occupation);
				}
				if (contextRequirement.OccupationType != SchoolJobTypes.Job)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetOccupationType(contextRequirement.OccupationType);
				}
				if (contextRequirement.OccupationUnlockable != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetOccupationUnlockable(contextRequirement.OccupationUnlockable);
				}
				if (contextRequirement.IsUnlockableFromPresentOccupation)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetIsUnlockableFromPresentOccupation(contextRequirement.IsUnlockableFromPresentOccupation);
				}
				if (contextRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetOccupationFrom(contextRequirement.OccupationFrom);
				}
				if (contextRequirement.MinLevel != 0)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetMinLevel(contextRequirement.MinLevel);
				}
				if (contextRequirement.CompanyTag != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetCompanyTag(contextRequirement.CompanyTag);
				}
				if (contextRequirement.Company != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetCompany(contextRequirement.Company);
				}
				if (contextRequirement.Domain != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetDomain(contextRequirement.Domain);
				}
				if (contextRequirement.Interaction != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetInteraction(contextRequirement.Interaction);
				}
				if (contextRequirement.MultipleInteractions != null)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleInteractions_SetArraySize(contextRequirement.MultipleInteractions.Length);
					for (int m = 0; m < contextRequirement.MultipleInteractions.Length; m++)
					{
						UlongAndGuid ulongAndGuid3 = contextRequirement.MultipleInteractions[m];
						ulong gUID5 = ulongAndGuid3.GUID;
						if (ulongAndGuid3.GUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleInteractions_GetArrayElement(m, gUID5)
								.SetGUID(ulongAndGuid3.GUID);
						}
						if (ulongAndGuid3.Value != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).MultipleInteractions_GetArrayElement(m, gUID5)
								.SetValue(ulongAndGuid3.Value);
						}
					}
				}
				if (contextRequirement.InteractionGroup != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetInteractionGroup(contextRequirement.InteractionGroup);
				}
				if (contextRequirement.InteractionGroupToIgnore != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetInteractionGroupToIgnore(contextRequirement.InteractionGroupToIgnore);
				}
				if (contextRequirement.ItemState != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetItemState(contextRequirement.ItemState);
				}
				if (contextRequirement.PersonalityTrait != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetPersonalityTrait(contextRequirement.PersonalityTrait);
				}
				if (contextRequirement.OtherPersonalityTrait != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetOtherPersonalityTrait(contextRequirement.OtherPersonalityTrait);
				}
				if (contextRequirement.PersonalityTraitCategory != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetPersonalityTraitCategory(contextRequirement.PersonalityTraitCategory);
				}
				if (contextRequirement.LotType != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetLotType(contextRequirement.LotType);
				}
				if (contextRequirement.IsLotTypeForbidden)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetIsLotTypeForbidden(contextRequirement.IsLotTypeForbidden);
				}
				if (contextRequirement.Need != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetNeed(contextRequirement.Need);
				}
				if (contextRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetRandomSeedType(contextRequirement.RandomSeedType);
				}
				if (contextRequirement.ValueFrom != 0)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetValueFrom(contextRequirement.ValueFrom);
				}
				if (contextRequirement.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetNumberOfSkillsToHaveLeveled(contextRequirement.NumberOfSkillsToHaveLeveled);
				}
				if (contextRequirement.Emotion != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetEmotion(contextRequirement.Emotion);
				}
				if (contextRequirement.PositiveEmotion)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetPositiveEmotion(contextRequirement.PositiveEmotion);
				}
				if (contextRequirement.BrainLogicGUID != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetBrainLogicGUID(contextRequirement.BrainLogicGUID);
				}
				if (contextRequirement.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetEmotionsInControl(contextRequirement.EmotionsInControl);
				}
				if (contextRequirement.StatusEffectsToIgnore != null)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).StatusEffectsToIgnore_SetArraySize(contextRequirement.StatusEffectsToIgnore.Length);
					for (int n = 0; n < contextRequirement.StatusEffectsToIgnore.Length; n++)
					{
						UlongAndGuid ulongAndGuid4 = contextRequirement.StatusEffectsToIgnore[n];
						ulong gUID6 = ulongAndGuid4.GUID;
						if (ulongAndGuid4.GUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).StatusEffectsToIgnore_GetArrayElement(n, gUID6)
								.SetGUID(ulongAndGuid4.GUID);
						}
						if (ulongAndGuid4.Value != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).StatusEffectsToIgnore_GetArrayElement(n, gUID6)
								.SetValue(ulongAndGuid4.Value);
						}
					}
				}
				if (contextRequirement.BodySlider != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetBodySlider(contextRequirement.BodySlider);
				}
				if (contextRequirement.TogetherCard != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetTogetherCard(contextRequirement.TogetherCard);
				}
				if (contextRequirement.TogetherCardCategory != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetTogetherCardCategory(contextRequirement.TogetherCardCategory);
				}
				if (contextRequirement.CheckLevelValue)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetCheckLevelValue(contextRequirement.CheckLevelValue);
				}
				if (contextRequirement.Rule != ComparaisonOperator.LessThan)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetRule(contextRequirement.Rule);
				}
				if (contextRequirement.Value != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetValue(contextRequirement.Value);
				}
				if (contextRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetNumberOfItemsRule(contextRequirement.NumberOfItemsRule);
				}
				if (contextRequirement.NumberOfItemsValue != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetNumberOfItemsValue(contextRequirement.NumberOfItemsValue);
				}
				if (contextRequirement.MinutesValue != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetMinutesValue(contextRequirement.MinutesValue);
				}
				if (contextRequirement.TimeOfDayMinimum != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetTimeOfDayMinimum(contextRequirement.TimeOfDayMinimum);
				}
				if (contextRequirement.TimeOfDayMaximum != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetTimeOfDayMaximum(contextRequirement.TimeOfDayMaximum);
				}
				if (contextRequirement.MemoryType != MemoryLogType.Action)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetMemoryType(contextRequirement.MemoryType);
				}
				if (contextRequirement.Interval != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetInterval(contextRequirement.Interval);
				}
				if (contextRequirement.CheckInside)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetCheckInside(contextRequirement.CheckInside);
				}
				if (contextRequirement.TargettingSpecificItemTag)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetTargettingSpecificItemTag(contextRequirement.TargettingSpecificItemTag);
				}
				if (contextRequirement.CatalogueItem != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetCatalogueItem(contextRequirement.CatalogueItem);
				}
				if (contextRequirement.CatalogueItemTag != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetCatalogueItemTag(contextRequirement.CatalogueItemTag);
				}
				if (contextRequirement.TargettingSpecificItemSkin)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetTargettingSpecificItemSkin(contextRequirement.TargettingSpecificItemSkin);
				}
				if (contextRequirement.ItemSkin != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetItemSkin(contextRequirement.ItemSkin);
				}
				if (contextRequirement.ItemSkins != null)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).ItemSkins_SetArraySize(contextRequirement.ItemSkins.Length);
					for (int num2 = 0; num2 < contextRequirement.ItemSkins.Length; num2++)
					{
						UlongAndGuid ulongAndGuid5 = contextRequirement.ItemSkins[num2];
						ulong gUID7 = ulongAndGuid5.GUID;
						if (ulongAndGuid5.GUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).ItemSkins_GetArrayElement(num2, gUID7)
								.SetGUID(ulongAndGuid5.GUID);
						}
						if (ulongAndGuid5.Value != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).ItemSkins_GetArrayElement(num2, gUID7)
								.SetValue(ulongAndGuid5.Value);
						}
					}
				}
				if (contextRequirement.TargettingSpecificItemSkinProperty)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetTargettingSpecificItemSkinProperty(contextRequirement.TargettingSpecificItemSkinProperty);
				}
				if (contextRequirement.SkinPropertyTag != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetSkinPropertyTag(contextRequirement.SkinPropertyTag);
				}
				if (contextRequirement.Price != 0)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetPrice(contextRequirement.Price);
				}
				if (contextRequirement.Equipment != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetEquipment(contextRequirement.Equipment);
				}
				if (contextRequirement.EquipmentTag != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetEquipmentTag(contextRequirement.EquipmentTag);
				}
				if (contextRequirement.NewspaperArticle != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetNewspaperArticle(contextRequirement.NewspaperArticle);
				}
				if (contextRequirement.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetNumberOfIssuesSinceLastPublished(contextRequirement.NumberOfIssuesSinceLastPublished);
				}
				if (contextRequirement.TimePeriodSinceInMinutes != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetTimePeriodSinceInMinutes(contextRequirement.TimePeriodSinceInMinutes);
				}
				if (contextRequirement.OnlyCheckActiveOccupations)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetOnlyCheckActiveOccupations(contextRequirement.OnlyCheckActiveOccupations);
				}
				if (contextRequirement.WithOccupationRequirements != null)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_SetArraySize(contextRequirement.WithOccupationRequirements.Length);
					for (int num3 = 0; num3 < contextRequirement.WithOccupationRequirements.Length; num3++)
					{
						ContextRequirement contextRequirement3 = contextRequirement.WithOccupationRequirements[num3];
						ulong gUID8 = contextRequirement3.GUID;
						if (contextRequirement3.GUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetGUID(contextRequirement3.GUID);
						}
						if (contextRequirement3.Type != ContextRequirementType.Undefined)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetType(contextRequirement3.Type);
						}
						if (contextRequirement3.IgnoringSelf)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetIgnoringSelf(contextRequirement3.IgnoringSelf);
						}
						if (contextRequirement3.OneSideOfPairMustBeInHousehold)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement3.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement3.RecentAction != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetRecentAction(contextRequirement3.RecentAction);
						}
						if (contextRequirement3.RelationshipLabel != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetRelationshipLabel(contextRequirement3.RelationshipLabel);
						}
						if (contextRequirement3.RelationshipLabelUseEquivalences)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetRelationshipLabelUseEquivalences(contextRequirement3.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement3.WithRelationshipLabel != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetWithRelationshipLabel(contextRequirement3.WithRelationshipLabel);
						}
						if (contextRequirement3.OtherCharacterMustBeInHousehold)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetOtherCharacterMustBeInHousehold(contextRequirement3.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement3.OtherCharacterMustNotBeInHousehold)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement3.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement3.Skill != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetSkill(contextRequirement3.Skill);
						}
						if (contextRequirement3.ItemSkinType != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetItemSkinType(contextRequirement3.ItemSkinType);
						}
						if (contextRequirement3.SkinSkillRequirementProperty != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetSkinSkillRequirementProperty(contextRequirement3.SkinSkillRequirementProperty);
						}
						if (contextRequirement3.InteractionSkin != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetInteractionSkin(contextRequirement3.InteractionSkin);
						}
						if (contextRequirement3.IgnoreKnowledgeSkills)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetIgnoreKnowledgeSkills(contextRequirement3.IgnoreKnowledgeSkills);
						}
						if (contextRequirement3.WithLevelRequirement)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetWithLevelRequirement(contextRequirement3.WithLevelRequirement);
						}
						if (contextRequirement3.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetSkillLevelingRequirementRule(contextRequirement3.SkillLevelingRequirementRule);
						}
						if (contextRequirement3.SkillLevelingRequirementValue != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetSkillLevelingRequirementValue(contextRequirement3.SkillLevelingRequirementValue);
						}
						if (contextRequirement3.Want != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetWant(contextRequirement3.Want);
						}
						if (contextRequirement3.Aura != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetAura(contextRequirement3.Aura);
						}
						if (contextRequirement3.Occupation != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetOccupation(contextRequirement3.Occupation);
						}
						if (contextRequirement3.OccupationType != SchoolJobTypes.Job)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetOccupationType(contextRequirement3.OccupationType);
						}
						if (contextRequirement3.OccupationUnlockable != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetOccupationUnlockable(contextRequirement3.OccupationUnlockable);
						}
						if (contextRequirement3.IsUnlockableFromPresentOccupation)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetIsUnlockableFromPresentOccupation(contextRequirement3.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement3.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetOccupationFrom(contextRequirement3.OccupationFrom);
						}
						if (contextRequirement3.MinLevel != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetMinLevel(contextRequirement3.MinLevel);
						}
						if (contextRequirement3.CompanyTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetCompanyTag(contextRequirement3.CompanyTag);
						}
						if (contextRequirement3.Company != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetCompany(contextRequirement3.Company);
						}
						if (contextRequirement3.Domain != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetDomain(contextRequirement3.Domain);
						}
						if (contextRequirement3.Interaction != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetInteraction(contextRequirement3.Interaction);
						}
						if (contextRequirement3.InteractionGroup != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetInteractionGroup(contextRequirement3.InteractionGroup);
						}
						if (contextRequirement3.InteractionGroupToIgnore != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetInteractionGroupToIgnore(contextRequirement3.InteractionGroupToIgnore);
						}
						if (contextRequirement3.ItemState != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetItemState(contextRequirement3.ItemState);
						}
						if (contextRequirement3.PersonalityTrait != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetPersonalityTrait(contextRequirement3.PersonalityTrait);
						}
						if (contextRequirement3.OtherPersonalityTrait != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetOtherPersonalityTrait(contextRequirement3.OtherPersonalityTrait);
						}
						if (contextRequirement3.PersonalityTraitCategory != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetPersonalityTraitCategory(contextRequirement3.PersonalityTraitCategory);
						}
						if (contextRequirement3.LotType != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetLotType(contextRequirement3.LotType);
						}
						if (contextRequirement3.IsLotTypeForbidden)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetIsLotTypeForbidden(contextRequirement3.IsLotTypeForbidden);
						}
						if (contextRequirement3.Need != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetNeed(contextRequirement3.Need);
						}
						if (contextRequirement3.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetRandomSeedType(contextRequirement3.RandomSeedType);
						}
						if (contextRequirement3.ValueFrom != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetValueFrom(contextRequirement3.ValueFrom);
						}
						if (contextRequirement3.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement3.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement3.Emotion != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetEmotion(contextRequirement3.Emotion);
						}
						if (contextRequirement3.PositiveEmotion)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetPositiveEmotion(contextRequirement3.PositiveEmotion);
						}
						if (contextRequirement3.BrainLogicGUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetBrainLogicGUID(contextRequirement3.BrainLogicGUID);
						}
						if (contextRequirement3.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetEmotionsInControl(contextRequirement3.EmotionsInControl);
						}
						if (contextRequirement3.BodySlider != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetBodySlider(contextRequirement3.BodySlider);
						}
						if (contextRequirement3.TogetherCard != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetTogetherCard(contextRequirement3.TogetherCard);
						}
						if (contextRequirement3.TogetherCardCategory != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetTogetherCardCategory(contextRequirement3.TogetherCardCategory);
						}
						if (contextRequirement3.CheckLevelValue)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetCheckLevelValue(contextRequirement3.CheckLevelValue);
						}
						if (contextRequirement3.Rule != ComparaisonOperator.LessThan)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetRule(contextRequirement3.Rule);
						}
						if (contextRequirement3.Value != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetValue(contextRequirement3.Value);
						}
						if (contextRequirement3.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetNumberOfItemsRule(contextRequirement3.NumberOfItemsRule);
						}
						if (contextRequirement3.NumberOfItemsValue != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetNumberOfItemsValue(contextRequirement3.NumberOfItemsValue);
						}
						if (contextRequirement3.MinutesValue != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetMinutesValue(contextRequirement3.MinutesValue);
						}
						if (contextRequirement3.TimeOfDayMinimum != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetTimeOfDayMinimum(contextRequirement3.TimeOfDayMinimum);
						}
						if (contextRequirement3.TimeOfDayMaximum != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetTimeOfDayMaximum(contextRequirement3.TimeOfDayMaximum);
						}
						if (contextRequirement3.MemoryType != MemoryLogType.Action)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetMemoryType(contextRequirement3.MemoryType);
						}
						if (contextRequirement3.Interval != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetInterval(contextRequirement3.Interval);
						}
						if (contextRequirement3.CheckInside)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetCheckInside(contextRequirement3.CheckInside);
						}
						if (contextRequirement3.TargettingSpecificItemTag)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetTargettingSpecificItemTag(contextRequirement3.TargettingSpecificItemTag);
						}
						if (contextRequirement3.CatalogueItem != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetCatalogueItem(contextRequirement3.CatalogueItem);
						}
						if (contextRequirement3.CatalogueItemTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetCatalogueItemTag(contextRequirement3.CatalogueItemTag);
						}
						if (contextRequirement3.TargettingSpecificItemSkin)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetTargettingSpecificItemSkin(contextRequirement3.TargettingSpecificItemSkin);
						}
						if (contextRequirement3.ItemSkin != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetItemSkin(contextRequirement3.ItemSkin);
						}
						if (contextRequirement3.TargettingSpecificItemSkinProperty)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetTargettingSpecificItemSkinProperty(contextRequirement3.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement3.SkinPropertyTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetSkinPropertyTag(contextRequirement3.SkinPropertyTag);
						}
						if (contextRequirement3.Price != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetPrice(contextRequirement3.Price);
						}
						if (contextRequirement3.Equipment != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetEquipment(contextRequirement3.Equipment);
						}
						if (contextRequirement3.EquipmentTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetEquipmentTag(contextRequirement3.EquipmentTag);
						}
						if (contextRequirement3.NewspaperArticle != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetNewspaperArticle(contextRequirement3.NewspaperArticle);
						}
						if (contextRequirement3.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement3.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement3.TimePeriodSinceInMinutes != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetTimePeriodSinceInMinutes(contextRequirement3.TimePeriodSinceInMinutes);
						}
						if (contextRequirement3.OnlyCheckActiveOccupations)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetOnlyCheckActiveOccupations(contextRequirement3.OnlyCheckActiveOccupations);
						}
						if (contextRequirement3.KnownInformation != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetKnownInformation(contextRequirement3.KnownInformation);
						}
						if (contextRequirement3.Letter != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetLetter(contextRequirement3.Letter);
						}
						if (contextRequirement3.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetSocialActivityCharacterState(contextRequirement3.SocialActivityCharacterState);
						}
						if (contextRequirement3.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetSocialClusterCharacterStatus(contextRequirement3.SocialClusterCharacterStatus);
						}
						if (contextRequirement3.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetSocialClusterStatus(contextRequirement3.SocialClusterStatus);
						}
						if (contextRequirement3.Secret != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetSecret(contextRequirement3.Secret);
						}
						if (contextRequirement3.StatusEffect != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetStatusEffect(contextRequirement3.StatusEffect);
						}
						if (contextRequirement3.OutcomeType != OutcomeType.None)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetOutcomeType(contextRequirement3.OutcomeType);
						}
						if (contextRequirement3.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetItemTarget(contextRequirement3.ItemTarget);
						}
						if (contextRequirement3.Goal != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetGoal(contextRequirement3.Goal);
						}
						if (contextRequirement3.CheckForAnyCharacterInHousehold)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetCheckForAnyCharacterInHousehold(contextRequirement3.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement3.Score != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetScore(contextRequirement3.Score);
						}
						if (contextRequirement3.MaximumScoreValue != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetMaximumScoreValue(contextRequirement3.MaximumScoreValue);
						}
						if (contextRequirement3.CharacterRequirement != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetCharacterRequirement(contextRequirement3.CharacterRequirement);
						}
						if (contextRequirement3.ModelType != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetModelType(contextRequirement3.ModelType);
						}
						if (contextRequirement3.LocatorTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetLocatorTag(contextRequirement3.LocatorTag);
						}
						if (contextRequirement3.LifeStage != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetLifeStage(contextRequirement3.LifeStage);
						}
						if (contextRequirement3.EmotionToIgnore != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetEmotionToIgnore(contextRequirement3.EmotionToIgnore);
						}
						if (contextRequirement3.Days != ScheduleDaysOfWeek.None)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetDays(contextRequirement3.Days);
						}
						if (contextRequirement3.SuccessRateBaseLevel != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetSuccessRateBaseLevel(contextRequirement3.SuccessRateBaseLevel);
						}
						if (contextRequirement3.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetCharacterConversationRole(contextRequirement3.CharacterConversationRole);
						}
						if (contextRequirement3.ConversationTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetConversationTag(contextRequirement3.ConversationTag);
						}
						if (contextRequirement3.CheckOnlyIdleCharacters)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetCheckOnlyIdleCharacters(contextRequirement3.CheckOnlyIdleCharacters);
						}
						if (contextRequirement3.MustBeDifferentActions)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetMustBeDifferentActions(contextRequirement3.MustBeDifferentActions);
						}
						if (contextRequirement3.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetMultipleRequirementConditionType(contextRequirement3.MultipleRequirementConditionType);
						}
						if (contextRequirement3.RandomValueMinIsDynamic)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetRandomValueMinIsDynamic(contextRequirement3.RandomValueMinIsDynamic);
						}
						if (contextRequirement3.RandomValueMaxIsDynamic)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetRandomValueMaxIsDynamic(contextRequirement3.RandomValueMaxIsDynamic);
						}
						if (contextRequirement3.RandomValueMin != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetRandomValueMin(contextRequirement3.RandomValueMin);
						}
						if (contextRequirement3.RandomValueMax != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetRandomValueMax(contextRequirement3.RandomValueMax);
						}
						if (contextRequirement3.RandomValueWeighted)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetRandomValueWeighted(contextRequirement3.RandomValueWeighted);
						}
						if (contextRequirement3.RoundToInt)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetRoundToInt(contextRequirement3.RoundToInt);
						}
						if (contextRequirement3.TogetherCardMustSucceed)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetTogetherCardMustSucceed(contextRequirement3.TogetherCardMustSucceed);
						}
						if (contextRequirement3.SpecialLot != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetSpecialLot(contextRequirement3.SpecialLot);
						}
						if (contextRequirement3.Gender != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetGender(contextRequirement3.Gender);
						}
						if (contextRequirement3.CommunityBundle != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetCommunityBundle(contextRequirement3.CommunityBundle);
						}
						if (contextRequirement3.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetStorytellerBool(contextRequirement3.StorytellerBool);
						}
						if (contextRequirement3.Level != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetLevel(contextRequirement3.Level);
						}
						if (contextRequirement3.DoNotUseForTargetting)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetDoNotUseForTargetting(contextRequirement3.DoNotUseForTargetting);
						}
						if (contextRequirement3.TownAutonomyRule != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetTownAutonomyRule(contextRequirement3.TownAutonomyRule);
						}
						if (contextRequirement3.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetTownAutonomyDestinationState(contextRequirement3.TownAutonomyDestinationState);
						}
						if (contextRequirement3.LotItemLayer != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetLotItemLayer(contextRequirement3.LotItemLayer);
						}
						if (contextRequirement3.FastTravelMethod != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetFastTravelMethod(contextRequirement3.FastTravelMethod);
						}
						if (contextRequirement3.ItemFinderRule != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetItemFinderRule(contextRequirement3.ItemFinderRule);
						}
						if (contextRequirement3.ItemSlotType != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetItemSlotType(contextRequirement3.ItemSlotType);
						}
						if (contextRequirement3.AllSlotMustBeAvailable)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetAllSlotMustBeAvailable(contextRequirement3.AllSlotMustBeAvailable);
						}
						if (contextRequirement3.CharacterGUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetCharacterGUID(contextRequirement3.CharacterGUID);
						}
						if (contextRequirement3.MustBeTrue)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetMustBeTrue(contextRequirement3.MustBeTrue);
						}
						if (contextRequirement3.ItemSpawnerGroup != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetItemSpawnerGroup(contextRequirement3.ItemSpawnerGroup);
						}
						if (contextRequirement3.FromCollection != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetFromCollection(contextRequirement3.FromCollection);
						}
						if (contextRequirement3.DistanceFromLot != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetDistanceFromLot(contextRequirement3.DistanceFromLot);
						}
						if (contextRequirement3.WithCurrentGroup)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetWithCurrentGroup(contextRequirement3.WithCurrentGroup);
						}
						if (contextRequirement3.WithAnyCharacter)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).WithOccupationRequirements_GetArrayElement(num3, gUID8)
								.SetWithAnyCharacter(contextRequirement3.WithAnyCharacter);
						}
					}
				}
				if (contextRequirement.KnownInformation != 0)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetKnownInformation(contextRequirement.KnownInformation);
				}
				if (contextRequirement.Letter != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetLetter(contextRequirement.Letter);
				}
				if (contextRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetSocialActivityCharacterState(contextRequirement.SocialActivityCharacterState);
				}
				if (contextRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetSocialClusterCharacterStatus(contextRequirement.SocialClusterCharacterStatus);
				}
				if (contextRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetSocialClusterStatus(contextRequirement.SocialClusterStatus);
				}
				if (contextRequirement.Secret != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetSecret(contextRequirement.Secret);
				}
				if (contextRequirement.StatusEffect != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetStatusEffect(contextRequirement.StatusEffect);
				}
				if (contextRequirement.OutcomeType != OutcomeType.None)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetOutcomeType(contextRequirement.OutcomeType);
				}
				if (contextRequirement.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetItemTarget(contextRequirement.ItemTarget);
				}
				if (contextRequirement.Goal != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetGoal(contextRequirement.Goal);
				}
				if (contextRequirement.CheckForAnyCharacterInHousehold)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetCheckForAnyCharacterInHousehold(contextRequirement.CheckForAnyCharacterInHousehold);
				}
				if (contextRequirement.Score != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetScore(contextRequirement.Score);
				}
				if (contextRequirement.MaximumScoreValue != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetMaximumScoreValue(contextRequirement.MaximumScoreValue);
				}
				if (contextRequirement.CharacterRequirement != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetCharacterRequirement(contextRequirement.CharacterRequirement);
				}
				if (contextRequirement.ModelType != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetModelType(contextRequirement.ModelType);
				}
				if (contextRequirement.LocatorTag != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetLocatorTag(contextRequirement.LocatorTag);
				}
				if (contextRequirement.LifeStage != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetLifeStage(contextRequirement.LifeStage);
				}
				if (contextRequirement.EmotionToIgnore != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetEmotionToIgnore(contextRequirement.EmotionToIgnore);
				}
				if (contextRequirement.Days != ScheduleDaysOfWeek.None)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetDays(contextRequirement.Days);
				}
				if (contextRequirement.SuccessRateBaseLevel != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetSuccessRateBaseLevel(contextRequirement.SuccessRateBaseLevel);
				}
				if (contextRequirement.SuccessRateModifiers != null)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SuccessRateModifiers_SetArraySize(contextRequirement.SuccessRateModifiers.Length);
					for (int num4 = 0; num4 < contextRequirement.SuccessRateModifiers.Length; num4++)
					{
						UlongAndGuid ulongAndGuid6 = contextRequirement.SuccessRateModifiers[num4];
						ulong gUID9 = ulongAndGuid6.GUID;
						if (ulongAndGuid6.GUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SuccessRateModifiers_GetArrayElement(num4, gUID9)
								.SetGUID(ulongAndGuid6.GUID);
						}
						if (ulongAndGuid6.Value != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SuccessRateModifiers_GetArrayElement(num4, gUID9)
								.SetValue(ulongAndGuid6.Value);
						}
					}
				}
				if (contextRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetCharacterConversationRole(contextRequirement.CharacterConversationRole);
				}
				if (contextRequirement.ConversationTag != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetConversationTag(contextRequirement.ConversationTag);
				}
				if (contextRequirement.CheckOnlyIdleCharacters)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetCheckOnlyIdleCharacters(contextRequirement.CheckOnlyIdleCharacters);
				}
				if (contextRequirement.MustBeDifferentActions)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetMustBeDifferentActions(contextRequirement.MustBeDifferentActions);
				}
				if (contextRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetMultipleRequirementConditionType(contextRequirement.MultipleRequirementConditionType);
				}
				if (contextRequirement.RandomValueMinIsDynamic)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetRandomValueMinIsDynamic(contextRequirement.RandomValueMinIsDynamic);
				}
				if (contextRequirement.RandomValueMaxIsDynamic)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMaxIsDynamic);
				}
				if (contextRequirement.RandomValueMin != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetRandomValueMin(contextRequirement.RandomValueMin);
				}
				if (contextRequirement.RandomValueMax != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetRandomValueMax(contextRequirement.RandomValueMax);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement != null)
				{
					if (contextRequirement.RandomValueMinDynamicRequirement.GUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetGUID(contextRequirement.RandomValueMinDynamicRequirement.GUID);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetType(contextRequirement.RandomValueMinDynamicRequirement.Type);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.IgnoringSelf)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetIgnoringSelf(contextRequirement.RandomValueMinDynamicRequirement.IgnoringSelf);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetOneSideOfPairMustBeInHousehold(contextRequirement.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RecentAction != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetRecentAction(contextRequirement.RandomValueMinDynamicRequirement.RecentAction);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RelationshipLabel != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetRelationshipLabel(contextRequirement.RandomValueMinDynamicRequirement.RelationshipLabel);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetRelationshipLabelUseEquivalences(contextRequirement.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.WithRelationshipLabel != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetWithRelationshipLabel(contextRequirement.RandomValueMinDynamicRequirement.WithRelationshipLabel);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetOtherCharacterMustBeInHousehold(contextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Skill != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetSkill(contextRequirement.RandomValueMinDynamicRequirement.Skill);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemSkinType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetItemSkinType(contextRequirement.RandomValueMinDynamicRequirement.ItemSkinType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetSkinSkillRequirementProperty(contextRequirement.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.InteractionSkin != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetInteractionSkin(contextRequirement.RandomValueMinDynamicRequirement.InteractionSkin);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetIgnoreKnowledgeSkills(contextRequirement.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.WithLevelRequirement)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetWithLevelRequirement(contextRequirement.RandomValueMinDynamicRequirement.WithLevelRequirement);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetSkillLevelingRequirementRule(contextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetSkillLevelingRequirementValue(contextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Want != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetWant(contextRequirement.RandomValueMinDynamicRequirement.Want);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Aura != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetAura(contextRequirement.RandomValueMinDynamicRequirement.Aura);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Occupation != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetOccupation(contextRequirement.RandomValueMinDynamicRequirement.Occupation);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetOccupationType(contextRequirement.RandomValueMinDynamicRequirement.OccupationType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OccupationUnlockable != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetOccupationUnlockable(contextRequirement.RandomValueMinDynamicRequirement.OccupationUnlockable);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetIsUnlockableFromPresentOccupation(contextRequirement.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetOccupationFrom(contextRequirement.RandomValueMinDynamicRequirement.OccupationFrom);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MinLevel != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetMinLevel(contextRequirement.RandomValueMinDynamicRequirement.MinLevel);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CompanyTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetCompanyTag(contextRequirement.RandomValueMinDynamicRequirement.CompanyTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Company != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetCompany(contextRequirement.RandomValueMinDynamicRequirement.Company);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Domain != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetDomain(contextRequirement.RandomValueMinDynamicRequirement.Domain);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Interaction != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetInteraction(contextRequirement.RandomValueMinDynamicRequirement.Interaction);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.InteractionGroup != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetInteractionGroup(contextRequirement.RandomValueMinDynamicRequirement.InteractionGroup);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetInteractionGroupToIgnore(contextRequirement.RandomValueMinDynamicRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemState != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetItemState(contextRequirement.RandomValueMinDynamicRequirement.ItemState);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.PersonalityTrait != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetPersonalityTrait(contextRequirement.RandomValueMinDynamicRequirement.PersonalityTrait);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetOtherPersonalityTrait(contextRequirement.RandomValueMinDynamicRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetPersonalityTraitCategory(contextRequirement.RandomValueMinDynamicRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.LotType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetLotType(contextRequirement.RandomValueMinDynamicRequirement.LotType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.IsLotTypeForbidden)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetIsLotTypeForbidden(contextRequirement.RandomValueMinDynamicRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Need != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetNeed(contextRequirement.RandomValueMinDynamicRequirement.Need);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetRandomSeedType(contextRequirement.RandomValueMinDynamicRequirement.RandomSeedType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ValueFrom != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetValueFrom(contextRequirement.RandomValueMinDynamicRequirement.ValueFrom);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetNumberOfSkillsToHaveLeveled(contextRequirement.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Emotion != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetEmotion(contextRequirement.RandomValueMinDynamicRequirement.Emotion);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.PositiveEmotion)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetPositiveEmotion(contextRequirement.RandomValueMinDynamicRequirement.PositiveEmotion);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.BrainLogicGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetBrainLogicGUID(contextRequirement.RandomValueMinDynamicRequirement.BrainLogicGUID);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetEmotionsInControl(contextRequirement.RandomValueMinDynamicRequirement.EmotionsInControl);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.BodySlider != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetBodySlider(contextRequirement.RandomValueMinDynamicRequirement.BodySlider);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TogetherCard != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetTogetherCard(contextRequirement.RandomValueMinDynamicRequirement.TogetherCard);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TogetherCardCategory != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetTogetherCardCategory(contextRequirement.RandomValueMinDynamicRequirement.TogetherCardCategory);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CheckLevelValue)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetCheckLevelValue(contextRequirement.RandomValueMinDynamicRequirement.CheckLevelValue);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetRule(contextRequirement.RandomValueMinDynamicRequirement.Rule);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Value != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetValue(contextRequirement.RandomValueMinDynamicRequirement.Value);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetNumberOfItemsRule(contextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsRule);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetNumberOfItemsValue(contextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsValue);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MinutesValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetMinutesValue(contextRequirement.RandomValueMinDynamicRequirement.MinutesValue);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetTimeOfDayMinimum(contextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetTimeOfDayMaximum(contextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetMemoryType(contextRequirement.RandomValueMinDynamicRequirement.MemoryType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Interval != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetInterval(contextRequirement.RandomValueMinDynamicRequirement.Interval);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CheckInside)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetCheckInside(contextRequirement.RandomValueMinDynamicRequirement.CheckInside);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemTag)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetTargettingSpecificItemTag(contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CatalogueItem != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetCatalogueItem(contextRequirement.RandomValueMinDynamicRequirement.CatalogueItem);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CatalogueItemTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetCatalogueItemTag(contextRequirement.RandomValueMinDynamicRequirement.CatalogueItemTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkin(contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemSkin != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetItemSkin(contextRequirement.RandomValueMinDynamicRequirement.ItemSkin);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkinProperty(contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SkinPropertyTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetSkinPropertyTag(contextRequirement.RandomValueMinDynamicRequirement.SkinPropertyTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Price != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetPrice(contextRequirement.RandomValueMinDynamicRequirement.Price);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Equipment != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetEquipment(contextRequirement.RandomValueMinDynamicRequirement.Equipment);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.EquipmentTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetEquipmentTag(contextRequirement.RandomValueMinDynamicRequirement.EquipmentTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.NewspaperArticle != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetNewspaperArticle(contextRequirement.RandomValueMinDynamicRequirement.NewspaperArticle);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetNumberOfIssuesSinceLastPublished(contextRequirement.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetTimePeriodSinceInMinutes(contextRequirement.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetOnlyCheckActiveOccupations(contextRequirement.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.KnownInformation != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetKnownInformation(contextRequirement.RandomValueMinDynamicRequirement.KnownInformation);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Letter != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetLetter(contextRequirement.RandomValueMinDynamicRequirement.Letter);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetSocialActivityCharacterState(contextRequirement.RandomValueMinDynamicRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetSocialClusterCharacterStatus(contextRequirement.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetSocialClusterStatus(contextRequirement.RandomValueMinDynamicRequirement.SocialClusterStatus);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Secret != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetSecret(contextRequirement.RandomValueMinDynamicRequirement.Secret);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.StatusEffect != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetStatusEffect(contextRequirement.RandomValueMinDynamicRequirement.StatusEffect);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetOutcomeType(contextRequirement.RandomValueMinDynamicRequirement.OutcomeType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetItemTarget(contextRequirement.RandomValueMinDynamicRequirement.ItemTarget);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Goal != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetGoal(contextRequirement.RandomValueMinDynamicRequirement.Goal);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetCheckForAnyCharacterInHousehold(contextRequirement.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Score != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetScore(contextRequirement.RandomValueMinDynamicRequirement.Score);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MaximumScoreValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetMaximumScoreValue(contextRequirement.RandomValueMinDynamicRequirement.MaximumScoreValue);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CharacterRequirement != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetCharacterRequirement(contextRequirement.RandomValueMinDynamicRequirement.CharacterRequirement);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ModelType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetModelType(contextRequirement.RandomValueMinDynamicRequirement.ModelType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.LocatorTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetLocatorTag(contextRequirement.RandomValueMinDynamicRequirement.LocatorTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.LifeStage != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetLifeStage(contextRequirement.RandomValueMinDynamicRequirement.LifeStage);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.EmotionToIgnore != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetEmotionToIgnore(contextRequirement.RandomValueMinDynamicRequirement.EmotionToIgnore);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetDays(contextRequirement.RandomValueMinDynamicRequirement.Days);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetSuccessRateBaseLevel(contextRequirement.RandomValueMinDynamicRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetCharacterConversationRole(contextRequirement.RandomValueMinDynamicRequirement.CharacterConversationRole);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ConversationTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetConversationTag(contextRequirement.RandomValueMinDynamicRequirement.ConversationTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetCheckOnlyIdleCharacters(contextRequirement.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MustBeDifferentActions)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetMustBeDifferentActions(contextRequirement.RandomValueMinDynamicRequirement.MustBeDifferentActions);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetMultipleRequirementConditionType(contextRequirement.RandomValueMinDynamicRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetRandomValueMinIsDynamic(contextRequirement.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueMin != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetRandomValueMin(contextRequirement.RandomValueMinDynamicRequirement.RandomValueMin);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueMax != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetRandomValueMax(contextRequirement.RandomValueMinDynamicRequirement.RandomValueMax);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueWeighted)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetRandomValueWeighted(contextRequirement.RandomValueMinDynamicRequirement.RandomValueWeighted);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RoundToInt)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetRoundToInt(contextRequirement.RandomValueMinDynamicRequirement.RoundToInt);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TogetherCardMustSucceed)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetTogetherCardMustSucceed(contextRequirement.RandomValueMinDynamicRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SpecialLot != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetSpecialLot(contextRequirement.RandomValueMinDynamicRequirement.SpecialLot);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Gender != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetGender(contextRequirement.RandomValueMinDynamicRequirement.Gender);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CommunityBundle != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetCommunityBundle(contextRequirement.RandomValueMinDynamicRequirement.CommunityBundle);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetStorytellerBool(contextRequirement.RandomValueMinDynamicRequirement.StorytellerBool);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Level != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetLevel(contextRequirement.RandomValueMinDynamicRequirement.Level);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.DoNotUseForTargetting)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetDoNotUseForTargetting(contextRequirement.RandomValueMinDynamicRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TownAutonomyRule != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetTownAutonomyRule(contextRequirement.RandomValueMinDynamicRequirement.TownAutonomyRule);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetTownAutonomyDestinationState(contextRequirement.RandomValueMinDynamicRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.LotItemLayer != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetLotItemLayer(contextRequirement.RandomValueMinDynamicRequirement.LotItemLayer);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.FastTravelMethod != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetFastTravelMethod(contextRequirement.RandomValueMinDynamicRequirement.FastTravelMethod);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemFinderRule != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetItemFinderRule(contextRequirement.RandomValueMinDynamicRequirement.ItemFinderRule);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemSlotType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetItemSlotType(contextRequirement.RandomValueMinDynamicRequirement.ItemSlotType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetAllSlotMustBeAvailable(contextRequirement.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CharacterGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetCharacterGUID(contextRequirement.RandomValueMinDynamicRequirement.CharacterGUID);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MustBeTrue)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetMustBeTrue(contextRequirement.RandomValueMinDynamicRequirement.MustBeTrue);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetItemSpawnerGroup(contextRequirement.RandomValueMinDynamicRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.FromCollection != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetFromCollection(contextRequirement.RandomValueMinDynamicRequirement.FromCollection);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.DistanceFromLot != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetDistanceFromLot(contextRequirement.RandomValueMinDynamicRequirement.DistanceFromLot);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.WithCurrentGroup)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetWithCurrentGroup(contextRequirement.RandomValueMinDynamicRequirement.WithCurrentGroup);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.WithAnyCharacter)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMinDynamicRequirement.SetWithAnyCharacter(contextRequirement.RandomValueMinDynamicRequirement.WithAnyCharacter);
					}
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement != null)
				{
					if (contextRequirement.RandomValueMaxDynamicRequirement.GUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetGUID(contextRequirement.RandomValueMaxDynamicRequirement.GUID);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetType(contextRequirement.RandomValueMaxDynamicRequirement.Type);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.IgnoringSelf)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetIgnoringSelf(contextRequirement.RandomValueMaxDynamicRequirement.IgnoringSelf);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetOneSideOfPairMustBeInHousehold(contextRequirement.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RecentAction != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetRecentAction(contextRequirement.RandomValueMaxDynamicRequirement.RecentAction);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabel != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetRelationshipLabel(contextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabel);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetRelationshipLabelUseEquivalences(contextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.WithRelationshipLabel != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetWithRelationshipLabel(contextRequirement.RandomValueMaxDynamicRequirement.WithRelationshipLabel);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetOtherCharacterMustBeInHousehold(contextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Skill != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetSkill(contextRequirement.RandomValueMaxDynamicRequirement.Skill);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemSkinType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetItemSkinType(contextRequirement.RandomValueMaxDynamicRequirement.ItemSkinType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetSkinSkillRequirementProperty(contextRequirement.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.InteractionSkin != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetInteractionSkin(contextRequirement.RandomValueMaxDynamicRequirement.InteractionSkin);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetIgnoreKnowledgeSkills(contextRequirement.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.WithLevelRequirement)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetWithLevelRequirement(contextRequirement.RandomValueMaxDynamicRequirement.WithLevelRequirement);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementRule(contextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementValue(contextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Want != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetWant(contextRequirement.RandomValueMaxDynamicRequirement.Want);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Aura != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetAura(contextRequirement.RandomValueMaxDynamicRequirement.Aura);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Occupation != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetOccupation(contextRequirement.RandomValueMaxDynamicRequirement.Occupation);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetOccupationType(contextRequirement.RandomValueMaxDynamicRequirement.OccupationType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OccupationUnlockable != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetOccupationUnlockable(contextRequirement.RandomValueMaxDynamicRequirement.OccupationUnlockable);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetIsUnlockableFromPresentOccupation(contextRequirement.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetOccupationFrom(contextRequirement.RandomValueMaxDynamicRequirement.OccupationFrom);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MinLevel != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetMinLevel(contextRequirement.RandomValueMaxDynamicRequirement.MinLevel);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CompanyTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetCompanyTag(contextRequirement.RandomValueMaxDynamicRequirement.CompanyTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Company != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetCompany(contextRequirement.RandomValueMaxDynamicRequirement.Company);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Domain != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetDomain(contextRequirement.RandomValueMaxDynamicRequirement.Domain);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Interaction != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetInteraction(contextRequirement.RandomValueMaxDynamicRequirement.Interaction);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.InteractionGroup != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetInteractionGroup(contextRequirement.RandomValueMaxDynamicRequirement.InteractionGroup);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetInteractionGroupToIgnore(contextRequirement.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemState != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetItemState(contextRequirement.RandomValueMaxDynamicRequirement.ItemState);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.PersonalityTrait != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetPersonalityTrait(contextRequirement.RandomValueMaxDynamicRequirement.PersonalityTrait);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetOtherPersonalityTrait(contextRequirement.RandomValueMaxDynamicRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetPersonalityTraitCategory(contextRequirement.RandomValueMaxDynamicRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.LotType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetLotType(contextRequirement.RandomValueMaxDynamicRequirement.LotType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.IsLotTypeForbidden)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetIsLotTypeForbidden(contextRequirement.RandomValueMaxDynamicRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Need != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetNeed(contextRequirement.RandomValueMaxDynamicRequirement.Need);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetRandomSeedType(contextRequirement.RandomValueMaxDynamicRequirement.RandomSeedType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ValueFrom != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetValueFrom(contextRequirement.RandomValueMaxDynamicRequirement.ValueFrom);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetNumberOfSkillsToHaveLeveled(contextRequirement.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Emotion != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetEmotion(contextRequirement.RandomValueMaxDynamicRequirement.Emotion);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.PositiveEmotion)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetPositiveEmotion(contextRequirement.RandomValueMaxDynamicRequirement.PositiveEmotion);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.BrainLogicGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetBrainLogicGUID(contextRequirement.RandomValueMaxDynamicRequirement.BrainLogicGUID);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetEmotionsInControl(contextRequirement.RandomValueMaxDynamicRequirement.EmotionsInControl);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.BodySlider != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetBodySlider(contextRequirement.RandomValueMaxDynamicRequirement.BodySlider);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TogetherCard != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetTogetherCard(contextRequirement.RandomValueMaxDynamicRequirement.TogetherCard);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TogetherCardCategory != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetTogetherCardCategory(contextRequirement.RandomValueMaxDynamicRequirement.TogetherCardCategory);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CheckLevelValue)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetCheckLevelValue(contextRequirement.RandomValueMaxDynamicRequirement.CheckLevelValue);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetRule(contextRequirement.RandomValueMaxDynamicRequirement.Rule);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Value != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetValue(contextRequirement.RandomValueMaxDynamicRequirement.Value);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetNumberOfItemsRule(contextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsRule);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetNumberOfItemsValue(contextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsValue);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MinutesValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetMinutesValue(contextRequirement.RandomValueMaxDynamicRequirement.MinutesValue);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetTimeOfDayMinimum(contextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetTimeOfDayMaximum(contextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetMemoryType(contextRequirement.RandomValueMaxDynamicRequirement.MemoryType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Interval != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetInterval(contextRequirement.RandomValueMaxDynamicRequirement.Interval);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CheckInside)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetCheckInside(contextRequirement.RandomValueMaxDynamicRequirement.CheckInside);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemTag(contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CatalogueItem != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetCatalogueItem(contextRequirement.RandomValueMaxDynamicRequirement.CatalogueItem);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CatalogueItemTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetCatalogueItemTag(contextRequirement.RandomValueMaxDynamicRequirement.CatalogueItemTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkin(contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemSkin != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetItemSkin(contextRequirement.RandomValueMaxDynamicRequirement.ItemSkin);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkinProperty(contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SkinPropertyTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetSkinPropertyTag(contextRequirement.RandomValueMaxDynamicRequirement.SkinPropertyTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Price != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetPrice(contextRequirement.RandomValueMaxDynamicRequirement.Price);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Equipment != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetEquipment(contextRequirement.RandomValueMaxDynamicRequirement.Equipment);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.EquipmentTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetEquipmentTag(contextRequirement.RandomValueMaxDynamicRequirement.EquipmentTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.NewspaperArticle != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetNewspaperArticle(contextRequirement.RandomValueMaxDynamicRequirement.NewspaperArticle);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetNumberOfIssuesSinceLastPublished(contextRequirement.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetTimePeriodSinceInMinutes(contextRequirement.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetOnlyCheckActiveOccupations(contextRequirement.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.KnownInformation != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetKnownInformation(contextRequirement.RandomValueMaxDynamicRequirement.KnownInformation);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Letter != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetLetter(contextRequirement.RandomValueMaxDynamicRequirement.Letter);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetSocialActivityCharacterState(contextRequirement.RandomValueMaxDynamicRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetSocialClusterCharacterStatus(contextRequirement.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetSocialClusterStatus(contextRequirement.RandomValueMaxDynamicRequirement.SocialClusterStatus);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Secret != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetSecret(contextRequirement.RandomValueMaxDynamicRequirement.Secret);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.StatusEffect != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetStatusEffect(contextRequirement.RandomValueMaxDynamicRequirement.StatusEffect);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetOutcomeType(contextRequirement.RandomValueMaxDynamicRequirement.OutcomeType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetItemTarget(contextRequirement.RandomValueMaxDynamicRequirement.ItemTarget);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Goal != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetGoal(contextRequirement.RandomValueMaxDynamicRequirement.Goal);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetCheckForAnyCharacterInHousehold(contextRequirement.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Score != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetScore(contextRequirement.RandomValueMaxDynamicRequirement.Score);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MaximumScoreValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetMaximumScoreValue(contextRequirement.RandomValueMaxDynamicRequirement.MaximumScoreValue);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CharacterRequirement != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetCharacterRequirement(contextRequirement.RandomValueMaxDynamicRequirement.CharacterRequirement);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ModelType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetModelType(contextRequirement.RandomValueMaxDynamicRequirement.ModelType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.LocatorTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetLocatorTag(contextRequirement.RandomValueMaxDynamicRequirement.LocatorTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.LifeStage != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetLifeStage(contextRequirement.RandomValueMaxDynamicRequirement.LifeStage);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.EmotionToIgnore != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetEmotionToIgnore(contextRequirement.RandomValueMaxDynamicRequirement.EmotionToIgnore);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetDays(contextRequirement.RandomValueMaxDynamicRequirement.Days);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetSuccessRateBaseLevel(contextRequirement.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetCharacterConversationRole(contextRequirement.RandomValueMaxDynamicRequirement.CharacterConversationRole);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ConversationTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetConversationTag(contextRequirement.RandomValueMaxDynamicRequirement.ConversationTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetCheckOnlyIdleCharacters(contextRequirement.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MustBeDifferentActions)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetMustBeDifferentActions(contextRequirement.RandomValueMaxDynamicRequirement.MustBeDifferentActions);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetMultipleRequirementConditionType(contextRequirement.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetRandomValueMinIsDynamic(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMin != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetRandomValueMin(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMin);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMax != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetRandomValueMax(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMax);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueWeighted)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetRandomValueWeighted(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueWeighted);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RoundToInt)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetRoundToInt(contextRequirement.RandomValueMaxDynamicRequirement.RoundToInt);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetTogetherCardMustSucceed(contextRequirement.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SpecialLot != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetSpecialLot(contextRequirement.RandomValueMaxDynamicRequirement.SpecialLot);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Gender != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetGender(contextRequirement.RandomValueMaxDynamicRequirement.Gender);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CommunityBundle != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetCommunityBundle(contextRequirement.RandomValueMaxDynamicRequirement.CommunityBundle);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetStorytellerBool(contextRequirement.RandomValueMaxDynamicRequirement.StorytellerBool);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Level != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetLevel(contextRequirement.RandomValueMaxDynamicRequirement.Level);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.DoNotUseForTargetting)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetDoNotUseForTargetting(contextRequirement.RandomValueMaxDynamicRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyRule != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetTownAutonomyRule(contextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyRule);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetTownAutonomyDestinationState(contextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.LotItemLayer != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetLotItemLayer(contextRequirement.RandomValueMaxDynamicRequirement.LotItemLayer);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.FastTravelMethod != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetFastTravelMethod(contextRequirement.RandomValueMaxDynamicRequirement.FastTravelMethod);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemFinderRule != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetItemFinderRule(contextRequirement.RandomValueMaxDynamicRequirement.ItemFinderRule);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemSlotType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetItemSlotType(contextRequirement.RandomValueMaxDynamicRequirement.ItemSlotType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetAllSlotMustBeAvailable(contextRequirement.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CharacterGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetCharacterGUID(contextRequirement.RandomValueMaxDynamicRequirement.CharacterGUID);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MustBeTrue)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetMustBeTrue(contextRequirement.RandomValueMaxDynamicRequirement.MustBeTrue);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetItemSpawnerGroup(contextRequirement.RandomValueMaxDynamicRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.FromCollection != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetFromCollection(contextRequirement.RandomValueMaxDynamicRequirement.FromCollection);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.DistanceFromLot != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetDistanceFromLot(contextRequirement.RandomValueMaxDynamicRequirement.DistanceFromLot);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.WithCurrentGroup)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetWithCurrentGroup(contextRequirement.RandomValueMaxDynamicRequirement.WithCurrentGroup);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.WithAnyCharacter)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).RandomValueMaxDynamicRequirement.SetWithAnyCharacter(contextRequirement.RandomValueMaxDynamicRequirement.WithAnyCharacter);
					}
				}
				if (contextRequirement.RandomValueWeighted)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetRandomValueWeighted(contextRequirement.RandomValueWeighted);
				}
				if (contextRequirement.RoundToInt)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetRoundToInt(contextRequirement.RoundToInt);
				}
				if (contextRequirement.TogetherCardMustSucceed)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetTogetherCardMustSucceed(contextRequirement.TogetherCardMustSucceed);
				}
				if (contextRequirement.SpecialLot != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetSpecialLot(contextRequirement.SpecialLot);
				}
				if (contextRequirement.Gender != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetGender(contextRequirement.Gender);
				}
				if (contextRequirement.AutonomyTags != null)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).AutonomyTags_SetArraySize(contextRequirement.AutonomyTags.Length);
					for (int num5 = 0; num5 < contextRequirement.AutonomyTags.Length; num5++)
					{
						UlongAndGuid ulongAndGuid7 = contextRequirement.AutonomyTags[num5];
						ulong gUID10 = ulongAndGuid7.GUID;
						if (ulongAndGuid7.GUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).AutonomyTags_GetArrayElement(num5, gUID10)
								.SetGUID(ulongAndGuid7.GUID);
						}
						if (ulongAndGuid7.Value != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).AutonomyTags_GetArrayElement(num5, gUID10)
								.SetValue(ulongAndGuid7.Value);
						}
					}
				}
				if (contextRequirement.CommunityBundle != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetCommunityBundle(contextRequirement.CommunityBundle);
				}
				if (contextRequirement.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetStorytellerBool(contextRequirement.StorytellerBool);
				}
				if (contextRequirement.Level != 0)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetLevel(contextRequirement.Level);
				}
				if (contextRequirement.DoNotUseForTargetting)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetDoNotUseForTargetting(contextRequirement.DoNotUseForTargetting);
				}
				if (contextRequirement.TownAutonomyRule != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetTownAutonomyRule(contextRequirement.TownAutonomyRule);
				}
				if (contextRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetTownAutonomyDestinationState(contextRequirement.TownAutonomyDestinationState);
				}
				if (contextRequirement.LotItemLayer != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetLotItemLayer(contextRequirement.LotItemLayer);
				}
				if (contextRequirement.FastTravelMethod != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetFastTravelMethod(contextRequirement.FastTravelMethod);
				}
				if (contextRequirement.ItemFinderRule != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetItemFinderRule(contextRequirement.ItemFinderRule);
				}
				if (contextRequirement.ItemSlotType != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetItemSlotType(contextRequirement.ItemSlotType);
				}
				if (contextRequirement.AllSlotMustBeAvailable)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetAllSlotMustBeAvailable(contextRequirement.AllSlotMustBeAvailable);
				}
				if (contextRequirement.CharacterGUID != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetCharacterGUID(contextRequirement.CharacterGUID);
				}
				if (contextRequirement.MustBeTrue)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetMustBeTrue(contextRequirement.MustBeTrue);
				}
				if (contextRequirement.ItemSpawnerGroup != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetItemSpawnerGroup(contextRequirement.ItemSpawnerGroup);
				}
				if (contextRequirement.FromCollection != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetFromCollection(contextRequirement.FromCollection);
				}
				if (contextRequirement.DistanceFromLot != 0f)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetDistanceFromLot(contextRequirement.DistanceFromLot);
				}
				if (contextRequirement.WithCurrentGroup)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetWithCurrentGroup(contextRequirement.WithCurrentGroup);
				}
				if (contextRequirement.WithAnyCharacter)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).RequirementsForPickingThisCard_GetArrayElement(i, gUID).SetWithAnyCharacter(contextRequirement.WithAnyCharacter);
				}
			}
		}
		if (item.ReferencedRequirements != null)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).ReferencedRequirements_SetArraySize(item.ReferencedRequirements.Length);
			for (int num6 = 0; num6 < item.ReferencedRequirements.Length; num6++)
			{
				UlongAndGuid ulongAndGuid8 = item.ReferencedRequirements[num6];
				ulong gUID11 = ulongAndGuid8.GUID;
				if (ulongAndGuid8.GUID != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).ReferencedRequirements_GetArrayElement(num6, gUID11).SetGUID(ulongAndGuid8.GUID);
				}
				if (ulongAndGuid8.Value != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).ReferencedRequirements_GetArrayElement(num6, gUID11).SetValue(ulongAndGuid8.Value);
				}
			}
		}
		if (item.CanBeUsedByLifestage != 0L)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetCanBeUsedByLifestage(item.CanBeUsedByLifestage);
		}
		if (item.CanAffectLifestage != 0L)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetCanAffectLifestage(item.CanAffectLifestage);
		}
		if (item.Replies != null)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).Replies_SetArraySize(item.Replies.Length);
			for (int num7 = 0; num7 < item.Replies.Length; num7++)
			{
				UlongAndGuid ulongAndGuid9 = item.Replies[num7];
				ulong gUID12 = ulongAndGuid9.GUID;
				if (ulongAndGuid9.GUID != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).Replies_GetArrayElement(num7, gUID12).SetGUID(ulongAndGuid9.GUID);
				}
				if (ulongAndGuid9.Value != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).Replies_GetArrayElement(num7, gUID12).SetValue(ulongAndGuid9.Value);
				}
			}
		}
		if (item.ForceAppearing)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetForceAppearing(item.ForceAppearing);
		}
		if (item.CardWeight != 0L)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetCardWeight(item.CardWeight);
		}
		if (item.CanBeOfferedToManyCharactersAtATime)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetCanBeOfferedToManyCharactersAtATime(item.CanBeOfferedToManyCharactersAtATime);
		}
		if (item.OverridesCooldown)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetOverridesCooldown(item.OverridesCooldown);
		}
		if (item.OverridenCooldown != 0f)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetOverridenCooldown(item.OverridenCooldown);
		}
		if (item.OutcomesLogic != null)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_SetArraySize(item.OutcomesLogic.Length);
			for (int num8 = 0; num8 < item.OutcomesLogic.Length; num8++)
			{
				BrainLogicLine brainLogicLine = item.OutcomesLogic[num8];
				ulong gUID13 = brainLogicLine.GUID;
				if (brainLogicLine.GUID != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).SetGUID(brainLogicLine.GUID);
				}
				if (brainLogicLine.LogicType != BrainLogicType.DO)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).SetLogicType(brainLogicLine.LogicType);
				}
				if (brainLogicLine.ContextRequirement != null)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_SetArraySize(brainLogicLine.ContextRequirement.Length);
					for (int num9 = 0; num9 < brainLogicLine.ContextRequirement.Length; num9++)
					{
						ContextRequirement contextRequirement4 = brainLogicLine.ContextRequirement[num9];
						ulong gUID14 = contextRequirement4.GUID;
						if (contextRequirement4.GUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetGUID(contextRequirement4.GUID);
						}
						if (contextRequirement4.Type != ContextRequirementType.Undefined)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetType(contextRequirement4.Type);
						}
						if (contextRequirement4.IgnoringSelf)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetIgnoringSelf(contextRequirement4.IgnoringSelf);
						}
						if (contextRequirement4.OneSideOfPairMustBeInHousehold)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement4.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement4.RecentAction != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetRecentAction(contextRequirement4.RecentAction);
						}
						if (contextRequirement4.RelationshipLabel != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetRelationshipLabel(contextRequirement4.RelationshipLabel);
						}
						if (contextRequirement4.RelationshipLabelUseEquivalences)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetRelationshipLabelUseEquivalences(contextRequirement4.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement4.WithRelationshipLabel != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetWithRelationshipLabel(contextRequirement4.WithRelationshipLabel);
						}
						if (contextRequirement4.OtherCharacterMustBeInHousehold)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetOtherCharacterMustBeInHousehold(contextRequirement4.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement4.OtherCharacterMustNotBeInHousehold)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement4.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement4.Skill != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetSkill(contextRequirement4.Skill);
						}
						if (contextRequirement4.ItemSkinType != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetItemSkinType(contextRequirement4.ItemSkinType);
						}
						if (contextRequirement4.SkinSkillRequirementProperty != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetSkinSkillRequirementProperty(contextRequirement4.SkinSkillRequirementProperty);
						}
						if (contextRequirement4.InteractionSkin != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetInteractionSkin(contextRequirement4.InteractionSkin);
						}
						if (contextRequirement4.IgnoreKnowledgeSkills)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetIgnoreKnowledgeSkills(contextRequirement4.IgnoreKnowledgeSkills);
						}
						if (contextRequirement4.WithLevelRequirement)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetWithLevelRequirement(contextRequirement4.WithLevelRequirement);
						}
						if (contextRequirement4.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetSkillLevelingRequirementRule(contextRequirement4.SkillLevelingRequirementRule);
						}
						if (contextRequirement4.SkillLevelingRequirementValue != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetSkillLevelingRequirementValue(contextRequirement4.SkillLevelingRequirementValue);
						}
						if (contextRequirement4.Want != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetWant(contextRequirement4.Want);
						}
						if (contextRequirement4.Aura != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetAura(contextRequirement4.Aura);
						}
						if (contextRequirement4.Occupation != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetOccupation(contextRequirement4.Occupation);
						}
						if (contextRequirement4.OccupationType != SchoolJobTypes.Job)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetOccupationType(contextRequirement4.OccupationType);
						}
						if (contextRequirement4.OccupationUnlockable != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetOccupationUnlockable(contextRequirement4.OccupationUnlockable);
						}
						if (contextRequirement4.IsUnlockableFromPresentOccupation)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetIsUnlockableFromPresentOccupation(contextRequirement4.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement4.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetOccupationFrom(contextRequirement4.OccupationFrom);
						}
						if (contextRequirement4.MinLevel != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetMinLevel(contextRequirement4.MinLevel);
						}
						if (contextRequirement4.CompanyTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetCompanyTag(contextRequirement4.CompanyTag);
						}
						if (contextRequirement4.Company != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetCompany(contextRequirement4.Company);
						}
						if (contextRequirement4.Domain != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetDomain(contextRequirement4.Domain);
						}
						if (contextRequirement4.Interaction != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetInteraction(contextRequirement4.Interaction);
						}
						if (contextRequirement4.InteractionGroup != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetInteractionGroup(contextRequirement4.InteractionGroup);
						}
						if (contextRequirement4.InteractionGroupToIgnore != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetInteractionGroupToIgnore(contextRequirement4.InteractionGroupToIgnore);
						}
						if (contextRequirement4.ItemState != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetItemState(contextRequirement4.ItemState);
						}
						if (contextRequirement4.PersonalityTrait != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetPersonalityTrait(contextRequirement4.PersonalityTrait);
						}
						if (contextRequirement4.OtherPersonalityTrait != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetOtherPersonalityTrait(contextRequirement4.OtherPersonalityTrait);
						}
						if (contextRequirement4.PersonalityTraitCategory != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetPersonalityTraitCategory(contextRequirement4.PersonalityTraitCategory);
						}
						if (contextRequirement4.LotType != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetLotType(contextRequirement4.LotType);
						}
						if (contextRequirement4.IsLotTypeForbidden)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetIsLotTypeForbidden(contextRequirement4.IsLotTypeForbidden);
						}
						if (contextRequirement4.Need != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetNeed(contextRequirement4.Need);
						}
						if (contextRequirement4.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetRandomSeedType(contextRequirement4.RandomSeedType);
						}
						if (contextRequirement4.ValueFrom != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetValueFrom(contextRequirement4.ValueFrom);
						}
						if (contextRequirement4.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement4.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement4.Emotion != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetEmotion(contextRequirement4.Emotion);
						}
						if (contextRequirement4.PositiveEmotion)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetPositiveEmotion(contextRequirement4.PositiveEmotion);
						}
						if (contextRequirement4.BrainLogicGUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetBrainLogicGUID(contextRequirement4.BrainLogicGUID);
						}
						if (contextRequirement4.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetEmotionsInControl(contextRequirement4.EmotionsInControl);
						}
						if (contextRequirement4.BodySlider != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetBodySlider(contextRequirement4.BodySlider);
						}
						if (contextRequirement4.TogetherCard != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetTogetherCard(contextRequirement4.TogetherCard);
						}
						if (contextRequirement4.TogetherCardCategory != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetTogetherCardCategory(contextRequirement4.TogetherCardCategory);
						}
						if (contextRequirement4.CheckLevelValue)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetCheckLevelValue(contextRequirement4.CheckLevelValue);
						}
						if (contextRequirement4.Rule != ComparaisonOperator.LessThan)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetRule(contextRequirement4.Rule);
						}
						if (contextRequirement4.Value != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetValue(contextRequirement4.Value);
						}
						if (contextRequirement4.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetNumberOfItemsRule(contextRequirement4.NumberOfItemsRule);
						}
						if (contextRequirement4.NumberOfItemsValue != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetNumberOfItemsValue(contextRequirement4.NumberOfItemsValue);
						}
						if (contextRequirement4.MinutesValue != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetMinutesValue(contextRequirement4.MinutesValue);
						}
						if (contextRequirement4.TimeOfDayMinimum != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetTimeOfDayMinimum(contextRequirement4.TimeOfDayMinimum);
						}
						if (contextRequirement4.TimeOfDayMaximum != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetTimeOfDayMaximum(contextRequirement4.TimeOfDayMaximum);
						}
						if (contextRequirement4.MemoryType != MemoryLogType.Action)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetMemoryType(contextRequirement4.MemoryType);
						}
						if (contextRequirement4.Interval != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetInterval(contextRequirement4.Interval);
						}
						if (contextRequirement4.CheckInside)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetCheckInside(contextRequirement4.CheckInside);
						}
						if (contextRequirement4.TargettingSpecificItemTag)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetTargettingSpecificItemTag(contextRequirement4.TargettingSpecificItemTag);
						}
						if (contextRequirement4.CatalogueItem != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetCatalogueItem(contextRequirement4.CatalogueItem);
						}
						if (contextRequirement4.CatalogueItemTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetCatalogueItemTag(contextRequirement4.CatalogueItemTag);
						}
						if (contextRequirement4.TargettingSpecificItemSkin)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetTargettingSpecificItemSkin(contextRequirement4.TargettingSpecificItemSkin);
						}
						if (contextRequirement4.ItemSkin != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetItemSkin(contextRequirement4.ItemSkin);
						}
						if (contextRequirement4.TargettingSpecificItemSkinProperty)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetTargettingSpecificItemSkinProperty(contextRequirement4.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement4.SkinPropertyTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetSkinPropertyTag(contextRequirement4.SkinPropertyTag);
						}
						if (contextRequirement4.Price != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetPrice(contextRequirement4.Price);
						}
						if (contextRequirement4.Equipment != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetEquipment(contextRequirement4.Equipment);
						}
						if (contextRequirement4.EquipmentTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetEquipmentTag(contextRequirement4.EquipmentTag);
						}
						if (contextRequirement4.NewspaperArticle != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetNewspaperArticle(contextRequirement4.NewspaperArticle);
						}
						if (contextRequirement4.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement4.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement4.TimePeriodSinceInMinutes != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetTimePeriodSinceInMinutes(contextRequirement4.TimePeriodSinceInMinutes);
						}
						if (contextRequirement4.OnlyCheckActiveOccupations)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetOnlyCheckActiveOccupations(contextRequirement4.OnlyCheckActiveOccupations);
						}
						if (contextRequirement4.KnownInformation != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetKnownInformation(contextRequirement4.KnownInformation);
						}
						if (contextRequirement4.Letter != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetLetter(contextRequirement4.Letter);
						}
						if (contextRequirement4.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetSocialActivityCharacterState(contextRequirement4.SocialActivityCharacterState);
						}
						if (contextRequirement4.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetSocialClusterCharacterStatus(contextRequirement4.SocialClusterCharacterStatus);
						}
						if (contextRequirement4.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetSocialClusterStatus(contextRequirement4.SocialClusterStatus);
						}
						if (contextRequirement4.Secret != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetSecret(contextRequirement4.Secret);
						}
						if (contextRequirement4.StatusEffect != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetStatusEffect(contextRequirement4.StatusEffect);
						}
						if (contextRequirement4.OutcomeType != OutcomeType.None)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetOutcomeType(contextRequirement4.OutcomeType);
						}
						if (contextRequirement4.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetItemTarget(contextRequirement4.ItemTarget);
						}
						if (contextRequirement4.Goal != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetGoal(contextRequirement4.Goal);
						}
						if (contextRequirement4.CheckForAnyCharacterInHousehold)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetCheckForAnyCharacterInHousehold(contextRequirement4.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement4.Score != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetScore(contextRequirement4.Score);
						}
						if (contextRequirement4.MaximumScoreValue != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetMaximumScoreValue(contextRequirement4.MaximumScoreValue);
						}
						if (contextRequirement4.CharacterRequirement != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetCharacterRequirement(contextRequirement4.CharacterRequirement);
						}
						if (contextRequirement4.ModelType != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetModelType(contextRequirement4.ModelType);
						}
						if (contextRequirement4.LocatorTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetLocatorTag(contextRequirement4.LocatorTag);
						}
						if (contextRequirement4.LifeStage != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetLifeStage(contextRequirement4.LifeStage);
						}
						if (contextRequirement4.EmotionToIgnore != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetEmotionToIgnore(contextRequirement4.EmotionToIgnore);
						}
						if (contextRequirement4.Days != ScheduleDaysOfWeek.None)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetDays(contextRequirement4.Days);
						}
						if (contextRequirement4.SuccessRateBaseLevel != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetSuccessRateBaseLevel(contextRequirement4.SuccessRateBaseLevel);
						}
						if (contextRequirement4.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetCharacterConversationRole(contextRequirement4.CharacterConversationRole);
						}
						if (contextRequirement4.ConversationTag != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetConversationTag(contextRequirement4.ConversationTag);
						}
						if (contextRequirement4.CheckOnlyIdleCharacters)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetCheckOnlyIdleCharacters(contextRequirement4.CheckOnlyIdleCharacters);
						}
						if (contextRequirement4.MustBeDifferentActions)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetMustBeDifferentActions(contextRequirement4.MustBeDifferentActions);
						}
						if (contextRequirement4.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetMultipleRequirementConditionType(contextRequirement4.MultipleRequirementConditionType);
						}
						if (contextRequirement4.RandomValueMinIsDynamic)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetRandomValueMinIsDynamic(contextRequirement4.RandomValueMinIsDynamic);
						}
						if (contextRequirement4.RandomValueMaxIsDynamic)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetRandomValueMaxIsDynamic(contextRequirement4.RandomValueMaxIsDynamic);
						}
						if (contextRequirement4.RandomValueMin != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetRandomValueMin(contextRequirement4.RandomValueMin);
						}
						if (contextRequirement4.RandomValueMax != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetRandomValueMax(contextRequirement4.RandomValueMax);
						}
						if (contextRequirement4.RandomValueWeighted)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetRandomValueWeighted(contextRequirement4.RandomValueWeighted);
						}
						if (contextRequirement4.RoundToInt)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetRoundToInt(contextRequirement4.RoundToInt);
						}
						if (contextRequirement4.TogetherCardMustSucceed)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetTogetherCardMustSucceed(contextRequirement4.TogetherCardMustSucceed);
						}
						if (contextRequirement4.SpecialLot != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetSpecialLot(contextRequirement4.SpecialLot);
						}
						if (contextRequirement4.Gender != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetGender(contextRequirement4.Gender);
						}
						if (contextRequirement4.CommunityBundle != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetCommunityBundle(contextRequirement4.CommunityBundle);
						}
						if (contextRequirement4.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetStorytellerBool(contextRequirement4.StorytellerBool);
						}
						if (contextRequirement4.Level != 0)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetLevel(contextRequirement4.Level);
						}
						if (contextRequirement4.DoNotUseForTargetting)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetDoNotUseForTargetting(contextRequirement4.DoNotUseForTargetting);
						}
						if (contextRequirement4.TownAutonomyRule != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetTownAutonomyRule(contextRequirement4.TownAutonomyRule);
						}
						if (contextRequirement4.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetTownAutonomyDestinationState(contextRequirement4.TownAutonomyDestinationState);
						}
						if (contextRequirement4.LotItemLayer != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetLotItemLayer(contextRequirement4.LotItemLayer);
						}
						if (contextRequirement4.FastTravelMethod != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetFastTravelMethod(contextRequirement4.FastTravelMethod);
						}
						if (contextRequirement4.ItemFinderRule != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetItemFinderRule(contextRequirement4.ItemFinderRule);
						}
						if (contextRequirement4.ItemSlotType != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetItemSlotType(contextRequirement4.ItemSlotType);
						}
						if (contextRequirement4.AllSlotMustBeAvailable)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetAllSlotMustBeAvailable(contextRequirement4.AllSlotMustBeAvailable);
						}
						if (contextRequirement4.CharacterGUID != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetCharacterGUID(contextRequirement4.CharacterGUID);
						}
						if (contextRequirement4.MustBeTrue)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetMustBeTrue(contextRequirement4.MustBeTrue);
						}
						if (contextRequirement4.ItemSpawnerGroup != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetItemSpawnerGroup(contextRequirement4.ItemSpawnerGroup);
						}
						if (contextRequirement4.FromCollection != 0L)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetFromCollection(contextRequirement4.FromCollection);
						}
						if (contextRequirement4.DistanceFromLot != 0f)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetDistanceFromLot(contextRequirement4.DistanceFromLot);
						}
						if (contextRequirement4.WithCurrentGroup)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetWithCurrentGroup(contextRequirement4.WithCurrentGroup);
						}
						if (contextRequirement4.WithAnyCharacter)
						{
							Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).ContextRequirement_GetArrayElement(num9, gUID14)
								.SetWithAnyCharacter(contextRequirement4.WithAnyCharacter);
						}
					}
				}
				if (brainLogicLine.ContextRequirementEvaluation != ConditionEvaluation.All)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).SetContextRequirementEvaluation(brainLogicLine.ContextRequirementEvaluation);
				}
				if (brainLogicLine.Outcome != null)
				{
					if (brainLogicLine.Outcome.GUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetGUID(brainLogicLine.Outcome.GUID);
					}
					if (brainLogicLine.Outcome.Type != OutcomeType.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetType(brainLogicLine.Outcome.Type);
					}
					if (brainLogicLine.Outcome.Timing != ActionTiming.Start)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetTiming(brainLogicLine.Outcome.Timing);
					}
					if (brainLogicLine.Outcome.Skill != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSkill(brainLogicLine.Outcome.Skill);
					}
					if (brainLogicLine.Outcome.SkillLevelToSet != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSkillLevelToSet(brainLogicLine.Outcome.SkillLevelToSet);
					}
					if (brainLogicLine.Outcome.SkillExperienceGained != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSkillExperienceGained(brainLogicLine.Outcome.SkillExperienceGained);
					}
					if (brainLogicLine.Outcome.AmongSkillsAlreadyPractised)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetAmongSkillsAlreadyPractised(brainLogicLine.Outcome.AmongSkillsAlreadyPractised);
					}
					if (brainLogicLine.Outcome.AmongSkillsUsefulForOccupation)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetAmongSkillsUsefulForOccupation(brainLogicLine.Outcome.AmongSkillsUsefulForOccupation);
					}
					if (brainLogicLine.Outcome.AmongSkillsWorkedOnToday)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetAmongSkillsWorkedOnToday(brainLogicLine.Outcome.AmongSkillsWorkedOnToday);
					}
					if (brainLogicLine.Outcome.PreventSkillLevelUp)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetPreventSkillLevelUp(brainLogicLine.Outcome.PreventSkillLevelUp);
					}
					if (brainLogicLine.Outcome.MessageToCall != null)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetMessageToCall(brainLogicLine.Outcome.MessageToCall);
					}
					if (brainLogicLine.Outcome.CheatToCall != null)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCheatToCall(brainLogicLine.Outcome.CheatToCall);
					}
					if (brainLogicLine.Outcome.LabelToAffect != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetLabelToAffect(brainLogicLine.Outcome.LabelToAffect);
					}
					if (brainLogicLine.Outcome.LabelToImprove != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetLabelToImprove(brainLogicLine.Outcome.LabelToImprove);
					}
					if (brainLogicLine.Outcome.InformationToGet != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetInformationToGet(brainLogicLine.Outcome.InformationToGet);
					}
					if (brainLogicLine.Outcome.Occupation != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetOccupation(brainLogicLine.Outcome.Occupation);
					}
					if (brainLogicLine.Outcome.TargetsSpecificCharacter)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetTargetsSpecificCharacter(brainLogicLine.Outcome.TargetsSpecificCharacter);
					}
					if (brainLogicLine.Outcome.CharacterIndex != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCharacterIndex(brainLogicLine.Outcome.CharacterIndex);
					}
					if (brainLogicLine.Outcome.BillableElement != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetBillableElement(brainLogicLine.Outcome.BillableElement);
					}
					if (brainLogicLine.Outcome.UsageAmount != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetUsageAmount(brainLogicLine.Outcome.UsageAmount);
					}
					if (brainLogicLine.Outcome.MoneyAmount != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetMoneyAmount(brainLogicLine.Outcome.MoneyAmount);
					}
					if (brainLogicLine.Outcome.SkinMoneyProperty != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSkinMoneyProperty(brainLogicLine.Outcome.SkinMoneyProperty);
					}
					if (brainLogicLine.Outcome.StanceChangeValue != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetStanceChangeValue(brainLogicLine.Outcome.StanceChangeValue);
					}
					if (brainLogicLine.Outcome.UsesStaticSuccessRate)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetUsesStaticSuccessRate(brainLogicLine.Outcome.UsesStaticSuccessRate);
					}
					if (brainLogicLine.Outcome.IgnoreGlobalModifiers)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetIgnoreGlobalModifiers(brainLogicLine.Outcome.IgnoreGlobalModifiers);
					}
					if (brainLogicLine.Outcome.SuccessRateBaseLevel != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSuccessRateBaseLevel(brainLogicLine.Outcome.SuccessRateBaseLevel);
					}
					if (brainLogicLine.Outcome.SuccessRate != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSuccessRate(brainLogicLine.Outcome.SuccessRate);
					}
					if (brainLogicLine.Outcome.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetRandomSeedType(brainLogicLine.Outcome.RandomSeedType);
					}
					if (brainLogicLine.Outcome.InteractionSkinGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetInteractionSkinGUID(brainLogicLine.Outcome.InteractionSkinGUID);
					}
					if (brainLogicLine.Outcome.Notification != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetNotification(brainLogicLine.Outcome.Notification);
					}
					if (brainLogicLine.Outcome.IgnoreNonHouseholdCharacters)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetIgnoreNonHouseholdCharacters(brainLogicLine.Outcome.IgnoreNonHouseholdCharacters);
					}
					if (brainLogicLine.Outcome.NotificationNoMoreSkins != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetNotificationNoMoreSkins(brainLogicLine.Outcome.NotificationNoMoreSkins);
					}
					if (brainLogicLine.Outcome.NotificationAlreadyKnown != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetNotificationAlreadyKnown(brainLogicLine.Outcome.NotificationAlreadyKnown);
					}
					if (brainLogicLine.Outcome.PrefabGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetPrefabGUID(brainLogicLine.Outcome.PrefabGUID);
					}
					if (brainLogicLine.Outcome.CatalogueItemGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCatalogueItemGUID(brainLogicLine.Outcome.CatalogueItemGUID);
					}
					if (brainLogicLine.Outcome.DoNotAttemptToAddDataItem)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetDoNotAttemptToAddDataItem(brainLogicLine.Outcome.DoNotAttemptToAddDataItem);
					}
					if (brainLogicLine.Outcome.ShowNotification)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetShowNotification(brainLogicLine.Outcome.ShowNotification);
					}
					if (brainLogicLine.Outcome.CatalogueItemSkinnedByTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCatalogueItemSkinnedByTag(brainLogicLine.Outcome.CatalogueItemSkinnedByTag);
					}
					if (brainLogicLine.Outcome.CatalogueItemSkinnedByTagHasSteps)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCatalogueItemSkinnedByTagHasSteps(brainLogicLine.Outcome.CatalogueItemSkinnedByTagHasSteps);
					}
					if (brainLogicLine.Outcome.CatalogueItemSkinnedByTagStepState != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCatalogueItemSkinnedByTagStepState(brainLogicLine.Outcome.CatalogueItemSkinnedByTagStepState);
					}
					if (brainLogicLine.Outcome.CatalogueItemFurtherSkinned)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCatalogueItemFurtherSkinned(brainLogicLine.Outcome.CatalogueItemFurtherSkinned);
					}
					if (brainLogicLine.Outcome.CatalogueItemFurtherSkinnedByTagStepState != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCatalogueItemFurtherSkinnedByTagStepState(brainLogicLine.Outcome.CatalogueItemFurtherSkinnedByTagStepState);
					}
					if (brainLogicLine.Outcome.CatalogueItemTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCatalogueItemTag(brainLogicLine.Outcome.CatalogueItemTag);
					}
					if (brainLogicLine.Outcome.CopyItemStates)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCopyItemStates(brainLogicLine.Outcome.CopyItemStates);
					}
					if (brainLogicLine.Outcome.WholeNumberOnly)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetWholeNumberOnly(brainLogicLine.Outcome.WholeNumberOnly);
					}
					if (brainLogicLine.Outcome.CollectibleElement != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCollectibleElement(brainLogicLine.Outcome.CollectibleElement);
					}
					if (brainLogicLine.Outcome.ItemLocatorTagGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetItemLocatorTagGUID(brainLogicLine.Outcome.ItemLocatorTagGUID);
					}
					if (brainLogicLine.Outcome.Want != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetWant(brainLogicLine.Outcome.Want);
					}
					if (brainLogicLine.Outcome.WantIgnoresLimit)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetWantIgnoresLimit(brainLogicLine.Outcome.WantIgnoresLimit);
					}
					if (brainLogicLine.Outcome.IsGenericEmotion)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetIsGenericEmotion(brainLogicLine.Outcome.IsGenericEmotion);
					}
					if (brainLogicLine.Outcome.Emotion != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetEmotion(brainLogicLine.Outcome.Emotion);
					}
					if (brainLogicLine.Outcome.ExperienceToLevelUpPercentage != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetExperienceToLevelUpPercentage(brainLogicLine.Outcome.ExperienceToLevelUpPercentage);
					}
					if (brainLogicLine.Outcome.IsSkillRangeValues)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetIsSkillRangeValues(brainLogicLine.Outcome.IsSkillRangeValues);
					}
					if (brainLogicLine.Outcome.SkillLevelRule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSkillLevelRule(brainLogicLine.Outcome.SkillLevelRule);
					}
					if (brainLogicLine.Outcome.SkillLevelValue != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSkillLevelValue(brainLogicLine.Outcome.SkillLevelValue);
					}
					if (brainLogicLine.Outcome.StartSkillLevelValue != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetStartSkillLevelValue(brainLogicLine.Outcome.StartSkillLevelValue);
					}
					if (brainLogicLine.Outcome.EndSkillLevelValue != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetEndSkillLevelValue(brainLogicLine.Outcome.EndSkillLevelValue);
					}
					if (brainLogicLine.Outcome.EmotionType != EmotionsInControl.None)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetEmotionType(brainLogicLine.Outcome.EmotionType);
					}
					if (brainLogicLine.Outcome.ConsumeEmotionHasRules)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetConsumeEmotionHasRules(brainLogicLine.Outcome.ConsumeEmotionHasRules);
					}
					if (brainLogicLine.Outcome.ConsumeEmotionRule != ComparaisonOperator.LessThan)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetConsumeEmotionRule(brainLogicLine.Outcome.ConsumeEmotionRule);
					}
					if (brainLogicLine.Outcome.ConsumeEmotionRuleValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetConsumeEmotionRuleValue(brainLogicLine.Outcome.ConsumeEmotionRuleValue);
					}
					if (brainLogicLine.Outcome.Secret != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSecret(brainLogicLine.Outcome.Secret);
					}
					if (brainLogicLine.Outcome.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetAffectedOccupation(brainLogicLine.Outcome.AffectedOccupation);
					}
					if (brainLogicLine.Outcome.Company != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCompany(brainLogicLine.Outcome.Company);
					}
					if (brainLogicLine.Outcome.Unlockable != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetUnlockable(brainLogicLine.Outcome.Unlockable);
					}
					if (brainLogicLine.Outcome.NumberOfVacationDays != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetNumberOfVacationDays(brainLogicLine.Outcome.NumberOfVacationDays);
					}
					if (brainLogicLine.Outcome.StayInCurrentInteraction)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetStayInCurrentInteraction(brainLogicLine.Outcome.StayInCurrentInteraction);
					}
					if (brainLogicLine.Outcome.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetItemTarget(brainLogicLine.Outcome.ItemTarget);
					}
					if (brainLogicLine.Outcome.GiveMoney)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetGiveMoney(brainLogicLine.Outcome.GiveMoney);
					}
					if (brainLogicLine.Outcome.BodyLocatorGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetBodyLocatorGUID(brainLogicLine.Outcome.BodyLocatorGUID);
					}
					if (brainLogicLine.Outcome.MakeTakenItemCreatedItem)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetMakeTakenItemCreatedItem(brainLogicLine.Outcome.MakeTakenItemCreatedItem);
					}
					if (brainLogicLine.Outcome.InjectSkinFromItemIntoInteraction)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetInjectSkinFromItemIntoInteraction(brainLogicLine.Outcome.InjectSkinFromItemIntoInteraction);
					}
					if (brainLogicLine.Outcome.MakeItemPlacedOnClickedItem)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetMakeItemPlacedOnClickedItem(brainLogicLine.Outcome.MakeItemPlacedOnClickedItem);
					}
					if (brainLogicLine.Outcome.InjectSkinnedSkin)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetInjectSkinnedSkin(brainLogicLine.Outcome.InjectSkinnedSkin);
					}
					if (brainLogicLine.Outcome.SkinPropertyTagToGrabSkinFrom != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSkinPropertyTagToGrabSkinFrom(brainLogicLine.Outcome.SkinPropertyTagToGrabSkinFrom);
					}
					if (brainLogicLine.Outcome.Duration != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetDuration(brainLogicLine.Outcome.Duration);
					}
					if (brainLogicLine.Outcome.PullCovers)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetPullCovers(brainLogicLine.Outcome.PullCovers);
					}
					if (brainLogicLine.Outcome.RemoveFromDeformation)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetRemoveFromDeformation(brainLogicLine.Outcome.RemoveFromDeformation);
					}
					if (brainLogicLine.Outcome.ItemDirtinessLogic != ActionTiming.Start)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetItemDirtinessLogic(brainLogicLine.Outcome.ItemDirtinessLogic);
					}
					if (brainLogicLine.Outcome.SkinToInject != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSkinToInject(brainLogicLine.Outcome.SkinToInject);
					}
					if (brainLogicLine.Outcome.ItemSkinType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetItemSkinType(brainLogicLine.Outcome.ItemSkinType);
					}
					if (brainLogicLine.Outcome.SkinSkillRequirementProperty != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSkinSkillRequirementProperty(brainLogicLine.Outcome.SkinSkillRequirementProperty);
					}
					if (brainLogicLine.Outcome.AudioContainerSkinTag != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetAudioContainerSkinTag(brainLogicLine.Outcome.AudioContainerSkinTag);
					}
					if (brainLogicLine.Outcome.Equipment != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetEquipment(brainLogicLine.Outcome.Equipment);
					}
					if (brainLogicLine.Outcome.NeedToAffect != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetNeedToAffect(brainLogicLine.Outcome.NeedToAffect);
					}
					if (brainLogicLine.Outcome.StatusEffectGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetStatusEffectGUID(brainLogicLine.Outcome.StatusEffectGUID);
					}
					if (brainLogicLine.Outcome.StatusEffectHasOverrideDuration)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetStatusEffectHasOverrideDuration(brainLogicLine.Outcome.StatusEffectHasOverrideDuration);
					}
					if (brainLogicLine.Outcome.StatusEffectOverrideDuration != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetStatusEffectOverrideDuration(brainLogicLine.Outcome.StatusEffectOverrideDuration);
					}
					if (brainLogicLine.Outcome.ShowStatusEffectAdded)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetShowStatusEffectAdded(brainLogicLine.Outcome.ShowStatusEffectAdded);
					}
					if (brainLogicLine.Outcome.PersonalityExperienceGained != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetPersonalityExperienceGained(brainLogicLine.Outcome.PersonalityExperienceGained);
					}
					if (brainLogicLine.Outcome.BasedOnVariable)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetBasedOnVariable(brainLogicLine.Outcome.BasedOnVariable);
					}
					if (brainLogicLine.Outcome.Multiplier != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetMultiplier(brainLogicLine.Outcome.Multiplier);
					}
					if (brainLogicLine.Outcome.NeedDecayValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetNeedDecayValue(brainLogicLine.Outcome.NeedDecayValue);
					}
					if (brainLogicLine.Outcome.NeedReliefValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetNeedReliefValue(brainLogicLine.Outcome.NeedReliefValue);
					}
					if (brainLogicLine.Outcome.NeedValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetNeedValue(brainLogicLine.Outcome.NeedValue);
					}
					if (brainLogicLine.Outcome.SkillPercentageValueToLevelUp != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSkillPercentageValueToLevelUp(brainLogicLine.Outcome.SkillPercentageValueToLevelUp);
					}
					if (brainLogicLine.Outcome.FloatingTextProfile != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetFloatingTextProfile(brainLogicLine.Outcome.FloatingTextProfile);
					}
					if (brainLogicLine.Outcome.FloatingTextTranslationKey != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetFloatingTextTranslationKey(brainLogicLine.Outcome.FloatingTextTranslationKey);
					}
					if (brainLogicLine.Outcome.NumberOfPoints != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetNumberOfPoints(brainLogicLine.Outcome.NumberOfPoints);
					}
					if (brainLogicLine.Outcome.Domain != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetDomain(brainLogicLine.Outcome.Domain);
					}
					if (brainLogicLine.Outcome.Increment != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetIncrement(brainLogicLine.Outcome.Increment);
					}
					if (brainLogicLine.Outcome.UnlockableValue != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetUnlockableValue(brainLogicLine.Outcome.UnlockableValue);
					}
					if (brainLogicLine.Outcome.MakeTargetMainCharacter)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetMakeTargetMainCharacter(brainLogicLine.Outcome.MakeTargetMainCharacter);
					}
					if (brainLogicLine.Outcome.IgnoringSelf)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetIgnoringSelf(brainLogicLine.Outcome.IgnoringSelf);
					}
					if (brainLogicLine.Outcome.MinutesValue != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetMinutesValue(brainLogicLine.Outcome.MinutesValue);
					}
					if (brainLogicLine.Outcome.AngleOffset != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetAngleOffset(brainLogicLine.Outcome.AngleOffset);
					}
					if (brainLogicLine.Outcome.SpecialLot != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSpecialLot(brainLogicLine.Outcome.SpecialLot);
					}
					if (brainLogicLine.Outcome.ScrollingEnvironmentSquence != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetScrollingEnvironmentSquence(brainLogicLine.Outcome.ScrollingEnvironmentSquence);
					}
					if (brainLogicLine.Outcome.AchievementToTrigger != null)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetAchievementToTrigger(brainLogicLine.Outcome.AchievementToTrigger);
					}
					if (brainLogicLine.Outcome.Name != null)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetName(brainLogicLine.Outcome.Name);
					}
					if (brainLogicLine.Outcome.NormalizedPosition != 0f)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetNormalizedPosition(brainLogicLine.Outcome.NormalizedPosition);
					}
					if (brainLogicLine.Outcome.Storyboard != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetStoryboard(brainLogicLine.Outcome.Storyboard);
					}
					if (brainLogicLine.Outcome.OutfitType != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetOutfitType(brainLogicLine.Outcome.OutfitType);
					}
					if (brainLogicLine.Outcome.SpecificOutfit != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetSpecificOutfit(brainLogicLine.Outcome.SpecificOutfit);
					}
					if (brainLogicLine.Outcome.LimitedCharacterCreatorAccess != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetLimitedCharacterCreatorAccess(brainLogicLine.Outcome.LimitedCharacterCreatorAccess);
					}
					if (brainLogicLine.Outcome.Value != 0)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetValue(brainLogicLine.Outcome.Value);
					}
					if (brainLogicLine.Outcome.CalendarEvent != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCalendarEvent(brainLogicLine.Outcome.CalendarEvent);
					}
					if (brainLogicLine.Outcome.Goal != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetGoal(brainLogicLine.Outcome.Goal);
					}
					if (brainLogicLine.Outcome.Letter != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetLetter(brainLogicLine.Outcome.Letter);
					}
					if (brainLogicLine.Outcome.Aura != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetAura(brainLogicLine.Outcome.Aura);
					}
					if (brainLogicLine.Outcome.AlsoUpdateInteraction)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetAlsoUpdateInteraction(brainLogicLine.Outcome.AlsoUpdateInteraction);
					}
					if (brainLogicLine.Outcome.ItemPlacementSlotsTypeGUID != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetItemPlacementSlotsTypeGUID(brainLogicLine.Outcome.ItemPlacementSlotsTypeGUID);
					}
					if (brainLogicLine.Outcome.PlaceItemOnTargetedItemPlacementSlot)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetPlaceItemOnTargetedItemPlacementSlot(brainLogicLine.Outcome.PlaceItemOnTargetedItemPlacementSlot);
					}
					if (brainLogicLine.Outcome.PageToOpen != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetPageToOpen(brainLogicLine.Outcome.PageToOpen);
					}
					if (brainLogicLine.Outcome.AudioContainer != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetAudioContainer(brainLogicLine.Outcome.AudioContainer);
					}
					if (brainLogicLine.Outcome.TownAutonomyRule != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetTownAutonomyRule(brainLogicLine.Outcome.TownAutonomyRule);
					}
					if (brainLogicLine.Outcome.NotificationOnUserSelectedCharacter != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetNotificationOnUserSelectedCharacter(brainLogicLine.Outcome.NotificationOnUserSelectedCharacter);
					}
					if (brainLogicLine.Outcome.DropOnFloor)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetDropOnFloor(brainLogicLine.Outcome.DropOnFloor);
					}
					if (brainLogicLine.Outcome.FastTravelMethod != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetFastTravelMethod(brainLogicLine.Outcome.FastTravelMethod);
					}
					if (brainLogicLine.Outcome.LotTypeToZoom != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetLotTypeToZoom(brainLogicLine.Outcome.LotTypeToZoom);
					}
					if (brainLogicLine.Outcome.CompanyLotToZoom != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCompanyLotToZoom(brainLogicLine.Outcome.CompanyLotToZoom);
					}
					if (brainLogicLine.Outcome.LotGUIDToZoom != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetLotGUIDToZoom(brainLogicLine.Outcome.LotGUIDToZoom);
					}
					if (brainLogicLine.Outcome.CameraShakeProfile != 0L)
					{
						Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).Outcome.SetCameraShakeProfile(brainLogicLine.Outcome.CameraShakeProfile);
					}
				}
				if (brainLogicLine.SeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).SetSeedType(brainLogicLine.SeedType);
				}
				if (brainLogicLine.PickAmount != 0)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).SetPickAmount(brainLogicLine.PickAmount);
				}
				if (brainLogicLine.Indentation != 0)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).OutcomesLogic_GetArrayElement(num8, gUID13).SetIndentation(brainLogicLine.Indentation);
				}
			}
		}
		if (item.ReferencedOutcomes != null)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).ReferencedOutcomes_SetArraySize(item.ReferencedOutcomes.Length);
			for (int num10 = 0; num10 < item.ReferencedOutcomes.Length; num10++)
			{
				UlongAndGuid ulongAndGuid10 = item.ReferencedOutcomes[num10];
				ulong gUID15 = ulongAndGuid10.GUID;
				if (ulongAndGuid10.GUID != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).ReferencedOutcomes_GetArrayElement(num10, gUID15).SetGUID(ulongAndGuid10.GUID);
				}
				if (ulongAndGuid10.Value != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).ReferencedOutcomes_GetArrayElement(num10, gUID15).SetValue(ulongAndGuid10.Value);
				}
			}
		}
		if (item.IgnoreGlobalOutcomes)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetIgnoreGlobalOutcomes(item.IgnoreGlobalOutcomes);
		}
		if (item.HasSuccessChance)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetHasSuccessChance(item.HasSuccessChance);
		}
		if (item.SuccessChance != 0L)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetSuccessChance(item.SuccessChance);
		}
		if (item.SuccessChanceModifiers != null)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SuccessChanceModifiers_SetArraySize(item.SuccessChanceModifiers.Length);
			for (int num11 = 0; num11 < item.SuccessChanceModifiers.Length; num11++)
			{
				UlongAndGuid ulongAndGuid11 = item.SuccessChanceModifiers[num11];
				ulong gUID16 = ulongAndGuid11.GUID;
				if (ulongAndGuid11.GUID != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SuccessChanceModifiers_GetArrayElement(num11, gUID16).SetGUID(ulongAndGuid11.GUID);
				}
				if (ulongAndGuid11.Value != 0L)
				{
					Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SuccessChanceModifiers_GetArrayElement(num11, gUID16).SetValue(ulongAndGuid11.Value);
				}
			}
		}
		if (item.IsImportant)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetIsImportant(item.IsImportant);
		}
		if (item.OverrideConversationTag != 0L)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetOverrideConversationTag(item.OverrideConversationTag);
		}
		if (item.OverrideConversationTagIfFailed != 0L)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetOverrideConversationTagIfFailed(item.OverrideConversationTagIfFailed);
		}
		if (item.InjectSkinIntoCard)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetInjectSkinIntoCard(item.InjectSkinIntoCard);
		}
		if (item.InjectRequestIntoCard)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetInjectRequestIntoCard(item.InjectRequestIntoCard);
		}
		if (item.TargetsAnotherCharacter)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetTargetsAnotherCharacter(item.TargetsAnotherCharacter);
		}
		if (item.TargetsRandomPairOfCharactersMeetingRequirements)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetTargetsRandomPairOfCharactersMeetingRequirements(item.TargetsRandomPairOfCharactersMeetingRequirements);
		}
		if (item.Category != 0L)
		{
			Settings.Together2SetterAPI.AllTogetherCards_GetArrayElement(num, newGUID).SetCategory(item.Category);
		}
	}
}
