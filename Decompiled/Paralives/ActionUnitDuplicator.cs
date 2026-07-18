using Setting;

public class ActionUnitDuplicator
{
	public static void Duplicate(ActionUnit item)
	{
		int num = Settings.Get<Actions>().AllActions.Length;
		Settings.ActionsSetterAPI.AllActions_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.Type != ActionUnitType.Single)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetType(item.Type);
		}
		if (item.Items != null)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Items_SetArraySize(item.Items.Length);
			for (int i = 0; i < item.Items.Length; i++)
			{
				ActionUnitBackpack actionUnitBackpack = item.Items[i];
				ulong gUID = actionUnitBackpack.GUID;
				if (actionUnitBackpack.GUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Items_GetArrayElement(i, gUID).SetGUID(actionUnitBackpack.GUID);
				}
				if (actionUnitBackpack.ActionUnit != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Items_GetArrayElement(i, gUID).SetActionUnit(actionUnitBackpack.ActionUnit);
				}
			}
		}
		if (item.SkinTag != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetSkinTag(item.SkinTag);
		}
		if (item.ItemStateSkinStepValue != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetItemStateSkinStepValue(item.ItemStateSkinStepValue);
		}
		if (item.SwitchRequirements != null)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_SetArraySize(item.SwitchRequirements.Length);
			for (int j = 0; j < item.SwitchRequirements.Length; j++)
			{
				ContextRequirement contextRequirement = item.SwitchRequirements[j];
				ulong gUID2 = contextRequirement.GUID;
				if (contextRequirement.GUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetGUID(contextRequirement.GUID);
				}
				if (contextRequirement.Type != ContextRequirementType.Undefined)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetType(contextRequirement.Type);
				}
				if (contextRequirement.MultipleRequirements != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_SetArraySize(contextRequirement.MultipleRequirements.Length);
					for (int k = 0; k < contextRequirement.MultipleRequirements.Length; k++)
					{
						ContextRequirement contextRequirement2 = contextRequirement.MultipleRequirements[k];
						ulong gUID3 = contextRequirement2.GUID;
						if (contextRequirement2.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetGUID(contextRequirement2.GUID);
						}
						if (contextRequirement2.Type != ContextRequirementType.Undefined)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetType(contextRequirement2.Type);
						}
						if (contextRequirement2.IgnoringSelf)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetIgnoringSelf(contextRequirement2.IgnoringSelf);
						}
						if (contextRequirement2.OneSideOfPairMustBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement2.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement2.RecentAction != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetRecentAction(contextRequirement2.RecentAction);
						}
						if (contextRequirement2.RelationshipLabel != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetRelationshipLabel(contextRequirement2.RelationshipLabel);
						}
						if (contextRequirement2.RelationshipLabelUseEquivalences)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetRelationshipLabelUseEquivalences(contextRequirement2.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement2.WithRelationshipLabel != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetWithRelationshipLabel(contextRequirement2.WithRelationshipLabel);
						}
						if (contextRequirement2.OtherCharacterMustBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetOtherCharacterMustBeInHousehold(contextRequirement2.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement2.OtherCharacterMustNotBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement2.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement2.Skill != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetSkill(contextRequirement2.Skill);
						}
						if (contextRequirement2.ItemSkinType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetItemSkinType(contextRequirement2.ItemSkinType);
						}
						if (contextRequirement2.SkinSkillRequirementProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetSkinSkillRequirementProperty(contextRequirement2.SkinSkillRequirementProperty);
						}
						if (contextRequirement2.InteractionSkin != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetInteractionSkin(contextRequirement2.InteractionSkin);
						}
						if (contextRequirement2.IgnoreKnowledgeSkills)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetIgnoreKnowledgeSkills(contextRequirement2.IgnoreKnowledgeSkills);
						}
						if (contextRequirement2.WithLevelRequirement)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetWithLevelRequirement(contextRequirement2.WithLevelRequirement);
						}
						if (contextRequirement2.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetSkillLevelingRequirementRule(contextRequirement2.SkillLevelingRequirementRule);
						}
						if (contextRequirement2.SkillLevelingRequirementValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetSkillLevelingRequirementValue(contextRequirement2.SkillLevelingRequirementValue);
						}
						if (contextRequirement2.Want != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetWant(contextRequirement2.Want);
						}
						if (contextRequirement2.Aura != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetAura(contextRequirement2.Aura);
						}
						if (contextRequirement2.Occupation != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetOccupation(contextRequirement2.Occupation);
						}
						if (contextRequirement2.OccupationType != SchoolJobTypes.Job)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetOccupationType(contextRequirement2.OccupationType);
						}
						if (contextRequirement2.OccupationUnlockable != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetOccupationUnlockable(contextRequirement2.OccupationUnlockable);
						}
						if (contextRequirement2.IsUnlockableFromPresentOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetIsUnlockableFromPresentOccupation(contextRequirement2.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement2.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetOccupationFrom(contextRequirement2.OccupationFrom);
						}
						if (contextRequirement2.MinLevel != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetMinLevel(contextRequirement2.MinLevel);
						}
						if (contextRequirement2.CompanyTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetCompanyTag(contextRequirement2.CompanyTag);
						}
						if (contextRequirement2.Company != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetCompany(contextRequirement2.Company);
						}
						if (contextRequirement2.Domain != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetDomain(contextRequirement2.Domain);
						}
						if (contextRequirement2.Interaction != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetInteraction(contextRequirement2.Interaction);
						}
						if (contextRequirement2.InteractionGroup != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetInteractionGroup(contextRequirement2.InteractionGroup);
						}
						if (contextRequirement2.InteractionGroupToIgnore != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetInteractionGroupToIgnore(contextRequirement2.InteractionGroupToIgnore);
						}
						if (contextRequirement2.ItemState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetItemState(contextRequirement2.ItemState);
						}
						if (contextRequirement2.PersonalityTrait != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetPersonalityTrait(contextRequirement2.PersonalityTrait);
						}
						if (contextRequirement2.OtherPersonalityTrait != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetOtherPersonalityTrait(contextRequirement2.OtherPersonalityTrait);
						}
						if (contextRequirement2.PersonalityTraitCategory != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetPersonalityTraitCategory(contextRequirement2.PersonalityTraitCategory);
						}
						if (contextRequirement2.LotType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetLotType(contextRequirement2.LotType);
						}
						if (contextRequirement2.IsLotTypeForbidden)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetIsLotTypeForbidden(contextRequirement2.IsLotTypeForbidden);
						}
						if (contextRequirement2.Need != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetNeed(contextRequirement2.Need);
						}
						if (contextRequirement2.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetRandomSeedType(contextRequirement2.RandomSeedType);
						}
						if (contextRequirement2.ValueFrom != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetValueFrom(contextRequirement2.ValueFrom);
						}
						if (contextRequirement2.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement2.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement2.Emotion != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetEmotion(contextRequirement2.Emotion);
						}
						if (contextRequirement2.PositiveEmotion)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetPositiveEmotion(contextRequirement2.PositiveEmotion);
						}
						if (contextRequirement2.BrainLogicGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetBrainLogicGUID(contextRequirement2.BrainLogicGUID);
						}
						if (contextRequirement2.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetEmotionsInControl(contextRequirement2.EmotionsInControl);
						}
						if (contextRequirement2.BodySlider != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetBodySlider(contextRequirement2.BodySlider);
						}
						if (contextRequirement2.TogetherCard != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetTogetherCard(contextRequirement2.TogetherCard);
						}
						if (contextRequirement2.TogetherCardCategory != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetTogetherCardCategory(contextRequirement2.TogetherCardCategory);
						}
						if (contextRequirement2.CheckLevelValue)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetCheckLevelValue(contextRequirement2.CheckLevelValue);
						}
						if (contextRequirement2.Rule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetRule(contextRequirement2.Rule);
						}
						if (contextRequirement2.Value != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetValue(contextRequirement2.Value);
						}
						if (contextRequirement2.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetNumberOfItemsRule(contextRequirement2.NumberOfItemsRule);
						}
						if (contextRequirement2.NumberOfItemsValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetNumberOfItemsValue(contextRequirement2.NumberOfItemsValue);
						}
						if (contextRequirement2.MinutesValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetMinutesValue(contextRequirement2.MinutesValue);
						}
						if (contextRequirement2.TimeOfDayMinimum != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetTimeOfDayMinimum(contextRequirement2.TimeOfDayMinimum);
						}
						if (contextRequirement2.TimeOfDayMaximum != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetTimeOfDayMaximum(contextRequirement2.TimeOfDayMaximum);
						}
						if (contextRequirement2.MemoryType != MemoryLogType.Action)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetMemoryType(contextRequirement2.MemoryType);
						}
						if (contextRequirement2.Interval != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetInterval(contextRequirement2.Interval);
						}
						if (contextRequirement2.CheckInside)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetCheckInside(contextRequirement2.CheckInside);
						}
						if (contextRequirement2.TargettingSpecificItemTag)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetTargettingSpecificItemTag(contextRequirement2.TargettingSpecificItemTag);
						}
						if (contextRequirement2.CatalogueItem != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetCatalogueItem(contextRequirement2.CatalogueItem);
						}
						if (contextRequirement2.CatalogueItemTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetCatalogueItemTag(contextRequirement2.CatalogueItemTag);
						}
						if (contextRequirement2.TargettingSpecificItemSkin)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetTargettingSpecificItemSkin(contextRequirement2.TargettingSpecificItemSkin);
						}
						if (contextRequirement2.ItemSkin != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetItemSkin(contextRequirement2.ItemSkin);
						}
						if (contextRequirement2.TargettingSpecificItemSkinProperty)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetTargettingSpecificItemSkinProperty(contextRequirement2.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement2.SkinPropertyTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetSkinPropertyTag(contextRequirement2.SkinPropertyTag);
						}
						if (contextRequirement2.Price != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetPrice(contextRequirement2.Price);
						}
						if (contextRequirement2.Equipment != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetEquipment(contextRequirement2.Equipment);
						}
						if (contextRequirement2.EquipmentTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetEquipmentTag(contextRequirement2.EquipmentTag);
						}
						if (contextRequirement2.NewspaperArticle != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetNewspaperArticle(contextRequirement2.NewspaperArticle);
						}
						if (contextRequirement2.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement2.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement2.TimePeriodSinceInMinutes != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetTimePeriodSinceInMinutes(contextRequirement2.TimePeriodSinceInMinutes);
						}
						if (contextRequirement2.OnlyCheckActiveOccupations)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetOnlyCheckActiveOccupations(contextRequirement2.OnlyCheckActiveOccupations);
						}
						if (contextRequirement2.KnownInformation != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetKnownInformation(contextRequirement2.KnownInformation);
						}
						if (contextRequirement2.Letter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetLetter(contextRequirement2.Letter);
						}
						if (contextRequirement2.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetSocialActivityCharacterState(contextRequirement2.SocialActivityCharacterState);
						}
						if (contextRequirement2.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetSocialClusterCharacterStatus(contextRequirement2.SocialClusterCharacterStatus);
						}
						if (contextRequirement2.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetSocialClusterStatus(contextRequirement2.SocialClusterStatus);
						}
						if (contextRequirement2.Secret != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetSecret(contextRequirement2.Secret);
						}
						if (contextRequirement2.StatusEffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetStatusEffect(contextRequirement2.StatusEffect);
						}
						if (contextRequirement2.OutcomeType != OutcomeType.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetOutcomeType(contextRequirement2.OutcomeType);
						}
						if (contextRequirement2.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetItemTarget(contextRequirement2.ItemTarget);
						}
						if (contextRequirement2.Goal != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetGoal(contextRequirement2.Goal);
						}
						if (contextRequirement2.CheckForAnyCharacterInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetCheckForAnyCharacterInHousehold(contextRequirement2.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement2.Score != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetScore(contextRequirement2.Score);
						}
						if (contextRequirement2.MaximumScoreValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetMaximumScoreValue(contextRequirement2.MaximumScoreValue);
						}
						if (contextRequirement2.CharacterRequirement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetCharacterRequirement(contextRequirement2.CharacterRequirement);
						}
						if (contextRequirement2.ModelType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetModelType(contextRequirement2.ModelType);
						}
						if (contextRequirement2.LocatorTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetLocatorTag(contextRequirement2.LocatorTag);
						}
						if (contextRequirement2.LifeStage != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetLifeStage(contextRequirement2.LifeStage);
						}
						if (contextRequirement2.EmotionToIgnore != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetEmotionToIgnore(contextRequirement2.EmotionToIgnore);
						}
						if (contextRequirement2.Days != ScheduleDaysOfWeek.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetDays(contextRequirement2.Days);
						}
						if (contextRequirement2.SuccessRateBaseLevel != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetSuccessRateBaseLevel(contextRequirement2.SuccessRateBaseLevel);
						}
						if (contextRequirement2.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetCharacterConversationRole(contextRequirement2.CharacterConversationRole);
						}
						if (contextRequirement2.ConversationTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetConversationTag(contextRequirement2.ConversationTag);
						}
						if (contextRequirement2.CheckOnlyIdleCharacters)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetCheckOnlyIdleCharacters(contextRequirement2.CheckOnlyIdleCharacters);
						}
						if (contextRequirement2.MustBeDifferentActions)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetMustBeDifferentActions(contextRequirement2.MustBeDifferentActions);
						}
						if (contextRequirement2.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetMultipleRequirementConditionType(contextRequirement2.MultipleRequirementConditionType);
						}
						if (contextRequirement2.RandomValueMinIsDynamic)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetRandomValueMinIsDynamic(contextRequirement2.RandomValueMinIsDynamic);
						}
						if (contextRequirement2.RandomValueMaxIsDynamic)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetRandomValueMaxIsDynamic(contextRequirement2.RandomValueMaxIsDynamic);
						}
						if (contextRequirement2.RandomValueMin != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetRandomValueMin(contextRequirement2.RandomValueMin);
						}
						if (contextRequirement2.RandomValueMax != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetRandomValueMax(contextRequirement2.RandomValueMax);
						}
						if (contextRequirement2.RandomValueWeighted)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetRandomValueWeighted(contextRequirement2.RandomValueWeighted);
						}
						if (contextRequirement2.RoundToInt)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetRoundToInt(contextRequirement2.RoundToInt);
						}
						if (contextRequirement2.TogetherCardMustSucceed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetTogetherCardMustSucceed(contextRequirement2.TogetherCardMustSucceed);
						}
						if (contextRequirement2.SpecialLot != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetSpecialLot(contextRequirement2.SpecialLot);
						}
						if (contextRequirement2.Gender != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetGender(contextRequirement2.Gender);
						}
						if (contextRequirement2.CommunityBundle != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetCommunityBundle(contextRequirement2.CommunityBundle);
						}
						if (contextRequirement2.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetStorytellerBool(contextRequirement2.StorytellerBool);
						}
						if (contextRequirement2.Level != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetLevel(contextRequirement2.Level);
						}
						if (contextRequirement2.DoNotUseForTargetting)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetDoNotUseForTargetting(contextRequirement2.DoNotUseForTargetting);
						}
						if (contextRequirement2.TownAutonomyRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetTownAutonomyRule(contextRequirement2.TownAutonomyRule);
						}
						if (contextRequirement2.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetTownAutonomyDestinationState(contextRequirement2.TownAutonomyDestinationState);
						}
						if (contextRequirement2.LotItemLayer != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetLotItemLayer(contextRequirement2.LotItemLayer);
						}
						if (contextRequirement2.FastTravelMethod != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetFastTravelMethod(contextRequirement2.FastTravelMethod);
						}
						if (contextRequirement2.ItemFinderRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetItemFinderRule(contextRequirement2.ItemFinderRule);
						}
						if (contextRequirement2.ItemSlotType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetItemSlotType(contextRequirement2.ItemSlotType);
						}
						if (contextRequirement2.AllSlotMustBeAvailable)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetAllSlotMustBeAvailable(contextRequirement2.AllSlotMustBeAvailable);
						}
						if (contextRequirement2.CharacterGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetCharacterGUID(contextRequirement2.CharacterGUID);
						}
						if (contextRequirement2.MustBeTrue)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetMustBeTrue(contextRequirement2.MustBeTrue);
						}
						if (contextRequirement2.ItemSpawnerGroup != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetItemSpawnerGroup(contextRequirement2.ItemSpawnerGroup);
						}
						if (contextRequirement2.FromCollection != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetFromCollection(contextRequirement2.FromCollection);
						}
						if (contextRequirement2.DistanceFromLot != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetDistanceFromLot(contextRequirement2.DistanceFromLot);
						}
						if (contextRequirement2.WithCurrentGroup)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetWithCurrentGroup(contextRequirement2.WithCurrentGroup);
						}
						if (contextRequirement2.WithAnyCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleRequirements_GetArrayElement(k, gUID3)
								.SetWithAnyCharacter(contextRequirement2.WithAnyCharacter);
						}
					}
				}
				if (contextRequirement.Requirement != null)
				{
					if (contextRequirement.Requirement.GUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetGUID(contextRequirement.Requirement.GUID);
					}
					if (contextRequirement.Requirement.Type != ContextRequirementType.Undefined)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetType(contextRequirement.Requirement.Type);
					}
					if (contextRequirement.Requirement.IgnoringSelf)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetIgnoringSelf(contextRequirement.Requirement.IgnoringSelf);
					}
					if (contextRequirement.Requirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetOneSideOfPairMustBeInHousehold(contextRequirement.Requirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement.Requirement.RecentAction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetRecentAction(contextRequirement.Requirement.RecentAction);
					}
					if (contextRequirement.Requirement.RelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetRelationshipLabel(contextRequirement.Requirement.RelationshipLabel);
					}
					if (contextRequirement.Requirement.RelationshipLabelUseEquivalences)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetRelationshipLabelUseEquivalences(contextRequirement.Requirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement.Requirement.WithRelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetWithRelationshipLabel(contextRequirement.Requirement.WithRelationshipLabel);
					}
					if (contextRequirement.Requirement.OtherCharacterMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetOtherCharacterMustBeInHousehold(contextRequirement.Requirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement.Requirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement.Requirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement.Requirement.Skill != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetSkill(contextRequirement.Requirement.Skill);
					}
					if (contextRequirement.Requirement.ItemSkinType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetItemSkinType(contextRequirement.Requirement.ItemSkinType);
					}
					if (contextRequirement.Requirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetSkinSkillRequirementProperty(contextRequirement.Requirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement.Requirement.InteractionSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetInteractionSkin(contextRequirement.Requirement.InteractionSkin);
					}
					if (contextRequirement.Requirement.IgnoreKnowledgeSkills)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetIgnoreKnowledgeSkills(contextRequirement.Requirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement.Requirement.WithLevelRequirement)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetWithLevelRequirement(contextRequirement.Requirement.WithLevelRequirement);
					}
					if (contextRequirement.Requirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetSkillLevelingRequirementRule(contextRequirement.Requirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement.Requirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetSkillLevelingRequirementValue(contextRequirement.Requirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement.Requirement.Want != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetWant(contextRequirement.Requirement.Want);
					}
					if (contextRequirement.Requirement.Aura != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetAura(contextRequirement.Requirement.Aura);
					}
					if (contextRequirement.Requirement.Occupation != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetOccupation(contextRequirement.Requirement.Occupation);
					}
					if (contextRequirement.Requirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetOccupationType(contextRequirement.Requirement.OccupationType);
					}
					if (contextRequirement.Requirement.OccupationUnlockable != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetOccupationUnlockable(contextRequirement.Requirement.OccupationUnlockable);
					}
					if (contextRequirement.Requirement.IsUnlockableFromPresentOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetIsUnlockableFromPresentOccupation(contextRequirement.Requirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement.Requirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetOccupationFrom(contextRequirement.Requirement.OccupationFrom);
					}
					if (contextRequirement.Requirement.MinLevel != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetMinLevel(contextRequirement.Requirement.MinLevel);
					}
					if (contextRequirement.Requirement.CompanyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetCompanyTag(contextRequirement.Requirement.CompanyTag);
					}
					if (contextRequirement.Requirement.Company != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetCompany(contextRequirement.Requirement.Company);
					}
					if (contextRequirement.Requirement.Domain != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetDomain(contextRequirement.Requirement.Domain);
					}
					if (contextRequirement.Requirement.Interaction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetInteraction(contextRequirement.Requirement.Interaction);
					}
					if (contextRequirement.Requirement.InteractionGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetInteractionGroup(contextRequirement.Requirement.InteractionGroup);
					}
					if (contextRequirement.Requirement.InteractionGroupToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetInteractionGroupToIgnore(contextRequirement.Requirement.InteractionGroupToIgnore);
					}
					if (contextRequirement.Requirement.ItemState != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetItemState(contextRequirement.Requirement.ItemState);
					}
					if (contextRequirement.Requirement.PersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetPersonalityTrait(contextRequirement.Requirement.PersonalityTrait);
					}
					if (contextRequirement.Requirement.OtherPersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetOtherPersonalityTrait(contextRequirement.Requirement.OtherPersonalityTrait);
					}
					if (contextRequirement.Requirement.PersonalityTraitCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetPersonalityTraitCategory(contextRequirement.Requirement.PersonalityTraitCategory);
					}
					if (contextRequirement.Requirement.LotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetLotType(contextRequirement.Requirement.LotType);
					}
					if (contextRequirement.Requirement.IsLotTypeForbidden)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetIsLotTypeForbidden(contextRequirement.Requirement.IsLotTypeForbidden);
					}
					if (contextRequirement.Requirement.Need != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetNeed(contextRequirement.Requirement.Need);
					}
					if (contextRequirement.Requirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetRandomSeedType(contextRequirement.Requirement.RandomSeedType);
					}
					if (contextRequirement.Requirement.ValueFrom != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetValueFrom(contextRequirement.Requirement.ValueFrom);
					}
					if (contextRequirement.Requirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetNumberOfSkillsToHaveLeveled(contextRequirement.Requirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement.Requirement.Emotion != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetEmotion(contextRequirement.Requirement.Emotion);
					}
					if (contextRequirement.Requirement.PositiveEmotion)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetPositiveEmotion(contextRequirement.Requirement.PositiveEmotion);
					}
					if (contextRequirement.Requirement.BrainLogicGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetBrainLogicGUID(contextRequirement.Requirement.BrainLogicGUID);
					}
					if (contextRequirement.Requirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetEmotionsInControl(contextRequirement.Requirement.EmotionsInControl);
					}
					if (contextRequirement.Requirement.BodySlider != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetBodySlider(contextRequirement.Requirement.BodySlider);
					}
					if (contextRequirement.Requirement.TogetherCard != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetTogetherCard(contextRequirement.Requirement.TogetherCard);
					}
					if (contextRequirement.Requirement.TogetherCardCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetTogetherCardCategory(contextRequirement.Requirement.TogetherCardCategory);
					}
					if (contextRequirement.Requirement.CheckLevelValue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetCheckLevelValue(contextRequirement.Requirement.CheckLevelValue);
					}
					if (contextRequirement.Requirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetRule(contextRequirement.Requirement.Rule);
					}
					if (contextRequirement.Requirement.Value != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetValue(contextRequirement.Requirement.Value);
					}
					if (contextRequirement.Requirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetNumberOfItemsRule(contextRequirement.Requirement.NumberOfItemsRule);
					}
					if (contextRequirement.Requirement.NumberOfItemsValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetNumberOfItemsValue(contextRequirement.Requirement.NumberOfItemsValue);
					}
					if (contextRequirement.Requirement.MinutesValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetMinutesValue(contextRequirement.Requirement.MinutesValue);
					}
					if (contextRequirement.Requirement.TimeOfDayMinimum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetTimeOfDayMinimum(contextRequirement.Requirement.TimeOfDayMinimum);
					}
					if (contextRequirement.Requirement.TimeOfDayMaximum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetTimeOfDayMaximum(contextRequirement.Requirement.TimeOfDayMaximum);
					}
					if (contextRequirement.Requirement.MemoryType != MemoryLogType.Action)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetMemoryType(contextRequirement.Requirement.MemoryType);
					}
					if (contextRequirement.Requirement.Interval != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetInterval(contextRequirement.Requirement.Interval);
					}
					if (contextRequirement.Requirement.CheckInside)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetCheckInside(contextRequirement.Requirement.CheckInside);
					}
					if (contextRequirement.Requirement.TargettingSpecificItemTag)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetTargettingSpecificItemTag(contextRequirement.Requirement.TargettingSpecificItemTag);
					}
					if (contextRequirement.Requirement.CatalogueItem != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetCatalogueItem(contextRequirement.Requirement.CatalogueItem);
					}
					if (contextRequirement.Requirement.CatalogueItemTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetCatalogueItemTag(contextRequirement.Requirement.CatalogueItemTag);
					}
					if (contextRequirement.Requirement.TargettingSpecificItemSkin)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetTargettingSpecificItemSkin(contextRequirement.Requirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement.Requirement.ItemSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetItemSkin(contextRequirement.Requirement.ItemSkin);
					}
					if (contextRequirement.Requirement.TargettingSpecificItemSkinProperty)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetTargettingSpecificItemSkinProperty(contextRequirement.Requirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement.Requirement.SkinPropertyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetSkinPropertyTag(contextRequirement.Requirement.SkinPropertyTag);
					}
					if (contextRequirement.Requirement.Price != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetPrice(contextRequirement.Requirement.Price);
					}
					if (contextRequirement.Requirement.Equipment != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetEquipment(contextRequirement.Requirement.Equipment);
					}
					if (contextRequirement.Requirement.EquipmentTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetEquipmentTag(contextRequirement.Requirement.EquipmentTag);
					}
					if (contextRequirement.Requirement.NewspaperArticle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetNewspaperArticle(contextRequirement.Requirement.NewspaperArticle);
					}
					if (contextRequirement.Requirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetNumberOfIssuesSinceLastPublished(contextRequirement.Requirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement.Requirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetTimePeriodSinceInMinutes(contextRequirement.Requirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement.Requirement.OnlyCheckActiveOccupations)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetOnlyCheckActiveOccupations(contextRequirement.Requirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement.Requirement.KnownInformation != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetKnownInformation(contextRequirement.Requirement.KnownInformation);
					}
					if (contextRequirement.Requirement.Letter != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetLetter(contextRequirement.Requirement.Letter);
					}
					if (contextRequirement.Requirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetSocialActivityCharacterState(contextRequirement.Requirement.SocialActivityCharacterState);
					}
					if (contextRequirement.Requirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetSocialClusterCharacterStatus(contextRequirement.Requirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement.Requirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetSocialClusterStatus(contextRequirement.Requirement.SocialClusterStatus);
					}
					if (contextRequirement.Requirement.Secret != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetSecret(contextRequirement.Requirement.Secret);
					}
					if (contextRequirement.Requirement.StatusEffect != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetStatusEffect(contextRequirement.Requirement.StatusEffect);
					}
					if (contextRequirement.Requirement.OutcomeType != OutcomeType.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetOutcomeType(contextRequirement.Requirement.OutcomeType);
					}
					if (contextRequirement.Requirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetItemTarget(contextRequirement.Requirement.ItemTarget);
					}
					if (contextRequirement.Requirement.Goal != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetGoal(contextRequirement.Requirement.Goal);
					}
					if (contextRequirement.Requirement.CheckForAnyCharacterInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetCheckForAnyCharacterInHousehold(contextRequirement.Requirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement.Requirement.Score != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetScore(contextRequirement.Requirement.Score);
					}
					if (contextRequirement.Requirement.MaximumScoreValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetMaximumScoreValue(contextRequirement.Requirement.MaximumScoreValue);
					}
					if (contextRequirement.Requirement.CharacterRequirement != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetCharacterRequirement(contextRequirement.Requirement.CharacterRequirement);
					}
					if (contextRequirement.Requirement.ModelType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetModelType(contextRequirement.Requirement.ModelType);
					}
					if (contextRequirement.Requirement.LocatorTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetLocatorTag(contextRequirement.Requirement.LocatorTag);
					}
					if (contextRequirement.Requirement.LifeStage != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetLifeStage(contextRequirement.Requirement.LifeStage);
					}
					if (contextRequirement.Requirement.EmotionToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetEmotionToIgnore(contextRequirement.Requirement.EmotionToIgnore);
					}
					if (contextRequirement.Requirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetDays(contextRequirement.Requirement.Days);
					}
					if (contextRequirement.Requirement.SuccessRateBaseLevel != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetSuccessRateBaseLevel(contextRequirement.Requirement.SuccessRateBaseLevel);
					}
					if (contextRequirement.Requirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetCharacterConversationRole(contextRequirement.Requirement.CharacterConversationRole);
					}
					if (contextRequirement.Requirement.ConversationTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetConversationTag(contextRequirement.Requirement.ConversationTag);
					}
					if (contextRequirement.Requirement.CheckOnlyIdleCharacters)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetCheckOnlyIdleCharacters(contextRequirement.Requirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement.Requirement.MustBeDifferentActions)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetMustBeDifferentActions(contextRequirement.Requirement.MustBeDifferentActions);
					}
					if (contextRequirement.Requirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetMultipleRequirementConditionType(contextRequirement.Requirement.MultipleRequirementConditionType);
					}
					if (contextRequirement.Requirement.RandomValueMinIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetRandomValueMinIsDynamic(contextRequirement.Requirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement.Requirement.RandomValueMaxIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetRandomValueMaxIsDynamic(contextRequirement.Requirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement.Requirement.RandomValueMin != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetRandomValueMin(contextRequirement.Requirement.RandomValueMin);
					}
					if (contextRequirement.Requirement.RandomValueMax != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetRandomValueMax(contextRequirement.Requirement.RandomValueMax);
					}
					if (contextRequirement.Requirement.RandomValueWeighted)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetRandomValueWeighted(contextRequirement.Requirement.RandomValueWeighted);
					}
					if (contextRequirement.Requirement.RoundToInt)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetRoundToInt(contextRequirement.Requirement.RoundToInt);
					}
					if (contextRequirement.Requirement.TogetherCardMustSucceed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetTogetherCardMustSucceed(contextRequirement.Requirement.TogetherCardMustSucceed);
					}
					if (contextRequirement.Requirement.SpecialLot != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetSpecialLot(contextRequirement.Requirement.SpecialLot);
					}
					if (contextRequirement.Requirement.Gender != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetGender(contextRequirement.Requirement.Gender);
					}
					if (contextRequirement.Requirement.CommunityBundle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetCommunityBundle(contextRequirement.Requirement.CommunityBundle);
					}
					if (contextRequirement.Requirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetStorytellerBool(contextRequirement.Requirement.StorytellerBool);
					}
					if (contextRequirement.Requirement.Level != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetLevel(contextRequirement.Requirement.Level);
					}
					if (contextRequirement.Requirement.DoNotUseForTargetting)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetDoNotUseForTargetting(contextRequirement.Requirement.DoNotUseForTargetting);
					}
					if (contextRequirement.Requirement.TownAutonomyRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetTownAutonomyRule(contextRequirement.Requirement.TownAutonomyRule);
					}
					if (contextRequirement.Requirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetTownAutonomyDestinationState(contextRequirement.Requirement.TownAutonomyDestinationState);
					}
					if (contextRequirement.Requirement.LotItemLayer != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetLotItemLayer(contextRequirement.Requirement.LotItemLayer);
					}
					if (contextRequirement.Requirement.FastTravelMethod != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetFastTravelMethod(contextRequirement.Requirement.FastTravelMethod);
					}
					if (contextRequirement.Requirement.ItemFinderRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetItemFinderRule(contextRequirement.Requirement.ItemFinderRule);
					}
					if (contextRequirement.Requirement.ItemSlotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetItemSlotType(contextRequirement.Requirement.ItemSlotType);
					}
					if (contextRequirement.Requirement.AllSlotMustBeAvailable)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetAllSlotMustBeAvailable(contextRequirement.Requirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement.Requirement.CharacterGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetCharacterGUID(contextRequirement.Requirement.CharacterGUID);
					}
					if (contextRequirement.Requirement.MustBeTrue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetMustBeTrue(contextRequirement.Requirement.MustBeTrue);
					}
					if (contextRequirement.Requirement.ItemSpawnerGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetItemSpawnerGroup(contextRequirement.Requirement.ItemSpawnerGroup);
					}
					if (contextRequirement.Requirement.FromCollection != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetFromCollection(contextRequirement.Requirement.FromCollection);
					}
					if (contextRequirement.Requirement.DistanceFromLot != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetDistanceFromLot(contextRequirement.Requirement.DistanceFromLot);
					}
					if (contextRequirement.Requirement.WithCurrentGroup)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetWithCurrentGroup(contextRequirement.Requirement.WithCurrentGroup);
					}
					if (contextRequirement.Requirement.WithAnyCharacter)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).Requirement.SetWithAnyCharacter(contextRequirement.Requirement.WithAnyCharacter);
					}
				}
				if (contextRequirement.IgnoringSelf)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetIgnoringSelf(contextRequirement.IgnoringSelf);
				}
				if (contextRequirement.OneSideOfPairMustBeInHousehold)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetOneSideOfPairMustBeInHousehold(contextRequirement.OneSideOfPairMustBeInHousehold);
				}
				if (contextRequirement.RecentAction != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetRecentAction(contextRequirement.RecentAction);
				}
				if (contextRequirement.RecentActions != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RecentActions_SetArraySize(contextRequirement.RecentActions.Length);
					for (int l = 0; l < contextRequirement.RecentActions.Length; l++)
					{
						UlongAndGuid ulongAndGuid = contextRequirement.RecentActions[l];
						ulong gUID4 = ulongAndGuid.GUID;
						if (ulongAndGuid.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RecentActions_GetArrayElement(l, gUID4)
								.SetGUID(ulongAndGuid.GUID);
						}
						if (ulongAndGuid.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RecentActions_GetArrayElement(l, gUID4)
								.SetValue(ulongAndGuid.Value);
						}
					}
				}
				if (contextRequirement.RelationshipLabel != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetRelationshipLabel(contextRequirement.RelationshipLabel);
				}
				if (contextRequirement.RelationshipLabelUseEquivalences)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetRelationshipLabelUseEquivalences(contextRequirement.RelationshipLabelUseEquivalences);
				}
				if (contextRequirement.WithRelationshipLabel != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetWithRelationshipLabel(contextRequirement.WithRelationshipLabel);
				}
				if (contextRequirement.OtherCharacterMustBeInHousehold)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetOtherCharacterMustBeInHousehold(contextRequirement.OtherCharacterMustBeInHousehold);
				}
				if (contextRequirement.OtherCharacterMustNotBeInHousehold)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetOtherCharacterMustNotBeInHousehold(contextRequirement.OtherCharacterMustNotBeInHousehold);
				}
				if (contextRequirement.MustHaveAtLeastOneOfTheseLabels != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MustHaveAtLeastOneOfTheseLabels_SetArraySize(contextRequirement.MustHaveAtLeastOneOfTheseLabels.Length);
					for (int m = 0; m < contextRequirement.MustHaveAtLeastOneOfTheseLabels.Length; m++)
					{
						UlongAndGuid ulongAndGuid2 = contextRequirement.MustHaveAtLeastOneOfTheseLabels[m];
						ulong gUID5 = ulongAndGuid2.GUID;
						if (ulongAndGuid2.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MustHaveAtLeastOneOfTheseLabels_GetArrayElement(m, gUID5)
								.SetGUID(ulongAndGuid2.GUID);
						}
						if (ulongAndGuid2.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MustHaveAtLeastOneOfTheseLabels_GetArrayElement(m, gUID5)
								.SetValue(ulongAndGuid2.Value);
						}
					}
				}
				if (contextRequirement.Skill != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetSkill(contextRequirement.Skill);
				}
				if (contextRequirement.ItemSkinType != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetItemSkinType(contextRequirement.ItemSkinType);
				}
				if (contextRequirement.SkinSkillRequirementProperty != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetSkinSkillRequirementProperty(contextRequirement.SkinSkillRequirementProperty);
				}
				if (contextRequirement.InteractionSkin != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetInteractionSkin(contextRequirement.InteractionSkin);
				}
				if (contextRequirement.IgnoreKnowledgeSkills)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetIgnoreKnowledgeSkills(contextRequirement.IgnoreKnowledgeSkills);
				}
				if (contextRequirement.WithLevelRequirement)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetWithLevelRequirement(contextRequirement.WithLevelRequirement);
				}
				if (contextRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetSkillLevelingRequirementRule(contextRequirement.SkillLevelingRequirementRule);
				}
				if (contextRequirement.SkillLevelingRequirementValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetSkillLevelingRequirementValue(contextRequirement.SkillLevelingRequirementValue);
				}
				if (contextRequirement.Want != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetWant(contextRequirement.Want);
				}
				if (contextRequirement.Aura != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetAura(contextRequirement.Aura);
				}
				if (contextRequirement.Occupation != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetOccupation(contextRequirement.Occupation);
				}
				if (contextRequirement.OccupationType != SchoolJobTypes.Job)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetOccupationType(contextRequirement.OccupationType);
				}
				if (contextRequirement.OccupationUnlockable != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetOccupationUnlockable(contextRequirement.OccupationUnlockable);
				}
				if (contextRequirement.IsUnlockableFromPresentOccupation)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetIsUnlockableFromPresentOccupation(contextRequirement.IsUnlockableFromPresentOccupation);
				}
				if (contextRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetOccupationFrom(contextRequirement.OccupationFrom);
				}
				if (contextRequirement.MinLevel != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetMinLevel(contextRequirement.MinLevel);
				}
				if (contextRequirement.CompanyTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetCompanyTag(contextRequirement.CompanyTag);
				}
				if (contextRequirement.Company != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetCompany(contextRequirement.Company);
				}
				if (contextRequirement.Domain != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetDomain(contextRequirement.Domain);
				}
				if (contextRequirement.Interaction != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetInteraction(contextRequirement.Interaction);
				}
				if (contextRequirement.MultipleInteractions != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleInteractions_SetArraySize(contextRequirement.MultipleInteractions.Length);
					for (int n = 0; n < contextRequirement.MultipleInteractions.Length; n++)
					{
						UlongAndGuid ulongAndGuid3 = contextRequirement.MultipleInteractions[n];
						ulong gUID6 = ulongAndGuid3.GUID;
						if (ulongAndGuid3.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleInteractions_GetArrayElement(n, gUID6)
								.SetGUID(ulongAndGuid3.GUID);
						}
						if (ulongAndGuid3.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).MultipleInteractions_GetArrayElement(n, gUID6)
								.SetValue(ulongAndGuid3.Value);
						}
					}
				}
				if (contextRequirement.InteractionGroup != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetInteractionGroup(contextRequirement.InteractionGroup);
				}
				if (contextRequirement.InteractionGroupToIgnore != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetInteractionGroupToIgnore(contextRequirement.InteractionGroupToIgnore);
				}
				if (contextRequirement.ItemState != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetItemState(contextRequirement.ItemState);
				}
				if (contextRequirement.PersonalityTrait != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetPersonalityTrait(contextRequirement.PersonalityTrait);
				}
				if (contextRequirement.OtherPersonalityTrait != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetOtherPersonalityTrait(contextRequirement.OtherPersonalityTrait);
				}
				if (contextRequirement.PersonalityTraitCategory != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetPersonalityTraitCategory(contextRequirement.PersonalityTraitCategory);
				}
				if (contextRequirement.LotType != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetLotType(contextRequirement.LotType);
				}
				if (contextRequirement.IsLotTypeForbidden)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetIsLotTypeForbidden(contextRequirement.IsLotTypeForbidden);
				}
				if (contextRequirement.Need != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetNeed(contextRequirement.Need);
				}
				if (contextRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetRandomSeedType(contextRequirement.RandomSeedType);
				}
				if (contextRequirement.ValueFrom != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetValueFrom(contextRequirement.ValueFrom);
				}
				if (contextRequirement.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetNumberOfSkillsToHaveLeveled(contextRequirement.NumberOfSkillsToHaveLeveled);
				}
				if (contextRequirement.Emotion != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetEmotion(contextRequirement.Emotion);
				}
				if (contextRequirement.PositiveEmotion)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetPositiveEmotion(contextRequirement.PositiveEmotion);
				}
				if (contextRequirement.BrainLogicGUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetBrainLogicGUID(contextRequirement.BrainLogicGUID);
				}
				if (contextRequirement.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetEmotionsInControl(contextRequirement.EmotionsInControl);
				}
				if (contextRequirement.StatusEffectsToIgnore != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).StatusEffectsToIgnore_SetArraySize(contextRequirement.StatusEffectsToIgnore.Length);
					for (int num2 = 0; num2 < contextRequirement.StatusEffectsToIgnore.Length; num2++)
					{
						UlongAndGuid ulongAndGuid4 = contextRequirement.StatusEffectsToIgnore[num2];
						ulong gUID7 = ulongAndGuid4.GUID;
						if (ulongAndGuid4.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).StatusEffectsToIgnore_GetArrayElement(num2, gUID7)
								.SetGUID(ulongAndGuid4.GUID);
						}
						if (ulongAndGuid4.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).StatusEffectsToIgnore_GetArrayElement(num2, gUID7)
								.SetValue(ulongAndGuid4.Value);
						}
					}
				}
				if (contextRequirement.BodySlider != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetBodySlider(contextRequirement.BodySlider);
				}
				if (contextRequirement.TogetherCard != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetTogetherCard(contextRequirement.TogetherCard);
				}
				if (contextRequirement.TogetherCardCategory != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetTogetherCardCategory(contextRequirement.TogetherCardCategory);
				}
				if (contextRequirement.CheckLevelValue)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetCheckLevelValue(contextRequirement.CheckLevelValue);
				}
				if (contextRequirement.Rule != ComparaisonOperator.LessThan)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetRule(contextRequirement.Rule);
				}
				if (contextRequirement.Value != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetValue(contextRequirement.Value);
				}
				if (contextRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetNumberOfItemsRule(contextRequirement.NumberOfItemsRule);
				}
				if (contextRequirement.NumberOfItemsValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetNumberOfItemsValue(contextRequirement.NumberOfItemsValue);
				}
				if (contextRequirement.MinutesValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetMinutesValue(contextRequirement.MinutesValue);
				}
				if (contextRequirement.TimeOfDayMinimum != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetTimeOfDayMinimum(contextRequirement.TimeOfDayMinimum);
				}
				if (contextRequirement.TimeOfDayMaximum != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetTimeOfDayMaximum(contextRequirement.TimeOfDayMaximum);
				}
				if (contextRequirement.MemoryType != MemoryLogType.Action)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetMemoryType(contextRequirement.MemoryType);
				}
				if (contextRequirement.Interval != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetInterval(contextRequirement.Interval);
				}
				if (contextRequirement.CheckInside)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetCheckInside(contextRequirement.CheckInside);
				}
				if (contextRequirement.TargettingSpecificItemTag)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetTargettingSpecificItemTag(contextRequirement.TargettingSpecificItemTag);
				}
				if (contextRequirement.CatalogueItem != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetCatalogueItem(contextRequirement.CatalogueItem);
				}
				if (contextRequirement.CatalogueItemTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetCatalogueItemTag(contextRequirement.CatalogueItemTag);
				}
				if (contextRequirement.TargettingSpecificItemSkin)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetTargettingSpecificItemSkin(contextRequirement.TargettingSpecificItemSkin);
				}
				if (contextRequirement.ItemSkin != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetItemSkin(contextRequirement.ItemSkin);
				}
				if (contextRequirement.ItemSkins != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).ItemSkins_SetArraySize(contextRequirement.ItemSkins.Length);
					for (int num3 = 0; num3 < contextRequirement.ItemSkins.Length; num3++)
					{
						UlongAndGuid ulongAndGuid5 = contextRequirement.ItemSkins[num3];
						ulong gUID8 = ulongAndGuid5.GUID;
						if (ulongAndGuid5.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).ItemSkins_GetArrayElement(num3, gUID8)
								.SetGUID(ulongAndGuid5.GUID);
						}
						if (ulongAndGuid5.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).ItemSkins_GetArrayElement(num3, gUID8)
								.SetValue(ulongAndGuid5.Value);
						}
					}
				}
				if (contextRequirement.TargettingSpecificItemSkinProperty)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetTargettingSpecificItemSkinProperty(contextRequirement.TargettingSpecificItemSkinProperty);
				}
				if (contextRequirement.SkinPropertyTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetSkinPropertyTag(contextRequirement.SkinPropertyTag);
				}
				if (contextRequirement.Price != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetPrice(contextRequirement.Price);
				}
				if (contextRequirement.Equipment != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetEquipment(contextRequirement.Equipment);
				}
				if (contextRequirement.EquipmentTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetEquipmentTag(contextRequirement.EquipmentTag);
				}
				if (contextRequirement.NewspaperArticle != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetNewspaperArticle(contextRequirement.NewspaperArticle);
				}
				if (contextRequirement.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetNumberOfIssuesSinceLastPublished(contextRequirement.NumberOfIssuesSinceLastPublished);
				}
				if (contextRequirement.TimePeriodSinceInMinutes != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetTimePeriodSinceInMinutes(contextRequirement.TimePeriodSinceInMinutes);
				}
				if (contextRequirement.OnlyCheckActiveOccupations)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetOnlyCheckActiveOccupations(contextRequirement.OnlyCheckActiveOccupations);
				}
				if (contextRequirement.WithOccupationRequirements != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_SetArraySize(contextRequirement.WithOccupationRequirements.Length);
					for (int num4 = 0; num4 < contextRequirement.WithOccupationRequirements.Length; num4++)
					{
						ContextRequirement contextRequirement3 = contextRequirement.WithOccupationRequirements[num4];
						ulong gUID9 = contextRequirement3.GUID;
						if (contextRequirement3.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetGUID(contextRequirement3.GUID);
						}
						if (contextRequirement3.Type != ContextRequirementType.Undefined)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetType(contextRequirement3.Type);
						}
						if (contextRequirement3.IgnoringSelf)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetIgnoringSelf(contextRequirement3.IgnoringSelf);
						}
						if (contextRequirement3.OneSideOfPairMustBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement3.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement3.RecentAction != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetRecentAction(contextRequirement3.RecentAction);
						}
						if (contextRequirement3.RelationshipLabel != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetRelationshipLabel(contextRequirement3.RelationshipLabel);
						}
						if (contextRequirement3.RelationshipLabelUseEquivalences)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetRelationshipLabelUseEquivalences(contextRequirement3.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement3.WithRelationshipLabel != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetWithRelationshipLabel(contextRequirement3.WithRelationshipLabel);
						}
						if (contextRequirement3.OtherCharacterMustBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetOtherCharacterMustBeInHousehold(contextRequirement3.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement3.OtherCharacterMustNotBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement3.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement3.Skill != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetSkill(contextRequirement3.Skill);
						}
						if (contextRequirement3.ItemSkinType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetItemSkinType(contextRequirement3.ItemSkinType);
						}
						if (contextRequirement3.SkinSkillRequirementProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetSkinSkillRequirementProperty(contextRequirement3.SkinSkillRequirementProperty);
						}
						if (contextRequirement3.InteractionSkin != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetInteractionSkin(contextRequirement3.InteractionSkin);
						}
						if (contextRequirement3.IgnoreKnowledgeSkills)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetIgnoreKnowledgeSkills(contextRequirement3.IgnoreKnowledgeSkills);
						}
						if (contextRequirement3.WithLevelRequirement)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetWithLevelRequirement(contextRequirement3.WithLevelRequirement);
						}
						if (contextRequirement3.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetSkillLevelingRequirementRule(contextRequirement3.SkillLevelingRequirementRule);
						}
						if (contextRequirement3.SkillLevelingRequirementValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetSkillLevelingRequirementValue(contextRequirement3.SkillLevelingRequirementValue);
						}
						if (contextRequirement3.Want != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetWant(contextRequirement3.Want);
						}
						if (contextRequirement3.Aura != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetAura(contextRequirement3.Aura);
						}
						if (contextRequirement3.Occupation != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetOccupation(contextRequirement3.Occupation);
						}
						if (contextRequirement3.OccupationType != SchoolJobTypes.Job)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetOccupationType(contextRequirement3.OccupationType);
						}
						if (contextRequirement3.OccupationUnlockable != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetOccupationUnlockable(contextRequirement3.OccupationUnlockable);
						}
						if (contextRequirement3.IsUnlockableFromPresentOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetIsUnlockableFromPresentOccupation(contextRequirement3.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement3.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetOccupationFrom(contextRequirement3.OccupationFrom);
						}
						if (contextRequirement3.MinLevel != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetMinLevel(contextRequirement3.MinLevel);
						}
						if (contextRequirement3.CompanyTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetCompanyTag(contextRequirement3.CompanyTag);
						}
						if (contextRequirement3.Company != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetCompany(contextRequirement3.Company);
						}
						if (contextRequirement3.Domain != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetDomain(contextRequirement3.Domain);
						}
						if (contextRequirement3.Interaction != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetInteraction(contextRequirement3.Interaction);
						}
						if (contextRequirement3.InteractionGroup != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetInteractionGroup(contextRequirement3.InteractionGroup);
						}
						if (contextRequirement3.InteractionGroupToIgnore != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetInteractionGroupToIgnore(contextRequirement3.InteractionGroupToIgnore);
						}
						if (contextRequirement3.ItemState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetItemState(contextRequirement3.ItemState);
						}
						if (contextRequirement3.PersonalityTrait != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetPersonalityTrait(contextRequirement3.PersonalityTrait);
						}
						if (contextRequirement3.OtherPersonalityTrait != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetOtherPersonalityTrait(contextRequirement3.OtherPersonalityTrait);
						}
						if (contextRequirement3.PersonalityTraitCategory != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetPersonalityTraitCategory(contextRequirement3.PersonalityTraitCategory);
						}
						if (contextRequirement3.LotType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetLotType(contextRequirement3.LotType);
						}
						if (contextRequirement3.IsLotTypeForbidden)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetIsLotTypeForbidden(contextRequirement3.IsLotTypeForbidden);
						}
						if (contextRequirement3.Need != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetNeed(contextRequirement3.Need);
						}
						if (contextRequirement3.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetRandomSeedType(contextRequirement3.RandomSeedType);
						}
						if (contextRequirement3.ValueFrom != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetValueFrom(contextRequirement3.ValueFrom);
						}
						if (contextRequirement3.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement3.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement3.Emotion != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetEmotion(contextRequirement3.Emotion);
						}
						if (contextRequirement3.PositiveEmotion)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetPositiveEmotion(contextRequirement3.PositiveEmotion);
						}
						if (contextRequirement3.BrainLogicGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetBrainLogicGUID(contextRequirement3.BrainLogicGUID);
						}
						if (contextRequirement3.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetEmotionsInControl(contextRequirement3.EmotionsInControl);
						}
						if (contextRequirement3.BodySlider != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetBodySlider(contextRequirement3.BodySlider);
						}
						if (contextRequirement3.TogetherCard != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetTogetherCard(contextRequirement3.TogetherCard);
						}
						if (contextRequirement3.TogetherCardCategory != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetTogetherCardCategory(contextRequirement3.TogetherCardCategory);
						}
						if (contextRequirement3.CheckLevelValue)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetCheckLevelValue(contextRequirement3.CheckLevelValue);
						}
						if (contextRequirement3.Rule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetRule(contextRequirement3.Rule);
						}
						if (contextRequirement3.Value != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetValue(contextRequirement3.Value);
						}
						if (contextRequirement3.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetNumberOfItemsRule(contextRequirement3.NumberOfItemsRule);
						}
						if (contextRequirement3.NumberOfItemsValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetNumberOfItemsValue(contextRequirement3.NumberOfItemsValue);
						}
						if (contextRequirement3.MinutesValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetMinutesValue(contextRequirement3.MinutesValue);
						}
						if (contextRequirement3.TimeOfDayMinimum != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetTimeOfDayMinimum(contextRequirement3.TimeOfDayMinimum);
						}
						if (contextRequirement3.TimeOfDayMaximum != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetTimeOfDayMaximum(contextRequirement3.TimeOfDayMaximum);
						}
						if (contextRequirement3.MemoryType != MemoryLogType.Action)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetMemoryType(contextRequirement3.MemoryType);
						}
						if (contextRequirement3.Interval != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetInterval(contextRequirement3.Interval);
						}
						if (contextRequirement3.CheckInside)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetCheckInside(contextRequirement3.CheckInside);
						}
						if (contextRequirement3.TargettingSpecificItemTag)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetTargettingSpecificItemTag(contextRequirement3.TargettingSpecificItemTag);
						}
						if (contextRequirement3.CatalogueItem != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetCatalogueItem(contextRequirement3.CatalogueItem);
						}
						if (contextRequirement3.CatalogueItemTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetCatalogueItemTag(contextRequirement3.CatalogueItemTag);
						}
						if (contextRequirement3.TargettingSpecificItemSkin)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetTargettingSpecificItemSkin(contextRequirement3.TargettingSpecificItemSkin);
						}
						if (contextRequirement3.ItemSkin != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetItemSkin(contextRequirement3.ItemSkin);
						}
						if (contextRequirement3.TargettingSpecificItemSkinProperty)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetTargettingSpecificItemSkinProperty(contextRequirement3.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement3.SkinPropertyTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetSkinPropertyTag(contextRequirement3.SkinPropertyTag);
						}
						if (contextRequirement3.Price != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetPrice(contextRequirement3.Price);
						}
						if (contextRequirement3.Equipment != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetEquipment(contextRequirement3.Equipment);
						}
						if (contextRequirement3.EquipmentTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetEquipmentTag(contextRequirement3.EquipmentTag);
						}
						if (contextRequirement3.NewspaperArticle != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetNewspaperArticle(contextRequirement3.NewspaperArticle);
						}
						if (contextRequirement3.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement3.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement3.TimePeriodSinceInMinutes != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetTimePeriodSinceInMinutes(contextRequirement3.TimePeriodSinceInMinutes);
						}
						if (contextRequirement3.OnlyCheckActiveOccupations)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetOnlyCheckActiveOccupations(contextRequirement3.OnlyCheckActiveOccupations);
						}
						if (contextRequirement3.KnownInformation != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetKnownInformation(contextRequirement3.KnownInformation);
						}
						if (contextRequirement3.Letter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetLetter(contextRequirement3.Letter);
						}
						if (contextRequirement3.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetSocialActivityCharacterState(contextRequirement3.SocialActivityCharacterState);
						}
						if (contextRequirement3.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetSocialClusterCharacterStatus(contextRequirement3.SocialClusterCharacterStatus);
						}
						if (contextRequirement3.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetSocialClusterStatus(contextRequirement3.SocialClusterStatus);
						}
						if (contextRequirement3.Secret != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetSecret(contextRequirement3.Secret);
						}
						if (contextRequirement3.StatusEffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetStatusEffect(contextRequirement3.StatusEffect);
						}
						if (contextRequirement3.OutcomeType != OutcomeType.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetOutcomeType(contextRequirement3.OutcomeType);
						}
						if (contextRequirement3.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetItemTarget(contextRequirement3.ItemTarget);
						}
						if (contextRequirement3.Goal != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetGoal(contextRequirement3.Goal);
						}
						if (contextRequirement3.CheckForAnyCharacterInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetCheckForAnyCharacterInHousehold(contextRequirement3.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement3.Score != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetScore(contextRequirement3.Score);
						}
						if (contextRequirement3.MaximumScoreValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetMaximumScoreValue(contextRequirement3.MaximumScoreValue);
						}
						if (contextRequirement3.CharacterRequirement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetCharacterRequirement(contextRequirement3.CharacterRequirement);
						}
						if (contextRequirement3.ModelType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetModelType(contextRequirement3.ModelType);
						}
						if (contextRequirement3.LocatorTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetLocatorTag(contextRequirement3.LocatorTag);
						}
						if (contextRequirement3.LifeStage != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetLifeStage(contextRequirement3.LifeStage);
						}
						if (contextRequirement3.EmotionToIgnore != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetEmotionToIgnore(contextRequirement3.EmotionToIgnore);
						}
						if (contextRequirement3.Days != ScheduleDaysOfWeek.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetDays(contextRequirement3.Days);
						}
						if (contextRequirement3.SuccessRateBaseLevel != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetSuccessRateBaseLevel(contextRequirement3.SuccessRateBaseLevel);
						}
						if (contextRequirement3.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetCharacterConversationRole(contextRequirement3.CharacterConversationRole);
						}
						if (contextRequirement3.ConversationTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetConversationTag(contextRequirement3.ConversationTag);
						}
						if (contextRequirement3.CheckOnlyIdleCharacters)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetCheckOnlyIdleCharacters(contextRequirement3.CheckOnlyIdleCharacters);
						}
						if (contextRequirement3.MustBeDifferentActions)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetMustBeDifferentActions(contextRequirement3.MustBeDifferentActions);
						}
						if (contextRequirement3.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetMultipleRequirementConditionType(contextRequirement3.MultipleRequirementConditionType);
						}
						if (contextRequirement3.RandomValueMinIsDynamic)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetRandomValueMinIsDynamic(contextRequirement3.RandomValueMinIsDynamic);
						}
						if (contextRequirement3.RandomValueMaxIsDynamic)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetRandomValueMaxIsDynamic(contextRequirement3.RandomValueMaxIsDynamic);
						}
						if (contextRequirement3.RandomValueMin != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetRandomValueMin(contextRequirement3.RandomValueMin);
						}
						if (contextRequirement3.RandomValueMax != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetRandomValueMax(contextRequirement3.RandomValueMax);
						}
						if (contextRequirement3.RandomValueWeighted)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetRandomValueWeighted(contextRequirement3.RandomValueWeighted);
						}
						if (contextRequirement3.RoundToInt)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetRoundToInt(contextRequirement3.RoundToInt);
						}
						if (contextRequirement3.TogetherCardMustSucceed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetTogetherCardMustSucceed(contextRequirement3.TogetherCardMustSucceed);
						}
						if (contextRequirement3.SpecialLot != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetSpecialLot(contextRequirement3.SpecialLot);
						}
						if (contextRequirement3.Gender != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetGender(contextRequirement3.Gender);
						}
						if (contextRequirement3.CommunityBundle != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetCommunityBundle(contextRequirement3.CommunityBundle);
						}
						if (contextRequirement3.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetStorytellerBool(contextRequirement3.StorytellerBool);
						}
						if (contextRequirement3.Level != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetLevel(contextRequirement3.Level);
						}
						if (contextRequirement3.DoNotUseForTargetting)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetDoNotUseForTargetting(contextRequirement3.DoNotUseForTargetting);
						}
						if (contextRequirement3.TownAutonomyRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetTownAutonomyRule(contextRequirement3.TownAutonomyRule);
						}
						if (contextRequirement3.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetTownAutonomyDestinationState(contextRequirement3.TownAutonomyDestinationState);
						}
						if (contextRequirement3.LotItemLayer != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetLotItemLayer(contextRequirement3.LotItemLayer);
						}
						if (contextRequirement3.FastTravelMethod != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetFastTravelMethod(contextRequirement3.FastTravelMethod);
						}
						if (contextRequirement3.ItemFinderRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetItemFinderRule(contextRequirement3.ItemFinderRule);
						}
						if (contextRequirement3.ItemSlotType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetItemSlotType(contextRequirement3.ItemSlotType);
						}
						if (contextRequirement3.AllSlotMustBeAvailable)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetAllSlotMustBeAvailable(contextRequirement3.AllSlotMustBeAvailable);
						}
						if (contextRequirement3.CharacterGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetCharacterGUID(contextRequirement3.CharacterGUID);
						}
						if (contextRequirement3.MustBeTrue)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetMustBeTrue(contextRequirement3.MustBeTrue);
						}
						if (contextRequirement3.ItemSpawnerGroup != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetItemSpawnerGroup(contextRequirement3.ItemSpawnerGroup);
						}
						if (contextRequirement3.FromCollection != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetFromCollection(contextRequirement3.FromCollection);
						}
						if (contextRequirement3.DistanceFromLot != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetDistanceFromLot(contextRequirement3.DistanceFromLot);
						}
						if (contextRequirement3.WithCurrentGroup)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetWithCurrentGroup(contextRequirement3.WithCurrentGroup);
						}
						if (contextRequirement3.WithAnyCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).WithOccupationRequirements_GetArrayElement(num4, gUID9)
								.SetWithAnyCharacter(contextRequirement3.WithAnyCharacter);
						}
					}
				}
				if (contextRequirement.KnownInformation != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetKnownInformation(contextRequirement.KnownInformation);
				}
				if (contextRequirement.Letter != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetLetter(contextRequirement.Letter);
				}
				if (contextRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetSocialActivityCharacterState(contextRequirement.SocialActivityCharacterState);
				}
				if (contextRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetSocialClusterCharacterStatus(contextRequirement.SocialClusterCharacterStatus);
				}
				if (contextRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetSocialClusterStatus(contextRequirement.SocialClusterStatus);
				}
				if (contextRequirement.Secret != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetSecret(contextRequirement.Secret);
				}
				if (contextRequirement.StatusEffect != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetStatusEffect(contextRequirement.StatusEffect);
				}
				if (contextRequirement.OutcomeType != OutcomeType.None)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetOutcomeType(contextRequirement.OutcomeType);
				}
				if (contextRequirement.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetItemTarget(contextRequirement.ItemTarget);
				}
				if (contextRequirement.Goal != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetGoal(contextRequirement.Goal);
				}
				if (contextRequirement.CheckForAnyCharacterInHousehold)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetCheckForAnyCharacterInHousehold(contextRequirement.CheckForAnyCharacterInHousehold);
				}
				if (contextRequirement.Score != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetScore(contextRequirement.Score);
				}
				if (contextRequirement.MaximumScoreValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetMaximumScoreValue(contextRequirement.MaximumScoreValue);
				}
				if (contextRequirement.CharacterRequirement != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetCharacterRequirement(contextRequirement.CharacterRequirement);
				}
				if (contextRequirement.ModelType != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetModelType(contextRequirement.ModelType);
				}
				if (contextRequirement.LocatorTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetLocatorTag(contextRequirement.LocatorTag);
				}
				if (contextRequirement.LifeStage != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetLifeStage(contextRequirement.LifeStage);
				}
				if (contextRequirement.EmotionToIgnore != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetEmotionToIgnore(contextRequirement.EmotionToIgnore);
				}
				if (contextRequirement.Days != ScheduleDaysOfWeek.None)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetDays(contextRequirement.Days);
				}
				if (contextRequirement.SuccessRateBaseLevel != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetSuccessRateBaseLevel(contextRequirement.SuccessRateBaseLevel);
				}
				if (contextRequirement.SuccessRateModifiers != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SuccessRateModifiers_SetArraySize(contextRequirement.SuccessRateModifiers.Length);
					for (int num5 = 0; num5 < contextRequirement.SuccessRateModifiers.Length; num5++)
					{
						UlongAndGuid ulongAndGuid6 = contextRequirement.SuccessRateModifiers[num5];
						ulong gUID10 = ulongAndGuid6.GUID;
						if (ulongAndGuid6.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SuccessRateModifiers_GetArrayElement(num5, gUID10)
								.SetGUID(ulongAndGuid6.GUID);
						}
						if (ulongAndGuid6.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SuccessRateModifiers_GetArrayElement(num5, gUID10)
								.SetValue(ulongAndGuid6.Value);
						}
					}
				}
				if (contextRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetCharacterConversationRole(contextRequirement.CharacterConversationRole);
				}
				if (contextRequirement.ConversationTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetConversationTag(contextRequirement.ConversationTag);
				}
				if (contextRequirement.CheckOnlyIdleCharacters)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetCheckOnlyIdleCharacters(contextRequirement.CheckOnlyIdleCharacters);
				}
				if (contextRequirement.MustBeDifferentActions)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetMustBeDifferentActions(contextRequirement.MustBeDifferentActions);
				}
				if (contextRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetMultipleRequirementConditionType(contextRequirement.MultipleRequirementConditionType);
				}
				if (contextRequirement.RandomValueMinIsDynamic)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetRandomValueMinIsDynamic(contextRequirement.RandomValueMinIsDynamic);
				}
				if (contextRequirement.RandomValueMaxIsDynamic)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMaxIsDynamic);
				}
				if (contextRequirement.RandomValueMin != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetRandomValueMin(contextRequirement.RandomValueMin);
				}
				if (contextRequirement.RandomValueMax != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetRandomValueMax(contextRequirement.RandomValueMax);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement != null)
				{
					if (contextRequirement.RandomValueMinDynamicRequirement.GUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetGUID(contextRequirement.RandomValueMinDynamicRequirement.GUID);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetType(contextRequirement.RandomValueMinDynamicRequirement.Type);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.IgnoringSelf)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetIgnoringSelf(contextRequirement.RandomValueMinDynamicRequirement.IgnoringSelf);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetOneSideOfPairMustBeInHousehold(contextRequirement.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RecentAction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetRecentAction(contextRequirement.RandomValueMinDynamicRequirement.RecentAction);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetRelationshipLabel(contextRequirement.RandomValueMinDynamicRequirement.RelationshipLabel);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetRelationshipLabelUseEquivalences(contextRequirement.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.WithRelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetWithRelationshipLabel(contextRequirement.RandomValueMinDynamicRequirement.WithRelationshipLabel);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetOtherCharacterMustBeInHousehold(contextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Skill != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetSkill(contextRequirement.RandomValueMinDynamicRequirement.Skill);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemSkinType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetItemSkinType(contextRequirement.RandomValueMinDynamicRequirement.ItemSkinType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetSkinSkillRequirementProperty(contextRequirement.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.InteractionSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetInteractionSkin(contextRequirement.RandomValueMinDynamicRequirement.InteractionSkin);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetIgnoreKnowledgeSkills(contextRequirement.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.WithLevelRequirement)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetWithLevelRequirement(contextRequirement.RandomValueMinDynamicRequirement.WithLevelRequirement);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetSkillLevelingRequirementRule(contextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetSkillLevelingRequirementValue(contextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Want != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetWant(contextRequirement.RandomValueMinDynamicRequirement.Want);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Aura != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetAura(contextRequirement.RandomValueMinDynamicRequirement.Aura);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Occupation != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetOccupation(contextRequirement.RandomValueMinDynamicRequirement.Occupation);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetOccupationType(contextRequirement.RandomValueMinDynamicRequirement.OccupationType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OccupationUnlockable != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetOccupationUnlockable(contextRequirement.RandomValueMinDynamicRequirement.OccupationUnlockable);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetIsUnlockableFromPresentOccupation(contextRequirement.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetOccupationFrom(contextRequirement.RandomValueMinDynamicRequirement.OccupationFrom);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MinLevel != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetMinLevel(contextRequirement.RandomValueMinDynamicRequirement.MinLevel);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CompanyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetCompanyTag(contextRequirement.RandomValueMinDynamicRequirement.CompanyTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Company != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetCompany(contextRequirement.RandomValueMinDynamicRequirement.Company);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Domain != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetDomain(contextRequirement.RandomValueMinDynamicRequirement.Domain);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Interaction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetInteraction(contextRequirement.RandomValueMinDynamicRequirement.Interaction);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.InteractionGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetInteractionGroup(contextRequirement.RandomValueMinDynamicRequirement.InteractionGroup);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetInteractionGroupToIgnore(contextRequirement.RandomValueMinDynamicRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemState != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetItemState(contextRequirement.RandomValueMinDynamicRequirement.ItemState);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.PersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetPersonalityTrait(contextRequirement.RandomValueMinDynamicRequirement.PersonalityTrait);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetOtherPersonalityTrait(contextRequirement.RandomValueMinDynamicRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetPersonalityTraitCategory(contextRequirement.RandomValueMinDynamicRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.LotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetLotType(contextRequirement.RandomValueMinDynamicRequirement.LotType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.IsLotTypeForbidden)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetIsLotTypeForbidden(contextRequirement.RandomValueMinDynamicRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Need != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetNeed(contextRequirement.RandomValueMinDynamicRequirement.Need);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetRandomSeedType(contextRequirement.RandomValueMinDynamicRequirement.RandomSeedType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ValueFrom != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetValueFrom(contextRequirement.RandomValueMinDynamicRequirement.ValueFrom);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetNumberOfSkillsToHaveLeveled(contextRequirement.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Emotion != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetEmotion(contextRequirement.RandomValueMinDynamicRequirement.Emotion);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.PositiveEmotion)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetPositiveEmotion(contextRequirement.RandomValueMinDynamicRequirement.PositiveEmotion);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.BrainLogicGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetBrainLogicGUID(contextRequirement.RandomValueMinDynamicRequirement.BrainLogicGUID);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetEmotionsInControl(contextRequirement.RandomValueMinDynamicRequirement.EmotionsInControl);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.BodySlider != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetBodySlider(contextRequirement.RandomValueMinDynamicRequirement.BodySlider);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TogetherCard != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetTogetherCard(contextRequirement.RandomValueMinDynamicRequirement.TogetherCard);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TogetherCardCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetTogetherCardCategory(contextRequirement.RandomValueMinDynamicRequirement.TogetherCardCategory);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CheckLevelValue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetCheckLevelValue(contextRequirement.RandomValueMinDynamicRequirement.CheckLevelValue);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetRule(contextRequirement.RandomValueMinDynamicRequirement.Rule);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Value != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetValue(contextRequirement.RandomValueMinDynamicRequirement.Value);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetNumberOfItemsRule(contextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsRule);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetNumberOfItemsValue(contextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsValue);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MinutesValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetMinutesValue(contextRequirement.RandomValueMinDynamicRequirement.MinutesValue);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetTimeOfDayMinimum(contextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetTimeOfDayMaximum(contextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetMemoryType(contextRequirement.RandomValueMinDynamicRequirement.MemoryType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Interval != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetInterval(contextRequirement.RandomValueMinDynamicRequirement.Interval);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CheckInside)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetCheckInside(contextRequirement.RandomValueMinDynamicRequirement.CheckInside);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemTag)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetTargettingSpecificItemTag(contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CatalogueItem != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetCatalogueItem(contextRequirement.RandomValueMinDynamicRequirement.CatalogueItem);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CatalogueItemTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetCatalogueItemTag(contextRequirement.RandomValueMinDynamicRequirement.CatalogueItemTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkin(contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetItemSkin(contextRequirement.RandomValueMinDynamicRequirement.ItemSkin);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkinProperty(contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SkinPropertyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetSkinPropertyTag(contextRequirement.RandomValueMinDynamicRequirement.SkinPropertyTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Price != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetPrice(contextRequirement.RandomValueMinDynamicRequirement.Price);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Equipment != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetEquipment(contextRequirement.RandomValueMinDynamicRequirement.Equipment);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.EquipmentTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetEquipmentTag(contextRequirement.RandomValueMinDynamicRequirement.EquipmentTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.NewspaperArticle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetNewspaperArticle(contextRequirement.RandomValueMinDynamicRequirement.NewspaperArticle);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetNumberOfIssuesSinceLastPublished(contextRequirement.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetTimePeriodSinceInMinutes(contextRequirement.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetOnlyCheckActiveOccupations(contextRequirement.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.KnownInformation != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetKnownInformation(contextRequirement.RandomValueMinDynamicRequirement.KnownInformation);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Letter != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetLetter(contextRequirement.RandomValueMinDynamicRequirement.Letter);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetSocialActivityCharacterState(contextRequirement.RandomValueMinDynamicRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetSocialClusterCharacterStatus(contextRequirement.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetSocialClusterStatus(contextRequirement.RandomValueMinDynamicRequirement.SocialClusterStatus);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Secret != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetSecret(contextRequirement.RandomValueMinDynamicRequirement.Secret);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.StatusEffect != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetStatusEffect(contextRequirement.RandomValueMinDynamicRequirement.StatusEffect);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetOutcomeType(contextRequirement.RandomValueMinDynamicRequirement.OutcomeType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetItemTarget(contextRequirement.RandomValueMinDynamicRequirement.ItemTarget);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Goal != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetGoal(contextRequirement.RandomValueMinDynamicRequirement.Goal);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetCheckForAnyCharacterInHousehold(contextRequirement.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Score != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetScore(contextRequirement.RandomValueMinDynamicRequirement.Score);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MaximumScoreValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetMaximumScoreValue(contextRequirement.RandomValueMinDynamicRequirement.MaximumScoreValue);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CharacterRequirement != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetCharacterRequirement(contextRequirement.RandomValueMinDynamicRequirement.CharacterRequirement);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ModelType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetModelType(contextRequirement.RandomValueMinDynamicRequirement.ModelType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.LocatorTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetLocatorTag(contextRequirement.RandomValueMinDynamicRequirement.LocatorTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.LifeStage != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetLifeStage(contextRequirement.RandomValueMinDynamicRequirement.LifeStage);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.EmotionToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetEmotionToIgnore(contextRequirement.RandomValueMinDynamicRequirement.EmotionToIgnore);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetDays(contextRequirement.RandomValueMinDynamicRequirement.Days);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetSuccessRateBaseLevel(contextRequirement.RandomValueMinDynamicRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetCharacterConversationRole(contextRequirement.RandomValueMinDynamicRequirement.CharacterConversationRole);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ConversationTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetConversationTag(contextRequirement.RandomValueMinDynamicRequirement.ConversationTag);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetCheckOnlyIdleCharacters(contextRequirement.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MustBeDifferentActions)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetMustBeDifferentActions(contextRequirement.RandomValueMinDynamicRequirement.MustBeDifferentActions);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetMultipleRequirementConditionType(contextRequirement.RandomValueMinDynamicRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetRandomValueMinIsDynamic(contextRequirement.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueMin != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetRandomValueMin(contextRequirement.RandomValueMinDynamicRequirement.RandomValueMin);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueMax != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetRandomValueMax(contextRequirement.RandomValueMinDynamicRequirement.RandomValueMax);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueWeighted)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetRandomValueWeighted(contextRequirement.RandomValueMinDynamicRequirement.RandomValueWeighted);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.RoundToInt)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetRoundToInt(contextRequirement.RandomValueMinDynamicRequirement.RoundToInt);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TogetherCardMustSucceed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetTogetherCardMustSucceed(contextRequirement.RandomValueMinDynamicRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.SpecialLot != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetSpecialLot(contextRequirement.RandomValueMinDynamicRequirement.SpecialLot);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Gender != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetGender(contextRequirement.RandomValueMinDynamicRequirement.Gender);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CommunityBundle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetCommunityBundle(contextRequirement.RandomValueMinDynamicRequirement.CommunityBundle);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetStorytellerBool(contextRequirement.RandomValueMinDynamicRequirement.StorytellerBool);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.Level != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetLevel(contextRequirement.RandomValueMinDynamicRequirement.Level);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.DoNotUseForTargetting)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetDoNotUseForTargetting(contextRequirement.RandomValueMinDynamicRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TownAutonomyRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetTownAutonomyRule(contextRequirement.RandomValueMinDynamicRequirement.TownAutonomyRule);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetTownAutonomyDestinationState(contextRequirement.RandomValueMinDynamicRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.LotItemLayer != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetLotItemLayer(contextRequirement.RandomValueMinDynamicRequirement.LotItemLayer);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.FastTravelMethod != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetFastTravelMethod(contextRequirement.RandomValueMinDynamicRequirement.FastTravelMethod);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemFinderRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetItemFinderRule(contextRequirement.RandomValueMinDynamicRequirement.ItemFinderRule);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemSlotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetItemSlotType(contextRequirement.RandomValueMinDynamicRequirement.ItemSlotType);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetAllSlotMustBeAvailable(contextRequirement.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.CharacterGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetCharacterGUID(contextRequirement.RandomValueMinDynamicRequirement.CharacterGUID);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.MustBeTrue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetMustBeTrue(contextRequirement.RandomValueMinDynamicRequirement.MustBeTrue);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetItemSpawnerGroup(contextRequirement.RandomValueMinDynamicRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.FromCollection != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetFromCollection(contextRequirement.RandomValueMinDynamicRequirement.FromCollection);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.DistanceFromLot != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetDistanceFromLot(contextRequirement.RandomValueMinDynamicRequirement.DistanceFromLot);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.WithCurrentGroup)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetWithCurrentGroup(contextRequirement.RandomValueMinDynamicRequirement.WithCurrentGroup);
					}
					if (contextRequirement.RandomValueMinDynamicRequirement.WithAnyCharacter)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMinDynamicRequirement.SetWithAnyCharacter(contextRequirement.RandomValueMinDynamicRequirement.WithAnyCharacter);
					}
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement != null)
				{
					if (contextRequirement.RandomValueMaxDynamicRequirement.GUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetGUID(contextRequirement.RandomValueMaxDynamicRequirement.GUID);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetType(contextRequirement.RandomValueMaxDynamicRequirement.Type);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.IgnoringSelf)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetIgnoringSelf(contextRequirement.RandomValueMaxDynamicRequirement.IgnoringSelf);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetOneSideOfPairMustBeInHousehold(contextRequirement.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RecentAction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetRecentAction(contextRequirement.RandomValueMaxDynamicRequirement.RecentAction);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetRelationshipLabel(contextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabel);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetRelationshipLabelUseEquivalences(contextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.WithRelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetWithRelationshipLabel(contextRequirement.RandomValueMaxDynamicRequirement.WithRelationshipLabel);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetOtherCharacterMustBeInHousehold(contextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Skill != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetSkill(contextRequirement.RandomValueMaxDynamicRequirement.Skill);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemSkinType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetItemSkinType(contextRequirement.RandomValueMaxDynamicRequirement.ItemSkinType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetSkinSkillRequirementProperty(contextRequirement.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.InteractionSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetInteractionSkin(contextRequirement.RandomValueMaxDynamicRequirement.InteractionSkin);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetIgnoreKnowledgeSkills(contextRequirement.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.WithLevelRequirement)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetWithLevelRequirement(contextRequirement.RandomValueMaxDynamicRequirement.WithLevelRequirement);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementRule(contextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementValue(contextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Want != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetWant(contextRequirement.RandomValueMaxDynamicRequirement.Want);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Aura != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetAura(contextRequirement.RandomValueMaxDynamicRequirement.Aura);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Occupation != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetOccupation(contextRequirement.RandomValueMaxDynamicRequirement.Occupation);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetOccupationType(contextRequirement.RandomValueMaxDynamicRequirement.OccupationType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OccupationUnlockable != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetOccupationUnlockable(contextRequirement.RandomValueMaxDynamicRequirement.OccupationUnlockable);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetIsUnlockableFromPresentOccupation(contextRequirement.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetOccupationFrom(contextRequirement.RandomValueMaxDynamicRequirement.OccupationFrom);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MinLevel != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetMinLevel(contextRequirement.RandomValueMaxDynamicRequirement.MinLevel);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CompanyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetCompanyTag(contextRequirement.RandomValueMaxDynamicRequirement.CompanyTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Company != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetCompany(contextRequirement.RandomValueMaxDynamicRequirement.Company);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Domain != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetDomain(contextRequirement.RandomValueMaxDynamicRequirement.Domain);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Interaction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetInteraction(contextRequirement.RandomValueMaxDynamicRequirement.Interaction);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.InteractionGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetInteractionGroup(contextRequirement.RandomValueMaxDynamicRequirement.InteractionGroup);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetInteractionGroupToIgnore(contextRequirement.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemState != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetItemState(contextRequirement.RandomValueMaxDynamicRequirement.ItemState);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.PersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetPersonalityTrait(contextRequirement.RandomValueMaxDynamicRequirement.PersonalityTrait);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetOtherPersonalityTrait(contextRequirement.RandomValueMaxDynamicRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetPersonalityTraitCategory(contextRequirement.RandomValueMaxDynamicRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.LotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetLotType(contextRequirement.RandomValueMaxDynamicRequirement.LotType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.IsLotTypeForbidden)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetIsLotTypeForbidden(contextRequirement.RandomValueMaxDynamicRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Need != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetNeed(contextRequirement.RandomValueMaxDynamicRequirement.Need);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetRandomSeedType(contextRequirement.RandomValueMaxDynamicRequirement.RandomSeedType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ValueFrom != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetValueFrom(contextRequirement.RandomValueMaxDynamicRequirement.ValueFrom);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetNumberOfSkillsToHaveLeveled(contextRequirement.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Emotion != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetEmotion(contextRequirement.RandomValueMaxDynamicRequirement.Emotion);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.PositiveEmotion)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetPositiveEmotion(contextRequirement.RandomValueMaxDynamicRequirement.PositiveEmotion);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.BrainLogicGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetBrainLogicGUID(contextRequirement.RandomValueMaxDynamicRequirement.BrainLogicGUID);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetEmotionsInControl(contextRequirement.RandomValueMaxDynamicRequirement.EmotionsInControl);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.BodySlider != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetBodySlider(contextRequirement.RandomValueMaxDynamicRequirement.BodySlider);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TogetherCard != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetTogetherCard(contextRequirement.RandomValueMaxDynamicRequirement.TogetherCard);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TogetherCardCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetTogetherCardCategory(contextRequirement.RandomValueMaxDynamicRequirement.TogetherCardCategory);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CheckLevelValue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetCheckLevelValue(contextRequirement.RandomValueMaxDynamicRequirement.CheckLevelValue);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetRule(contextRequirement.RandomValueMaxDynamicRequirement.Rule);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Value != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetValue(contextRequirement.RandomValueMaxDynamicRequirement.Value);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetNumberOfItemsRule(contextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsRule);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetNumberOfItemsValue(contextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsValue);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MinutesValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetMinutesValue(contextRequirement.RandomValueMaxDynamicRequirement.MinutesValue);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetTimeOfDayMinimum(contextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetTimeOfDayMaximum(contextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetMemoryType(contextRequirement.RandomValueMaxDynamicRequirement.MemoryType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Interval != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetInterval(contextRequirement.RandomValueMaxDynamicRequirement.Interval);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CheckInside)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetCheckInside(contextRequirement.RandomValueMaxDynamicRequirement.CheckInside);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemTag(contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CatalogueItem != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetCatalogueItem(contextRequirement.RandomValueMaxDynamicRequirement.CatalogueItem);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CatalogueItemTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetCatalogueItemTag(contextRequirement.RandomValueMaxDynamicRequirement.CatalogueItemTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkin(contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetItemSkin(contextRequirement.RandomValueMaxDynamicRequirement.ItemSkin);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkinProperty(contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SkinPropertyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetSkinPropertyTag(contextRequirement.RandomValueMaxDynamicRequirement.SkinPropertyTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Price != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetPrice(contextRequirement.RandomValueMaxDynamicRequirement.Price);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Equipment != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetEquipment(contextRequirement.RandomValueMaxDynamicRequirement.Equipment);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.EquipmentTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetEquipmentTag(contextRequirement.RandomValueMaxDynamicRequirement.EquipmentTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.NewspaperArticle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetNewspaperArticle(contextRequirement.RandomValueMaxDynamicRequirement.NewspaperArticle);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetNumberOfIssuesSinceLastPublished(contextRequirement.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetTimePeriodSinceInMinutes(contextRequirement.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetOnlyCheckActiveOccupations(contextRequirement.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.KnownInformation != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetKnownInformation(contextRequirement.RandomValueMaxDynamicRequirement.KnownInformation);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Letter != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetLetter(contextRequirement.RandomValueMaxDynamicRequirement.Letter);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetSocialActivityCharacterState(contextRequirement.RandomValueMaxDynamicRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetSocialClusterCharacterStatus(contextRequirement.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetSocialClusterStatus(contextRequirement.RandomValueMaxDynamicRequirement.SocialClusterStatus);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Secret != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetSecret(contextRequirement.RandomValueMaxDynamicRequirement.Secret);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.StatusEffect != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetStatusEffect(contextRequirement.RandomValueMaxDynamicRequirement.StatusEffect);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetOutcomeType(contextRequirement.RandomValueMaxDynamicRequirement.OutcomeType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetItemTarget(contextRequirement.RandomValueMaxDynamicRequirement.ItemTarget);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Goal != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetGoal(contextRequirement.RandomValueMaxDynamicRequirement.Goal);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetCheckForAnyCharacterInHousehold(contextRequirement.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Score != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetScore(contextRequirement.RandomValueMaxDynamicRequirement.Score);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MaximumScoreValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetMaximumScoreValue(contextRequirement.RandomValueMaxDynamicRequirement.MaximumScoreValue);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CharacterRequirement != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetCharacterRequirement(contextRequirement.RandomValueMaxDynamicRequirement.CharacterRequirement);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ModelType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetModelType(contextRequirement.RandomValueMaxDynamicRequirement.ModelType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.LocatorTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetLocatorTag(contextRequirement.RandomValueMaxDynamicRequirement.LocatorTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.LifeStage != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetLifeStage(contextRequirement.RandomValueMaxDynamicRequirement.LifeStage);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.EmotionToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetEmotionToIgnore(contextRequirement.RandomValueMaxDynamicRequirement.EmotionToIgnore);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetDays(contextRequirement.RandomValueMaxDynamicRequirement.Days);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetSuccessRateBaseLevel(contextRequirement.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetCharacterConversationRole(contextRequirement.RandomValueMaxDynamicRequirement.CharacterConversationRole);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ConversationTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetConversationTag(contextRequirement.RandomValueMaxDynamicRequirement.ConversationTag);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetCheckOnlyIdleCharacters(contextRequirement.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MustBeDifferentActions)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetMustBeDifferentActions(contextRequirement.RandomValueMaxDynamicRequirement.MustBeDifferentActions);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetMultipleRequirementConditionType(contextRequirement.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetRandomValueMinIsDynamic(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMin != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetRandomValueMin(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMin);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMax != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetRandomValueMax(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMax);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueWeighted)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetRandomValueWeighted(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueWeighted);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.RoundToInt)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetRoundToInt(contextRequirement.RandomValueMaxDynamicRequirement.RoundToInt);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetTogetherCardMustSucceed(contextRequirement.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.SpecialLot != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetSpecialLot(contextRequirement.RandomValueMaxDynamicRequirement.SpecialLot);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Gender != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetGender(contextRequirement.RandomValueMaxDynamicRequirement.Gender);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CommunityBundle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetCommunityBundle(contextRequirement.RandomValueMaxDynamicRequirement.CommunityBundle);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetStorytellerBool(contextRequirement.RandomValueMaxDynamicRequirement.StorytellerBool);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.Level != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetLevel(contextRequirement.RandomValueMaxDynamicRequirement.Level);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.DoNotUseForTargetting)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetDoNotUseForTargetting(contextRequirement.RandomValueMaxDynamicRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetTownAutonomyRule(contextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyRule);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetTownAutonomyDestinationState(contextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.LotItemLayer != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetLotItemLayer(contextRequirement.RandomValueMaxDynamicRequirement.LotItemLayer);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.FastTravelMethod != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetFastTravelMethod(contextRequirement.RandomValueMaxDynamicRequirement.FastTravelMethod);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemFinderRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetItemFinderRule(contextRequirement.RandomValueMaxDynamicRequirement.ItemFinderRule);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemSlotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetItemSlotType(contextRequirement.RandomValueMaxDynamicRequirement.ItemSlotType);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetAllSlotMustBeAvailable(contextRequirement.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.CharacterGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetCharacterGUID(contextRequirement.RandomValueMaxDynamicRequirement.CharacterGUID);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.MustBeTrue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetMustBeTrue(contextRequirement.RandomValueMaxDynamicRequirement.MustBeTrue);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetItemSpawnerGroup(contextRequirement.RandomValueMaxDynamicRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.FromCollection != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetFromCollection(contextRequirement.RandomValueMaxDynamicRequirement.FromCollection);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.DistanceFromLot != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetDistanceFromLot(contextRequirement.RandomValueMaxDynamicRequirement.DistanceFromLot);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.WithCurrentGroup)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetWithCurrentGroup(contextRequirement.RandomValueMaxDynamicRequirement.WithCurrentGroup);
					}
					if (contextRequirement.RandomValueMaxDynamicRequirement.WithAnyCharacter)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).RandomValueMaxDynamicRequirement.SetWithAnyCharacter(contextRequirement.RandomValueMaxDynamicRequirement.WithAnyCharacter);
					}
				}
				if (contextRequirement.RandomValueWeighted)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetRandomValueWeighted(contextRequirement.RandomValueWeighted);
				}
				if (contextRequirement.RoundToInt)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetRoundToInt(contextRequirement.RoundToInt);
				}
				if (contextRequirement.TogetherCardMustSucceed)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetTogetherCardMustSucceed(contextRequirement.TogetherCardMustSucceed);
				}
				if (contextRequirement.SpecialLot != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetSpecialLot(contextRequirement.SpecialLot);
				}
				if (contextRequirement.Gender != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetGender(contextRequirement.Gender);
				}
				if (contextRequirement.AutonomyTags != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).AutonomyTags_SetArraySize(contextRequirement.AutonomyTags.Length);
					for (int num6 = 0; num6 < contextRequirement.AutonomyTags.Length; num6++)
					{
						UlongAndGuid ulongAndGuid7 = contextRequirement.AutonomyTags[num6];
						ulong gUID11 = ulongAndGuid7.GUID;
						if (ulongAndGuid7.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).AutonomyTags_GetArrayElement(num6, gUID11)
								.SetGUID(ulongAndGuid7.GUID);
						}
						if (ulongAndGuid7.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).AutonomyTags_GetArrayElement(num6, gUID11)
								.SetValue(ulongAndGuid7.Value);
						}
					}
				}
				if (contextRequirement.CommunityBundle != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetCommunityBundle(contextRequirement.CommunityBundle);
				}
				if (contextRequirement.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetStorytellerBool(contextRequirement.StorytellerBool);
				}
				if (contextRequirement.Level != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetLevel(contextRequirement.Level);
				}
				if (contextRequirement.DoNotUseForTargetting)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetDoNotUseForTargetting(contextRequirement.DoNotUseForTargetting);
				}
				if (contextRequirement.TownAutonomyRule != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetTownAutonomyRule(contextRequirement.TownAutonomyRule);
				}
				if (contextRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetTownAutonomyDestinationState(contextRequirement.TownAutonomyDestinationState);
				}
				if (contextRequirement.LotItemLayer != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetLotItemLayer(contextRequirement.LotItemLayer);
				}
				if (contextRequirement.FastTravelMethod != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetFastTravelMethod(contextRequirement.FastTravelMethod);
				}
				if (contextRequirement.ItemFinderRule != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetItemFinderRule(contextRequirement.ItemFinderRule);
				}
				if (contextRequirement.ItemSlotType != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetItemSlotType(contextRequirement.ItemSlotType);
				}
				if (contextRequirement.AllSlotMustBeAvailable)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetAllSlotMustBeAvailable(contextRequirement.AllSlotMustBeAvailable);
				}
				if (contextRequirement.CharacterGUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetCharacterGUID(contextRequirement.CharacterGUID);
				}
				if (contextRequirement.MustBeTrue)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetMustBeTrue(contextRequirement.MustBeTrue);
				}
				if (contextRequirement.ItemSpawnerGroup != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetItemSpawnerGroup(contextRequirement.ItemSpawnerGroup);
				}
				if (contextRequirement.FromCollection != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetFromCollection(contextRequirement.FromCollection);
				}
				if (contextRequirement.DistanceFromLot != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetDistanceFromLot(contextRequirement.DistanceFromLot);
				}
				if (contextRequirement.WithCurrentGroup)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetWithCurrentGroup(contextRequirement.WithCurrentGroup);
				}
				if (contextRequirement.WithAnyCharacter)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SwitchRequirements_GetArrayElement(j, gUID2).SetWithAnyCharacter(contextRequirement.WithAnyCharacter);
				}
			}
		}
		if (item.LoopType != AnimationLoopType.PlayOnce)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetLoopType(item.LoopType);
		}
		if (item.IsCancellable)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetIsCancellable(item.IsCancellable);
		}
		if (item.Animation != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetAnimation(item.Animation);
		}
		if (item.EnforcedPosture != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetEnforcedPosture(item.EnforcedPosture);
		}
		if (item.SupportsMultitasking)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetSupportsMultitasking(item.SupportsMultitasking);
		}
		if (item.AllowedPostureForMultitasking != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetAllowedPostureForMultitasking(item.AllowedPostureForMultitasking);
		}
		if (item.MainHandFullyOccupied)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetMainHandFullyOccupied(item.MainHandFullyOccupied);
		}
		if (item.SecondHandFullyOccupied)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetSecondHandFullyOccupied(item.SecondHandFullyOccupied);
		}
		if (item.EndCondition != ActionEndCondition.None)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetEndCondition(item.EndCondition);
		}
		if (item.EndConditionFixedDurationInMinutes != 0f)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetEndConditionFixedDurationInMinutes(item.EndConditionFixedDurationInMinutes);
		}
		if (item.EndConditionRealtimeSeconds != 0f)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetEndConditionRealtimeSeconds(item.EndConditionRealtimeSeconds);
		}
		if (item.Requirements != null)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_SetArraySize(item.Requirements.Length);
			for (int num7 = 0; num7 < item.Requirements.Length; num7++)
			{
				ContextRequirement contextRequirement4 = item.Requirements[num7];
				ulong gUID12 = contextRequirement4.GUID;
				if (contextRequirement4.GUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetGUID(contextRequirement4.GUID);
				}
				if (contextRequirement4.Type != ContextRequirementType.Undefined)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetType(contextRequirement4.Type);
				}
				if (contextRequirement4.MultipleRequirements != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_SetArraySize(contextRequirement4.MultipleRequirements.Length);
					for (int num8 = 0; num8 < contextRequirement4.MultipleRequirements.Length; num8++)
					{
						ContextRequirement contextRequirement5 = contextRequirement4.MultipleRequirements[num8];
						ulong gUID13 = contextRequirement5.GUID;
						if (contextRequirement5.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetGUID(contextRequirement5.GUID);
						}
						if (contextRequirement5.Type != ContextRequirementType.Undefined)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetType(contextRequirement5.Type);
						}
						if (contextRequirement5.IgnoringSelf)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetIgnoringSelf(contextRequirement5.IgnoringSelf);
						}
						if (contextRequirement5.OneSideOfPairMustBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement5.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement5.RecentAction != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetRecentAction(contextRequirement5.RecentAction);
						}
						if (contextRequirement5.RelationshipLabel != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetRelationshipLabel(contextRequirement5.RelationshipLabel);
						}
						if (contextRequirement5.RelationshipLabelUseEquivalences)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetRelationshipLabelUseEquivalences(contextRequirement5.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement5.WithRelationshipLabel != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetWithRelationshipLabel(contextRequirement5.WithRelationshipLabel);
						}
						if (contextRequirement5.OtherCharacterMustBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetOtherCharacterMustBeInHousehold(contextRequirement5.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement5.OtherCharacterMustNotBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement5.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement5.Skill != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetSkill(contextRequirement5.Skill);
						}
						if (contextRequirement5.ItemSkinType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetItemSkinType(contextRequirement5.ItemSkinType);
						}
						if (contextRequirement5.SkinSkillRequirementProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetSkinSkillRequirementProperty(contextRequirement5.SkinSkillRequirementProperty);
						}
						if (contextRequirement5.InteractionSkin != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetInteractionSkin(contextRequirement5.InteractionSkin);
						}
						if (contextRequirement5.IgnoreKnowledgeSkills)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetIgnoreKnowledgeSkills(contextRequirement5.IgnoreKnowledgeSkills);
						}
						if (contextRequirement5.WithLevelRequirement)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetWithLevelRequirement(contextRequirement5.WithLevelRequirement);
						}
						if (contextRequirement5.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetSkillLevelingRequirementRule(contextRequirement5.SkillLevelingRequirementRule);
						}
						if (contextRequirement5.SkillLevelingRequirementValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetSkillLevelingRequirementValue(contextRequirement5.SkillLevelingRequirementValue);
						}
						if (contextRequirement5.Want != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetWant(contextRequirement5.Want);
						}
						if (contextRequirement5.Aura != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetAura(contextRequirement5.Aura);
						}
						if (contextRequirement5.Occupation != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetOccupation(contextRequirement5.Occupation);
						}
						if (contextRequirement5.OccupationType != SchoolJobTypes.Job)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetOccupationType(contextRequirement5.OccupationType);
						}
						if (contextRequirement5.OccupationUnlockable != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetOccupationUnlockable(contextRequirement5.OccupationUnlockable);
						}
						if (contextRequirement5.IsUnlockableFromPresentOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetIsUnlockableFromPresentOccupation(contextRequirement5.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement5.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetOccupationFrom(contextRequirement5.OccupationFrom);
						}
						if (contextRequirement5.MinLevel != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetMinLevel(contextRequirement5.MinLevel);
						}
						if (contextRequirement5.CompanyTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetCompanyTag(contextRequirement5.CompanyTag);
						}
						if (contextRequirement5.Company != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetCompany(contextRequirement5.Company);
						}
						if (contextRequirement5.Domain != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetDomain(contextRequirement5.Domain);
						}
						if (contextRequirement5.Interaction != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetInteraction(contextRequirement5.Interaction);
						}
						if (contextRequirement5.InteractionGroup != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetInteractionGroup(contextRequirement5.InteractionGroup);
						}
						if (contextRequirement5.InteractionGroupToIgnore != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetInteractionGroupToIgnore(contextRequirement5.InteractionGroupToIgnore);
						}
						if (contextRequirement5.ItemState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetItemState(contextRequirement5.ItemState);
						}
						if (contextRequirement5.PersonalityTrait != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetPersonalityTrait(contextRequirement5.PersonalityTrait);
						}
						if (contextRequirement5.OtherPersonalityTrait != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetOtherPersonalityTrait(contextRequirement5.OtherPersonalityTrait);
						}
						if (contextRequirement5.PersonalityTraitCategory != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetPersonalityTraitCategory(contextRequirement5.PersonalityTraitCategory);
						}
						if (contextRequirement5.LotType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetLotType(contextRequirement5.LotType);
						}
						if (contextRequirement5.IsLotTypeForbidden)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetIsLotTypeForbidden(contextRequirement5.IsLotTypeForbidden);
						}
						if (contextRequirement5.Need != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetNeed(contextRequirement5.Need);
						}
						if (contextRequirement5.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetRandomSeedType(contextRequirement5.RandomSeedType);
						}
						if (contextRequirement5.ValueFrom != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetValueFrom(contextRequirement5.ValueFrom);
						}
						if (contextRequirement5.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement5.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement5.Emotion != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetEmotion(contextRequirement5.Emotion);
						}
						if (contextRequirement5.PositiveEmotion)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetPositiveEmotion(contextRequirement5.PositiveEmotion);
						}
						if (contextRequirement5.BrainLogicGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetBrainLogicGUID(contextRequirement5.BrainLogicGUID);
						}
						if (contextRequirement5.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetEmotionsInControl(contextRequirement5.EmotionsInControl);
						}
						if (contextRequirement5.BodySlider != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetBodySlider(contextRequirement5.BodySlider);
						}
						if (contextRequirement5.TogetherCard != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetTogetherCard(contextRequirement5.TogetherCard);
						}
						if (contextRequirement5.TogetherCardCategory != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetTogetherCardCategory(contextRequirement5.TogetherCardCategory);
						}
						if (contextRequirement5.CheckLevelValue)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetCheckLevelValue(contextRequirement5.CheckLevelValue);
						}
						if (contextRequirement5.Rule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetRule(contextRequirement5.Rule);
						}
						if (contextRequirement5.Value != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetValue(contextRequirement5.Value);
						}
						if (contextRequirement5.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetNumberOfItemsRule(contextRequirement5.NumberOfItemsRule);
						}
						if (contextRequirement5.NumberOfItemsValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetNumberOfItemsValue(contextRequirement5.NumberOfItemsValue);
						}
						if (contextRequirement5.MinutesValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetMinutesValue(contextRequirement5.MinutesValue);
						}
						if (contextRequirement5.TimeOfDayMinimum != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetTimeOfDayMinimum(contextRequirement5.TimeOfDayMinimum);
						}
						if (contextRequirement5.TimeOfDayMaximum != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetTimeOfDayMaximum(contextRequirement5.TimeOfDayMaximum);
						}
						if (contextRequirement5.MemoryType != MemoryLogType.Action)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetMemoryType(contextRequirement5.MemoryType);
						}
						if (contextRequirement5.Interval != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetInterval(contextRequirement5.Interval);
						}
						if (contextRequirement5.CheckInside)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetCheckInside(contextRequirement5.CheckInside);
						}
						if (contextRequirement5.TargettingSpecificItemTag)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetTargettingSpecificItemTag(contextRequirement5.TargettingSpecificItemTag);
						}
						if (contextRequirement5.CatalogueItem != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetCatalogueItem(contextRequirement5.CatalogueItem);
						}
						if (contextRequirement5.CatalogueItemTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetCatalogueItemTag(contextRequirement5.CatalogueItemTag);
						}
						if (contextRequirement5.TargettingSpecificItemSkin)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetTargettingSpecificItemSkin(contextRequirement5.TargettingSpecificItemSkin);
						}
						if (contextRequirement5.ItemSkin != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetItemSkin(contextRequirement5.ItemSkin);
						}
						if (contextRequirement5.TargettingSpecificItemSkinProperty)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetTargettingSpecificItemSkinProperty(contextRequirement5.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement5.SkinPropertyTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetSkinPropertyTag(contextRequirement5.SkinPropertyTag);
						}
						if (contextRequirement5.Price != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetPrice(contextRequirement5.Price);
						}
						if (contextRequirement5.Equipment != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetEquipment(contextRequirement5.Equipment);
						}
						if (contextRequirement5.EquipmentTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetEquipmentTag(contextRequirement5.EquipmentTag);
						}
						if (contextRequirement5.NewspaperArticle != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetNewspaperArticle(contextRequirement5.NewspaperArticle);
						}
						if (contextRequirement5.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement5.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement5.TimePeriodSinceInMinutes != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetTimePeriodSinceInMinutes(contextRequirement5.TimePeriodSinceInMinutes);
						}
						if (contextRequirement5.OnlyCheckActiveOccupations)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetOnlyCheckActiveOccupations(contextRequirement5.OnlyCheckActiveOccupations);
						}
						if (contextRequirement5.KnownInformation != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetKnownInformation(contextRequirement5.KnownInformation);
						}
						if (contextRequirement5.Letter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetLetter(contextRequirement5.Letter);
						}
						if (contextRequirement5.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetSocialActivityCharacterState(contextRequirement5.SocialActivityCharacterState);
						}
						if (contextRequirement5.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetSocialClusterCharacterStatus(contextRequirement5.SocialClusterCharacterStatus);
						}
						if (contextRequirement5.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetSocialClusterStatus(contextRequirement5.SocialClusterStatus);
						}
						if (contextRequirement5.Secret != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetSecret(contextRequirement5.Secret);
						}
						if (contextRequirement5.StatusEffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetStatusEffect(contextRequirement5.StatusEffect);
						}
						if (contextRequirement5.OutcomeType != OutcomeType.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetOutcomeType(contextRequirement5.OutcomeType);
						}
						if (contextRequirement5.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetItemTarget(contextRequirement5.ItemTarget);
						}
						if (contextRequirement5.Goal != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetGoal(contextRequirement5.Goal);
						}
						if (contextRequirement5.CheckForAnyCharacterInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetCheckForAnyCharacterInHousehold(contextRequirement5.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement5.Score != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetScore(contextRequirement5.Score);
						}
						if (contextRequirement5.MaximumScoreValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetMaximumScoreValue(contextRequirement5.MaximumScoreValue);
						}
						if (contextRequirement5.CharacterRequirement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetCharacterRequirement(contextRequirement5.CharacterRequirement);
						}
						if (contextRequirement5.ModelType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetModelType(contextRequirement5.ModelType);
						}
						if (contextRequirement5.LocatorTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetLocatorTag(contextRequirement5.LocatorTag);
						}
						if (contextRequirement5.LifeStage != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetLifeStage(contextRequirement5.LifeStage);
						}
						if (contextRequirement5.EmotionToIgnore != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetEmotionToIgnore(contextRequirement5.EmotionToIgnore);
						}
						if (contextRequirement5.Days != ScheduleDaysOfWeek.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetDays(contextRequirement5.Days);
						}
						if (contextRequirement5.SuccessRateBaseLevel != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetSuccessRateBaseLevel(contextRequirement5.SuccessRateBaseLevel);
						}
						if (contextRequirement5.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetCharacterConversationRole(contextRequirement5.CharacterConversationRole);
						}
						if (contextRequirement5.ConversationTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetConversationTag(contextRequirement5.ConversationTag);
						}
						if (contextRequirement5.CheckOnlyIdleCharacters)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetCheckOnlyIdleCharacters(contextRequirement5.CheckOnlyIdleCharacters);
						}
						if (contextRequirement5.MustBeDifferentActions)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetMustBeDifferentActions(contextRequirement5.MustBeDifferentActions);
						}
						if (contextRequirement5.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetMultipleRequirementConditionType(contextRequirement5.MultipleRequirementConditionType);
						}
						if (contextRequirement5.RandomValueMinIsDynamic)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetRandomValueMinIsDynamic(contextRequirement5.RandomValueMinIsDynamic);
						}
						if (contextRequirement5.RandomValueMaxIsDynamic)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetRandomValueMaxIsDynamic(contextRequirement5.RandomValueMaxIsDynamic);
						}
						if (contextRequirement5.RandomValueMin != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetRandomValueMin(contextRequirement5.RandomValueMin);
						}
						if (contextRequirement5.RandomValueMax != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetRandomValueMax(contextRequirement5.RandomValueMax);
						}
						if (contextRequirement5.RandomValueWeighted)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetRandomValueWeighted(contextRequirement5.RandomValueWeighted);
						}
						if (contextRequirement5.RoundToInt)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetRoundToInt(contextRequirement5.RoundToInt);
						}
						if (contextRequirement5.TogetherCardMustSucceed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetTogetherCardMustSucceed(contextRequirement5.TogetherCardMustSucceed);
						}
						if (contextRequirement5.SpecialLot != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetSpecialLot(contextRequirement5.SpecialLot);
						}
						if (contextRequirement5.Gender != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetGender(contextRequirement5.Gender);
						}
						if (contextRequirement5.CommunityBundle != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetCommunityBundle(contextRequirement5.CommunityBundle);
						}
						if (contextRequirement5.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetStorytellerBool(contextRequirement5.StorytellerBool);
						}
						if (contextRequirement5.Level != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetLevel(contextRequirement5.Level);
						}
						if (contextRequirement5.DoNotUseForTargetting)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetDoNotUseForTargetting(contextRequirement5.DoNotUseForTargetting);
						}
						if (contextRequirement5.TownAutonomyRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetTownAutonomyRule(contextRequirement5.TownAutonomyRule);
						}
						if (contextRequirement5.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetTownAutonomyDestinationState(contextRequirement5.TownAutonomyDestinationState);
						}
						if (contextRequirement5.LotItemLayer != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetLotItemLayer(contextRequirement5.LotItemLayer);
						}
						if (contextRequirement5.FastTravelMethod != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetFastTravelMethod(contextRequirement5.FastTravelMethod);
						}
						if (contextRequirement5.ItemFinderRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetItemFinderRule(contextRequirement5.ItemFinderRule);
						}
						if (contextRequirement5.ItemSlotType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetItemSlotType(contextRequirement5.ItemSlotType);
						}
						if (contextRequirement5.AllSlotMustBeAvailable)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetAllSlotMustBeAvailable(contextRequirement5.AllSlotMustBeAvailable);
						}
						if (contextRequirement5.CharacterGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetCharacterGUID(contextRequirement5.CharacterGUID);
						}
						if (contextRequirement5.MustBeTrue)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetMustBeTrue(contextRequirement5.MustBeTrue);
						}
						if (contextRequirement5.ItemSpawnerGroup != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetItemSpawnerGroup(contextRequirement5.ItemSpawnerGroup);
						}
						if (contextRequirement5.FromCollection != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetFromCollection(contextRequirement5.FromCollection);
						}
						if (contextRequirement5.DistanceFromLot != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetDistanceFromLot(contextRequirement5.DistanceFromLot);
						}
						if (contextRequirement5.WithCurrentGroup)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetWithCurrentGroup(contextRequirement5.WithCurrentGroup);
						}
						if (contextRequirement5.WithAnyCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleRequirements_GetArrayElement(num8, gUID13)
								.SetWithAnyCharacter(contextRequirement5.WithAnyCharacter);
						}
					}
				}
				if (contextRequirement4.Requirement != null)
				{
					if (contextRequirement4.Requirement.GUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetGUID(contextRequirement4.Requirement.GUID);
					}
					if (contextRequirement4.Requirement.Type != ContextRequirementType.Undefined)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetType(contextRequirement4.Requirement.Type);
					}
					if (contextRequirement4.Requirement.IgnoringSelf)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetIgnoringSelf(contextRequirement4.Requirement.IgnoringSelf);
					}
					if (contextRequirement4.Requirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetOneSideOfPairMustBeInHousehold(contextRequirement4.Requirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement4.Requirement.RecentAction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetRecentAction(contextRequirement4.Requirement.RecentAction);
					}
					if (contextRequirement4.Requirement.RelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetRelationshipLabel(contextRequirement4.Requirement.RelationshipLabel);
					}
					if (contextRequirement4.Requirement.RelationshipLabelUseEquivalences)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetRelationshipLabelUseEquivalences(contextRequirement4.Requirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement4.Requirement.WithRelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetWithRelationshipLabel(contextRequirement4.Requirement.WithRelationshipLabel);
					}
					if (contextRequirement4.Requirement.OtherCharacterMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetOtherCharacterMustBeInHousehold(contextRequirement4.Requirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement4.Requirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement4.Requirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement4.Requirement.Skill != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetSkill(contextRequirement4.Requirement.Skill);
					}
					if (contextRequirement4.Requirement.ItemSkinType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetItemSkinType(contextRequirement4.Requirement.ItemSkinType);
					}
					if (contextRequirement4.Requirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetSkinSkillRequirementProperty(contextRequirement4.Requirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement4.Requirement.InteractionSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetInteractionSkin(contextRequirement4.Requirement.InteractionSkin);
					}
					if (contextRequirement4.Requirement.IgnoreKnowledgeSkills)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetIgnoreKnowledgeSkills(contextRequirement4.Requirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement4.Requirement.WithLevelRequirement)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetWithLevelRequirement(contextRequirement4.Requirement.WithLevelRequirement);
					}
					if (contextRequirement4.Requirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetSkillLevelingRequirementRule(contextRequirement4.Requirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement4.Requirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetSkillLevelingRequirementValue(contextRequirement4.Requirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement4.Requirement.Want != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetWant(contextRequirement4.Requirement.Want);
					}
					if (contextRequirement4.Requirement.Aura != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetAura(contextRequirement4.Requirement.Aura);
					}
					if (contextRequirement4.Requirement.Occupation != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetOccupation(contextRequirement4.Requirement.Occupation);
					}
					if (contextRequirement4.Requirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetOccupationType(contextRequirement4.Requirement.OccupationType);
					}
					if (contextRequirement4.Requirement.OccupationUnlockable != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetOccupationUnlockable(contextRequirement4.Requirement.OccupationUnlockable);
					}
					if (contextRequirement4.Requirement.IsUnlockableFromPresentOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetIsUnlockableFromPresentOccupation(contextRequirement4.Requirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement4.Requirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetOccupationFrom(contextRequirement4.Requirement.OccupationFrom);
					}
					if (contextRequirement4.Requirement.MinLevel != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetMinLevel(contextRequirement4.Requirement.MinLevel);
					}
					if (contextRequirement4.Requirement.CompanyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetCompanyTag(contextRequirement4.Requirement.CompanyTag);
					}
					if (contextRequirement4.Requirement.Company != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetCompany(contextRequirement4.Requirement.Company);
					}
					if (contextRequirement4.Requirement.Domain != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetDomain(contextRequirement4.Requirement.Domain);
					}
					if (contextRequirement4.Requirement.Interaction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetInteraction(contextRequirement4.Requirement.Interaction);
					}
					if (contextRequirement4.Requirement.InteractionGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetInteractionGroup(contextRequirement4.Requirement.InteractionGroup);
					}
					if (contextRequirement4.Requirement.InteractionGroupToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetInteractionGroupToIgnore(contextRequirement4.Requirement.InteractionGroupToIgnore);
					}
					if (contextRequirement4.Requirement.ItemState != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetItemState(contextRequirement4.Requirement.ItemState);
					}
					if (contextRequirement4.Requirement.PersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetPersonalityTrait(contextRequirement4.Requirement.PersonalityTrait);
					}
					if (contextRequirement4.Requirement.OtherPersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetOtherPersonalityTrait(contextRequirement4.Requirement.OtherPersonalityTrait);
					}
					if (contextRequirement4.Requirement.PersonalityTraitCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetPersonalityTraitCategory(contextRequirement4.Requirement.PersonalityTraitCategory);
					}
					if (contextRequirement4.Requirement.LotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetLotType(contextRequirement4.Requirement.LotType);
					}
					if (contextRequirement4.Requirement.IsLotTypeForbidden)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetIsLotTypeForbidden(contextRequirement4.Requirement.IsLotTypeForbidden);
					}
					if (contextRequirement4.Requirement.Need != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetNeed(contextRequirement4.Requirement.Need);
					}
					if (contextRequirement4.Requirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetRandomSeedType(contextRequirement4.Requirement.RandomSeedType);
					}
					if (contextRequirement4.Requirement.ValueFrom != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetValueFrom(contextRequirement4.Requirement.ValueFrom);
					}
					if (contextRequirement4.Requirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetNumberOfSkillsToHaveLeveled(contextRequirement4.Requirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement4.Requirement.Emotion != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetEmotion(contextRequirement4.Requirement.Emotion);
					}
					if (contextRequirement4.Requirement.PositiveEmotion)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetPositiveEmotion(contextRequirement4.Requirement.PositiveEmotion);
					}
					if (contextRequirement4.Requirement.BrainLogicGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetBrainLogicGUID(contextRequirement4.Requirement.BrainLogicGUID);
					}
					if (contextRequirement4.Requirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetEmotionsInControl(contextRequirement4.Requirement.EmotionsInControl);
					}
					if (contextRequirement4.Requirement.BodySlider != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetBodySlider(contextRequirement4.Requirement.BodySlider);
					}
					if (contextRequirement4.Requirement.TogetherCard != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetTogetherCard(contextRequirement4.Requirement.TogetherCard);
					}
					if (contextRequirement4.Requirement.TogetherCardCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetTogetherCardCategory(contextRequirement4.Requirement.TogetherCardCategory);
					}
					if (contextRequirement4.Requirement.CheckLevelValue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetCheckLevelValue(contextRequirement4.Requirement.CheckLevelValue);
					}
					if (contextRequirement4.Requirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetRule(contextRequirement4.Requirement.Rule);
					}
					if (contextRequirement4.Requirement.Value != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetValue(contextRequirement4.Requirement.Value);
					}
					if (contextRequirement4.Requirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetNumberOfItemsRule(contextRequirement4.Requirement.NumberOfItemsRule);
					}
					if (contextRequirement4.Requirement.NumberOfItemsValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetNumberOfItemsValue(contextRequirement4.Requirement.NumberOfItemsValue);
					}
					if (contextRequirement4.Requirement.MinutesValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetMinutesValue(contextRequirement4.Requirement.MinutesValue);
					}
					if (contextRequirement4.Requirement.TimeOfDayMinimum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetTimeOfDayMinimum(contextRequirement4.Requirement.TimeOfDayMinimum);
					}
					if (contextRequirement4.Requirement.TimeOfDayMaximum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetTimeOfDayMaximum(contextRequirement4.Requirement.TimeOfDayMaximum);
					}
					if (contextRequirement4.Requirement.MemoryType != MemoryLogType.Action)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetMemoryType(contextRequirement4.Requirement.MemoryType);
					}
					if (contextRequirement4.Requirement.Interval != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetInterval(contextRequirement4.Requirement.Interval);
					}
					if (contextRequirement4.Requirement.CheckInside)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetCheckInside(contextRequirement4.Requirement.CheckInside);
					}
					if (contextRequirement4.Requirement.TargettingSpecificItemTag)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetTargettingSpecificItemTag(contextRequirement4.Requirement.TargettingSpecificItemTag);
					}
					if (contextRequirement4.Requirement.CatalogueItem != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetCatalogueItem(contextRequirement4.Requirement.CatalogueItem);
					}
					if (contextRequirement4.Requirement.CatalogueItemTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetCatalogueItemTag(contextRequirement4.Requirement.CatalogueItemTag);
					}
					if (contextRequirement4.Requirement.TargettingSpecificItemSkin)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetTargettingSpecificItemSkin(contextRequirement4.Requirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement4.Requirement.ItemSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetItemSkin(contextRequirement4.Requirement.ItemSkin);
					}
					if (contextRequirement4.Requirement.TargettingSpecificItemSkinProperty)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetTargettingSpecificItemSkinProperty(contextRequirement4.Requirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement4.Requirement.SkinPropertyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetSkinPropertyTag(contextRequirement4.Requirement.SkinPropertyTag);
					}
					if (contextRequirement4.Requirement.Price != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetPrice(contextRequirement4.Requirement.Price);
					}
					if (contextRequirement4.Requirement.Equipment != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetEquipment(contextRequirement4.Requirement.Equipment);
					}
					if (contextRequirement4.Requirement.EquipmentTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetEquipmentTag(contextRequirement4.Requirement.EquipmentTag);
					}
					if (contextRequirement4.Requirement.NewspaperArticle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetNewspaperArticle(contextRequirement4.Requirement.NewspaperArticle);
					}
					if (contextRequirement4.Requirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetNumberOfIssuesSinceLastPublished(contextRequirement4.Requirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement4.Requirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetTimePeriodSinceInMinutes(contextRequirement4.Requirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement4.Requirement.OnlyCheckActiveOccupations)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetOnlyCheckActiveOccupations(contextRequirement4.Requirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement4.Requirement.KnownInformation != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetKnownInformation(contextRequirement4.Requirement.KnownInformation);
					}
					if (contextRequirement4.Requirement.Letter != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetLetter(contextRequirement4.Requirement.Letter);
					}
					if (contextRequirement4.Requirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetSocialActivityCharacterState(contextRequirement4.Requirement.SocialActivityCharacterState);
					}
					if (contextRequirement4.Requirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetSocialClusterCharacterStatus(contextRequirement4.Requirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement4.Requirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetSocialClusterStatus(contextRequirement4.Requirement.SocialClusterStatus);
					}
					if (contextRequirement4.Requirement.Secret != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetSecret(contextRequirement4.Requirement.Secret);
					}
					if (contextRequirement4.Requirement.StatusEffect != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetStatusEffect(contextRequirement4.Requirement.StatusEffect);
					}
					if (contextRequirement4.Requirement.OutcomeType != OutcomeType.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetOutcomeType(contextRequirement4.Requirement.OutcomeType);
					}
					if (contextRequirement4.Requirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetItemTarget(contextRequirement4.Requirement.ItemTarget);
					}
					if (contextRequirement4.Requirement.Goal != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetGoal(contextRequirement4.Requirement.Goal);
					}
					if (contextRequirement4.Requirement.CheckForAnyCharacterInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetCheckForAnyCharacterInHousehold(contextRequirement4.Requirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement4.Requirement.Score != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetScore(contextRequirement4.Requirement.Score);
					}
					if (contextRequirement4.Requirement.MaximumScoreValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetMaximumScoreValue(contextRequirement4.Requirement.MaximumScoreValue);
					}
					if (contextRequirement4.Requirement.CharacterRequirement != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetCharacterRequirement(contextRequirement4.Requirement.CharacterRequirement);
					}
					if (contextRequirement4.Requirement.ModelType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetModelType(contextRequirement4.Requirement.ModelType);
					}
					if (contextRequirement4.Requirement.LocatorTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetLocatorTag(contextRequirement4.Requirement.LocatorTag);
					}
					if (contextRequirement4.Requirement.LifeStage != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetLifeStage(contextRequirement4.Requirement.LifeStage);
					}
					if (contextRequirement4.Requirement.EmotionToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetEmotionToIgnore(contextRequirement4.Requirement.EmotionToIgnore);
					}
					if (contextRequirement4.Requirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetDays(contextRequirement4.Requirement.Days);
					}
					if (contextRequirement4.Requirement.SuccessRateBaseLevel != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetSuccessRateBaseLevel(contextRequirement4.Requirement.SuccessRateBaseLevel);
					}
					if (contextRequirement4.Requirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetCharacterConversationRole(contextRequirement4.Requirement.CharacterConversationRole);
					}
					if (contextRequirement4.Requirement.ConversationTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetConversationTag(contextRequirement4.Requirement.ConversationTag);
					}
					if (contextRequirement4.Requirement.CheckOnlyIdleCharacters)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetCheckOnlyIdleCharacters(contextRequirement4.Requirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement4.Requirement.MustBeDifferentActions)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetMustBeDifferentActions(contextRequirement4.Requirement.MustBeDifferentActions);
					}
					if (contextRequirement4.Requirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetMultipleRequirementConditionType(contextRequirement4.Requirement.MultipleRequirementConditionType);
					}
					if (contextRequirement4.Requirement.RandomValueMinIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetRandomValueMinIsDynamic(contextRequirement4.Requirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement4.Requirement.RandomValueMaxIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetRandomValueMaxIsDynamic(contextRequirement4.Requirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement4.Requirement.RandomValueMin != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetRandomValueMin(contextRequirement4.Requirement.RandomValueMin);
					}
					if (contextRequirement4.Requirement.RandomValueMax != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetRandomValueMax(contextRequirement4.Requirement.RandomValueMax);
					}
					if (contextRequirement4.Requirement.RandomValueWeighted)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetRandomValueWeighted(contextRequirement4.Requirement.RandomValueWeighted);
					}
					if (contextRequirement4.Requirement.RoundToInt)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetRoundToInt(contextRequirement4.Requirement.RoundToInt);
					}
					if (contextRequirement4.Requirement.TogetherCardMustSucceed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetTogetherCardMustSucceed(contextRequirement4.Requirement.TogetherCardMustSucceed);
					}
					if (contextRequirement4.Requirement.SpecialLot != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetSpecialLot(contextRequirement4.Requirement.SpecialLot);
					}
					if (contextRequirement4.Requirement.Gender != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetGender(contextRequirement4.Requirement.Gender);
					}
					if (contextRequirement4.Requirement.CommunityBundle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetCommunityBundle(contextRequirement4.Requirement.CommunityBundle);
					}
					if (contextRequirement4.Requirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetStorytellerBool(contextRequirement4.Requirement.StorytellerBool);
					}
					if (contextRequirement4.Requirement.Level != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetLevel(contextRequirement4.Requirement.Level);
					}
					if (contextRequirement4.Requirement.DoNotUseForTargetting)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetDoNotUseForTargetting(contextRequirement4.Requirement.DoNotUseForTargetting);
					}
					if (contextRequirement4.Requirement.TownAutonomyRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetTownAutonomyRule(contextRequirement4.Requirement.TownAutonomyRule);
					}
					if (contextRequirement4.Requirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetTownAutonomyDestinationState(contextRequirement4.Requirement.TownAutonomyDestinationState);
					}
					if (contextRequirement4.Requirement.LotItemLayer != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetLotItemLayer(contextRequirement4.Requirement.LotItemLayer);
					}
					if (contextRequirement4.Requirement.FastTravelMethod != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetFastTravelMethod(contextRequirement4.Requirement.FastTravelMethod);
					}
					if (contextRequirement4.Requirement.ItemFinderRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetItemFinderRule(contextRequirement4.Requirement.ItemFinderRule);
					}
					if (contextRequirement4.Requirement.ItemSlotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetItemSlotType(contextRequirement4.Requirement.ItemSlotType);
					}
					if (contextRequirement4.Requirement.AllSlotMustBeAvailable)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetAllSlotMustBeAvailable(contextRequirement4.Requirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement4.Requirement.CharacterGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetCharacterGUID(contextRequirement4.Requirement.CharacterGUID);
					}
					if (contextRequirement4.Requirement.MustBeTrue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetMustBeTrue(contextRequirement4.Requirement.MustBeTrue);
					}
					if (contextRequirement4.Requirement.ItemSpawnerGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetItemSpawnerGroup(contextRequirement4.Requirement.ItemSpawnerGroup);
					}
					if (contextRequirement4.Requirement.FromCollection != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetFromCollection(contextRequirement4.Requirement.FromCollection);
					}
					if (contextRequirement4.Requirement.DistanceFromLot != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetDistanceFromLot(contextRequirement4.Requirement.DistanceFromLot);
					}
					if (contextRequirement4.Requirement.WithCurrentGroup)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetWithCurrentGroup(contextRequirement4.Requirement.WithCurrentGroup);
					}
					if (contextRequirement4.Requirement.WithAnyCharacter)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).Requirement.SetWithAnyCharacter(contextRequirement4.Requirement.WithAnyCharacter);
					}
				}
				if (contextRequirement4.IgnoringSelf)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetIgnoringSelf(contextRequirement4.IgnoringSelf);
				}
				if (contextRequirement4.OneSideOfPairMustBeInHousehold)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetOneSideOfPairMustBeInHousehold(contextRequirement4.OneSideOfPairMustBeInHousehold);
				}
				if (contextRequirement4.RecentAction != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetRecentAction(contextRequirement4.RecentAction);
				}
				if (contextRequirement4.RecentActions != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RecentActions_SetArraySize(contextRequirement4.RecentActions.Length);
					for (int num9 = 0; num9 < contextRequirement4.RecentActions.Length; num9++)
					{
						UlongAndGuid ulongAndGuid8 = contextRequirement4.RecentActions[num9];
						ulong gUID14 = ulongAndGuid8.GUID;
						if (ulongAndGuid8.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RecentActions_GetArrayElement(num9, gUID14)
								.SetGUID(ulongAndGuid8.GUID);
						}
						if (ulongAndGuid8.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RecentActions_GetArrayElement(num9, gUID14)
								.SetValue(ulongAndGuid8.Value);
						}
					}
				}
				if (contextRequirement4.RelationshipLabel != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetRelationshipLabel(contextRequirement4.RelationshipLabel);
				}
				if (contextRequirement4.RelationshipLabelUseEquivalences)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetRelationshipLabelUseEquivalences(contextRequirement4.RelationshipLabelUseEquivalences);
				}
				if (contextRequirement4.WithRelationshipLabel != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetWithRelationshipLabel(contextRequirement4.WithRelationshipLabel);
				}
				if (contextRequirement4.OtherCharacterMustBeInHousehold)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetOtherCharacterMustBeInHousehold(contextRequirement4.OtherCharacterMustBeInHousehold);
				}
				if (contextRequirement4.OtherCharacterMustNotBeInHousehold)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetOtherCharacterMustNotBeInHousehold(contextRequirement4.OtherCharacterMustNotBeInHousehold);
				}
				if (contextRequirement4.MustHaveAtLeastOneOfTheseLabels != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MustHaveAtLeastOneOfTheseLabels_SetArraySize(contextRequirement4.MustHaveAtLeastOneOfTheseLabels.Length);
					for (int num10 = 0; num10 < contextRequirement4.MustHaveAtLeastOneOfTheseLabels.Length; num10++)
					{
						UlongAndGuid ulongAndGuid9 = contextRequirement4.MustHaveAtLeastOneOfTheseLabels[num10];
						ulong gUID15 = ulongAndGuid9.GUID;
						if (ulongAndGuid9.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MustHaveAtLeastOneOfTheseLabels_GetArrayElement(num10, gUID15)
								.SetGUID(ulongAndGuid9.GUID);
						}
						if (ulongAndGuid9.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MustHaveAtLeastOneOfTheseLabels_GetArrayElement(num10, gUID15)
								.SetValue(ulongAndGuid9.Value);
						}
					}
				}
				if (contextRequirement4.Skill != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetSkill(contextRequirement4.Skill);
				}
				if (contextRequirement4.ItemSkinType != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetItemSkinType(contextRequirement4.ItemSkinType);
				}
				if (contextRequirement4.SkinSkillRequirementProperty != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetSkinSkillRequirementProperty(contextRequirement4.SkinSkillRequirementProperty);
				}
				if (contextRequirement4.InteractionSkin != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetInteractionSkin(contextRequirement4.InteractionSkin);
				}
				if (contextRequirement4.IgnoreKnowledgeSkills)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetIgnoreKnowledgeSkills(contextRequirement4.IgnoreKnowledgeSkills);
				}
				if (contextRequirement4.WithLevelRequirement)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetWithLevelRequirement(contextRequirement4.WithLevelRequirement);
				}
				if (contextRequirement4.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetSkillLevelingRequirementRule(contextRequirement4.SkillLevelingRequirementRule);
				}
				if (contextRequirement4.SkillLevelingRequirementValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetSkillLevelingRequirementValue(contextRequirement4.SkillLevelingRequirementValue);
				}
				if (contextRequirement4.Want != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetWant(contextRequirement4.Want);
				}
				if (contextRequirement4.Aura != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetAura(contextRequirement4.Aura);
				}
				if (contextRequirement4.Occupation != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetOccupation(contextRequirement4.Occupation);
				}
				if (contextRequirement4.OccupationType != SchoolJobTypes.Job)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetOccupationType(contextRequirement4.OccupationType);
				}
				if (contextRequirement4.OccupationUnlockable != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetOccupationUnlockable(contextRequirement4.OccupationUnlockable);
				}
				if (contextRequirement4.IsUnlockableFromPresentOccupation)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetIsUnlockableFromPresentOccupation(contextRequirement4.IsUnlockableFromPresentOccupation);
				}
				if (contextRequirement4.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetOccupationFrom(contextRequirement4.OccupationFrom);
				}
				if (contextRequirement4.MinLevel != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetMinLevel(contextRequirement4.MinLevel);
				}
				if (contextRequirement4.CompanyTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetCompanyTag(contextRequirement4.CompanyTag);
				}
				if (contextRequirement4.Company != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetCompany(contextRequirement4.Company);
				}
				if (contextRequirement4.Domain != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetDomain(contextRequirement4.Domain);
				}
				if (contextRequirement4.Interaction != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetInteraction(contextRequirement4.Interaction);
				}
				if (contextRequirement4.MultipleInteractions != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleInteractions_SetArraySize(contextRequirement4.MultipleInteractions.Length);
					for (int num11 = 0; num11 < contextRequirement4.MultipleInteractions.Length; num11++)
					{
						UlongAndGuid ulongAndGuid10 = contextRequirement4.MultipleInteractions[num11];
						ulong gUID16 = ulongAndGuid10.GUID;
						if (ulongAndGuid10.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleInteractions_GetArrayElement(num11, gUID16)
								.SetGUID(ulongAndGuid10.GUID);
						}
						if (ulongAndGuid10.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).MultipleInteractions_GetArrayElement(num11, gUID16)
								.SetValue(ulongAndGuid10.Value);
						}
					}
				}
				if (contextRequirement4.InteractionGroup != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetInteractionGroup(contextRequirement4.InteractionGroup);
				}
				if (contextRequirement4.InteractionGroupToIgnore != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetInteractionGroupToIgnore(contextRequirement4.InteractionGroupToIgnore);
				}
				if (contextRequirement4.ItemState != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetItemState(contextRequirement4.ItemState);
				}
				if (contextRequirement4.PersonalityTrait != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetPersonalityTrait(contextRequirement4.PersonalityTrait);
				}
				if (contextRequirement4.OtherPersonalityTrait != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetOtherPersonalityTrait(contextRequirement4.OtherPersonalityTrait);
				}
				if (contextRequirement4.PersonalityTraitCategory != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetPersonalityTraitCategory(contextRequirement4.PersonalityTraitCategory);
				}
				if (contextRequirement4.LotType != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetLotType(contextRequirement4.LotType);
				}
				if (contextRequirement4.IsLotTypeForbidden)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetIsLotTypeForbidden(contextRequirement4.IsLotTypeForbidden);
				}
				if (contextRequirement4.Need != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetNeed(contextRequirement4.Need);
				}
				if (contextRequirement4.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetRandomSeedType(contextRequirement4.RandomSeedType);
				}
				if (contextRequirement4.ValueFrom != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetValueFrom(contextRequirement4.ValueFrom);
				}
				if (contextRequirement4.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetNumberOfSkillsToHaveLeveled(contextRequirement4.NumberOfSkillsToHaveLeveled);
				}
				if (contextRequirement4.Emotion != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetEmotion(contextRequirement4.Emotion);
				}
				if (contextRequirement4.PositiveEmotion)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetPositiveEmotion(contextRequirement4.PositiveEmotion);
				}
				if (contextRequirement4.BrainLogicGUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetBrainLogicGUID(contextRequirement4.BrainLogicGUID);
				}
				if (contextRequirement4.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetEmotionsInControl(contextRequirement4.EmotionsInControl);
				}
				if (contextRequirement4.StatusEffectsToIgnore != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).StatusEffectsToIgnore_SetArraySize(contextRequirement4.StatusEffectsToIgnore.Length);
					for (int num12 = 0; num12 < contextRequirement4.StatusEffectsToIgnore.Length; num12++)
					{
						UlongAndGuid ulongAndGuid11 = contextRequirement4.StatusEffectsToIgnore[num12];
						ulong gUID17 = ulongAndGuid11.GUID;
						if (ulongAndGuid11.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).StatusEffectsToIgnore_GetArrayElement(num12, gUID17)
								.SetGUID(ulongAndGuid11.GUID);
						}
						if (ulongAndGuid11.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).StatusEffectsToIgnore_GetArrayElement(num12, gUID17)
								.SetValue(ulongAndGuid11.Value);
						}
					}
				}
				if (contextRequirement4.BodySlider != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetBodySlider(contextRequirement4.BodySlider);
				}
				if (contextRequirement4.TogetherCard != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetTogetherCard(contextRequirement4.TogetherCard);
				}
				if (contextRequirement4.TogetherCardCategory != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetTogetherCardCategory(contextRequirement4.TogetherCardCategory);
				}
				if (contextRequirement4.CheckLevelValue)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetCheckLevelValue(contextRequirement4.CheckLevelValue);
				}
				if (contextRequirement4.Rule != ComparaisonOperator.LessThan)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetRule(contextRequirement4.Rule);
				}
				if (contextRequirement4.Value != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetValue(contextRequirement4.Value);
				}
				if (contextRequirement4.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetNumberOfItemsRule(contextRequirement4.NumberOfItemsRule);
				}
				if (contextRequirement4.NumberOfItemsValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetNumberOfItemsValue(contextRequirement4.NumberOfItemsValue);
				}
				if (contextRequirement4.MinutesValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetMinutesValue(contextRequirement4.MinutesValue);
				}
				if (contextRequirement4.TimeOfDayMinimum != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetTimeOfDayMinimum(contextRequirement4.TimeOfDayMinimum);
				}
				if (contextRequirement4.TimeOfDayMaximum != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetTimeOfDayMaximum(contextRequirement4.TimeOfDayMaximum);
				}
				if (contextRequirement4.MemoryType != MemoryLogType.Action)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetMemoryType(contextRequirement4.MemoryType);
				}
				if (contextRequirement4.Interval != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetInterval(contextRequirement4.Interval);
				}
				if (contextRequirement4.CheckInside)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetCheckInside(contextRequirement4.CheckInside);
				}
				if (contextRequirement4.TargettingSpecificItemTag)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetTargettingSpecificItemTag(contextRequirement4.TargettingSpecificItemTag);
				}
				if (contextRequirement4.CatalogueItem != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetCatalogueItem(contextRequirement4.CatalogueItem);
				}
				if (contextRequirement4.CatalogueItemTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetCatalogueItemTag(contextRequirement4.CatalogueItemTag);
				}
				if (contextRequirement4.TargettingSpecificItemSkin)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetTargettingSpecificItemSkin(contextRequirement4.TargettingSpecificItemSkin);
				}
				if (contextRequirement4.ItemSkin != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetItemSkin(contextRequirement4.ItemSkin);
				}
				if (contextRequirement4.ItemSkins != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).ItemSkins_SetArraySize(contextRequirement4.ItemSkins.Length);
					for (int num13 = 0; num13 < contextRequirement4.ItemSkins.Length; num13++)
					{
						UlongAndGuid ulongAndGuid12 = contextRequirement4.ItemSkins[num13];
						ulong gUID18 = ulongAndGuid12.GUID;
						if (ulongAndGuid12.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).ItemSkins_GetArrayElement(num13, gUID18)
								.SetGUID(ulongAndGuid12.GUID);
						}
						if (ulongAndGuid12.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).ItemSkins_GetArrayElement(num13, gUID18)
								.SetValue(ulongAndGuid12.Value);
						}
					}
				}
				if (contextRequirement4.TargettingSpecificItemSkinProperty)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetTargettingSpecificItemSkinProperty(contextRequirement4.TargettingSpecificItemSkinProperty);
				}
				if (contextRequirement4.SkinPropertyTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetSkinPropertyTag(contextRequirement4.SkinPropertyTag);
				}
				if (contextRequirement4.Price != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetPrice(contextRequirement4.Price);
				}
				if (contextRequirement4.Equipment != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetEquipment(contextRequirement4.Equipment);
				}
				if (contextRequirement4.EquipmentTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetEquipmentTag(contextRequirement4.EquipmentTag);
				}
				if (contextRequirement4.NewspaperArticle != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetNewspaperArticle(contextRequirement4.NewspaperArticle);
				}
				if (contextRequirement4.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetNumberOfIssuesSinceLastPublished(contextRequirement4.NumberOfIssuesSinceLastPublished);
				}
				if (contextRequirement4.TimePeriodSinceInMinutes != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetTimePeriodSinceInMinutes(contextRequirement4.TimePeriodSinceInMinutes);
				}
				if (contextRequirement4.OnlyCheckActiveOccupations)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetOnlyCheckActiveOccupations(contextRequirement4.OnlyCheckActiveOccupations);
				}
				if (contextRequirement4.WithOccupationRequirements != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_SetArraySize(contextRequirement4.WithOccupationRequirements.Length);
					for (int num14 = 0; num14 < contextRequirement4.WithOccupationRequirements.Length; num14++)
					{
						ContextRequirement contextRequirement6 = contextRequirement4.WithOccupationRequirements[num14];
						ulong gUID19 = contextRequirement6.GUID;
						if (contextRequirement6.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetGUID(contextRequirement6.GUID);
						}
						if (contextRequirement6.Type != ContextRequirementType.Undefined)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetType(contextRequirement6.Type);
						}
						if (contextRequirement6.IgnoringSelf)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetIgnoringSelf(contextRequirement6.IgnoringSelf);
						}
						if (contextRequirement6.OneSideOfPairMustBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement6.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement6.RecentAction != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetRecentAction(contextRequirement6.RecentAction);
						}
						if (contextRequirement6.RelationshipLabel != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetRelationshipLabel(contextRequirement6.RelationshipLabel);
						}
						if (contextRequirement6.RelationshipLabelUseEquivalences)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetRelationshipLabelUseEquivalences(contextRequirement6.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement6.WithRelationshipLabel != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetWithRelationshipLabel(contextRequirement6.WithRelationshipLabel);
						}
						if (contextRequirement6.OtherCharacterMustBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetOtherCharacterMustBeInHousehold(contextRequirement6.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement6.OtherCharacterMustNotBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement6.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement6.Skill != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetSkill(contextRequirement6.Skill);
						}
						if (contextRequirement6.ItemSkinType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetItemSkinType(contextRequirement6.ItemSkinType);
						}
						if (contextRequirement6.SkinSkillRequirementProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetSkinSkillRequirementProperty(contextRequirement6.SkinSkillRequirementProperty);
						}
						if (contextRequirement6.InteractionSkin != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetInteractionSkin(contextRequirement6.InteractionSkin);
						}
						if (contextRequirement6.IgnoreKnowledgeSkills)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetIgnoreKnowledgeSkills(contextRequirement6.IgnoreKnowledgeSkills);
						}
						if (contextRequirement6.WithLevelRequirement)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetWithLevelRequirement(contextRequirement6.WithLevelRequirement);
						}
						if (contextRequirement6.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetSkillLevelingRequirementRule(contextRequirement6.SkillLevelingRequirementRule);
						}
						if (contextRequirement6.SkillLevelingRequirementValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetSkillLevelingRequirementValue(contextRequirement6.SkillLevelingRequirementValue);
						}
						if (contextRequirement6.Want != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetWant(contextRequirement6.Want);
						}
						if (contextRequirement6.Aura != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetAura(contextRequirement6.Aura);
						}
						if (contextRequirement6.Occupation != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetOccupation(contextRequirement6.Occupation);
						}
						if (contextRequirement6.OccupationType != SchoolJobTypes.Job)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetOccupationType(contextRequirement6.OccupationType);
						}
						if (contextRequirement6.OccupationUnlockable != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetOccupationUnlockable(contextRequirement6.OccupationUnlockable);
						}
						if (contextRequirement6.IsUnlockableFromPresentOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetIsUnlockableFromPresentOccupation(contextRequirement6.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement6.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetOccupationFrom(contextRequirement6.OccupationFrom);
						}
						if (contextRequirement6.MinLevel != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetMinLevel(contextRequirement6.MinLevel);
						}
						if (contextRequirement6.CompanyTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetCompanyTag(contextRequirement6.CompanyTag);
						}
						if (contextRequirement6.Company != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetCompany(contextRequirement6.Company);
						}
						if (contextRequirement6.Domain != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetDomain(contextRequirement6.Domain);
						}
						if (contextRequirement6.Interaction != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetInteraction(contextRequirement6.Interaction);
						}
						if (contextRequirement6.InteractionGroup != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetInteractionGroup(contextRequirement6.InteractionGroup);
						}
						if (contextRequirement6.InteractionGroupToIgnore != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetInteractionGroupToIgnore(contextRequirement6.InteractionGroupToIgnore);
						}
						if (contextRequirement6.ItemState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetItemState(contextRequirement6.ItemState);
						}
						if (contextRequirement6.PersonalityTrait != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetPersonalityTrait(contextRequirement6.PersonalityTrait);
						}
						if (contextRequirement6.OtherPersonalityTrait != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetOtherPersonalityTrait(contextRequirement6.OtherPersonalityTrait);
						}
						if (contextRequirement6.PersonalityTraitCategory != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetPersonalityTraitCategory(contextRequirement6.PersonalityTraitCategory);
						}
						if (contextRequirement6.LotType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetLotType(contextRequirement6.LotType);
						}
						if (contextRequirement6.IsLotTypeForbidden)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetIsLotTypeForbidden(contextRequirement6.IsLotTypeForbidden);
						}
						if (contextRequirement6.Need != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetNeed(contextRequirement6.Need);
						}
						if (contextRequirement6.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetRandomSeedType(contextRequirement6.RandomSeedType);
						}
						if (contextRequirement6.ValueFrom != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetValueFrom(contextRequirement6.ValueFrom);
						}
						if (contextRequirement6.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement6.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement6.Emotion != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetEmotion(contextRequirement6.Emotion);
						}
						if (contextRequirement6.PositiveEmotion)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetPositiveEmotion(contextRequirement6.PositiveEmotion);
						}
						if (contextRequirement6.BrainLogicGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetBrainLogicGUID(contextRequirement6.BrainLogicGUID);
						}
						if (contextRequirement6.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetEmotionsInControl(contextRequirement6.EmotionsInControl);
						}
						if (contextRequirement6.BodySlider != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetBodySlider(contextRequirement6.BodySlider);
						}
						if (contextRequirement6.TogetherCard != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetTogetherCard(contextRequirement6.TogetherCard);
						}
						if (contextRequirement6.TogetherCardCategory != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetTogetherCardCategory(contextRequirement6.TogetherCardCategory);
						}
						if (contextRequirement6.CheckLevelValue)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetCheckLevelValue(contextRequirement6.CheckLevelValue);
						}
						if (contextRequirement6.Rule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetRule(contextRequirement6.Rule);
						}
						if (contextRequirement6.Value != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetValue(contextRequirement6.Value);
						}
						if (contextRequirement6.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetNumberOfItemsRule(contextRequirement6.NumberOfItemsRule);
						}
						if (contextRequirement6.NumberOfItemsValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetNumberOfItemsValue(contextRequirement6.NumberOfItemsValue);
						}
						if (contextRequirement6.MinutesValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetMinutesValue(contextRequirement6.MinutesValue);
						}
						if (contextRequirement6.TimeOfDayMinimum != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetTimeOfDayMinimum(contextRequirement6.TimeOfDayMinimum);
						}
						if (contextRequirement6.TimeOfDayMaximum != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetTimeOfDayMaximum(contextRequirement6.TimeOfDayMaximum);
						}
						if (contextRequirement6.MemoryType != MemoryLogType.Action)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetMemoryType(contextRequirement6.MemoryType);
						}
						if (contextRequirement6.Interval != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetInterval(contextRequirement6.Interval);
						}
						if (contextRequirement6.CheckInside)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetCheckInside(contextRequirement6.CheckInside);
						}
						if (contextRequirement6.TargettingSpecificItemTag)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetTargettingSpecificItemTag(contextRequirement6.TargettingSpecificItemTag);
						}
						if (contextRequirement6.CatalogueItem != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetCatalogueItem(contextRequirement6.CatalogueItem);
						}
						if (contextRequirement6.CatalogueItemTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetCatalogueItemTag(contextRequirement6.CatalogueItemTag);
						}
						if (contextRequirement6.TargettingSpecificItemSkin)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetTargettingSpecificItemSkin(contextRequirement6.TargettingSpecificItemSkin);
						}
						if (contextRequirement6.ItemSkin != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetItemSkin(contextRequirement6.ItemSkin);
						}
						if (contextRequirement6.TargettingSpecificItemSkinProperty)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetTargettingSpecificItemSkinProperty(contextRequirement6.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement6.SkinPropertyTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetSkinPropertyTag(contextRequirement6.SkinPropertyTag);
						}
						if (contextRequirement6.Price != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetPrice(contextRequirement6.Price);
						}
						if (contextRequirement6.Equipment != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetEquipment(contextRequirement6.Equipment);
						}
						if (contextRequirement6.EquipmentTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetEquipmentTag(contextRequirement6.EquipmentTag);
						}
						if (contextRequirement6.NewspaperArticle != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetNewspaperArticle(contextRequirement6.NewspaperArticle);
						}
						if (contextRequirement6.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement6.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement6.TimePeriodSinceInMinutes != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetTimePeriodSinceInMinutes(contextRequirement6.TimePeriodSinceInMinutes);
						}
						if (contextRequirement6.OnlyCheckActiveOccupations)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetOnlyCheckActiveOccupations(contextRequirement6.OnlyCheckActiveOccupations);
						}
						if (contextRequirement6.KnownInformation != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetKnownInformation(contextRequirement6.KnownInformation);
						}
						if (contextRequirement6.Letter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetLetter(contextRequirement6.Letter);
						}
						if (contextRequirement6.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetSocialActivityCharacterState(contextRequirement6.SocialActivityCharacterState);
						}
						if (contextRequirement6.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetSocialClusterCharacterStatus(contextRequirement6.SocialClusterCharacterStatus);
						}
						if (contextRequirement6.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetSocialClusterStatus(contextRequirement6.SocialClusterStatus);
						}
						if (contextRequirement6.Secret != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetSecret(contextRequirement6.Secret);
						}
						if (contextRequirement6.StatusEffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetStatusEffect(contextRequirement6.StatusEffect);
						}
						if (contextRequirement6.OutcomeType != OutcomeType.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetOutcomeType(contextRequirement6.OutcomeType);
						}
						if (contextRequirement6.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetItemTarget(contextRequirement6.ItemTarget);
						}
						if (contextRequirement6.Goal != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetGoal(contextRequirement6.Goal);
						}
						if (contextRequirement6.CheckForAnyCharacterInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetCheckForAnyCharacterInHousehold(contextRequirement6.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement6.Score != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetScore(contextRequirement6.Score);
						}
						if (contextRequirement6.MaximumScoreValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetMaximumScoreValue(contextRequirement6.MaximumScoreValue);
						}
						if (contextRequirement6.CharacterRequirement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetCharacterRequirement(contextRequirement6.CharacterRequirement);
						}
						if (contextRequirement6.ModelType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetModelType(contextRequirement6.ModelType);
						}
						if (contextRequirement6.LocatorTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetLocatorTag(contextRequirement6.LocatorTag);
						}
						if (contextRequirement6.LifeStage != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetLifeStage(contextRequirement6.LifeStage);
						}
						if (contextRequirement6.EmotionToIgnore != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetEmotionToIgnore(contextRequirement6.EmotionToIgnore);
						}
						if (contextRequirement6.Days != ScheduleDaysOfWeek.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetDays(contextRequirement6.Days);
						}
						if (contextRequirement6.SuccessRateBaseLevel != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetSuccessRateBaseLevel(contextRequirement6.SuccessRateBaseLevel);
						}
						if (contextRequirement6.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetCharacterConversationRole(contextRequirement6.CharacterConversationRole);
						}
						if (contextRequirement6.ConversationTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetConversationTag(contextRequirement6.ConversationTag);
						}
						if (contextRequirement6.CheckOnlyIdleCharacters)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetCheckOnlyIdleCharacters(contextRequirement6.CheckOnlyIdleCharacters);
						}
						if (contextRequirement6.MustBeDifferentActions)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetMustBeDifferentActions(contextRequirement6.MustBeDifferentActions);
						}
						if (contextRequirement6.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetMultipleRequirementConditionType(contextRequirement6.MultipleRequirementConditionType);
						}
						if (contextRequirement6.RandomValueMinIsDynamic)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetRandomValueMinIsDynamic(contextRequirement6.RandomValueMinIsDynamic);
						}
						if (contextRequirement6.RandomValueMaxIsDynamic)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetRandomValueMaxIsDynamic(contextRequirement6.RandomValueMaxIsDynamic);
						}
						if (contextRequirement6.RandomValueMin != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetRandomValueMin(contextRequirement6.RandomValueMin);
						}
						if (contextRequirement6.RandomValueMax != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetRandomValueMax(contextRequirement6.RandomValueMax);
						}
						if (contextRequirement6.RandomValueWeighted)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetRandomValueWeighted(contextRequirement6.RandomValueWeighted);
						}
						if (contextRequirement6.RoundToInt)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetRoundToInt(contextRequirement6.RoundToInt);
						}
						if (contextRequirement6.TogetherCardMustSucceed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetTogetherCardMustSucceed(contextRequirement6.TogetherCardMustSucceed);
						}
						if (contextRequirement6.SpecialLot != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetSpecialLot(contextRequirement6.SpecialLot);
						}
						if (contextRequirement6.Gender != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetGender(contextRequirement6.Gender);
						}
						if (contextRequirement6.CommunityBundle != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetCommunityBundle(contextRequirement6.CommunityBundle);
						}
						if (contextRequirement6.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetStorytellerBool(contextRequirement6.StorytellerBool);
						}
						if (contextRequirement6.Level != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetLevel(contextRequirement6.Level);
						}
						if (contextRequirement6.DoNotUseForTargetting)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetDoNotUseForTargetting(contextRequirement6.DoNotUseForTargetting);
						}
						if (contextRequirement6.TownAutonomyRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetTownAutonomyRule(contextRequirement6.TownAutonomyRule);
						}
						if (contextRequirement6.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetTownAutonomyDestinationState(contextRequirement6.TownAutonomyDestinationState);
						}
						if (contextRequirement6.LotItemLayer != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetLotItemLayer(contextRequirement6.LotItemLayer);
						}
						if (contextRequirement6.FastTravelMethod != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetFastTravelMethod(contextRequirement6.FastTravelMethod);
						}
						if (contextRequirement6.ItemFinderRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetItemFinderRule(contextRequirement6.ItemFinderRule);
						}
						if (contextRequirement6.ItemSlotType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetItemSlotType(contextRequirement6.ItemSlotType);
						}
						if (contextRequirement6.AllSlotMustBeAvailable)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetAllSlotMustBeAvailable(contextRequirement6.AllSlotMustBeAvailable);
						}
						if (contextRequirement6.CharacterGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetCharacterGUID(contextRequirement6.CharacterGUID);
						}
						if (contextRequirement6.MustBeTrue)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetMustBeTrue(contextRequirement6.MustBeTrue);
						}
						if (contextRequirement6.ItemSpawnerGroup != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetItemSpawnerGroup(contextRequirement6.ItemSpawnerGroup);
						}
						if (contextRequirement6.FromCollection != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetFromCollection(contextRequirement6.FromCollection);
						}
						if (contextRequirement6.DistanceFromLot != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetDistanceFromLot(contextRequirement6.DistanceFromLot);
						}
						if (contextRequirement6.WithCurrentGroup)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetWithCurrentGroup(contextRequirement6.WithCurrentGroup);
						}
						if (contextRequirement6.WithAnyCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).WithOccupationRequirements_GetArrayElement(num14, gUID19)
								.SetWithAnyCharacter(contextRequirement6.WithAnyCharacter);
						}
					}
				}
				if (contextRequirement4.KnownInformation != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetKnownInformation(contextRequirement4.KnownInformation);
				}
				if (contextRequirement4.Letter != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetLetter(contextRequirement4.Letter);
				}
				if (contextRequirement4.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetSocialActivityCharacterState(contextRequirement4.SocialActivityCharacterState);
				}
				if (contextRequirement4.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetSocialClusterCharacterStatus(contextRequirement4.SocialClusterCharacterStatus);
				}
				if (contextRequirement4.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetSocialClusterStatus(contextRequirement4.SocialClusterStatus);
				}
				if (contextRequirement4.Secret != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetSecret(contextRequirement4.Secret);
				}
				if (contextRequirement4.StatusEffect != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetStatusEffect(contextRequirement4.StatusEffect);
				}
				if (contextRequirement4.OutcomeType != OutcomeType.None)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetOutcomeType(contextRequirement4.OutcomeType);
				}
				if (contextRequirement4.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetItemTarget(contextRequirement4.ItemTarget);
				}
				if (contextRequirement4.Goal != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetGoal(contextRequirement4.Goal);
				}
				if (contextRequirement4.CheckForAnyCharacterInHousehold)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetCheckForAnyCharacterInHousehold(contextRequirement4.CheckForAnyCharacterInHousehold);
				}
				if (contextRequirement4.Score != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetScore(contextRequirement4.Score);
				}
				if (contextRequirement4.MaximumScoreValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetMaximumScoreValue(contextRequirement4.MaximumScoreValue);
				}
				if (contextRequirement4.CharacterRequirement != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetCharacterRequirement(contextRequirement4.CharacterRequirement);
				}
				if (contextRequirement4.ModelType != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetModelType(contextRequirement4.ModelType);
				}
				if (contextRequirement4.LocatorTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetLocatorTag(contextRequirement4.LocatorTag);
				}
				if (contextRequirement4.LifeStage != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetLifeStage(contextRequirement4.LifeStage);
				}
				if (contextRequirement4.EmotionToIgnore != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetEmotionToIgnore(contextRequirement4.EmotionToIgnore);
				}
				if (contextRequirement4.Days != ScheduleDaysOfWeek.None)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetDays(contextRequirement4.Days);
				}
				if (contextRequirement4.SuccessRateBaseLevel != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetSuccessRateBaseLevel(contextRequirement4.SuccessRateBaseLevel);
				}
				if (contextRequirement4.SuccessRateModifiers != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SuccessRateModifiers_SetArraySize(contextRequirement4.SuccessRateModifiers.Length);
					for (int num15 = 0; num15 < contextRequirement4.SuccessRateModifiers.Length; num15++)
					{
						UlongAndGuid ulongAndGuid13 = contextRequirement4.SuccessRateModifiers[num15];
						ulong gUID20 = ulongAndGuid13.GUID;
						if (ulongAndGuid13.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SuccessRateModifiers_GetArrayElement(num15, gUID20)
								.SetGUID(ulongAndGuid13.GUID);
						}
						if (ulongAndGuid13.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SuccessRateModifiers_GetArrayElement(num15, gUID20)
								.SetValue(ulongAndGuid13.Value);
						}
					}
				}
				if (contextRequirement4.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetCharacterConversationRole(contextRequirement4.CharacterConversationRole);
				}
				if (contextRequirement4.ConversationTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetConversationTag(contextRequirement4.ConversationTag);
				}
				if (contextRequirement4.CheckOnlyIdleCharacters)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetCheckOnlyIdleCharacters(contextRequirement4.CheckOnlyIdleCharacters);
				}
				if (contextRequirement4.MustBeDifferentActions)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetMustBeDifferentActions(contextRequirement4.MustBeDifferentActions);
				}
				if (contextRequirement4.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetMultipleRequirementConditionType(contextRequirement4.MultipleRequirementConditionType);
				}
				if (contextRequirement4.RandomValueMinIsDynamic)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetRandomValueMinIsDynamic(contextRequirement4.RandomValueMinIsDynamic);
				}
				if (contextRequirement4.RandomValueMaxIsDynamic)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetRandomValueMaxIsDynamic(contextRequirement4.RandomValueMaxIsDynamic);
				}
				if (contextRequirement4.RandomValueMin != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetRandomValueMin(contextRequirement4.RandomValueMin);
				}
				if (contextRequirement4.RandomValueMax != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetRandomValueMax(contextRequirement4.RandomValueMax);
				}
				if (contextRequirement4.RandomValueMinDynamicRequirement != null)
				{
					if (contextRequirement4.RandomValueMinDynamicRequirement.GUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetGUID(contextRequirement4.RandomValueMinDynamicRequirement.GUID);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetType(contextRequirement4.RandomValueMinDynamicRequirement.Type);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.IgnoringSelf)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetIgnoringSelf(contextRequirement4.RandomValueMinDynamicRequirement.IgnoringSelf);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetOneSideOfPairMustBeInHousehold(contextRequirement4.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.RecentAction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetRecentAction(contextRequirement4.RandomValueMinDynamicRequirement.RecentAction);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.RelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetRelationshipLabel(contextRequirement4.RandomValueMinDynamicRequirement.RelationshipLabel);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetRelationshipLabelUseEquivalences(contextRequirement4.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.WithRelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetWithRelationshipLabel(contextRequirement4.RandomValueMinDynamicRequirement.WithRelationshipLabel);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetOtherCharacterMustBeInHousehold(contextRequirement4.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement4.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Skill != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetSkill(contextRequirement4.RandomValueMinDynamicRequirement.Skill);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.ItemSkinType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetItemSkinType(contextRequirement4.RandomValueMinDynamicRequirement.ItemSkinType);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetSkinSkillRequirementProperty(contextRequirement4.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.InteractionSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetInteractionSkin(contextRequirement4.RandomValueMinDynamicRequirement.InteractionSkin);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetIgnoreKnowledgeSkills(contextRequirement4.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.WithLevelRequirement)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetWithLevelRequirement(contextRequirement4.RandomValueMinDynamicRequirement.WithLevelRequirement);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetSkillLevelingRequirementRule(contextRequirement4.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetSkillLevelingRequirementValue(contextRequirement4.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Want != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetWant(contextRequirement4.RandomValueMinDynamicRequirement.Want);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Aura != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetAura(contextRequirement4.RandomValueMinDynamicRequirement.Aura);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Occupation != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetOccupation(contextRequirement4.RandomValueMinDynamicRequirement.Occupation);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetOccupationType(contextRequirement4.RandomValueMinDynamicRequirement.OccupationType);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.OccupationUnlockable != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetOccupationUnlockable(contextRequirement4.RandomValueMinDynamicRequirement.OccupationUnlockable);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetIsUnlockableFromPresentOccupation(contextRequirement4.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetOccupationFrom(contextRequirement4.RandomValueMinDynamicRequirement.OccupationFrom);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.MinLevel != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetMinLevel(contextRequirement4.RandomValueMinDynamicRequirement.MinLevel);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.CompanyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetCompanyTag(contextRequirement4.RandomValueMinDynamicRequirement.CompanyTag);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Company != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetCompany(contextRequirement4.RandomValueMinDynamicRequirement.Company);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Domain != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetDomain(contextRequirement4.RandomValueMinDynamicRequirement.Domain);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Interaction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetInteraction(contextRequirement4.RandomValueMinDynamicRequirement.Interaction);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.InteractionGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetInteractionGroup(contextRequirement4.RandomValueMinDynamicRequirement.InteractionGroup);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetInteractionGroupToIgnore(contextRequirement4.RandomValueMinDynamicRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.ItemState != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetItemState(contextRequirement4.RandomValueMinDynamicRequirement.ItemState);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.PersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetPersonalityTrait(contextRequirement4.RandomValueMinDynamicRequirement.PersonalityTrait);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetOtherPersonalityTrait(contextRequirement4.RandomValueMinDynamicRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetPersonalityTraitCategory(contextRequirement4.RandomValueMinDynamicRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.LotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetLotType(contextRequirement4.RandomValueMinDynamicRequirement.LotType);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.IsLotTypeForbidden)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetIsLotTypeForbidden(contextRequirement4.RandomValueMinDynamicRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Need != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetNeed(contextRequirement4.RandomValueMinDynamicRequirement.Need);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetRandomSeedType(contextRequirement4.RandomValueMinDynamicRequirement.RandomSeedType);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.ValueFrom != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetValueFrom(contextRequirement4.RandomValueMinDynamicRequirement.ValueFrom);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetNumberOfSkillsToHaveLeveled(contextRequirement4.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Emotion != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetEmotion(contextRequirement4.RandomValueMinDynamicRequirement.Emotion);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.PositiveEmotion)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetPositiveEmotion(contextRequirement4.RandomValueMinDynamicRequirement.PositiveEmotion);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.BrainLogicGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetBrainLogicGUID(contextRequirement4.RandomValueMinDynamicRequirement.BrainLogicGUID);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetEmotionsInControl(contextRequirement4.RandomValueMinDynamicRequirement.EmotionsInControl);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.BodySlider != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetBodySlider(contextRequirement4.RandomValueMinDynamicRequirement.BodySlider);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.TogetherCard != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetTogetherCard(contextRequirement4.RandomValueMinDynamicRequirement.TogetherCard);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.TogetherCardCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetTogetherCardCategory(contextRequirement4.RandomValueMinDynamicRequirement.TogetherCardCategory);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.CheckLevelValue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetCheckLevelValue(contextRequirement4.RandomValueMinDynamicRequirement.CheckLevelValue);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetRule(contextRequirement4.RandomValueMinDynamicRequirement.Rule);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Value != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetValue(contextRequirement4.RandomValueMinDynamicRequirement.Value);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetNumberOfItemsRule(contextRequirement4.RandomValueMinDynamicRequirement.NumberOfItemsRule);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.NumberOfItemsValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetNumberOfItemsValue(contextRequirement4.RandomValueMinDynamicRequirement.NumberOfItemsValue);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.MinutesValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetMinutesValue(contextRequirement4.RandomValueMinDynamicRequirement.MinutesValue);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetTimeOfDayMinimum(contextRequirement4.RandomValueMinDynamicRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetTimeOfDayMaximum(contextRequirement4.RandomValueMinDynamicRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetMemoryType(contextRequirement4.RandomValueMinDynamicRequirement.MemoryType);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Interval != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetInterval(contextRequirement4.RandomValueMinDynamicRequirement.Interval);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.CheckInside)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetCheckInside(contextRequirement4.RandomValueMinDynamicRequirement.CheckInside);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.TargettingSpecificItemTag)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetTargettingSpecificItemTag(contextRequirement4.RandomValueMinDynamicRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.CatalogueItem != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetCatalogueItem(contextRequirement4.RandomValueMinDynamicRequirement.CatalogueItem);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.CatalogueItemTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetCatalogueItemTag(contextRequirement4.RandomValueMinDynamicRequirement.CatalogueItemTag);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkin(contextRequirement4.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.ItemSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetItemSkin(contextRequirement4.RandomValueMinDynamicRequirement.ItemSkin);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkinProperty(contextRequirement4.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.SkinPropertyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetSkinPropertyTag(contextRequirement4.RandomValueMinDynamicRequirement.SkinPropertyTag);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Price != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetPrice(contextRequirement4.RandomValueMinDynamicRequirement.Price);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Equipment != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetEquipment(contextRequirement4.RandomValueMinDynamicRequirement.Equipment);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.EquipmentTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetEquipmentTag(contextRequirement4.RandomValueMinDynamicRequirement.EquipmentTag);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.NewspaperArticle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetNewspaperArticle(contextRequirement4.RandomValueMinDynamicRequirement.NewspaperArticle);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetNumberOfIssuesSinceLastPublished(contextRequirement4.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetTimePeriodSinceInMinutes(contextRequirement4.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetOnlyCheckActiveOccupations(contextRequirement4.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.KnownInformation != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetKnownInformation(contextRequirement4.RandomValueMinDynamicRequirement.KnownInformation);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Letter != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetLetter(contextRequirement4.RandomValueMinDynamicRequirement.Letter);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetSocialActivityCharacterState(contextRequirement4.RandomValueMinDynamicRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetSocialClusterCharacterStatus(contextRequirement4.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetSocialClusterStatus(contextRequirement4.RandomValueMinDynamicRequirement.SocialClusterStatus);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Secret != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetSecret(contextRequirement4.RandomValueMinDynamicRequirement.Secret);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.StatusEffect != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetStatusEffect(contextRequirement4.RandomValueMinDynamicRequirement.StatusEffect);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetOutcomeType(contextRequirement4.RandomValueMinDynamicRequirement.OutcomeType);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetItemTarget(contextRequirement4.RandomValueMinDynamicRequirement.ItemTarget);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Goal != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetGoal(contextRequirement4.RandomValueMinDynamicRequirement.Goal);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetCheckForAnyCharacterInHousehold(contextRequirement4.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Score != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetScore(contextRequirement4.RandomValueMinDynamicRequirement.Score);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.MaximumScoreValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetMaximumScoreValue(contextRequirement4.RandomValueMinDynamicRequirement.MaximumScoreValue);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.CharacterRequirement != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetCharacterRequirement(contextRequirement4.RandomValueMinDynamicRequirement.CharacterRequirement);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.ModelType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetModelType(contextRequirement4.RandomValueMinDynamicRequirement.ModelType);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.LocatorTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetLocatorTag(contextRequirement4.RandomValueMinDynamicRequirement.LocatorTag);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.LifeStage != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetLifeStage(contextRequirement4.RandomValueMinDynamicRequirement.LifeStage);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.EmotionToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetEmotionToIgnore(contextRequirement4.RandomValueMinDynamicRequirement.EmotionToIgnore);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetDays(contextRequirement4.RandomValueMinDynamicRequirement.Days);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetSuccessRateBaseLevel(contextRequirement4.RandomValueMinDynamicRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetCharacterConversationRole(contextRequirement4.RandomValueMinDynamicRequirement.CharacterConversationRole);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.ConversationTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetConversationTag(contextRequirement4.RandomValueMinDynamicRequirement.ConversationTag);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetCheckOnlyIdleCharacters(contextRequirement4.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.MustBeDifferentActions)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetMustBeDifferentActions(contextRequirement4.RandomValueMinDynamicRequirement.MustBeDifferentActions);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetMultipleRequirementConditionType(contextRequirement4.RandomValueMinDynamicRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetRandomValueMinIsDynamic(contextRequirement4.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetRandomValueMaxIsDynamic(contextRequirement4.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.RandomValueMin != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetRandomValueMin(contextRequirement4.RandomValueMinDynamicRequirement.RandomValueMin);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.RandomValueMax != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetRandomValueMax(contextRequirement4.RandomValueMinDynamicRequirement.RandomValueMax);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.RandomValueWeighted)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetRandomValueWeighted(contextRequirement4.RandomValueMinDynamicRequirement.RandomValueWeighted);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.RoundToInt)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetRoundToInt(contextRequirement4.RandomValueMinDynamicRequirement.RoundToInt);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.TogetherCardMustSucceed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetTogetherCardMustSucceed(contextRequirement4.RandomValueMinDynamicRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.SpecialLot != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetSpecialLot(contextRequirement4.RandomValueMinDynamicRequirement.SpecialLot);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Gender != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetGender(contextRequirement4.RandomValueMinDynamicRequirement.Gender);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.CommunityBundle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetCommunityBundle(contextRequirement4.RandomValueMinDynamicRequirement.CommunityBundle);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetStorytellerBool(contextRequirement4.RandomValueMinDynamicRequirement.StorytellerBool);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.Level != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetLevel(contextRequirement4.RandomValueMinDynamicRequirement.Level);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.DoNotUseForTargetting)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetDoNotUseForTargetting(contextRequirement4.RandomValueMinDynamicRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.TownAutonomyRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetTownAutonomyRule(contextRequirement4.RandomValueMinDynamicRequirement.TownAutonomyRule);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetTownAutonomyDestinationState(contextRequirement4.RandomValueMinDynamicRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.LotItemLayer != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetLotItemLayer(contextRequirement4.RandomValueMinDynamicRequirement.LotItemLayer);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.FastTravelMethod != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetFastTravelMethod(contextRequirement4.RandomValueMinDynamicRequirement.FastTravelMethod);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.ItemFinderRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetItemFinderRule(contextRequirement4.RandomValueMinDynamicRequirement.ItemFinderRule);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.ItemSlotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetItemSlotType(contextRequirement4.RandomValueMinDynamicRequirement.ItemSlotType);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetAllSlotMustBeAvailable(contextRequirement4.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.CharacterGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetCharacterGUID(contextRequirement4.RandomValueMinDynamicRequirement.CharacterGUID);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.MustBeTrue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetMustBeTrue(contextRequirement4.RandomValueMinDynamicRequirement.MustBeTrue);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetItemSpawnerGroup(contextRequirement4.RandomValueMinDynamicRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.FromCollection != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetFromCollection(contextRequirement4.RandomValueMinDynamicRequirement.FromCollection);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.DistanceFromLot != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetDistanceFromLot(contextRequirement4.RandomValueMinDynamicRequirement.DistanceFromLot);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.WithCurrentGroup)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetWithCurrentGroup(contextRequirement4.RandomValueMinDynamicRequirement.WithCurrentGroup);
					}
					if (contextRequirement4.RandomValueMinDynamicRequirement.WithAnyCharacter)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMinDynamicRequirement.SetWithAnyCharacter(contextRequirement4.RandomValueMinDynamicRequirement.WithAnyCharacter);
					}
				}
				if (contextRequirement4.RandomValueMaxDynamicRequirement != null)
				{
					if (contextRequirement4.RandomValueMaxDynamicRequirement.GUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetGUID(contextRequirement4.RandomValueMaxDynamicRequirement.GUID);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetType(contextRequirement4.RandomValueMaxDynamicRequirement.Type);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.IgnoringSelf)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetIgnoringSelf(contextRequirement4.RandomValueMaxDynamicRequirement.IgnoringSelf);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetOneSideOfPairMustBeInHousehold(contextRequirement4.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.RecentAction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetRecentAction(contextRequirement4.RandomValueMaxDynamicRequirement.RecentAction);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.RelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetRelationshipLabel(contextRequirement4.RandomValueMaxDynamicRequirement.RelationshipLabel);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetRelationshipLabelUseEquivalences(contextRequirement4.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.WithRelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetWithRelationshipLabel(contextRequirement4.RandomValueMaxDynamicRequirement.WithRelationshipLabel);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetOtherCharacterMustBeInHousehold(contextRequirement4.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement4.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Skill != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetSkill(contextRequirement4.RandomValueMaxDynamicRequirement.Skill);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.ItemSkinType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetItemSkinType(contextRequirement4.RandomValueMaxDynamicRequirement.ItemSkinType);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetSkinSkillRequirementProperty(contextRequirement4.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.InteractionSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetInteractionSkin(contextRequirement4.RandomValueMaxDynamicRequirement.InteractionSkin);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetIgnoreKnowledgeSkills(contextRequirement4.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.WithLevelRequirement)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetWithLevelRequirement(contextRequirement4.RandomValueMaxDynamicRequirement.WithLevelRequirement);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementRule(contextRequirement4.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementValue(contextRequirement4.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Want != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetWant(contextRequirement4.RandomValueMaxDynamicRequirement.Want);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Aura != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetAura(contextRequirement4.RandomValueMaxDynamicRequirement.Aura);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Occupation != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetOccupation(contextRequirement4.RandomValueMaxDynamicRequirement.Occupation);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetOccupationType(contextRequirement4.RandomValueMaxDynamicRequirement.OccupationType);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.OccupationUnlockable != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetOccupationUnlockable(contextRequirement4.RandomValueMaxDynamicRequirement.OccupationUnlockable);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetIsUnlockableFromPresentOccupation(contextRequirement4.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetOccupationFrom(contextRequirement4.RandomValueMaxDynamicRequirement.OccupationFrom);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.MinLevel != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetMinLevel(contextRequirement4.RandomValueMaxDynamicRequirement.MinLevel);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.CompanyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetCompanyTag(contextRequirement4.RandomValueMaxDynamicRequirement.CompanyTag);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Company != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetCompany(contextRequirement4.RandomValueMaxDynamicRequirement.Company);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Domain != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetDomain(contextRequirement4.RandomValueMaxDynamicRequirement.Domain);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Interaction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetInteraction(contextRequirement4.RandomValueMaxDynamicRequirement.Interaction);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.InteractionGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetInteractionGroup(contextRequirement4.RandomValueMaxDynamicRequirement.InteractionGroup);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetInteractionGroupToIgnore(contextRequirement4.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.ItemState != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetItemState(contextRequirement4.RandomValueMaxDynamicRequirement.ItemState);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.PersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetPersonalityTrait(contextRequirement4.RandomValueMaxDynamicRequirement.PersonalityTrait);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetOtherPersonalityTrait(contextRequirement4.RandomValueMaxDynamicRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetPersonalityTraitCategory(contextRequirement4.RandomValueMaxDynamicRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.LotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetLotType(contextRequirement4.RandomValueMaxDynamicRequirement.LotType);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.IsLotTypeForbidden)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetIsLotTypeForbidden(contextRequirement4.RandomValueMaxDynamicRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Need != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetNeed(contextRequirement4.RandomValueMaxDynamicRequirement.Need);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetRandomSeedType(contextRequirement4.RandomValueMaxDynamicRequirement.RandomSeedType);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.ValueFrom != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetValueFrom(contextRequirement4.RandomValueMaxDynamicRequirement.ValueFrom);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetNumberOfSkillsToHaveLeveled(contextRequirement4.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Emotion != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetEmotion(contextRequirement4.RandomValueMaxDynamicRequirement.Emotion);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.PositiveEmotion)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetPositiveEmotion(contextRequirement4.RandomValueMaxDynamicRequirement.PositiveEmotion);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.BrainLogicGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetBrainLogicGUID(contextRequirement4.RandomValueMaxDynamicRequirement.BrainLogicGUID);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetEmotionsInControl(contextRequirement4.RandomValueMaxDynamicRequirement.EmotionsInControl);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.BodySlider != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetBodySlider(contextRequirement4.RandomValueMaxDynamicRequirement.BodySlider);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.TogetherCard != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetTogetherCard(contextRequirement4.RandomValueMaxDynamicRequirement.TogetherCard);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.TogetherCardCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetTogetherCardCategory(contextRequirement4.RandomValueMaxDynamicRequirement.TogetherCardCategory);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.CheckLevelValue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetCheckLevelValue(contextRequirement4.RandomValueMaxDynamicRequirement.CheckLevelValue);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetRule(contextRequirement4.RandomValueMaxDynamicRequirement.Rule);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Value != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetValue(contextRequirement4.RandomValueMaxDynamicRequirement.Value);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetNumberOfItemsRule(contextRequirement4.RandomValueMaxDynamicRequirement.NumberOfItemsRule);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.NumberOfItemsValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetNumberOfItemsValue(contextRequirement4.RandomValueMaxDynamicRequirement.NumberOfItemsValue);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.MinutesValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetMinutesValue(contextRequirement4.RandomValueMaxDynamicRequirement.MinutesValue);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetTimeOfDayMinimum(contextRequirement4.RandomValueMaxDynamicRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetTimeOfDayMaximum(contextRequirement4.RandomValueMaxDynamicRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetMemoryType(contextRequirement4.RandomValueMaxDynamicRequirement.MemoryType);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Interval != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetInterval(contextRequirement4.RandomValueMaxDynamicRequirement.Interval);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.CheckInside)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetCheckInside(contextRequirement4.RandomValueMaxDynamicRequirement.CheckInside);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemTag(contextRequirement4.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.CatalogueItem != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetCatalogueItem(contextRequirement4.RandomValueMaxDynamicRequirement.CatalogueItem);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.CatalogueItemTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetCatalogueItemTag(contextRequirement4.RandomValueMaxDynamicRequirement.CatalogueItemTag);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkin(contextRequirement4.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.ItemSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetItemSkin(contextRequirement4.RandomValueMaxDynamicRequirement.ItemSkin);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkinProperty(contextRequirement4.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.SkinPropertyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetSkinPropertyTag(contextRequirement4.RandomValueMaxDynamicRequirement.SkinPropertyTag);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Price != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetPrice(contextRequirement4.RandomValueMaxDynamicRequirement.Price);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Equipment != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetEquipment(contextRequirement4.RandomValueMaxDynamicRequirement.Equipment);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.EquipmentTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetEquipmentTag(contextRequirement4.RandomValueMaxDynamicRequirement.EquipmentTag);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.NewspaperArticle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetNewspaperArticle(contextRequirement4.RandomValueMaxDynamicRequirement.NewspaperArticle);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetNumberOfIssuesSinceLastPublished(contextRequirement4.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetTimePeriodSinceInMinutes(contextRequirement4.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetOnlyCheckActiveOccupations(contextRequirement4.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.KnownInformation != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetKnownInformation(contextRequirement4.RandomValueMaxDynamicRequirement.KnownInformation);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Letter != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetLetter(contextRequirement4.RandomValueMaxDynamicRequirement.Letter);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetSocialActivityCharacterState(contextRequirement4.RandomValueMaxDynamicRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetSocialClusterCharacterStatus(contextRequirement4.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetSocialClusterStatus(contextRequirement4.RandomValueMaxDynamicRequirement.SocialClusterStatus);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Secret != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetSecret(contextRequirement4.RandomValueMaxDynamicRequirement.Secret);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.StatusEffect != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetStatusEffect(contextRequirement4.RandomValueMaxDynamicRequirement.StatusEffect);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetOutcomeType(contextRequirement4.RandomValueMaxDynamicRequirement.OutcomeType);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetItemTarget(contextRequirement4.RandomValueMaxDynamicRequirement.ItemTarget);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Goal != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetGoal(contextRequirement4.RandomValueMaxDynamicRequirement.Goal);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetCheckForAnyCharacterInHousehold(contextRequirement4.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Score != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetScore(contextRequirement4.RandomValueMaxDynamicRequirement.Score);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.MaximumScoreValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetMaximumScoreValue(contextRequirement4.RandomValueMaxDynamicRequirement.MaximumScoreValue);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.CharacterRequirement != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetCharacterRequirement(contextRequirement4.RandomValueMaxDynamicRequirement.CharacterRequirement);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.ModelType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetModelType(contextRequirement4.RandomValueMaxDynamicRequirement.ModelType);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.LocatorTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetLocatorTag(contextRequirement4.RandomValueMaxDynamicRequirement.LocatorTag);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.LifeStage != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetLifeStage(contextRequirement4.RandomValueMaxDynamicRequirement.LifeStage);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.EmotionToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetEmotionToIgnore(contextRequirement4.RandomValueMaxDynamicRequirement.EmotionToIgnore);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetDays(contextRequirement4.RandomValueMaxDynamicRequirement.Days);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetSuccessRateBaseLevel(contextRequirement4.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetCharacterConversationRole(contextRequirement4.RandomValueMaxDynamicRequirement.CharacterConversationRole);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.ConversationTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetConversationTag(contextRequirement4.RandomValueMaxDynamicRequirement.ConversationTag);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetCheckOnlyIdleCharacters(contextRequirement4.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.MustBeDifferentActions)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetMustBeDifferentActions(contextRequirement4.RandomValueMaxDynamicRequirement.MustBeDifferentActions);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetMultipleRequirementConditionType(contextRequirement4.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetRandomValueMinIsDynamic(contextRequirement4.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetRandomValueMaxIsDynamic(contextRequirement4.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.RandomValueMin != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetRandomValueMin(contextRequirement4.RandomValueMaxDynamicRequirement.RandomValueMin);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.RandomValueMax != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetRandomValueMax(contextRequirement4.RandomValueMaxDynamicRequirement.RandomValueMax);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.RandomValueWeighted)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetRandomValueWeighted(contextRequirement4.RandomValueMaxDynamicRequirement.RandomValueWeighted);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.RoundToInt)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetRoundToInt(contextRequirement4.RandomValueMaxDynamicRequirement.RoundToInt);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetTogetherCardMustSucceed(contextRequirement4.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.SpecialLot != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetSpecialLot(contextRequirement4.RandomValueMaxDynamicRequirement.SpecialLot);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Gender != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetGender(contextRequirement4.RandomValueMaxDynamicRequirement.Gender);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.CommunityBundle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetCommunityBundle(contextRequirement4.RandomValueMaxDynamicRequirement.CommunityBundle);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetStorytellerBool(contextRequirement4.RandomValueMaxDynamicRequirement.StorytellerBool);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.Level != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetLevel(contextRequirement4.RandomValueMaxDynamicRequirement.Level);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.DoNotUseForTargetting)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetDoNotUseForTargetting(contextRequirement4.RandomValueMaxDynamicRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.TownAutonomyRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetTownAutonomyRule(contextRequirement4.RandomValueMaxDynamicRequirement.TownAutonomyRule);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetTownAutonomyDestinationState(contextRequirement4.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.LotItemLayer != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetLotItemLayer(contextRequirement4.RandomValueMaxDynamicRequirement.LotItemLayer);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.FastTravelMethod != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetFastTravelMethod(contextRequirement4.RandomValueMaxDynamicRequirement.FastTravelMethod);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.ItemFinderRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetItemFinderRule(contextRequirement4.RandomValueMaxDynamicRequirement.ItemFinderRule);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.ItemSlotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetItemSlotType(contextRequirement4.RandomValueMaxDynamicRequirement.ItemSlotType);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetAllSlotMustBeAvailable(contextRequirement4.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.CharacterGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetCharacterGUID(contextRequirement4.RandomValueMaxDynamicRequirement.CharacterGUID);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.MustBeTrue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetMustBeTrue(contextRequirement4.RandomValueMaxDynamicRequirement.MustBeTrue);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetItemSpawnerGroup(contextRequirement4.RandomValueMaxDynamicRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.FromCollection != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetFromCollection(contextRequirement4.RandomValueMaxDynamicRequirement.FromCollection);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.DistanceFromLot != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetDistanceFromLot(contextRequirement4.RandomValueMaxDynamicRequirement.DistanceFromLot);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.WithCurrentGroup)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetWithCurrentGroup(contextRequirement4.RandomValueMaxDynamicRequirement.WithCurrentGroup);
					}
					if (contextRequirement4.RandomValueMaxDynamicRequirement.WithAnyCharacter)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).RandomValueMaxDynamicRequirement.SetWithAnyCharacter(contextRequirement4.RandomValueMaxDynamicRequirement.WithAnyCharacter);
					}
				}
				if (contextRequirement4.RandomValueWeighted)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetRandomValueWeighted(contextRequirement4.RandomValueWeighted);
				}
				if (contextRequirement4.RoundToInt)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetRoundToInt(contextRequirement4.RoundToInt);
				}
				if (contextRequirement4.TogetherCardMustSucceed)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetTogetherCardMustSucceed(contextRequirement4.TogetherCardMustSucceed);
				}
				if (contextRequirement4.SpecialLot != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetSpecialLot(contextRequirement4.SpecialLot);
				}
				if (contextRequirement4.Gender != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetGender(contextRequirement4.Gender);
				}
				if (contextRequirement4.AutonomyTags != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).AutonomyTags_SetArraySize(contextRequirement4.AutonomyTags.Length);
					for (int num16 = 0; num16 < contextRequirement4.AutonomyTags.Length; num16++)
					{
						UlongAndGuid ulongAndGuid14 = contextRequirement4.AutonomyTags[num16];
						ulong gUID21 = ulongAndGuid14.GUID;
						if (ulongAndGuid14.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).AutonomyTags_GetArrayElement(num16, gUID21)
								.SetGUID(ulongAndGuid14.GUID);
						}
						if (ulongAndGuid14.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).AutonomyTags_GetArrayElement(num16, gUID21)
								.SetValue(ulongAndGuid14.Value);
						}
					}
				}
				if (contextRequirement4.CommunityBundle != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetCommunityBundle(contextRequirement4.CommunityBundle);
				}
				if (contextRequirement4.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetStorytellerBool(contextRequirement4.StorytellerBool);
				}
				if (contextRequirement4.Level != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetLevel(contextRequirement4.Level);
				}
				if (contextRequirement4.DoNotUseForTargetting)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetDoNotUseForTargetting(contextRequirement4.DoNotUseForTargetting);
				}
				if (contextRequirement4.TownAutonomyRule != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetTownAutonomyRule(contextRequirement4.TownAutonomyRule);
				}
				if (contextRequirement4.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetTownAutonomyDestinationState(contextRequirement4.TownAutonomyDestinationState);
				}
				if (contextRequirement4.LotItemLayer != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetLotItemLayer(contextRequirement4.LotItemLayer);
				}
				if (contextRequirement4.FastTravelMethod != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetFastTravelMethod(contextRequirement4.FastTravelMethod);
				}
				if (contextRequirement4.ItemFinderRule != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetItemFinderRule(contextRequirement4.ItemFinderRule);
				}
				if (contextRequirement4.ItemSlotType != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetItemSlotType(contextRequirement4.ItemSlotType);
				}
				if (contextRequirement4.AllSlotMustBeAvailable)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetAllSlotMustBeAvailable(contextRequirement4.AllSlotMustBeAvailable);
				}
				if (contextRequirement4.CharacterGUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetCharacterGUID(contextRequirement4.CharacterGUID);
				}
				if (contextRequirement4.MustBeTrue)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetMustBeTrue(contextRequirement4.MustBeTrue);
				}
				if (contextRequirement4.ItemSpawnerGroup != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetItemSpawnerGroup(contextRequirement4.ItemSpawnerGroup);
				}
				if (contextRequirement4.FromCollection != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetFromCollection(contextRequirement4.FromCollection);
				}
				if (contextRequirement4.DistanceFromLot != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetDistanceFromLot(contextRequirement4.DistanceFromLot);
				}
				if (contextRequirement4.WithCurrentGroup)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetWithCurrentGroup(contextRequirement4.WithCurrentGroup);
				}
				if (contextRequirement4.WithAnyCharacter)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Requirements_GetArrayElement(num7, gUID12).SetWithAnyCharacter(contextRequirement4.WithAnyCharacter);
				}
			}
		}
		if (item.MinimumDurationInMinutes != 0f)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetMinimumDurationInMinutes(item.MinimumDurationInMinutes);
		}
		if (item.AudioContainerSkinTag != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetAudioContainerSkinTag(item.AudioContainerSkinTag);
		}
		if (item.HasConversation)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetHasConversation(item.HasConversation);
		}
		if (item.CarryingCharacterItemType != CarryingCharacterItemType.None)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetCarryingCharacterItemType(item.CarryingCharacterItemType);
		}
		if (item.OnCharacterBeingRestrictedToItem)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetOnCharacterBeingRestrictedToItem(item.OnCharacterBeingRestrictedToItem);
		}
		if (item.ItemFinderRule != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetItemFinderRule(item.ItemFinderRule);
		}
		if (item.SittingItemFinderRule != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetSittingItemFinderRule(item.SittingItemFinderRule);
		}
		if (item.SitOnConnectedSitting)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetSitOnConnectedSitting(item.SitOnConnectedSitting);
		}
		if (item.RequiredSlotType != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetRequiredSlotType(item.RequiredSlotType);
		}
		if (item.MinimumAvailableSlotsRequired != 0)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetMinimumAvailableSlotsRequired(item.MinimumAvailableSlotsRequired);
		}
		if (item.AllSlotsMustBeAvailable)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetAllSlotsMustBeAvailable(item.AllSlotsMustBeAvailable);
		}
		if (item.OnItemFinderNotFound != OnItemFinderNotFound.CancelInteraction)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetOnItemFinderNotFound(item.OnItemFinderNotFound);
		}
		if (item.OverrideActionWhenItemNotFound != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetOverrideActionWhenItemNotFound(item.OverrideActionWhenItemNotFound);
		}
		if (item.IgnoreLocatorAndSlotRules)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetIgnoreLocatorAndSlotRules(item.IgnoreLocatorAndSlotRules);
		}
		if (item.ItemLocatorToLocomotionTo != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetItemLocatorToLocomotionTo(item.ItemLocatorToLocomotionTo);
		}
		if (item.ExtraItemLocatorToLocomotionTo != null)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).ExtraItemLocatorToLocomotionTo_SetArraySize(item.ExtraItemLocatorToLocomotionTo.Length);
			for (int num17 = 0; num17 < item.ExtraItemLocatorToLocomotionTo.Length; num17++)
			{
				UlongAndGuid ulongAndGuid15 = item.ExtraItemLocatorToLocomotionTo[num17];
				ulong gUID22 = ulongAndGuid15.GUID;
				if (ulongAndGuid15.GUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).ExtraItemLocatorToLocomotionTo_GetArrayElement(num17, gUID22).SetGUID(ulongAndGuid15.GUID);
				}
				if (ulongAndGuid15.Value != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).ExtraItemLocatorToLocomotionTo_GetArrayElement(num17, gUID22).SetValue(ulongAndGuid15.Value);
				}
			}
		}
		if (item.OverrideDistanceForPathFindingToItem)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetOverrideDistanceForPathFindingToItem(item.OverrideDistanceForPathFindingToItem);
		}
		if (item.DistanceForPathfindingToItem != 0f)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetDistanceForPathfindingToItem(item.DistanceForPathfindingToItem);
		}
		if (item.CircleAngle != 0f)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetCircleAngle(item.CircleAngle);
		}
		if (item.HasLocomotion)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetHasLocomotion(item.HasLocomotion);
		}
		if (item.OnLocomotionPathFailure != OnLocomotionPathFailure.CancelInteraction)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetOnLocomotionPathFailure(item.OnLocomotionPathFailure);
		}
		if (item.CanUseOtherItemThenTheOneTargetted)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetCanUseOtherItemThenTheOneTargetted(item.CanUseOtherItemThenTheOneTargetted);
		}
		if (item.TagsToIgnoreLocatorRaycast != null)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).TagsToIgnoreLocatorRaycast_SetArraySize(item.TagsToIgnoreLocatorRaycast.Length);
			for (int num18 = 0; num18 < item.TagsToIgnoreLocatorRaycast.Length; num18++)
			{
				UlongAndGuid ulongAndGuid16 = item.TagsToIgnoreLocatorRaycast[num18];
				ulong gUID23 = ulongAndGuid16.GUID;
				if (ulongAndGuid16.GUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).TagsToIgnoreLocatorRaycast_GetArrayElement(num18, gUID23).SetGUID(ulongAndGuid16.GUID);
				}
				if (ulongAndGuid16.Value != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).TagsToIgnoreLocatorRaycast_GetArrayElement(num18, gUID23).SetValue(ulongAndGuid16.Value);
				}
			}
		}
		if (item.ItemLocatorToMoveTo != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetItemLocatorToMoveTo(item.ItemLocatorToMoveTo);
		}
		if (item.ItemLocatorToMoveToMoveSpeed != 0f)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetItemLocatorToMoveToMoveSpeed(item.ItemLocatorToMoveToMoveSpeed);
		}
		if (item.ItemLocatorToMoveToUseUsedItem)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetItemLocatorToMoveToUseUsedItem(item.ItemLocatorToMoveToUseUsedItem);
		}
		if (item.ItemLocatorToMoveToOffset != 0f)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetItemLocatorToMoveToOffset(item.ItemLocatorToMoveToOffset);
		}
		if (item.Outcomes != null)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_SetArraySize(item.Outcomes.Length);
			for (int num19 = 0; num19 < item.Outcomes.Length; num19++)
			{
				Outcome outcome = item.Outcomes[num19];
				ulong gUID24 = outcome.GUID;
				if (outcome.GUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetGUID(outcome.GUID);
				}
				if (outcome.Type != OutcomeType.None)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetType(outcome.Type);
				}
				if (outcome.Timing != ActionTiming.Start)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetTiming(outcome.Timing);
				}
				if (outcome.Skill != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSkill(outcome.Skill);
				}
				if (outcome.SkillLevelToSet != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSkillLevelToSet(outcome.SkillLevelToSet);
				}
				if (outcome.SkillExperienceGained != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSkillExperienceGained(outcome.SkillExperienceGained);
				}
				if (outcome.AmongSkillsAlreadyPractised)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetAmongSkillsAlreadyPractised(outcome.AmongSkillsAlreadyPractised);
				}
				if (outcome.AmongSkillsUsefulForOccupation)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetAmongSkillsUsefulForOccupation(outcome.AmongSkillsUsefulForOccupation);
				}
				if (outcome.AmongSkillsWorkedOnToday)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetAmongSkillsWorkedOnToday(outcome.AmongSkillsWorkedOnToday);
				}
				if (outcome.PreventSkillLevelUp)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetPreventSkillLevelUp(outcome.PreventSkillLevelUp);
				}
				if (outcome.MessageToCall != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetMessageToCall(outcome.MessageToCall);
				}
				if (outcome.CheatToCall != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCheatToCall(outcome.CheatToCall);
				}
				if (outcome.LabelToAffect != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetLabelToAffect(outcome.LabelToAffect);
				}
				if (outcome.LabelToImprove != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetLabelToImprove(outcome.LabelToImprove);
				}
				if (outcome.InformationToGet != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetInformationToGet(outcome.InformationToGet);
				}
				if (outcome.Occupation != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetOccupation(outcome.Occupation);
				}
				if (outcome.TargetsSpecificCharacter)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetTargetsSpecificCharacter(outcome.TargetsSpecificCharacter);
				}
				if (outcome.CharacterIndex != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCharacterIndex(outcome.CharacterIndex);
				}
				if (outcome.BillableElement != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetBillableElement(outcome.BillableElement);
				}
				if (outcome.UsageAmount != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetUsageAmount(outcome.UsageAmount);
				}
				if (outcome.MoneyAmount != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetMoneyAmount(outcome.MoneyAmount);
				}
				if (outcome.MoneyAmounts != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).MoneyAmounts_SetArraySize(outcome.MoneyAmounts.Length);
					for (int num20 = 0; num20 < outcome.MoneyAmounts.Length; num20++)
					{
						IntAndGuid intAndGuid = outcome.MoneyAmounts[num20];
						ulong gUID25 = intAndGuid.GUID;
						if (intAndGuid.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).MoneyAmounts_GetArrayElement(num20, gUID25)
								.SetGUID(intAndGuid.GUID);
						}
						if (intAndGuid.Value != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).MoneyAmounts_GetArrayElement(num20, gUID25)
								.SetValue(intAndGuid.Value);
						}
					}
				}
				if (outcome.MoneyOdds != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).MoneyOdds_SetArraySize(outcome.MoneyOdds.Length);
					for (int num21 = 0; num21 < outcome.MoneyOdds.Length; num21++)
					{
						IntAndGuid intAndGuid2 = outcome.MoneyOdds[num21];
						ulong gUID26 = intAndGuid2.GUID;
						if (intAndGuid2.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).MoneyOdds_GetArrayElement(num21, gUID26)
								.SetGUID(intAndGuid2.GUID);
						}
						if (intAndGuid2.Value != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).MoneyOdds_GetArrayElement(num21, gUID26)
								.SetValue(intAndGuid2.Value);
						}
					}
				}
				if (outcome.SkinMoneyProperty != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSkinMoneyProperty(outcome.SkinMoneyProperty);
				}
				if (outcome.StanceChangeValue != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetStanceChangeValue(outcome.StanceChangeValue);
				}
				if (outcome.OutcomesSuccess != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_SetArraySize(outcome.OutcomesSuccess.Length);
					for (int num22 = 0; num22 < outcome.OutcomesSuccess.Length; num22++)
					{
						Outcome outcome2 = outcome.OutcomesSuccess[num22];
						ulong gUID27 = outcome2.GUID;
						if (outcome2.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetGUID(outcome2.GUID);
						}
						if (outcome2.Type != OutcomeType.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetType(outcome2.Type);
						}
						if (outcome2.Timing != ActionTiming.Start)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetTiming(outcome2.Timing);
						}
						if (outcome2.Skill != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSkill(outcome2.Skill);
						}
						if (outcome2.SkillLevelToSet != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSkillLevelToSet(outcome2.SkillLevelToSet);
						}
						if (outcome2.SkillExperienceGained != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSkillExperienceGained(outcome2.SkillExperienceGained);
						}
						if (outcome2.AmongSkillsAlreadyPractised)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetAmongSkillsAlreadyPractised(outcome2.AmongSkillsAlreadyPractised);
						}
						if (outcome2.AmongSkillsUsefulForOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetAmongSkillsUsefulForOccupation(outcome2.AmongSkillsUsefulForOccupation);
						}
						if (outcome2.AmongSkillsWorkedOnToday)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetAmongSkillsWorkedOnToday(outcome2.AmongSkillsWorkedOnToday);
						}
						if (outcome2.PreventSkillLevelUp)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetPreventSkillLevelUp(outcome2.PreventSkillLevelUp);
						}
						if (outcome2.MessageToCall != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetMessageToCall(outcome2.MessageToCall);
						}
						if (outcome2.CheatToCall != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCheatToCall(outcome2.CheatToCall);
						}
						if (outcome2.LabelToAffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetLabelToAffect(outcome2.LabelToAffect);
						}
						if (outcome2.LabelToImprove != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetLabelToImprove(outcome2.LabelToImprove);
						}
						if (outcome2.InformationToGet != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetInformationToGet(outcome2.InformationToGet);
						}
						if (outcome2.Occupation != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetOccupation(outcome2.Occupation);
						}
						if (outcome2.TargetsSpecificCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetTargetsSpecificCharacter(outcome2.TargetsSpecificCharacter);
						}
						if (outcome2.CharacterIndex != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCharacterIndex(outcome2.CharacterIndex);
						}
						if (outcome2.BillableElement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetBillableElement(outcome2.BillableElement);
						}
						if (outcome2.UsageAmount != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetUsageAmount(outcome2.UsageAmount);
						}
						if (outcome2.MoneyAmount != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetMoneyAmount(outcome2.MoneyAmount);
						}
						if (outcome2.SkinMoneyProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSkinMoneyProperty(outcome2.SkinMoneyProperty);
						}
						if (outcome2.StanceChangeValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetStanceChangeValue(outcome2.StanceChangeValue);
						}
						if (outcome2.UsesStaticSuccessRate)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetUsesStaticSuccessRate(outcome2.UsesStaticSuccessRate);
						}
						if (outcome2.IgnoreGlobalModifiers)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetIgnoreGlobalModifiers(outcome2.IgnoreGlobalModifiers);
						}
						if (outcome2.SuccessRateBaseLevel != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSuccessRateBaseLevel(outcome2.SuccessRateBaseLevel);
						}
						if (outcome2.SuccessRate != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSuccessRate(outcome2.SuccessRate);
						}
						if (outcome2.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetRandomSeedType(outcome2.RandomSeedType);
						}
						if (outcome2.InteractionSkinGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetInteractionSkinGUID(outcome2.InteractionSkinGUID);
						}
						if (outcome2.Notification != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetNotification(outcome2.Notification);
						}
						if (outcome2.IgnoreNonHouseholdCharacters)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetIgnoreNonHouseholdCharacters(outcome2.IgnoreNonHouseholdCharacters);
						}
						if (outcome2.NotificationNoMoreSkins != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetNotificationNoMoreSkins(outcome2.NotificationNoMoreSkins);
						}
						if (outcome2.NotificationAlreadyKnown != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetNotificationAlreadyKnown(outcome2.NotificationAlreadyKnown);
						}
						if (outcome2.PrefabGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetPrefabGUID(outcome2.PrefabGUID);
						}
						if (outcome2.CatalogueItemGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCatalogueItemGUID(outcome2.CatalogueItemGUID);
						}
						if (outcome2.DoNotAttemptToAddDataItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetDoNotAttemptToAddDataItem(outcome2.DoNotAttemptToAddDataItem);
						}
						if (outcome2.ShowNotification)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetShowNotification(outcome2.ShowNotification);
						}
						if (outcome2.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCatalogueItemSkinnedByTag(outcome2.CatalogueItemSkinnedByTag);
						}
						if (outcome2.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome2.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome2.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCatalogueItemSkinnedByTagStepState(outcome2.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome2.CatalogueItemFurtherSkinned)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCatalogueItemFurtherSkinned(outcome2.CatalogueItemFurtherSkinned);
						}
						if (outcome2.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome2.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome2.CatalogueItemTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCatalogueItemTag(outcome2.CatalogueItemTag);
						}
						if (outcome2.CopyItemStates)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCopyItemStates(outcome2.CopyItemStates);
						}
						if (outcome2.WholeNumberOnly)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetWholeNumberOnly(outcome2.WholeNumberOnly);
						}
						if (outcome2.CollectibleElement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCollectibleElement(outcome2.CollectibleElement);
						}
						if (outcome2.ItemLocatorTagGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetItemLocatorTagGUID(outcome2.ItemLocatorTagGUID);
						}
						if (outcome2.Want != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetWant(outcome2.Want);
						}
						if (outcome2.WantIgnoresLimit)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetWantIgnoresLimit(outcome2.WantIgnoresLimit);
						}
						if (outcome2.IsGenericEmotion)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetIsGenericEmotion(outcome2.IsGenericEmotion);
						}
						if (outcome2.Emotion != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetEmotion(outcome2.Emotion);
						}
						if (outcome2.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetExperienceToLevelUpPercentage(outcome2.ExperienceToLevelUpPercentage);
						}
						if (outcome2.IsSkillRangeValues)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetIsSkillRangeValues(outcome2.IsSkillRangeValues);
						}
						if (outcome2.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSkillLevelRule(outcome2.SkillLevelRule);
						}
						if (outcome2.SkillLevelValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSkillLevelValue(outcome2.SkillLevelValue);
						}
						if (outcome2.StartSkillLevelValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetStartSkillLevelValue(outcome2.StartSkillLevelValue);
						}
						if (outcome2.EndSkillLevelValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetEndSkillLevelValue(outcome2.EndSkillLevelValue);
						}
						if (outcome2.EmotionType != EmotionsInControl.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetEmotionType(outcome2.EmotionType);
						}
						if (outcome2.ConsumeEmotionHasRules)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetConsumeEmotionHasRules(outcome2.ConsumeEmotionHasRules);
						}
						if (outcome2.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetConsumeEmotionRule(outcome2.ConsumeEmotionRule);
						}
						if (outcome2.ConsumeEmotionRuleValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetConsumeEmotionRuleValue(outcome2.ConsumeEmotionRuleValue);
						}
						if (outcome2.Secret != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSecret(outcome2.Secret);
						}
						if (outcome2.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetAffectedOccupation(outcome2.AffectedOccupation);
						}
						if (outcome2.Company != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCompany(outcome2.Company);
						}
						if (outcome2.Unlockable != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetUnlockable(outcome2.Unlockable);
						}
						if (outcome2.NumberOfVacationDays != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetNumberOfVacationDays(outcome2.NumberOfVacationDays);
						}
						if (outcome2.StayInCurrentInteraction)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetStayInCurrentInteraction(outcome2.StayInCurrentInteraction);
						}
						if (outcome2.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetItemTarget(outcome2.ItemTarget);
						}
						if (outcome2.GiveMoney)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetGiveMoney(outcome2.GiveMoney);
						}
						if (outcome2.BodyLocatorGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetBodyLocatorGUID(outcome2.BodyLocatorGUID);
						}
						if (outcome2.MakeTakenItemCreatedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetMakeTakenItemCreatedItem(outcome2.MakeTakenItemCreatedItem);
						}
						if (outcome2.InjectSkinFromItemIntoInteraction)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetInjectSkinFromItemIntoInteraction(outcome2.InjectSkinFromItemIntoInteraction);
						}
						if (outcome2.MakeItemPlacedOnClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetMakeItemPlacedOnClickedItem(outcome2.MakeItemPlacedOnClickedItem);
						}
						if (outcome2.InjectSkinnedSkin)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetInjectSkinnedSkin(outcome2.InjectSkinnedSkin);
						}
						if (outcome2.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSkinPropertyTagToGrabSkinFrom(outcome2.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome2.Duration != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetDuration(outcome2.Duration);
						}
						if (outcome2.PullCovers)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetPullCovers(outcome2.PullCovers);
						}
						if (outcome2.RemoveFromDeformation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetRemoveFromDeformation(outcome2.RemoveFromDeformation);
						}
						if (outcome2.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetItemDirtinessLogic(outcome2.ItemDirtinessLogic);
						}
						if (outcome2.SkinToInject != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSkinToInject(outcome2.SkinToInject);
						}
						if (outcome2.ItemSkinType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetItemSkinType(outcome2.ItemSkinType);
						}
						if (outcome2.SkinSkillRequirementProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSkinSkillRequirementProperty(outcome2.SkinSkillRequirementProperty);
						}
						if (outcome2.AudioContainerSkinTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetAudioContainerSkinTag(outcome2.AudioContainerSkinTag);
						}
						if (outcome2.Equipment != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetEquipment(outcome2.Equipment);
						}
						if (outcome2.NeedToAffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetNeedToAffect(outcome2.NeedToAffect);
						}
						if (outcome2.StatusEffectGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetStatusEffectGUID(outcome2.StatusEffectGUID);
						}
						if (outcome2.StatusEffectHasOverrideDuration)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetStatusEffectHasOverrideDuration(outcome2.StatusEffectHasOverrideDuration);
						}
						if (outcome2.StatusEffectOverrideDuration != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetStatusEffectOverrideDuration(outcome2.StatusEffectOverrideDuration);
						}
						if (outcome2.ShowStatusEffectAdded)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetShowStatusEffectAdded(outcome2.ShowStatusEffectAdded);
						}
						if (outcome2.PersonalityExperienceGained != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetPersonalityExperienceGained(outcome2.PersonalityExperienceGained);
						}
						if (outcome2.BasedOnVariable)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetBasedOnVariable(outcome2.BasedOnVariable);
						}
						if (outcome2.Multiplier != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetMultiplier(outcome2.Multiplier);
						}
						if (outcome2.NeedDecayValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetNeedDecayValue(outcome2.NeedDecayValue);
						}
						if (outcome2.NeedReliefValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetNeedReliefValue(outcome2.NeedReliefValue);
						}
						if (outcome2.NeedValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetNeedValue(outcome2.NeedValue);
						}
						if (outcome2.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSkillPercentageValueToLevelUp(outcome2.SkillPercentageValueToLevelUp);
						}
						if (outcome2.FloatingTextProfile != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetFloatingTextProfile(outcome2.FloatingTextProfile);
						}
						if (outcome2.FloatingTextTranslationKey != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetFloatingTextTranslationKey(outcome2.FloatingTextTranslationKey);
						}
						if (outcome2.NumberOfPoints != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetNumberOfPoints(outcome2.NumberOfPoints);
						}
						if (outcome2.Domain != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetDomain(outcome2.Domain);
						}
						if (outcome2.Increment != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetIncrement(outcome2.Increment);
						}
						if (outcome2.UnlockableValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetUnlockableValue(outcome2.UnlockableValue);
						}
						if (outcome2.MakeTargetMainCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetMakeTargetMainCharacter(outcome2.MakeTargetMainCharacter);
						}
						if (outcome2.IgnoringSelf)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetIgnoringSelf(outcome2.IgnoringSelf);
						}
						if (outcome2.MinutesValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetMinutesValue(outcome2.MinutesValue);
						}
						if (outcome2.AngleOffset != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetAngleOffset(outcome2.AngleOffset);
						}
						if (outcome2.SpecialLot != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSpecialLot(outcome2.SpecialLot);
						}
						if (outcome2.ScrollingEnvironmentSquence != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetScrollingEnvironmentSquence(outcome2.ScrollingEnvironmentSquence);
						}
						if (outcome2.AchievementToTrigger != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetAchievementToTrigger(outcome2.AchievementToTrigger);
						}
						if (outcome2.Name != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetName(outcome2.Name);
						}
						if (outcome2.NormalizedPosition != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetNormalizedPosition(outcome2.NormalizedPosition);
						}
						if (outcome2.Storyboard != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetStoryboard(outcome2.Storyboard);
						}
						if (outcome2.OutfitType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetOutfitType(outcome2.OutfitType);
						}
						if (outcome2.SpecificOutfit != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetSpecificOutfit(outcome2.SpecificOutfit);
						}
						if (outcome2.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetLimitedCharacterCreatorAccess(outcome2.LimitedCharacterCreatorAccess);
						}
						if (outcome2.Value != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetValue(outcome2.Value);
						}
						if (outcome2.CalendarEvent != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCalendarEvent(outcome2.CalendarEvent);
						}
						if (outcome2.Goal != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetGoal(outcome2.Goal);
						}
						if (outcome2.Letter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetLetter(outcome2.Letter);
						}
						if (outcome2.Aura != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetAura(outcome2.Aura);
						}
						if (outcome2.AlsoUpdateInteraction)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetAlsoUpdateInteraction(outcome2.AlsoUpdateInteraction);
						}
						if (outcome2.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetItemPlacementSlotsTypeGUID(outcome2.ItemPlacementSlotsTypeGUID);
						}
						if (outcome2.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome2.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome2.PageToOpen != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetPageToOpen(outcome2.PageToOpen);
						}
						if (outcome2.AudioContainer != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetAudioContainer(outcome2.AudioContainer);
						}
						if (outcome2.TownAutonomyRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetTownAutonomyRule(outcome2.TownAutonomyRule);
						}
						if (outcome2.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetNotificationOnUserSelectedCharacter(outcome2.NotificationOnUserSelectedCharacter);
						}
						if (outcome2.DropOnFloor)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetDropOnFloor(outcome2.DropOnFloor);
						}
						if (outcome2.FastTravelMethod != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetFastTravelMethod(outcome2.FastTravelMethod);
						}
						if (outcome2.LotTypeToZoom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetLotTypeToZoom(outcome2.LotTypeToZoom);
						}
						if (outcome2.CompanyLotToZoom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCompanyLotToZoom(outcome2.CompanyLotToZoom);
						}
						if (outcome2.LotGUIDToZoom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetLotGUIDToZoom(outcome2.LotGUIDToZoom);
						}
						if (outcome2.CameraShakeProfile != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesSuccess_GetArrayElement(num22, gUID27)
								.SetCameraShakeProfile(outcome2.CameraShakeProfile);
						}
					}
				}
				if (outcome.OutcomesFailure != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_SetArraySize(outcome.OutcomesFailure.Length);
					for (int num23 = 0; num23 < outcome.OutcomesFailure.Length; num23++)
					{
						Outcome outcome3 = outcome.OutcomesFailure[num23];
						ulong gUID28 = outcome3.GUID;
						if (outcome3.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetGUID(outcome3.GUID);
						}
						if (outcome3.Type != OutcomeType.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetType(outcome3.Type);
						}
						if (outcome3.Timing != ActionTiming.Start)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetTiming(outcome3.Timing);
						}
						if (outcome3.Skill != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSkill(outcome3.Skill);
						}
						if (outcome3.SkillLevelToSet != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSkillLevelToSet(outcome3.SkillLevelToSet);
						}
						if (outcome3.SkillExperienceGained != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSkillExperienceGained(outcome3.SkillExperienceGained);
						}
						if (outcome3.AmongSkillsAlreadyPractised)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetAmongSkillsAlreadyPractised(outcome3.AmongSkillsAlreadyPractised);
						}
						if (outcome3.AmongSkillsUsefulForOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetAmongSkillsUsefulForOccupation(outcome3.AmongSkillsUsefulForOccupation);
						}
						if (outcome3.AmongSkillsWorkedOnToday)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetAmongSkillsWorkedOnToday(outcome3.AmongSkillsWorkedOnToday);
						}
						if (outcome3.PreventSkillLevelUp)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetPreventSkillLevelUp(outcome3.PreventSkillLevelUp);
						}
						if (outcome3.MessageToCall != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetMessageToCall(outcome3.MessageToCall);
						}
						if (outcome3.CheatToCall != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCheatToCall(outcome3.CheatToCall);
						}
						if (outcome3.LabelToAffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetLabelToAffect(outcome3.LabelToAffect);
						}
						if (outcome3.LabelToImprove != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetLabelToImprove(outcome3.LabelToImprove);
						}
						if (outcome3.InformationToGet != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetInformationToGet(outcome3.InformationToGet);
						}
						if (outcome3.Occupation != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetOccupation(outcome3.Occupation);
						}
						if (outcome3.TargetsSpecificCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetTargetsSpecificCharacter(outcome3.TargetsSpecificCharacter);
						}
						if (outcome3.CharacterIndex != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCharacterIndex(outcome3.CharacterIndex);
						}
						if (outcome3.BillableElement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetBillableElement(outcome3.BillableElement);
						}
						if (outcome3.UsageAmount != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetUsageAmount(outcome3.UsageAmount);
						}
						if (outcome3.MoneyAmount != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetMoneyAmount(outcome3.MoneyAmount);
						}
						if (outcome3.SkinMoneyProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSkinMoneyProperty(outcome3.SkinMoneyProperty);
						}
						if (outcome3.StanceChangeValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetStanceChangeValue(outcome3.StanceChangeValue);
						}
						if (outcome3.UsesStaticSuccessRate)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetUsesStaticSuccessRate(outcome3.UsesStaticSuccessRate);
						}
						if (outcome3.IgnoreGlobalModifiers)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetIgnoreGlobalModifiers(outcome3.IgnoreGlobalModifiers);
						}
						if (outcome3.SuccessRateBaseLevel != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSuccessRateBaseLevel(outcome3.SuccessRateBaseLevel);
						}
						if (outcome3.SuccessRate != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSuccessRate(outcome3.SuccessRate);
						}
						if (outcome3.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetRandomSeedType(outcome3.RandomSeedType);
						}
						if (outcome3.InteractionSkinGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetInteractionSkinGUID(outcome3.InteractionSkinGUID);
						}
						if (outcome3.Notification != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetNotification(outcome3.Notification);
						}
						if (outcome3.IgnoreNonHouseholdCharacters)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetIgnoreNonHouseholdCharacters(outcome3.IgnoreNonHouseholdCharacters);
						}
						if (outcome3.NotificationNoMoreSkins != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetNotificationNoMoreSkins(outcome3.NotificationNoMoreSkins);
						}
						if (outcome3.NotificationAlreadyKnown != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetNotificationAlreadyKnown(outcome3.NotificationAlreadyKnown);
						}
						if (outcome3.PrefabGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetPrefabGUID(outcome3.PrefabGUID);
						}
						if (outcome3.CatalogueItemGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCatalogueItemGUID(outcome3.CatalogueItemGUID);
						}
						if (outcome3.DoNotAttemptToAddDataItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetDoNotAttemptToAddDataItem(outcome3.DoNotAttemptToAddDataItem);
						}
						if (outcome3.ShowNotification)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetShowNotification(outcome3.ShowNotification);
						}
						if (outcome3.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCatalogueItemSkinnedByTag(outcome3.CatalogueItemSkinnedByTag);
						}
						if (outcome3.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome3.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome3.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCatalogueItemSkinnedByTagStepState(outcome3.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome3.CatalogueItemFurtherSkinned)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCatalogueItemFurtherSkinned(outcome3.CatalogueItemFurtherSkinned);
						}
						if (outcome3.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome3.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome3.CatalogueItemTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCatalogueItemTag(outcome3.CatalogueItemTag);
						}
						if (outcome3.CopyItemStates)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCopyItemStates(outcome3.CopyItemStates);
						}
						if (outcome3.WholeNumberOnly)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetWholeNumberOnly(outcome3.WholeNumberOnly);
						}
						if (outcome3.CollectibleElement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCollectibleElement(outcome3.CollectibleElement);
						}
						if (outcome3.ItemLocatorTagGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetItemLocatorTagGUID(outcome3.ItemLocatorTagGUID);
						}
						if (outcome3.Want != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetWant(outcome3.Want);
						}
						if (outcome3.WantIgnoresLimit)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetWantIgnoresLimit(outcome3.WantIgnoresLimit);
						}
						if (outcome3.IsGenericEmotion)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetIsGenericEmotion(outcome3.IsGenericEmotion);
						}
						if (outcome3.Emotion != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetEmotion(outcome3.Emotion);
						}
						if (outcome3.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetExperienceToLevelUpPercentage(outcome3.ExperienceToLevelUpPercentage);
						}
						if (outcome3.IsSkillRangeValues)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetIsSkillRangeValues(outcome3.IsSkillRangeValues);
						}
						if (outcome3.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSkillLevelRule(outcome3.SkillLevelRule);
						}
						if (outcome3.SkillLevelValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSkillLevelValue(outcome3.SkillLevelValue);
						}
						if (outcome3.StartSkillLevelValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetStartSkillLevelValue(outcome3.StartSkillLevelValue);
						}
						if (outcome3.EndSkillLevelValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetEndSkillLevelValue(outcome3.EndSkillLevelValue);
						}
						if (outcome3.EmotionType != EmotionsInControl.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetEmotionType(outcome3.EmotionType);
						}
						if (outcome3.ConsumeEmotionHasRules)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetConsumeEmotionHasRules(outcome3.ConsumeEmotionHasRules);
						}
						if (outcome3.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetConsumeEmotionRule(outcome3.ConsumeEmotionRule);
						}
						if (outcome3.ConsumeEmotionRuleValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetConsumeEmotionRuleValue(outcome3.ConsumeEmotionRuleValue);
						}
						if (outcome3.Secret != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSecret(outcome3.Secret);
						}
						if (outcome3.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetAffectedOccupation(outcome3.AffectedOccupation);
						}
						if (outcome3.Company != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCompany(outcome3.Company);
						}
						if (outcome3.Unlockable != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetUnlockable(outcome3.Unlockable);
						}
						if (outcome3.NumberOfVacationDays != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetNumberOfVacationDays(outcome3.NumberOfVacationDays);
						}
						if (outcome3.StayInCurrentInteraction)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetStayInCurrentInteraction(outcome3.StayInCurrentInteraction);
						}
						if (outcome3.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetItemTarget(outcome3.ItemTarget);
						}
						if (outcome3.GiveMoney)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetGiveMoney(outcome3.GiveMoney);
						}
						if (outcome3.BodyLocatorGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetBodyLocatorGUID(outcome3.BodyLocatorGUID);
						}
						if (outcome3.MakeTakenItemCreatedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetMakeTakenItemCreatedItem(outcome3.MakeTakenItemCreatedItem);
						}
						if (outcome3.InjectSkinFromItemIntoInteraction)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetInjectSkinFromItemIntoInteraction(outcome3.InjectSkinFromItemIntoInteraction);
						}
						if (outcome3.MakeItemPlacedOnClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetMakeItemPlacedOnClickedItem(outcome3.MakeItemPlacedOnClickedItem);
						}
						if (outcome3.InjectSkinnedSkin)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetInjectSkinnedSkin(outcome3.InjectSkinnedSkin);
						}
						if (outcome3.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSkinPropertyTagToGrabSkinFrom(outcome3.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome3.Duration != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetDuration(outcome3.Duration);
						}
						if (outcome3.PullCovers)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetPullCovers(outcome3.PullCovers);
						}
						if (outcome3.RemoveFromDeformation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetRemoveFromDeformation(outcome3.RemoveFromDeformation);
						}
						if (outcome3.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetItemDirtinessLogic(outcome3.ItemDirtinessLogic);
						}
						if (outcome3.SkinToInject != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSkinToInject(outcome3.SkinToInject);
						}
						if (outcome3.ItemSkinType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetItemSkinType(outcome3.ItemSkinType);
						}
						if (outcome3.SkinSkillRequirementProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSkinSkillRequirementProperty(outcome3.SkinSkillRequirementProperty);
						}
						if (outcome3.AudioContainerSkinTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetAudioContainerSkinTag(outcome3.AudioContainerSkinTag);
						}
						if (outcome3.Equipment != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetEquipment(outcome3.Equipment);
						}
						if (outcome3.NeedToAffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetNeedToAffect(outcome3.NeedToAffect);
						}
						if (outcome3.StatusEffectGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetStatusEffectGUID(outcome3.StatusEffectGUID);
						}
						if (outcome3.StatusEffectHasOverrideDuration)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetStatusEffectHasOverrideDuration(outcome3.StatusEffectHasOverrideDuration);
						}
						if (outcome3.StatusEffectOverrideDuration != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetStatusEffectOverrideDuration(outcome3.StatusEffectOverrideDuration);
						}
						if (outcome3.ShowStatusEffectAdded)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetShowStatusEffectAdded(outcome3.ShowStatusEffectAdded);
						}
						if (outcome3.PersonalityExperienceGained != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetPersonalityExperienceGained(outcome3.PersonalityExperienceGained);
						}
						if (outcome3.BasedOnVariable)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetBasedOnVariable(outcome3.BasedOnVariable);
						}
						if (outcome3.Multiplier != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetMultiplier(outcome3.Multiplier);
						}
						if (outcome3.NeedDecayValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetNeedDecayValue(outcome3.NeedDecayValue);
						}
						if (outcome3.NeedReliefValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetNeedReliefValue(outcome3.NeedReliefValue);
						}
						if (outcome3.NeedValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetNeedValue(outcome3.NeedValue);
						}
						if (outcome3.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSkillPercentageValueToLevelUp(outcome3.SkillPercentageValueToLevelUp);
						}
						if (outcome3.FloatingTextProfile != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetFloatingTextProfile(outcome3.FloatingTextProfile);
						}
						if (outcome3.FloatingTextTranslationKey != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetFloatingTextTranslationKey(outcome3.FloatingTextTranslationKey);
						}
						if (outcome3.NumberOfPoints != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetNumberOfPoints(outcome3.NumberOfPoints);
						}
						if (outcome3.Domain != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetDomain(outcome3.Domain);
						}
						if (outcome3.Increment != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetIncrement(outcome3.Increment);
						}
						if (outcome3.UnlockableValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetUnlockableValue(outcome3.UnlockableValue);
						}
						if (outcome3.MakeTargetMainCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetMakeTargetMainCharacter(outcome3.MakeTargetMainCharacter);
						}
						if (outcome3.IgnoringSelf)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetIgnoringSelf(outcome3.IgnoringSelf);
						}
						if (outcome3.MinutesValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetMinutesValue(outcome3.MinutesValue);
						}
						if (outcome3.AngleOffset != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetAngleOffset(outcome3.AngleOffset);
						}
						if (outcome3.SpecialLot != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSpecialLot(outcome3.SpecialLot);
						}
						if (outcome3.ScrollingEnvironmentSquence != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetScrollingEnvironmentSquence(outcome3.ScrollingEnvironmentSquence);
						}
						if (outcome3.AchievementToTrigger != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetAchievementToTrigger(outcome3.AchievementToTrigger);
						}
						if (outcome3.Name != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetName(outcome3.Name);
						}
						if (outcome3.NormalizedPosition != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetNormalizedPosition(outcome3.NormalizedPosition);
						}
						if (outcome3.Storyboard != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetStoryboard(outcome3.Storyboard);
						}
						if (outcome3.OutfitType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetOutfitType(outcome3.OutfitType);
						}
						if (outcome3.SpecificOutfit != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetSpecificOutfit(outcome3.SpecificOutfit);
						}
						if (outcome3.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetLimitedCharacterCreatorAccess(outcome3.LimitedCharacterCreatorAccess);
						}
						if (outcome3.Value != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetValue(outcome3.Value);
						}
						if (outcome3.CalendarEvent != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCalendarEvent(outcome3.CalendarEvent);
						}
						if (outcome3.Goal != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetGoal(outcome3.Goal);
						}
						if (outcome3.Letter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetLetter(outcome3.Letter);
						}
						if (outcome3.Aura != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetAura(outcome3.Aura);
						}
						if (outcome3.AlsoUpdateInteraction)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetAlsoUpdateInteraction(outcome3.AlsoUpdateInteraction);
						}
						if (outcome3.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetItemPlacementSlotsTypeGUID(outcome3.ItemPlacementSlotsTypeGUID);
						}
						if (outcome3.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome3.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome3.PageToOpen != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetPageToOpen(outcome3.PageToOpen);
						}
						if (outcome3.AudioContainer != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetAudioContainer(outcome3.AudioContainer);
						}
						if (outcome3.TownAutonomyRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetTownAutonomyRule(outcome3.TownAutonomyRule);
						}
						if (outcome3.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetNotificationOnUserSelectedCharacter(outcome3.NotificationOnUserSelectedCharacter);
						}
						if (outcome3.DropOnFloor)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetDropOnFloor(outcome3.DropOnFloor);
						}
						if (outcome3.FastTravelMethod != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetFastTravelMethod(outcome3.FastTravelMethod);
						}
						if (outcome3.LotTypeToZoom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetLotTypeToZoom(outcome3.LotTypeToZoom);
						}
						if (outcome3.CompanyLotToZoom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCompanyLotToZoom(outcome3.CompanyLotToZoom);
						}
						if (outcome3.LotGUIDToZoom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetLotGUIDToZoom(outcome3.LotGUIDToZoom);
						}
						if (outcome3.CameraShakeProfile != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesFailure_GetArrayElement(num23, gUID28)
								.SetCameraShakeProfile(outcome3.CameraShakeProfile);
						}
					}
				}
				if (outcome.UsesStaticSuccessRate)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetUsesStaticSuccessRate(outcome.UsesStaticSuccessRate);
				}
				if (outcome.IgnoreGlobalModifiers)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetIgnoreGlobalModifiers(outcome.IgnoreGlobalModifiers);
				}
				if (outcome.SuccessRateBaseLevel != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSuccessRateBaseLevel(outcome.SuccessRateBaseLevel);
				}
				if (outcome.SuccessRate != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSuccessRate(outcome.SuccessRate);
				}
				if (outcome.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetRandomSeedType(outcome.RandomSeedType);
				}
				if (outcome.SuccessRateModifiers != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SuccessRateModifiers_SetArraySize(outcome.SuccessRateModifiers.Length);
					for (int num24 = 0; num24 < outcome.SuccessRateModifiers.Length; num24++)
					{
						UlongAndGuid ulongAndGuid17 = outcome.SuccessRateModifiers[num24];
						ulong gUID29 = ulongAndGuid17.GUID;
						if (ulongAndGuid17.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SuccessRateModifiers_GetArrayElement(num24, gUID29)
								.SetGUID(ulongAndGuid17.GUID);
						}
						if (ulongAndGuid17.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SuccessRateModifiers_GetArrayElement(num24, gUID29)
								.SetValue(ulongAndGuid17.Value);
						}
					}
				}
				if (outcome.InjectedInteraction != null)
				{
					if (outcome.InjectedInteraction.InjectedInteraction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).InjectedInteraction.SetInjectedInteraction(outcome.InjectedInteraction.InjectedInteraction);
					}
					if (outcome.InjectedInteraction.Priority != InjectionPriority.CancelAllActions)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).InjectedInteraction.SetPriority(outcome.InjectedInteraction.Priority);
					}
					if (outcome.InjectedInteraction.TargetPosition != TargetPositionOfInjectedInteraction.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).InjectedInteraction.SetTargetPosition(outcome.InjectedInteraction.TargetPosition);
					}
					if (outcome.InjectedInteraction.TargetOtherCharacter != TargetOtherCharacterOfInjectedInteraction.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).InjectedInteraction.SetTargetOtherCharacter(outcome.InjectedInteraction.TargetOtherCharacter);
					}
					if (outcome.InjectedInteraction.InjectToFirstCharacterOnly)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).InjectedInteraction.SetInjectToFirstCharacterOnly(outcome.InjectedInteraction.InjectToFirstCharacterOnly);
					}
					if (outcome.InjectedInteraction.InjectItemSlotAsTargetItem)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).InjectedInteraction.SetInjectItemSlotAsTargetItem(outcome.InjectedInteraction.InjectItemSlotAsTargetItem);
					}
					if (outcome.InjectedInteraction.InjectOtherCharacterAsTargetCharacter)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).InjectedInteraction.SetInjectOtherCharacterAsTargetCharacter(outcome.InjectedInteraction.InjectOtherCharacterAsTargetCharacter);
					}
				}
				if (outcome.InteractionSkinGUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetInteractionSkinGUID(outcome.InteractionSkinGUID);
				}
				if (outcome.Notification != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetNotification(outcome.Notification);
				}
				if (outcome.IgnoreNonHouseholdCharacters)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetIgnoreNonHouseholdCharacters(outcome.IgnoreNonHouseholdCharacters);
				}
				if (outcome.NotificationNoMoreSkins != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetNotificationNoMoreSkins(outcome.NotificationNoMoreSkins);
				}
				if (outcome.NotificationAlreadyKnown != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetNotificationAlreadyKnown(outcome.NotificationAlreadyKnown);
				}
				if (outcome.ChangeStateEffect != null)
				{
					if (outcome.ChangeStateEffect.Duration != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).ChangeStateEffect.SetDuration(outcome.ChangeStateEffect.Duration);
					}
					if (outcome.ChangeStateEffect.Instant)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).ChangeStateEffect.SetInstant(outcome.ChangeStateEffect.Instant);
					}
					if (outcome.ChangeStateEffect.State != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).ChangeStateEffect.SetState(outcome.ChangeStateEffect.State);
					}
					if (outcome.ChangeStateEffect.StateEffect != StateRuleEffect.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).ChangeStateEffect.SetStateEffect(outcome.ChangeStateEffect.StateEffect);
					}
					if (outcome.ChangeStateEffect.Value != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).ChangeStateEffect.SetValue(outcome.ChangeStateEffect.Value);
					}
				}
				if (outcome.PrefabGUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetPrefabGUID(outcome.PrefabGUID);
				}
				if (outcome.CatalogueItemGUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCatalogueItemGUID(outcome.CatalogueItemGUID);
				}
				if (outcome.DoNotAttemptToAddDataItem)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetDoNotAttemptToAddDataItem(outcome.DoNotAttemptToAddDataItem);
				}
				if (outcome.ShowNotification)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetShowNotification(outcome.ShowNotification);
				}
				if (outcome.CatalogueItemSkinnedByTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCatalogueItemSkinnedByTag(outcome.CatalogueItemSkinnedByTag);
				}
				if (outcome.CatalogueItemSkinnedByTagHasSteps)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCatalogueItemSkinnedByTagHasSteps(outcome.CatalogueItemSkinnedByTagHasSteps);
				}
				if (outcome.CatalogueItemSkinnedByTagStepState != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCatalogueItemSkinnedByTagStepState(outcome.CatalogueItemSkinnedByTagStepState);
				}
				if (outcome.CatalogueItemFurtherSkinned)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCatalogueItemFurtherSkinned(outcome.CatalogueItemFurtherSkinned);
				}
				if (outcome.CatalogueItemFurtherSkinnedByTagStepState != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCatalogueItemFurtherSkinnedByTagStepState(outcome.CatalogueItemFurtherSkinnedByTagStepState);
				}
				if (outcome.CatalogueItemTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCatalogueItemTag(outcome.CatalogueItemTag);
				}
				if (outcome.CopyItemStates)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCopyItemStates(outcome.CopyItemStates);
				}
				if (outcome.WholeNumberOnly)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetWholeNumberOnly(outcome.WholeNumberOnly);
				}
				if (outcome.CollectibleElement != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCollectibleElement(outcome.CollectibleElement);
				}
				if (outcome.ItemLocatorTagGUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetItemLocatorTagGUID(outcome.ItemLocatorTagGUID);
				}
				if (outcome.PriorityLocatorTag != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).PriorityLocatorTag_SetArraySize(outcome.PriorityLocatorTag.Length);
					for (int num25 = 0; num25 < outcome.PriorityLocatorTag.Length; num25++)
					{
						UlongAndGuid ulongAndGuid18 = outcome.PriorityLocatorTag[num25];
						ulong gUID30 = ulongAndGuid18.GUID;
						if (ulongAndGuid18.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).PriorityLocatorTag_GetArrayElement(num25, gUID30)
								.SetGUID(ulongAndGuid18.GUID);
						}
						if (ulongAndGuid18.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).PriorityLocatorTag_GetArrayElement(num25, gUID30)
								.SetValue(ulongAndGuid18.Value);
						}
					}
				}
				if (outcome.Want != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetWant(outcome.Want);
				}
				if (outcome.WantIgnoresLimit)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetWantIgnoresLimit(outcome.WantIgnoresLimit);
				}
				if (outcome.TargettedCharacterRequirement != null)
				{
					if (outcome.TargettedCharacterRequirement.GUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetGUID(outcome.TargettedCharacterRequirement.GUID);
					}
					if (outcome.TargettedCharacterRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetType(outcome.TargettedCharacterRequirement.Type);
					}
					if (outcome.TargettedCharacterRequirement.IgnoringSelf)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetIgnoringSelf(outcome.TargettedCharacterRequirement.IgnoringSelf);
					}
					if (outcome.TargettedCharacterRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetOneSideOfPairMustBeInHousehold(outcome.TargettedCharacterRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (outcome.TargettedCharacterRequirement.RecentAction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetRecentAction(outcome.TargettedCharacterRequirement.RecentAction);
					}
					if (outcome.TargettedCharacterRequirement.RelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetRelationshipLabel(outcome.TargettedCharacterRequirement.RelationshipLabel);
					}
					if (outcome.TargettedCharacterRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetRelationshipLabelUseEquivalences(outcome.TargettedCharacterRequirement.RelationshipLabelUseEquivalences);
					}
					if (outcome.TargettedCharacterRequirement.WithRelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetWithRelationshipLabel(outcome.TargettedCharacterRequirement.WithRelationshipLabel);
					}
					if (outcome.TargettedCharacterRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetOtherCharacterMustBeInHousehold(outcome.TargettedCharacterRequirement.OtherCharacterMustBeInHousehold);
					}
					if (outcome.TargettedCharacterRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetOtherCharacterMustNotBeInHousehold(outcome.TargettedCharacterRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (outcome.TargettedCharacterRequirement.Skill != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetSkill(outcome.TargettedCharacterRequirement.Skill);
					}
					if (outcome.TargettedCharacterRequirement.ItemSkinType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetItemSkinType(outcome.TargettedCharacterRequirement.ItemSkinType);
					}
					if (outcome.TargettedCharacterRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetSkinSkillRequirementProperty(outcome.TargettedCharacterRequirement.SkinSkillRequirementProperty);
					}
					if (outcome.TargettedCharacterRequirement.InteractionSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetInteractionSkin(outcome.TargettedCharacterRequirement.InteractionSkin);
					}
					if (outcome.TargettedCharacterRequirement.IgnoreKnowledgeSkills)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetIgnoreKnowledgeSkills(outcome.TargettedCharacterRequirement.IgnoreKnowledgeSkills);
					}
					if (outcome.TargettedCharacterRequirement.WithLevelRequirement)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetWithLevelRequirement(outcome.TargettedCharacterRequirement.WithLevelRequirement);
					}
					if (outcome.TargettedCharacterRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetSkillLevelingRequirementRule(outcome.TargettedCharacterRequirement.SkillLevelingRequirementRule);
					}
					if (outcome.TargettedCharacterRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetSkillLevelingRequirementValue(outcome.TargettedCharacterRequirement.SkillLevelingRequirementValue);
					}
					if (outcome.TargettedCharacterRequirement.Want != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetWant(outcome.TargettedCharacterRequirement.Want);
					}
					if (outcome.TargettedCharacterRequirement.Aura != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetAura(outcome.TargettedCharacterRequirement.Aura);
					}
					if (outcome.TargettedCharacterRequirement.Occupation != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetOccupation(outcome.TargettedCharacterRequirement.Occupation);
					}
					if (outcome.TargettedCharacterRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetOccupationType(outcome.TargettedCharacterRequirement.OccupationType);
					}
					if (outcome.TargettedCharacterRequirement.OccupationUnlockable != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetOccupationUnlockable(outcome.TargettedCharacterRequirement.OccupationUnlockable);
					}
					if (outcome.TargettedCharacterRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetIsUnlockableFromPresentOccupation(outcome.TargettedCharacterRequirement.IsUnlockableFromPresentOccupation);
					}
					if (outcome.TargettedCharacterRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetOccupationFrom(outcome.TargettedCharacterRequirement.OccupationFrom);
					}
					if (outcome.TargettedCharacterRequirement.MinLevel != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetMinLevel(outcome.TargettedCharacterRequirement.MinLevel);
					}
					if (outcome.TargettedCharacterRequirement.CompanyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetCompanyTag(outcome.TargettedCharacterRequirement.CompanyTag);
					}
					if (outcome.TargettedCharacterRequirement.Company != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetCompany(outcome.TargettedCharacterRequirement.Company);
					}
					if (outcome.TargettedCharacterRequirement.Domain != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetDomain(outcome.TargettedCharacterRequirement.Domain);
					}
					if (outcome.TargettedCharacterRequirement.Interaction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetInteraction(outcome.TargettedCharacterRequirement.Interaction);
					}
					if (outcome.TargettedCharacterRequirement.InteractionGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetInteractionGroup(outcome.TargettedCharacterRequirement.InteractionGroup);
					}
					if (outcome.TargettedCharacterRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetInteractionGroupToIgnore(outcome.TargettedCharacterRequirement.InteractionGroupToIgnore);
					}
					if (outcome.TargettedCharacterRequirement.ItemState != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetItemState(outcome.TargettedCharacterRequirement.ItemState);
					}
					if (outcome.TargettedCharacterRequirement.PersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetPersonalityTrait(outcome.TargettedCharacterRequirement.PersonalityTrait);
					}
					if (outcome.TargettedCharacterRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetOtherPersonalityTrait(outcome.TargettedCharacterRequirement.OtherPersonalityTrait);
					}
					if (outcome.TargettedCharacterRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetPersonalityTraitCategory(outcome.TargettedCharacterRequirement.PersonalityTraitCategory);
					}
					if (outcome.TargettedCharacterRequirement.LotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetLotType(outcome.TargettedCharacterRequirement.LotType);
					}
					if (outcome.TargettedCharacterRequirement.IsLotTypeForbidden)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetIsLotTypeForbidden(outcome.TargettedCharacterRequirement.IsLotTypeForbidden);
					}
					if (outcome.TargettedCharacterRequirement.Need != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetNeed(outcome.TargettedCharacterRequirement.Need);
					}
					if (outcome.TargettedCharacterRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetRandomSeedType(outcome.TargettedCharacterRequirement.RandomSeedType);
					}
					if (outcome.TargettedCharacterRequirement.ValueFrom != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetValueFrom(outcome.TargettedCharacterRequirement.ValueFrom);
					}
					if (outcome.TargettedCharacterRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetNumberOfSkillsToHaveLeveled(outcome.TargettedCharacterRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (outcome.TargettedCharacterRequirement.Emotion != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetEmotion(outcome.TargettedCharacterRequirement.Emotion);
					}
					if (outcome.TargettedCharacterRequirement.PositiveEmotion)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetPositiveEmotion(outcome.TargettedCharacterRequirement.PositiveEmotion);
					}
					if (outcome.TargettedCharacterRequirement.BrainLogicGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetBrainLogicGUID(outcome.TargettedCharacterRequirement.BrainLogicGUID);
					}
					if (outcome.TargettedCharacterRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetEmotionsInControl(outcome.TargettedCharacterRequirement.EmotionsInControl);
					}
					if (outcome.TargettedCharacterRequirement.BodySlider != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetBodySlider(outcome.TargettedCharacterRequirement.BodySlider);
					}
					if (outcome.TargettedCharacterRequirement.TogetherCard != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetTogetherCard(outcome.TargettedCharacterRequirement.TogetherCard);
					}
					if (outcome.TargettedCharacterRequirement.TogetherCardCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetTogetherCardCategory(outcome.TargettedCharacterRequirement.TogetherCardCategory);
					}
					if (outcome.TargettedCharacterRequirement.CheckLevelValue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetCheckLevelValue(outcome.TargettedCharacterRequirement.CheckLevelValue);
					}
					if (outcome.TargettedCharacterRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetRule(outcome.TargettedCharacterRequirement.Rule);
					}
					if (outcome.TargettedCharacterRequirement.Value != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetValue(outcome.TargettedCharacterRequirement.Value);
					}
					if (outcome.TargettedCharacterRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetNumberOfItemsRule(outcome.TargettedCharacterRequirement.NumberOfItemsRule);
					}
					if (outcome.TargettedCharacterRequirement.NumberOfItemsValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetNumberOfItemsValue(outcome.TargettedCharacterRequirement.NumberOfItemsValue);
					}
					if (outcome.TargettedCharacterRequirement.MinutesValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetMinutesValue(outcome.TargettedCharacterRequirement.MinutesValue);
					}
					if (outcome.TargettedCharacterRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetTimeOfDayMinimum(outcome.TargettedCharacterRequirement.TimeOfDayMinimum);
					}
					if (outcome.TargettedCharacterRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetTimeOfDayMaximum(outcome.TargettedCharacterRequirement.TimeOfDayMaximum);
					}
					if (outcome.TargettedCharacterRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetMemoryType(outcome.TargettedCharacterRequirement.MemoryType);
					}
					if (outcome.TargettedCharacterRequirement.Interval != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetInterval(outcome.TargettedCharacterRequirement.Interval);
					}
					if (outcome.TargettedCharacterRequirement.CheckInside)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetCheckInside(outcome.TargettedCharacterRequirement.CheckInside);
					}
					if (outcome.TargettedCharacterRequirement.TargettingSpecificItemTag)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetTargettingSpecificItemTag(outcome.TargettedCharacterRequirement.TargettingSpecificItemTag);
					}
					if (outcome.TargettedCharacterRequirement.CatalogueItem != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetCatalogueItem(outcome.TargettedCharacterRequirement.CatalogueItem);
					}
					if (outcome.TargettedCharacterRequirement.CatalogueItemTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetCatalogueItemTag(outcome.TargettedCharacterRequirement.CatalogueItemTag);
					}
					if (outcome.TargettedCharacterRequirement.TargettingSpecificItemSkin)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetTargettingSpecificItemSkin(outcome.TargettedCharacterRequirement.TargettingSpecificItemSkin);
					}
					if (outcome.TargettedCharacterRequirement.ItemSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetItemSkin(outcome.TargettedCharacterRequirement.ItemSkin);
					}
					if (outcome.TargettedCharacterRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetTargettingSpecificItemSkinProperty(outcome.TargettedCharacterRequirement.TargettingSpecificItemSkinProperty);
					}
					if (outcome.TargettedCharacterRequirement.SkinPropertyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetSkinPropertyTag(outcome.TargettedCharacterRequirement.SkinPropertyTag);
					}
					if (outcome.TargettedCharacterRequirement.Price != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetPrice(outcome.TargettedCharacterRequirement.Price);
					}
					if (outcome.TargettedCharacterRequirement.Equipment != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetEquipment(outcome.TargettedCharacterRequirement.Equipment);
					}
					if (outcome.TargettedCharacterRequirement.EquipmentTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetEquipmentTag(outcome.TargettedCharacterRequirement.EquipmentTag);
					}
					if (outcome.TargettedCharacterRequirement.NewspaperArticle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetNewspaperArticle(outcome.TargettedCharacterRequirement.NewspaperArticle);
					}
					if (outcome.TargettedCharacterRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetNumberOfIssuesSinceLastPublished(outcome.TargettedCharacterRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (outcome.TargettedCharacterRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetTimePeriodSinceInMinutes(outcome.TargettedCharacterRequirement.TimePeriodSinceInMinutes);
					}
					if (outcome.TargettedCharacterRequirement.OnlyCheckActiveOccupations)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetOnlyCheckActiveOccupations(outcome.TargettedCharacterRequirement.OnlyCheckActiveOccupations);
					}
					if (outcome.TargettedCharacterRequirement.KnownInformation != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetKnownInformation(outcome.TargettedCharacterRequirement.KnownInformation);
					}
					if (outcome.TargettedCharacterRequirement.Letter != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetLetter(outcome.TargettedCharacterRequirement.Letter);
					}
					if (outcome.TargettedCharacterRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetSocialActivityCharacterState(outcome.TargettedCharacterRequirement.SocialActivityCharacterState);
					}
					if (outcome.TargettedCharacterRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetSocialClusterCharacterStatus(outcome.TargettedCharacterRequirement.SocialClusterCharacterStatus);
					}
					if (outcome.TargettedCharacterRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetSocialClusterStatus(outcome.TargettedCharacterRequirement.SocialClusterStatus);
					}
					if (outcome.TargettedCharacterRequirement.Secret != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetSecret(outcome.TargettedCharacterRequirement.Secret);
					}
					if (outcome.TargettedCharacterRequirement.StatusEffect != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetStatusEffect(outcome.TargettedCharacterRequirement.StatusEffect);
					}
					if (outcome.TargettedCharacterRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetOutcomeType(outcome.TargettedCharacterRequirement.OutcomeType);
					}
					if (outcome.TargettedCharacterRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetItemTarget(outcome.TargettedCharacterRequirement.ItemTarget);
					}
					if (outcome.TargettedCharacterRequirement.Goal != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetGoal(outcome.TargettedCharacterRequirement.Goal);
					}
					if (outcome.TargettedCharacterRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetCheckForAnyCharacterInHousehold(outcome.TargettedCharacterRequirement.CheckForAnyCharacterInHousehold);
					}
					if (outcome.TargettedCharacterRequirement.Score != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetScore(outcome.TargettedCharacterRequirement.Score);
					}
					if (outcome.TargettedCharacterRequirement.MaximumScoreValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetMaximumScoreValue(outcome.TargettedCharacterRequirement.MaximumScoreValue);
					}
					if (outcome.TargettedCharacterRequirement.CharacterRequirement != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetCharacterRequirement(outcome.TargettedCharacterRequirement.CharacterRequirement);
					}
					if (outcome.TargettedCharacterRequirement.ModelType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetModelType(outcome.TargettedCharacterRequirement.ModelType);
					}
					if (outcome.TargettedCharacterRequirement.LocatorTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetLocatorTag(outcome.TargettedCharacterRequirement.LocatorTag);
					}
					if (outcome.TargettedCharacterRequirement.LifeStage != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetLifeStage(outcome.TargettedCharacterRequirement.LifeStage);
					}
					if (outcome.TargettedCharacterRequirement.EmotionToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetEmotionToIgnore(outcome.TargettedCharacterRequirement.EmotionToIgnore);
					}
					if (outcome.TargettedCharacterRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetDays(outcome.TargettedCharacterRequirement.Days);
					}
					if (outcome.TargettedCharacterRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetSuccessRateBaseLevel(outcome.TargettedCharacterRequirement.SuccessRateBaseLevel);
					}
					if (outcome.TargettedCharacterRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetCharacterConversationRole(outcome.TargettedCharacterRequirement.CharacterConversationRole);
					}
					if (outcome.TargettedCharacterRequirement.ConversationTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetConversationTag(outcome.TargettedCharacterRequirement.ConversationTag);
					}
					if (outcome.TargettedCharacterRequirement.CheckOnlyIdleCharacters)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetCheckOnlyIdleCharacters(outcome.TargettedCharacterRequirement.CheckOnlyIdleCharacters);
					}
					if (outcome.TargettedCharacterRequirement.MustBeDifferentActions)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetMustBeDifferentActions(outcome.TargettedCharacterRequirement.MustBeDifferentActions);
					}
					if (outcome.TargettedCharacterRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetMultipleRequirementConditionType(outcome.TargettedCharacterRequirement.MultipleRequirementConditionType);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueMinIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetRandomValueMinIsDynamic(outcome.TargettedCharacterRequirement.RandomValueMinIsDynamic);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueMaxIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetRandomValueMaxIsDynamic(outcome.TargettedCharacterRequirement.RandomValueMaxIsDynamic);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueMin != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetRandomValueMin(outcome.TargettedCharacterRequirement.RandomValueMin);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueMax != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetRandomValueMax(outcome.TargettedCharacterRequirement.RandomValueMax);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueWeighted)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetRandomValueWeighted(outcome.TargettedCharacterRequirement.RandomValueWeighted);
					}
					if (outcome.TargettedCharacterRequirement.RoundToInt)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetRoundToInt(outcome.TargettedCharacterRequirement.RoundToInt);
					}
					if (outcome.TargettedCharacterRequirement.TogetherCardMustSucceed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetTogetherCardMustSucceed(outcome.TargettedCharacterRequirement.TogetherCardMustSucceed);
					}
					if (outcome.TargettedCharacterRequirement.SpecialLot != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetSpecialLot(outcome.TargettedCharacterRequirement.SpecialLot);
					}
					if (outcome.TargettedCharacterRequirement.Gender != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetGender(outcome.TargettedCharacterRequirement.Gender);
					}
					if (outcome.TargettedCharacterRequirement.CommunityBundle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetCommunityBundle(outcome.TargettedCharacterRequirement.CommunityBundle);
					}
					if (outcome.TargettedCharacterRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetStorytellerBool(outcome.TargettedCharacterRequirement.StorytellerBool);
					}
					if (outcome.TargettedCharacterRequirement.Level != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetLevel(outcome.TargettedCharacterRequirement.Level);
					}
					if (outcome.TargettedCharacterRequirement.DoNotUseForTargetting)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetDoNotUseForTargetting(outcome.TargettedCharacterRequirement.DoNotUseForTargetting);
					}
					if (outcome.TargettedCharacterRequirement.TownAutonomyRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetTownAutonomyRule(outcome.TargettedCharacterRequirement.TownAutonomyRule);
					}
					if (outcome.TargettedCharacterRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetTownAutonomyDestinationState(outcome.TargettedCharacterRequirement.TownAutonomyDestinationState);
					}
					if (outcome.TargettedCharacterRequirement.LotItemLayer != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetLotItemLayer(outcome.TargettedCharacterRequirement.LotItemLayer);
					}
					if (outcome.TargettedCharacterRequirement.FastTravelMethod != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetFastTravelMethod(outcome.TargettedCharacterRequirement.FastTravelMethod);
					}
					if (outcome.TargettedCharacterRequirement.ItemFinderRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetItemFinderRule(outcome.TargettedCharacterRequirement.ItemFinderRule);
					}
					if (outcome.TargettedCharacterRequirement.ItemSlotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetItemSlotType(outcome.TargettedCharacterRequirement.ItemSlotType);
					}
					if (outcome.TargettedCharacterRequirement.AllSlotMustBeAvailable)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetAllSlotMustBeAvailable(outcome.TargettedCharacterRequirement.AllSlotMustBeAvailable);
					}
					if (outcome.TargettedCharacterRequirement.CharacterGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetCharacterGUID(outcome.TargettedCharacterRequirement.CharacterGUID);
					}
					if (outcome.TargettedCharacterRequirement.MustBeTrue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetMustBeTrue(outcome.TargettedCharacterRequirement.MustBeTrue);
					}
					if (outcome.TargettedCharacterRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetItemSpawnerGroup(outcome.TargettedCharacterRequirement.ItemSpawnerGroup);
					}
					if (outcome.TargettedCharacterRequirement.FromCollection != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetFromCollection(outcome.TargettedCharacterRequirement.FromCollection);
					}
					if (outcome.TargettedCharacterRequirement.DistanceFromLot != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetDistanceFromLot(outcome.TargettedCharacterRequirement.DistanceFromLot);
					}
					if (outcome.TargettedCharacterRequirement.WithCurrentGroup)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetWithCurrentGroup(outcome.TargettedCharacterRequirement.WithCurrentGroup);
					}
					if (outcome.TargettedCharacterRequirement.WithAnyCharacter)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).TargettedCharacterRequirement.SetWithAnyCharacter(outcome.TargettedCharacterRequirement.WithAnyCharacter);
					}
				}
				if (outcome.IsGenericEmotion)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetIsGenericEmotion(outcome.IsGenericEmotion);
				}
				if (outcome.Emotion != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetEmotion(outcome.Emotion);
				}
				if (outcome.ExperienceToLevelUpPercentage != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetExperienceToLevelUpPercentage(outcome.ExperienceToLevelUpPercentage);
				}
				if (outcome.IsSkillRangeValues)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetIsSkillRangeValues(outcome.IsSkillRangeValues);
				}
				if (outcome.SkillLevelRule != ComparaisonOperator.LessThan)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSkillLevelRule(outcome.SkillLevelRule);
				}
				if (outcome.SkillLevelValue != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSkillLevelValue(outcome.SkillLevelValue);
				}
				if (outcome.StartSkillLevelValue != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetStartSkillLevelValue(outcome.StartSkillLevelValue);
				}
				if (outcome.EndSkillLevelValue != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetEndSkillLevelValue(outcome.EndSkillLevelValue);
				}
				if (outcome.EmotionType != EmotionsInControl.None)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetEmotionType(outcome.EmotionType);
				}
				if (outcome.ConsumeEmotionHasRules)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetConsumeEmotionHasRules(outcome.ConsumeEmotionHasRules);
				}
				if (outcome.ConsumeEmotionRule != ComparaisonOperator.LessThan)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetConsumeEmotionRule(outcome.ConsumeEmotionRule);
				}
				if (outcome.ConsumeEmotionRuleValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetConsumeEmotionRuleValue(outcome.ConsumeEmotionRuleValue);
				}
				if (outcome.Secret != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSecret(outcome.Secret);
				}
				if (outcome.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetAffectedOccupation(outcome.AffectedOccupation);
				}
				if (outcome.AffectedOccupationRequirements != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_SetArraySize(outcome.AffectedOccupationRequirements.Length);
					for (int num26 = 0; num26 < outcome.AffectedOccupationRequirements.Length; num26++)
					{
						ContextRequirement contextRequirement7 = outcome.AffectedOccupationRequirements[num26];
						ulong gUID31 = contextRequirement7.GUID;
						if (contextRequirement7.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetGUID(contextRequirement7.GUID);
						}
						if (contextRequirement7.Type != ContextRequirementType.Undefined)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetType(contextRequirement7.Type);
						}
						if (contextRequirement7.IgnoringSelf)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetIgnoringSelf(contextRequirement7.IgnoringSelf);
						}
						if (contextRequirement7.OneSideOfPairMustBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement7.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement7.RecentAction != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetRecentAction(contextRequirement7.RecentAction);
						}
						if (contextRequirement7.RelationshipLabel != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetRelationshipLabel(contextRequirement7.RelationshipLabel);
						}
						if (contextRequirement7.RelationshipLabelUseEquivalences)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetRelationshipLabelUseEquivalences(contextRequirement7.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement7.WithRelationshipLabel != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetWithRelationshipLabel(contextRequirement7.WithRelationshipLabel);
						}
						if (contextRequirement7.OtherCharacterMustBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetOtherCharacterMustBeInHousehold(contextRequirement7.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement7.OtherCharacterMustNotBeInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement7.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement7.Skill != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetSkill(contextRequirement7.Skill);
						}
						if (contextRequirement7.ItemSkinType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetItemSkinType(contextRequirement7.ItemSkinType);
						}
						if (contextRequirement7.SkinSkillRequirementProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetSkinSkillRequirementProperty(contextRequirement7.SkinSkillRequirementProperty);
						}
						if (contextRequirement7.InteractionSkin != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetInteractionSkin(contextRequirement7.InteractionSkin);
						}
						if (contextRequirement7.IgnoreKnowledgeSkills)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetIgnoreKnowledgeSkills(contextRequirement7.IgnoreKnowledgeSkills);
						}
						if (contextRequirement7.WithLevelRequirement)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetWithLevelRequirement(contextRequirement7.WithLevelRequirement);
						}
						if (contextRequirement7.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetSkillLevelingRequirementRule(contextRequirement7.SkillLevelingRequirementRule);
						}
						if (contextRequirement7.SkillLevelingRequirementValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetSkillLevelingRequirementValue(contextRequirement7.SkillLevelingRequirementValue);
						}
						if (contextRequirement7.Want != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetWant(contextRequirement7.Want);
						}
						if (contextRequirement7.Aura != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetAura(contextRequirement7.Aura);
						}
						if (contextRequirement7.Occupation != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetOccupation(contextRequirement7.Occupation);
						}
						if (contextRequirement7.OccupationType != SchoolJobTypes.Job)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetOccupationType(contextRequirement7.OccupationType);
						}
						if (contextRequirement7.OccupationUnlockable != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetOccupationUnlockable(contextRequirement7.OccupationUnlockable);
						}
						if (contextRequirement7.IsUnlockableFromPresentOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetIsUnlockableFromPresentOccupation(contextRequirement7.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement7.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetOccupationFrom(contextRequirement7.OccupationFrom);
						}
						if (contextRequirement7.MinLevel != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetMinLevel(contextRequirement7.MinLevel);
						}
						if (contextRequirement7.CompanyTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetCompanyTag(contextRequirement7.CompanyTag);
						}
						if (contextRequirement7.Company != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetCompany(contextRequirement7.Company);
						}
						if (contextRequirement7.Domain != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetDomain(contextRequirement7.Domain);
						}
						if (contextRequirement7.Interaction != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetInteraction(contextRequirement7.Interaction);
						}
						if (contextRequirement7.InteractionGroup != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetInteractionGroup(contextRequirement7.InteractionGroup);
						}
						if (contextRequirement7.InteractionGroupToIgnore != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetInteractionGroupToIgnore(contextRequirement7.InteractionGroupToIgnore);
						}
						if (contextRequirement7.ItemState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetItemState(contextRequirement7.ItemState);
						}
						if (contextRequirement7.PersonalityTrait != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetPersonalityTrait(contextRequirement7.PersonalityTrait);
						}
						if (contextRequirement7.OtherPersonalityTrait != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetOtherPersonalityTrait(contextRequirement7.OtherPersonalityTrait);
						}
						if (contextRequirement7.PersonalityTraitCategory != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetPersonalityTraitCategory(contextRequirement7.PersonalityTraitCategory);
						}
						if (contextRequirement7.LotType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetLotType(contextRequirement7.LotType);
						}
						if (contextRequirement7.IsLotTypeForbidden)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetIsLotTypeForbidden(contextRequirement7.IsLotTypeForbidden);
						}
						if (contextRequirement7.Need != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetNeed(contextRequirement7.Need);
						}
						if (contextRequirement7.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetRandomSeedType(contextRequirement7.RandomSeedType);
						}
						if (contextRequirement7.ValueFrom != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetValueFrom(contextRequirement7.ValueFrom);
						}
						if (contextRequirement7.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement7.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement7.Emotion != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetEmotion(contextRequirement7.Emotion);
						}
						if (contextRequirement7.PositiveEmotion)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetPositiveEmotion(contextRequirement7.PositiveEmotion);
						}
						if (contextRequirement7.BrainLogicGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetBrainLogicGUID(contextRequirement7.BrainLogicGUID);
						}
						if (contextRequirement7.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetEmotionsInControl(contextRequirement7.EmotionsInControl);
						}
						if (contextRequirement7.BodySlider != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetBodySlider(contextRequirement7.BodySlider);
						}
						if (contextRequirement7.TogetherCard != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetTogetherCard(contextRequirement7.TogetherCard);
						}
						if (contextRequirement7.TogetherCardCategory != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetTogetherCardCategory(contextRequirement7.TogetherCardCategory);
						}
						if (contextRequirement7.CheckLevelValue)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetCheckLevelValue(contextRequirement7.CheckLevelValue);
						}
						if (contextRequirement7.Rule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetRule(contextRequirement7.Rule);
						}
						if (contextRequirement7.Value != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetValue(contextRequirement7.Value);
						}
						if (contextRequirement7.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetNumberOfItemsRule(contextRequirement7.NumberOfItemsRule);
						}
						if (contextRequirement7.NumberOfItemsValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetNumberOfItemsValue(contextRequirement7.NumberOfItemsValue);
						}
						if (contextRequirement7.MinutesValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetMinutesValue(contextRequirement7.MinutesValue);
						}
						if (contextRequirement7.TimeOfDayMinimum != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetTimeOfDayMinimum(contextRequirement7.TimeOfDayMinimum);
						}
						if (contextRequirement7.TimeOfDayMaximum != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetTimeOfDayMaximum(contextRequirement7.TimeOfDayMaximum);
						}
						if (contextRequirement7.MemoryType != MemoryLogType.Action)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetMemoryType(contextRequirement7.MemoryType);
						}
						if (contextRequirement7.Interval != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetInterval(contextRequirement7.Interval);
						}
						if (contextRequirement7.CheckInside)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetCheckInside(contextRequirement7.CheckInside);
						}
						if (contextRequirement7.TargettingSpecificItemTag)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetTargettingSpecificItemTag(contextRequirement7.TargettingSpecificItemTag);
						}
						if (contextRequirement7.CatalogueItem != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetCatalogueItem(contextRequirement7.CatalogueItem);
						}
						if (contextRequirement7.CatalogueItemTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetCatalogueItemTag(contextRequirement7.CatalogueItemTag);
						}
						if (contextRequirement7.TargettingSpecificItemSkin)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetTargettingSpecificItemSkin(contextRequirement7.TargettingSpecificItemSkin);
						}
						if (contextRequirement7.ItemSkin != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetItemSkin(contextRequirement7.ItemSkin);
						}
						if (contextRequirement7.TargettingSpecificItemSkinProperty)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetTargettingSpecificItemSkinProperty(contextRequirement7.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement7.SkinPropertyTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetSkinPropertyTag(contextRequirement7.SkinPropertyTag);
						}
						if (contextRequirement7.Price != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetPrice(contextRequirement7.Price);
						}
						if (contextRequirement7.Equipment != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetEquipment(contextRequirement7.Equipment);
						}
						if (contextRequirement7.EquipmentTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetEquipmentTag(contextRequirement7.EquipmentTag);
						}
						if (contextRequirement7.NewspaperArticle != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetNewspaperArticle(contextRequirement7.NewspaperArticle);
						}
						if (contextRequirement7.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement7.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement7.TimePeriodSinceInMinutes != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetTimePeriodSinceInMinutes(contextRequirement7.TimePeriodSinceInMinutes);
						}
						if (contextRequirement7.OnlyCheckActiveOccupations)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetOnlyCheckActiveOccupations(contextRequirement7.OnlyCheckActiveOccupations);
						}
						if (contextRequirement7.KnownInformation != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetKnownInformation(contextRequirement7.KnownInformation);
						}
						if (contextRequirement7.Letter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetLetter(contextRequirement7.Letter);
						}
						if (contextRequirement7.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetSocialActivityCharacterState(contextRequirement7.SocialActivityCharacterState);
						}
						if (contextRequirement7.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetSocialClusterCharacterStatus(contextRequirement7.SocialClusterCharacterStatus);
						}
						if (contextRequirement7.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetSocialClusterStatus(contextRequirement7.SocialClusterStatus);
						}
						if (contextRequirement7.Secret != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetSecret(contextRequirement7.Secret);
						}
						if (contextRequirement7.StatusEffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetStatusEffect(contextRequirement7.StatusEffect);
						}
						if (contextRequirement7.OutcomeType != OutcomeType.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetOutcomeType(contextRequirement7.OutcomeType);
						}
						if (contextRequirement7.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetItemTarget(contextRequirement7.ItemTarget);
						}
						if (contextRequirement7.Goal != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetGoal(contextRequirement7.Goal);
						}
						if (contextRequirement7.CheckForAnyCharacterInHousehold)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetCheckForAnyCharacterInHousehold(contextRequirement7.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement7.Score != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetScore(contextRequirement7.Score);
						}
						if (contextRequirement7.MaximumScoreValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetMaximumScoreValue(contextRequirement7.MaximumScoreValue);
						}
						if (contextRequirement7.CharacterRequirement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetCharacterRequirement(contextRequirement7.CharacterRequirement);
						}
						if (contextRequirement7.ModelType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetModelType(contextRequirement7.ModelType);
						}
						if (contextRequirement7.LocatorTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetLocatorTag(contextRequirement7.LocatorTag);
						}
						if (contextRequirement7.LifeStage != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetLifeStage(contextRequirement7.LifeStage);
						}
						if (contextRequirement7.EmotionToIgnore != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetEmotionToIgnore(contextRequirement7.EmotionToIgnore);
						}
						if (contextRequirement7.Days != ScheduleDaysOfWeek.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetDays(contextRequirement7.Days);
						}
						if (contextRequirement7.SuccessRateBaseLevel != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetSuccessRateBaseLevel(contextRequirement7.SuccessRateBaseLevel);
						}
						if (contextRequirement7.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetCharacterConversationRole(contextRequirement7.CharacterConversationRole);
						}
						if (contextRequirement7.ConversationTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetConversationTag(contextRequirement7.ConversationTag);
						}
						if (contextRequirement7.CheckOnlyIdleCharacters)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetCheckOnlyIdleCharacters(contextRequirement7.CheckOnlyIdleCharacters);
						}
						if (contextRequirement7.MustBeDifferentActions)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetMustBeDifferentActions(contextRequirement7.MustBeDifferentActions);
						}
						if (contextRequirement7.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetMultipleRequirementConditionType(contextRequirement7.MultipleRequirementConditionType);
						}
						if (contextRequirement7.RandomValueMinIsDynamic)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetRandomValueMinIsDynamic(contextRequirement7.RandomValueMinIsDynamic);
						}
						if (contextRequirement7.RandomValueMaxIsDynamic)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetRandomValueMaxIsDynamic(contextRequirement7.RandomValueMaxIsDynamic);
						}
						if (contextRequirement7.RandomValueMin != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetRandomValueMin(contextRequirement7.RandomValueMin);
						}
						if (contextRequirement7.RandomValueMax != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetRandomValueMax(contextRequirement7.RandomValueMax);
						}
						if (contextRequirement7.RandomValueWeighted)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetRandomValueWeighted(contextRequirement7.RandomValueWeighted);
						}
						if (contextRequirement7.RoundToInt)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetRoundToInt(contextRequirement7.RoundToInt);
						}
						if (contextRequirement7.TogetherCardMustSucceed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetTogetherCardMustSucceed(contextRequirement7.TogetherCardMustSucceed);
						}
						if (contextRequirement7.SpecialLot != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetSpecialLot(contextRequirement7.SpecialLot);
						}
						if (contextRequirement7.Gender != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetGender(contextRequirement7.Gender);
						}
						if (contextRequirement7.CommunityBundle != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetCommunityBundle(contextRequirement7.CommunityBundle);
						}
						if (contextRequirement7.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetStorytellerBool(contextRequirement7.StorytellerBool);
						}
						if (contextRequirement7.Level != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetLevel(contextRequirement7.Level);
						}
						if (contextRequirement7.DoNotUseForTargetting)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetDoNotUseForTargetting(contextRequirement7.DoNotUseForTargetting);
						}
						if (contextRequirement7.TownAutonomyRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetTownAutonomyRule(contextRequirement7.TownAutonomyRule);
						}
						if (contextRequirement7.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetTownAutonomyDestinationState(contextRequirement7.TownAutonomyDestinationState);
						}
						if (contextRequirement7.LotItemLayer != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetLotItemLayer(contextRequirement7.LotItemLayer);
						}
						if (contextRequirement7.FastTravelMethod != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetFastTravelMethod(contextRequirement7.FastTravelMethod);
						}
						if (contextRequirement7.ItemFinderRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetItemFinderRule(contextRequirement7.ItemFinderRule);
						}
						if (contextRequirement7.ItemSlotType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetItemSlotType(contextRequirement7.ItemSlotType);
						}
						if (contextRequirement7.AllSlotMustBeAvailable)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetAllSlotMustBeAvailable(contextRequirement7.AllSlotMustBeAvailable);
						}
						if (contextRequirement7.CharacterGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetCharacterGUID(contextRequirement7.CharacterGUID);
						}
						if (contextRequirement7.MustBeTrue)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetMustBeTrue(contextRequirement7.MustBeTrue);
						}
						if (contextRequirement7.ItemSpawnerGroup != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetItemSpawnerGroup(contextRequirement7.ItemSpawnerGroup);
						}
						if (contextRequirement7.FromCollection != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetFromCollection(contextRequirement7.FromCollection);
						}
						if (contextRequirement7.DistanceFromLot != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetDistanceFromLot(contextRequirement7.DistanceFromLot);
						}
						if (contextRequirement7.WithCurrentGroup)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetWithCurrentGroup(contextRequirement7.WithCurrentGroup);
						}
						if (contextRequirement7.WithAnyCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).AffectedOccupationRequirements_GetArrayElement(num26, gUID31)
								.SetWithAnyCharacter(contextRequirement7.WithAnyCharacter);
						}
					}
				}
				if (outcome.OccupationOffers != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OccupationOffers_SetArraySize(outcome.OccupationOffers.Length);
					for (int num27 = 0; num27 < outcome.OccupationOffers.Length; num27++)
					{
						UlongAndGuid ulongAndGuid19 = outcome.OccupationOffers[num27];
						ulong gUID32 = ulongAndGuid19.GUID;
						if (ulongAndGuid19.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OccupationOffers_GetArrayElement(num27, gUID32)
								.SetGUID(ulongAndGuid19.GUID);
						}
						if (ulongAndGuid19.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OccupationOffers_GetArrayElement(num27, gUID32)
								.SetValue(ulongAndGuid19.Value);
						}
					}
				}
				if (outcome.Company != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCompany(outcome.Company);
				}
				if (outcome.Unlockable != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetUnlockable(outcome.Unlockable);
				}
				if (outcome.NumberOfVacationDays != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetNumberOfVacationDays(outcome.NumberOfVacationDays);
				}
				if (outcome.StayInCurrentInteraction)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetStayInCurrentInteraction(outcome.StayInCurrentInteraction);
				}
				if (outcome.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetItemTarget(outcome.ItemTarget);
				}
				if (outcome.GiveMoney)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetGiveMoney(outcome.GiveMoney);
				}
				if (outcome.BodyLocatorGUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetBodyLocatorGUID(outcome.BodyLocatorGUID);
				}
				if (outcome.MakeTakenItemCreatedItem)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetMakeTakenItemCreatedItem(outcome.MakeTakenItemCreatedItem);
				}
				if (outcome.InjectSkinFromItemIntoInteraction)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetInjectSkinFromItemIntoInteraction(outcome.InjectSkinFromItemIntoInteraction);
				}
				if (outcome.MakeItemPlacedOnClickedItem)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetMakeItemPlacedOnClickedItem(outcome.MakeItemPlacedOnClickedItem);
				}
				if (outcome.InjectSkinnedSkin)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetInjectSkinnedSkin(outcome.InjectSkinnedSkin);
				}
				if (outcome.SkinPropertyTagToGrabSkinFrom != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSkinPropertyTagToGrabSkinFrom(outcome.SkinPropertyTagToGrabSkinFrom);
				}
				if (outcome.Duration != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetDuration(outcome.Duration);
				}
				if (outcome.PullCovers)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetPullCovers(outcome.PullCovers);
				}
				if (outcome.RemoveFromDeformation)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetRemoveFromDeformation(outcome.RemoveFromDeformation);
				}
				if (outcome.ItemDirtinessLogic != ActionTiming.Start)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetItemDirtinessLogic(outcome.ItemDirtinessLogic);
				}
				if (outcome.SkinToInject != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSkinToInject(outcome.SkinToInject);
				}
				if (outcome.ItemSkinType != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetItemSkinType(outcome.ItemSkinType);
				}
				if (outcome.SkinSkillRequirementProperty != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSkinSkillRequirementProperty(outcome.SkinSkillRequirementProperty);
				}
				if (outcome.AudioContainerSkinTag != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetAudioContainerSkinTag(outcome.AudioContainerSkinTag);
				}
				if (outcome.Equipment != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetEquipment(outcome.Equipment);
				}
				if (outcome.NeedToAffect != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetNeedToAffect(outcome.NeedToAffect);
				}
				if (outcome.NeedsToAffect != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).NeedsToAffect_SetArraySize(outcome.NeedsToAffect.Length);
					for (int num28 = 0; num28 < outcome.NeedsToAffect.Length; num28++)
					{
						UlongAndGuid ulongAndGuid20 = outcome.NeedsToAffect[num28];
						ulong gUID33 = ulongAndGuid20.GUID;
						if (ulongAndGuid20.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).NeedsToAffect_GetArrayElement(num28, gUID33)
								.SetGUID(ulongAndGuid20.GUID);
						}
						if (ulongAndGuid20.Value != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).NeedsToAffect_GetArrayElement(num28, gUID33)
								.SetValue(ulongAndGuid20.Value);
						}
					}
				}
				if (outcome.StatusEffectGUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetStatusEffectGUID(outcome.StatusEffectGUID);
				}
				if (outcome.StatusEffectHasOverrideDuration)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetStatusEffectHasOverrideDuration(outcome.StatusEffectHasOverrideDuration);
				}
				if (outcome.StatusEffectOverrideDuration != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetStatusEffectOverrideDuration(outcome.StatusEffectOverrideDuration);
				}
				if (outcome.ShowStatusEffectAdded)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetShowStatusEffectAdded(outcome.ShowStatusEffectAdded);
				}
				if (outcome.PersonalityExperienceGained != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetPersonalityExperienceGained(outcome.PersonalityExperienceGained);
				}
				if (outcome.BasedOnVariable)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetBasedOnVariable(outcome.BasedOnVariable);
				}
				if (outcome.VariableRequirement != null)
				{
					if (outcome.VariableRequirement.GUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetGUID(outcome.VariableRequirement.GUID);
					}
					if (outcome.VariableRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetType(outcome.VariableRequirement.Type);
					}
					if (outcome.VariableRequirement.IgnoringSelf)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetIgnoringSelf(outcome.VariableRequirement.IgnoringSelf);
					}
					if (outcome.VariableRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetOneSideOfPairMustBeInHousehold(outcome.VariableRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (outcome.VariableRequirement.RecentAction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetRecentAction(outcome.VariableRequirement.RecentAction);
					}
					if (outcome.VariableRequirement.RelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetRelationshipLabel(outcome.VariableRequirement.RelationshipLabel);
					}
					if (outcome.VariableRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetRelationshipLabelUseEquivalences(outcome.VariableRequirement.RelationshipLabelUseEquivalences);
					}
					if (outcome.VariableRequirement.WithRelationshipLabel != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetWithRelationshipLabel(outcome.VariableRequirement.WithRelationshipLabel);
					}
					if (outcome.VariableRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetOtherCharacterMustBeInHousehold(outcome.VariableRequirement.OtherCharacterMustBeInHousehold);
					}
					if (outcome.VariableRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetOtherCharacterMustNotBeInHousehold(outcome.VariableRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (outcome.VariableRequirement.Skill != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetSkill(outcome.VariableRequirement.Skill);
					}
					if (outcome.VariableRequirement.ItemSkinType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetItemSkinType(outcome.VariableRequirement.ItemSkinType);
					}
					if (outcome.VariableRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetSkinSkillRequirementProperty(outcome.VariableRequirement.SkinSkillRequirementProperty);
					}
					if (outcome.VariableRequirement.InteractionSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetInteractionSkin(outcome.VariableRequirement.InteractionSkin);
					}
					if (outcome.VariableRequirement.IgnoreKnowledgeSkills)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetIgnoreKnowledgeSkills(outcome.VariableRequirement.IgnoreKnowledgeSkills);
					}
					if (outcome.VariableRequirement.WithLevelRequirement)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetWithLevelRequirement(outcome.VariableRequirement.WithLevelRequirement);
					}
					if (outcome.VariableRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetSkillLevelingRequirementRule(outcome.VariableRequirement.SkillLevelingRequirementRule);
					}
					if (outcome.VariableRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetSkillLevelingRequirementValue(outcome.VariableRequirement.SkillLevelingRequirementValue);
					}
					if (outcome.VariableRequirement.Want != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetWant(outcome.VariableRequirement.Want);
					}
					if (outcome.VariableRequirement.Aura != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetAura(outcome.VariableRequirement.Aura);
					}
					if (outcome.VariableRequirement.Occupation != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetOccupation(outcome.VariableRequirement.Occupation);
					}
					if (outcome.VariableRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetOccupationType(outcome.VariableRequirement.OccupationType);
					}
					if (outcome.VariableRequirement.OccupationUnlockable != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetOccupationUnlockable(outcome.VariableRequirement.OccupationUnlockable);
					}
					if (outcome.VariableRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetIsUnlockableFromPresentOccupation(outcome.VariableRequirement.IsUnlockableFromPresentOccupation);
					}
					if (outcome.VariableRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetOccupationFrom(outcome.VariableRequirement.OccupationFrom);
					}
					if (outcome.VariableRequirement.MinLevel != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetMinLevel(outcome.VariableRequirement.MinLevel);
					}
					if (outcome.VariableRequirement.CompanyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetCompanyTag(outcome.VariableRequirement.CompanyTag);
					}
					if (outcome.VariableRequirement.Company != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetCompany(outcome.VariableRequirement.Company);
					}
					if (outcome.VariableRequirement.Domain != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetDomain(outcome.VariableRequirement.Domain);
					}
					if (outcome.VariableRequirement.Interaction != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetInteraction(outcome.VariableRequirement.Interaction);
					}
					if (outcome.VariableRequirement.InteractionGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetInteractionGroup(outcome.VariableRequirement.InteractionGroup);
					}
					if (outcome.VariableRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetInteractionGroupToIgnore(outcome.VariableRequirement.InteractionGroupToIgnore);
					}
					if (outcome.VariableRequirement.ItemState != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetItemState(outcome.VariableRequirement.ItemState);
					}
					if (outcome.VariableRequirement.PersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetPersonalityTrait(outcome.VariableRequirement.PersonalityTrait);
					}
					if (outcome.VariableRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetOtherPersonalityTrait(outcome.VariableRequirement.OtherPersonalityTrait);
					}
					if (outcome.VariableRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetPersonalityTraitCategory(outcome.VariableRequirement.PersonalityTraitCategory);
					}
					if (outcome.VariableRequirement.LotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetLotType(outcome.VariableRequirement.LotType);
					}
					if (outcome.VariableRequirement.IsLotTypeForbidden)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetIsLotTypeForbidden(outcome.VariableRequirement.IsLotTypeForbidden);
					}
					if (outcome.VariableRequirement.Need != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetNeed(outcome.VariableRequirement.Need);
					}
					if (outcome.VariableRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetRandomSeedType(outcome.VariableRequirement.RandomSeedType);
					}
					if (outcome.VariableRequirement.ValueFrom != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetValueFrom(outcome.VariableRequirement.ValueFrom);
					}
					if (outcome.VariableRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetNumberOfSkillsToHaveLeveled(outcome.VariableRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (outcome.VariableRequirement.Emotion != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetEmotion(outcome.VariableRequirement.Emotion);
					}
					if (outcome.VariableRequirement.PositiveEmotion)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetPositiveEmotion(outcome.VariableRequirement.PositiveEmotion);
					}
					if (outcome.VariableRequirement.BrainLogicGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetBrainLogicGUID(outcome.VariableRequirement.BrainLogicGUID);
					}
					if (outcome.VariableRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetEmotionsInControl(outcome.VariableRequirement.EmotionsInControl);
					}
					if (outcome.VariableRequirement.BodySlider != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetBodySlider(outcome.VariableRequirement.BodySlider);
					}
					if (outcome.VariableRequirement.TogetherCard != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetTogetherCard(outcome.VariableRequirement.TogetherCard);
					}
					if (outcome.VariableRequirement.TogetherCardCategory != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetTogetherCardCategory(outcome.VariableRequirement.TogetherCardCategory);
					}
					if (outcome.VariableRequirement.CheckLevelValue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetCheckLevelValue(outcome.VariableRequirement.CheckLevelValue);
					}
					if (outcome.VariableRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetRule(outcome.VariableRequirement.Rule);
					}
					if (outcome.VariableRequirement.Value != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetValue(outcome.VariableRequirement.Value);
					}
					if (outcome.VariableRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetNumberOfItemsRule(outcome.VariableRequirement.NumberOfItemsRule);
					}
					if (outcome.VariableRequirement.NumberOfItemsValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetNumberOfItemsValue(outcome.VariableRequirement.NumberOfItemsValue);
					}
					if (outcome.VariableRequirement.MinutesValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetMinutesValue(outcome.VariableRequirement.MinutesValue);
					}
					if (outcome.VariableRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetTimeOfDayMinimum(outcome.VariableRequirement.TimeOfDayMinimum);
					}
					if (outcome.VariableRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetTimeOfDayMaximum(outcome.VariableRequirement.TimeOfDayMaximum);
					}
					if (outcome.VariableRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetMemoryType(outcome.VariableRequirement.MemoryType);
					}
					if (outcome.VariableRequirement.Interval != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetInterval(outcome.VariableRequirement.Interval);
					}
					if (outcome.VariableRequirement.CheckInside)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetCheckInside(outcome.VariableRequirement.CheckInside);
					}
					if (outcome.VariableRequirement.TargettingSpecificItemTag)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetTargettingSpecificItemTag(outcome.VariableRequirement.TargettingSpecificItemTag);
					}
					if (outcome.VariableRequirement.CatalogueItem != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetCatalogueItem(outcome.VariableRequirement.CatalogueItem);
					}
					if (outcome.VariableRequirement.CatalogueItemTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetCatalogueItemTag(outcome.VariableRequirement.CatalogueItemTag);
					}
					if (outcome.VariableRequirement.TargettingSpecificItemSkin)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetTargettingSpecificItemSkin(outcome.VariableRequirement.TargettingSpecificItemSkin);
					}
					if (outcome.VariableRequirement.ItemSkin != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetItemSkin(outcome.VariableRequirement.ItemSkin);
					}
					if (outcome.VariableRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetTargettingSpecificItemSkinProperty(outcome.VariableRequirement.TargettingSpecificItemSkinProperty);
					}
					if (outcome.VariableRequirement.SkinPropertyTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetSkinPropertyTag(outcome.VariableRequirement.SkinPropertyTag);
					}
					if (outcome.VariableRequirement.Price != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetPrice(outcome.VariableRequirement.Price);
					}
					if (outcome.VariableRequirement.Equipment != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetEquipment(outcome.VariableRequirement.Equipment);
					}
					if (outcome.VariableRequirement.EquipmentTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetEquipmentTag(outcome.VariableRequirement.EquipmentTag);
					}
					if (outcome.VariableRequirement.NewspaperArticle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetNewspaperArticle(outcome.VariableRequirement.NewspaperArticle);
					}
					if (outcome.VariableRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetNumberOfIssuesSinceLastPublished(outcome.VariableRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (outcome.VariableRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetTimePeriodSinceInMinutes(outcome.VariableRequirement.TimePeriodSinceInMinutes);
					}
					if (outcome.VariableRequirement.OnlyCheckActiveOccupations)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetOnlyCheckActiveOccupations(outcome.VariableRequirement.OnlyCheckActiveOccupations);
					}
					if (outcome.VariableRequirement.KnownInformation != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetKnownInformation(outcome.VariableRequirement.KnownInformation);
					}
					if (outcome.VariableRequirement.Letter != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetLetter(outcome.VariableRequirement.Letter);
					}
					if (outcome.VariableRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetSocialActivityCharacterState(outcome.VariableRequirement.SocialActivityCharacterState);
					}
					if (outcome.VariableRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetSocialClusterCharacterStatus(outcome.VariableRequirement.SocialClusterCharacterStatus);
					}
					if (outcome.VariableRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetSocialClusterStatus(outcome.VariableRequirement.SocialClusterStatus);
					}
					if (outcome.VariableRequirement.Secret != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetSecret(outcome.VariableRequirement.Secret);
					}
					if (outcome.VariableRequirement.StatusEffect != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetStatusEffect(outcome.VariableRequirement.StatusEffect);
					}
					if (outcome.VariableRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetOutcomeType(outcome.VariableRequirement.OutcomeType);
					}
					if (outcome.VariableRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetItemTarget(outcome.VariableRequirement.ItemTarget);
					}
					if (outcome.VariableRequirement.Goal != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetGoal(outcome.VariableRequirement.Goal);
					}
					if (outcome.VariableRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetCheckForAnyCharacterInHousehold(outcome.VariableRequirement.CheckForAnyCharacterInHousehold);
					}
					if (outcome.VariableRequirement.Score != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetScore(outcome.VariableRequirement.Score);
					}
					if (outcome.VariableRequirement.MaximumScoreValue != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetMaximumScoreValue(outcome.VariableRequirement.MaximumScoreValue);
					}
					if (outcome.VariableRequirement.CharacterRequirement != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetCharacterRequirement(outcome.VariableRequirement.CharacterRequirement);
					}
					if (outcome.VariableRequirement.ModelType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetModelType(outcome.VariableRequirement.ModelType);
					}
					if (outcome.VariableRequirement.LocatorTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetLocatorTag(outcome.VariableRequirement.LocatorTag);
					}
					if (outcome.VariableRequirement.LifeStage != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetLifeStage(outcome.VariableRequirement.LifeStage);
					}
					if (outcome.VariableRequirement.EmotionToIgnore != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetEmotionToIgnore(outcome.VariableRequirement.EmotionToIgnore);
					}
					if (outcome.VariableRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetDays(outcome.VariableRequirement.Days);
					}
					if (outcome.VariableRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetSuccessRateBaseLevel(outcome.VariableRequirement.SuccessRateBaseLevel);
					}
					if (outcome.VariableRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetCharacterConversationRole(outcome.VariableRequirement.CharacterConversationRole);
					}
					if (outcome.VariableRequirement.ConversationTag != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetConversationTag(outcome.VariableRequirement.ConversationTag);
					}
					if (outcome.VariableRequirement.CheckOnlyIdleCharacters)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetCheckOnlyIdleCharacters(outcome.VariableRequirement.CheckOnlyIdleCharacters);
					}
					if (outcome.VariableRequirement.MustBeDifferentActions)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetMustBeDifferentActions(outcome.VariableRequirement.MustBeDifferentActions);
					}
					if (outcome.VariableRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetMultipleRequirementConditionType(outcome.VariableRequirement.MultipleRequirementConditionType);
					}
					if (outcome.VariableRequirement.RandomValueMinIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetRandomValueMinIsDynamic(outcome.VariableRequirement.RandomValueMinIsDynamic);
					}
					if (outcome.VariableRequirement.RandomValueMaxIsDynamic)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetRandomValueMaxIsDynamic(outcome.VariableRequirement.RandomValueMaxIsDynamic);
					}
					if (outcome.VariableRequirement.RandomValueMin != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetRandomValueMin(outcome.VariableRequirement.RandomValueMin);
					}
					if (outcome.VariableRequirement.RandomValueMax != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetRandomValueMax(outcome.VariableRequirement.RandomValueMax);
					}
					if (outcome.VariableRequirement.RandomValueWeighted)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetRandomValueWeighted(outcome.VariableRequirement.RandomValueWeighted);
					}
					if (outcome.VariableRequirement.RoundToInt)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetRoundToInt(outcome.VariableRequirement.RoundToInt);
					}
					if (outcome.VariableRequirement.TogetherCardMustSucceed)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetTogetherCardMustSucceed(outcome.VariableRequirement.TogetherCardMustSucceed);
					}
					if (outcome.VariableRequirement.SpecialLot != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetSpecialLot(outcome.VariableRequirement.SpecialLot);
					}
					if (outcome.VariableRequirement.Gender != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetGender(outcome.VariableRequirement.Gender);
					}
					if (outcome.VariableRequirement.CommunityBundle != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetCommunityBundle(outcome.VariableRequirement.CommunityBundle);
					}
					if (outcome.VariableRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetStorytellerBool(outcome.VariableRequirement.StorytellerBool);
					}
					if (outcome.VariableRequirement.Level != 0)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetLevel(outcome.VariableRequirement.Level);
					}
					if (outcome.VariableRequirement.DoNotUseForTargetting)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetDoNotUseForTargetting(outcome.VariableRequirement.DoNotUseForTargetting);
					}
					if (outcome.VariableRequirement.TownAutonomyRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetTownAutonomyRule(outcome.VariableRequirement.TownAutonomyRule);
					}
					if (outcome.VariableRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetTownAutonomyDestinationState(outcome.VariableRequirement.TownAutonomyDestinationState);
					}
					if (outcome.VariableRequirement.LotItemLayer != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetLotItemLayer(outcome.VariableRequirement.LotItemLayer);
					}
					if (outcome.VariableRequirement.FastTravelMethod != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetFastTravelMethod(outcome.VariableRequirement.FastTravelMethod);
					}
					if (outcome.VariableRequirement.ItemFinderRule != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetItemFinderRule(outcome.VariableRequirement.ItemFinderRule);
					}
					if (outcome.VariableRequirement.ItemSlotType != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetItemSlotType(outcome.VariableRequirement.ItemSlotType);
					}
					if (outcome.VariableRequirement.AllSlotMustBeAvailable)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetAllSlotMustBeAvailable(outcome.VariableRequirement.AllSlotMustBeAvailable);
					}
					if (outcome.VariableRequirement.CharacterGUID != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetCharacterGUID(outcome.VariableRequirement.CharacterGUID);
					}
					if (outcome.VariableRequirement.MustBeTrue)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetMustBeTrue(outcome.VariableRequirement.MustBeTrue);
					}
					if (outcome.VariableRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetItemSpawnerGroup(outcome.VariableRequirement.ItemSpawnerGroup);
					}
					if (outcome.VariableRequirement.FromCollection != 0L)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetFromCollection(outcome.VariableRequirement.FromCollection);
					}
					if (outcome.VariableRequirement.DistanceFromLot != 0f)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetDistanceFromLot(outcome.VariableRequirement.DistanceFromLot);
					}
					if (outcome.VariableRequirement.WithCurrentGroup)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetWithCurrentGroup(outcome.VariableRequirement.WithCurrentGroup);
					}
					if (outcome.VariableRequirement.WithAnyCharacter)
					{
						Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).VariableRequirement.SetWithAnyCharacter(outcome.VariableRequirement.WithAnyCharacter);
					}
				}
				if (outcome.Multiplier != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetMultiplier(outcome.Multiplier);
				}
				if (outcome.NeedDecayValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetNeedDecayValue(outcome.NeedDecayValue);
				}
				if (outcome.NeedReliefValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetNeedReliefValue(outcome.NeedReliefValue);
				}
				if (outcome.NeedValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetNeedValue(outcome.NeedValue);
				}
				if (outcome.SkillPercentageValueToLevelUp != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSkillPercentageValueToLevelUp(outcome.SkillPercentageValueToLevelUp);
				}
				if (outcome.FloatingTextProfile != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetFloatingTextProfile(outcome.FloatingTextProfile);
				}
				if (outcome.FloatingTextTranslationKey != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetFloatingTextTranslationKey(outcome.FloatingTextTranslationKey);
				}
				if (outcome.NumberOfPoints != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetNumberOfPoints(outcome.NumberOfPoints);
				}
				if (outcome.Domain != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetDomain(outcome.Domain);
				}
				if (outcome.Increment != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetIncrement(outcome.Increment);
				}
				if (outcome.UnlockableValue != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetUnlockableValue(outcome.UnlockableValue);
				}
				if (outcome.OutcomesToPerformOnTargetCharacter != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_SetArraySize(outcome.OutcomesToPerformOnTargetCharacter.Length);
					for (int num29 = 0; num29 < outcome.OutcomesToPerformOnTargetCharacter.Length; num29++)
					{
						Outcome outcome4 = outcome.OutcomesToPerformOnTargetCharacter[num29];
						ulong gUID34 = outcome4.GUID;
						if (outcome4.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetGUID(outcome4.GUID);
						}
						if (outcome4.Type != OutcomeType.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetType(outcome4.Type);
						}
						if (outcome4.Timing != ActionTiming.Start)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetTiming(outcome4.Timing);
						}
						if (outcome4.Skill != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSkill(outcome4.Skill);
						}
						if (outcome4.SkillLevelToSet != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSkillLevelToSet(outcome4.SkillLevelToSet);
						}
						if (outcome4.SkillExperienceGained != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSkillExperienceGained(outcome4.SkillExperienceGained);
						}
						if (outcome4.AmongSkillsAlreadyPractised)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetAmongSkillsAlreadyPractised(outcome4.AmongSkillsAlreadyPractised);
						}
						if (outcome4.AmongSkillsUsefulForOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetAmongSkillsUsefulForOccupation(outcome4.AmongSkillsUsefulForOccupation);
						}
						if (outcome4.AmongSkillsWorkedOnToday)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetAmongSkillsWorkedOnToday(outcome4.AmongSkillsWorkedOnToday);
						}
						if (outcome4.PreventSkillLevelUp)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetPreventSkillLevelUp(outcome4.PreventSkillLevelUp);
						}
						if (outcome4.MessageToCall != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetMessageToCall(outcome4.MessageToCall);
						}
						if (outcome4.CheatToCall != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCheatToCall(outcome4.CheatToCall);
						}
						if (outcome4.LabelToAffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetLabelToAffect(outcome4.LabelToAffect);
						}
						if (outcome4.LabelToImprove != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetLabelToImprove(outcome4.LabelToImprove);
						}
						if (outcome4.InformationToGet != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetInformationToGet(outcome4.InformationToGet);
						}
						if (outcome4.Occupation != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetOccupation(outcome4.Occupation);
						}
						if (outcome4.TargetsSpecificCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetTargetsSpecificCharacter(outcome4.TargetsSpecificCharacter);
						}
						if (outcome4.CharacterIndex != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCharacterIndex(outcome4.CharacterIndex);
						}
						if (outcome4.BillableElement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetBillableElement(outcome4.BillableElement);
						}
						if (outcome4.UsageAmount != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetUsageAmount(outcome4.UsageAmount);
						}
						if (outcome4.MoneyAmount != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetMoneyAmount(outcome4.MoneyAmount);
						}
						if (outcome4.SkinMoneyProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSkinMoneyProperty(outcome4.SkinMoneyProperty);
						}
						if (outcome4.StanceChangeValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetStanceChangeValue(outcome4.StanceChangeValue);
						}
						if (outcome4.UsesStaticSuccessRate)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetUsesStaticSuccessRate(outcome4.UsesStaticSuccessRate);
						}
						if (outcome4.IgnoreGlobalModifiers)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetIgnoreGlobalModifiers(outcome4.IgnoreGlobalModifiers);
						}
						if (outcome4.SuccessRateBaseLevel != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSuccessRateBaseLevel(outcome4.SuccessRateBaseLevel);
						}
						if (outcome4.SuccessRate != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSuccessRate(outcome4.SuccessRate);
						}
						if (outcome4.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetRandomSeedType(outcome4.RandomSeedType);
						}
						if (outcome4.InteractionSkinGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetInteractionSkinGUID(outcome4.InteractionSkinGUID);
						}
						if (outcome4.Notification != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetNotification(outcome4.Notification);
						}
						if (outcome4.IgnoreNonHouseholdCharacters)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetIgnoreNonHouseholdCharacters(outcome4.IgnoreNonHouseholdCharacters);
						}
						if (outcome4.NotificationNoMoreSkins != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetNotificationNoMoreSkins(outcome4.NotificationNoMoreSkins);
						}
						if (outcome4.NotificationAlreadyKnown != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetNotificationAlreadyKnown(outcome4.NotificationAlreadyKnown);
						}
						if (outcome4.PrefabGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetPrefabGUID(outcome4.PrefabGUID);
						}
						if (outcome4.CatalogueItemGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCatalogueItemGUID(outcome4.CatalogueItemGUID);
						}
						if (outcome4.DoNotAttemptToAddDataItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetDoNotAttemptToAddDataItem(outcome4.DoNotAttemptToAddDataItem);
						}
						if (outcome4.ShowNotification)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetShowNotification(outcome4.ShowNotification);
						}
						if (outcome4.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCatalogueItemSkinnedByTag(outcome4.CatalogueItemSkinnedByTag);
						}
						if (outcome4.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome4.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome4.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCatalogueItemSkinnedByTagStepState(outcome4.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome4.CatalogueItemFurtherSkinned)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCatalogueItemFurtherSkinned(outcome4.CatalogueItemFurtherSkinned);
						}
						if (outcome4.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome4.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome4.CatalogueItemTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCatalogueItemTag(outcome4.CatalogueItemTag);
						}
						if (outcome4.CopyItemStates)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCopyItemStates(outcome4.CopyItemStates);
						}
						if (outcome4.WholeNumberOnly)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetWholeNumberOnly(outcome4.WholeNumberOnly);
						}
						if (outcome4.CollectibleElement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCollectibleElement(outcome4.CollectibleElement);
						}
						if (outcome4.ItemLocatorTagGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetItemLocatorTagGUID(outcome4.ItemLocatorTagGUID);
						}
						if (outcome4.Want != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetWant(outcome4.Want);
						}
						if (outcome4.WantIgnoresLimit)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetWantIgnoresLimit(outcome4.WantIgnoresLimit);
						}
						if (outcome4.IsGenericEmotion)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetIsGenericEmotion(outcome4.IsGenericEmotion);
						}
						if (outcome4.Emotion != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetEmotion(outcome4.Emotion);
						}
						if (outcome4.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetExperienceToLevelUpPercentage(outcome4.ExperienceToLevelUpPercentage);
						}
						if (outcome4.IsSkillRangeValues)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetIsSkillRangeValues(outcome4.IsSkillRangeValues);
						}
						if (outcome4.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSkillLevelRule(outcome4.SkillLevelRule);
						}
						if (outcome4.SkillLevelValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSkillLevelValue(outcome4.SkillLevelValue);
						}
						if (outcome4.StartSkillLevelValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetStartSkillLevelValue(outcome4.StartSkillLevelValue);
						}
						if (outcome4.EndSkillLevelValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetEndSkillLevelValue(outcome4.EndSkillLevelValue);
						}
						if (outcome4.EmotionType != EmotionsInControl.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetEmotionType(outcome4.EmotionType);
						}
						if (outcome4.ConsumeEmotionHasRules)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetConsumeEmotionHasRules(outcome4.ConsumeEmotionHasRules);
						}
						if (outcome4.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetConsumeEmotionRule(outcome4.ConsumeEmotionRule);
						}
						if (outcome4.ConsumeEmotionRuleValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetConsumeEmotionRuleValue(outcome4.ConsumeEmotionRuleValue);
						}
						if (outcome4.Secret != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSecret(outcome4.Secret);
						}
						if (outcome4.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetAffectedOccupation(outcome4.AffectedOccupation);
						}
						if (outcome4.Company != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCompany(outcome4.Company);
						}
						if (outcome4.Unlockable != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetUnlockable(outcome4.Unlockable);
						}
						if (outcome4.NumberOfVacationDays != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetNumberOfVacationDays(outcome4.NumberOfVacationDays);
						}
						if (outcome4.StayInCurrentInteraction)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetStayInCurrentInteraction(outcome4.StayInCurrentInteraction);
						}
						if (outcome4.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetItemTarget(outcome4.ItemTarget);
						}
						if (outcome4.GiveMoney)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetGiveMoney(outcome4.GiveMoney);
						}
						if (outcome4.BodyLocatorGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetBodyLocatorGUID(outcome4.BodyLocatorGUID);
						}
						if (outcome4.MakeTakenItemCreatedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetMakeTakenItemCreatedItem(outcome4.MakeTakenItemCreatedItem);
						}
						if (outcome4.InjectSkinFromItemIntoInteraction)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetInjectSkinFromItemIntoInteraction(outcome4.InjectSkinFromItemIntoInteraction);
						}
						if (outcome4.MakeItemPlacedOnClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetMakeItemPlacedOnClickedItem(outcome4.MakeItemPlacedOnClickedItem);
						}
						if (outcome4.InjectSkinnedSkin)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetInjectSkinnedSkin(outcome4.InjectSkinnedSkin);
						}
						if (outcome4.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSkinPropertyTagToGrabSkinFrom(outcome4.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome4.Duration != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetDuration(outcome4.Duration);
						}
						if (outcome4.PullCovers)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetPullCovers(outcome4.PullCovers);
						}
						if (outcome4.RemoveFromDeformation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetRemoveFromDeformation(outcome4.RemoveFromDeformation);
						}
						if (outcome4.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetItemDirtinessLogic(outcome4.ItemDirtinessLogic);
						}
						if (outcome4.SkinToInject != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSkinToInject(outcome4.SkinToInject);
						}
						if (outcome4.ItemSkinType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetItemSkinType(outcome4.ItemSkinType);
						}
						if (outcome4.SkinSkillRequirementProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSkinSkillRequirementProperty(outcome4.SkinSkillRequirementProperty);
						}
						if (outcome4.AudioContainerSkinTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetAudioContainerSkinTag(outcome4.AudioContainerSkinTag);
						}
						if (outcome4.Equipment != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetEquipment(outcome4.Equipment);
						}
						if (outcome4.NeedToAffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetNeedToAffect(outcome4.NeedToAffect);
						}
						if (outcome4.StatusEffectGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetStatusEffectGUID(outcome4.StatusEffectGUID);
						}
						if (outcome4.StatusEffectHasOverrideDuration)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetStatusEffectHasOverrideDuration(outcome4.StatusEffectHasOverrideDuration);
						}
						if (outcome4.StatusEffectOverrideDuration != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetStatusEffectOverrideDuration(outcome4.StatusEffectOverrideDuration);
						}
						if (outcome4.ShowStatusEffectAdded)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetShowStatusEffectAdded(outcome4.ShowStatusEffectAdded);
						}
						if (outcome4.PersonalityExperienceGained != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetPersonalityExperienceGained(outcome4.PersonalityExperienceGained);
						}
						if (outcome4.BasedOnVariable)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetBasedOnVariable(outcome4.BasedOnVariable);
						}
						if (outcome4.Multiplier != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetMultiplier(outcome4.Multiplier);
						}
						if (outcome4.NeedDecayValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetNeedDecayValue(outcome4.NeedDecayValue);
						}
						if (outcome4.NeedReliefValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetNeedReliefValue(outcome4.NeedReliefValue);
						}
						if (outcome4.NeedValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetNeedValue(outcome4.NeedValue);
						}
						if (outcome4.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSkillPercentageValueToLevelUp(outcome4.SkillPercentageValueToLevelUp);
						}
						if (outcome4.FloatingTextProfile != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetFloatingTextProfile(outcome4.FloatingTextProfile);
						}
						if (outcome4.FloatingTextTranslationKey != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetFloatingTextTranslationKey(outcome4.FloatingTextTranslationKey);
						}
						if (outcome4.NumberOfPoints != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetNumberOfPoints(outcome4.NumberOfPoints);
						}
						if (outcome4.Domain != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetDomain(outcome4.Domain);
						}
						if (outcome4.Increment != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetIncrement(outcome4.Increment);
						}
						if (outcome4.UnlockableValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetUnlockableValue(outcome4.UnlockableValue);
						}
						if (outcome4.MakeTargetMainCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetMakeTargetMainCharacter(outcome4.MakeTargetMainCharacter);
						}
						if (outcome4.IgnoringSelf)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetIgnoringSelf(outcome4.IgnoringSelf);
						}
						if (outcome4.MinutesValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetMinutesValue(outcome4.MinutesValue);
						}
						if (outcome4.AngleOffset != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetAngleOffset(outcome4.AngleOffset);
						}
						if (outcome4.SpecialLot != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSpecialLot(outcome4.SpecialLot);
						}
						if (outcome4.ScrollingEnvironmentSquence != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetScrollingEnvironmentSquence(outcome4.ScrollingEnvironmentSquence);
						}
						if (outcome4.AchievementToTrigger != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetAchievementToTrigger(outcome4.AchievementToTrigger);
						}
						if (outcome4.Name != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetName(outcome4.Name);
						}
						if (outcome4.NormalizedPosition != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetNormalizedPosition(outcome4.NormalizedPosition);
						}
						if (outcome4.Storyboard != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetStoryboard(outcome4.Storyboard);
						}
						if (outcome4.OutfitType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetOutfitType(outcome4.OutfitType);
						}
						if (outcome4.SpecificOutfit != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetSpecificOutfit(outcome4.SpecificOutfit);
						}
						if (outcome4.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetLimitedCharacterCreatorAccess(outcome4.LimitedCharacterCreatorAccess);
						}
						if (outcome4.Value != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetValue(outcome4.Value);
						}
						if (outcome4.CalendarEvent != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCalendarEvent(outcome4.CalendarEvent);
						}
						if (outcome4.Goal != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetGoal(outcome4.Goal);
						}
						if (outcome4.Letter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetLetter(outcome4.Letter);
						}
						if (outcome4.Aura != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetAura(outcome4.Aura);
						}
						if (outcome4.AlsoUpdateInteraction)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetAlsoUpdateInteraction(outcome4.AlsoUpdateInteraction);
						}
						if (outcome4.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetItemPlacementSlotsTypeGUID(outcome4.ItemPlacementSlotsTypeGUID);
						}
						if (outcome4.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome4.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome4.PageToOpen != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetPageToOpen(outcome4.PageToOpen);
						}
						if (outcome4.AudioContainer != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetAudioContainer(outcome4.AudioContainer);
						}
						if (outcome4.TownAutonomyRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetTownAutonomyRule(outcome4.TownAutonomyRule);
						}
						if (outcome4.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetNotificationOnUserSelectedCharacter(outcome4.NotificationOnUserSelectedCharacter);
						}
						if (outcome4.DropOnFloor)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetDropOnFloor(outcome4.DropOnFloor);
						}
						if (outcome4.FastTravelMethod != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetFastTravelMethod(outcome4.FastTravelMethod);
						}
						if (outcome4.LotTypeToZoom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetLotTypeToZoom(outcome4.LotTypeToZoom);
						}
						if (outcome4.CompanyLotToZoom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCompanyLotToZoom(outcome4.CompanyLotToZoom);
						}
						if (outcome4.LotGUIDToZoom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetLotGUIDToZoom(outcome4.LotGUIDToZoom);
						}
						if (outcome4.CameraShakeProfile != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerformOnTargetCharacter_GetArrayElement(num29, gUID34)
								.SetCameraShakeProfile(outcome4.CameraShakeProfile);
						}
					}
				}
				if (outcome.MakeTargetMainCharacter)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetMakeTargetMainCharacter(outcome.MakeTargetMainCharacter);
				}
				if (outcome.OutcomesToPerform != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_SetArraySize(outcome.OutcomesToPerform.Length);
					for (int num30 = 0; num30 < outcome.OutcomesToPerform.Length; num30++)
					{
						Outcome outcome5 = outcome.OutcomesToPerform[num30];
						ulong gUID35 = outcome5.GUID;
						if (outcome5.GUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetGUID(outcome5.GUID);
						}
						if (outcome5.Type != OutcomeType.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetType(outcome5.Type);
						}
						if (outcome5.Timing != ActionTiming.Start)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetTiming(outcome5.Timing);
						}
						if (outcome5.Skill != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSkill(outcome5.Skill);
						}
						if (outcome5.SkillLevelToSet != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSkillLevelToSet(outcome5.SkillLevelToSet);
						}
						if (outcome5.SkillExperienceGained != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSkillExperienceGained(outcome5.SkillExperienceGained);
						}
						if (outcome5.AmongSkillsAlreadyPractised)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetAmongSkillsAlreadyPractised(outcome5.AmongSkillsAlreadyPractised);
						}
						if (outcome5.AmongSkillsUsefulForOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetAmongSkillsUsefulForOccupation(outcome5.AmongSkillsUsefulForOccupation);
						}
						if (outcome5.AmongSkillsWorkedOnToday)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetAmongSkillsWorkedOnToday(outcome5.AmongSkillsWorkedOnToday);
						}
						if (outcome5.PreventSkillLevelUp)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetPreventSkillLevelUp(outcome5.PreventSkillLevelUp);
						}
						if (outcome5.MessageToCall != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetMessageToCall(outcome5.MessageToCall);
						}
						if (outcome5.CheatToCall != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCheatToCall(outcome5.CheatToCall);
						}
						if (outcome5.LabelToAffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetLabelToAffect(outcome5.LabelToAffect);
						}
						if (outcome5.LabelToImprove != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetLabelToImprove(outcome5.LabelToImprove);
						}
						if (outcome5.InformationToGet != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetInformationToGet(outcome5.InformationToGet);
						}
						if (outcome5.Occupation != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetOccupation(outcome5.Occupation);
						}
						if (outcome5.TargetsSpecificCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetTargetsSpecificCharacter(outcome5.TargetsSpecificCharacter);
						}
						if (outcome5.CharacterIndex != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCharacterIndex(outcome5.CharacterIndex);
						}
						if (outcome5.BillableElement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetBillableElement(outcome5.BillableElement);
						}
						if (outcome5.UsageAmount != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetUsageAmount(outcome5.UsageAmount);
						}
						if (outcome5.MoneyAmount != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetMoneyAmount(outcome5.MoneyAmount);
						}
						if (outcome5.SkinMoneyProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSkinMoneyProperty(outcome5.SkinMoneyProperty);
						}
						if (outcome5.StanceChangeValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetStanceChangeValue(outcome5.StanceChangeValue);
						}
						if (outcome5.UsesStaticSuccessRate)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetUsesStaticSuccessRate(outcome5.UsesStaticSuccessRate);
						}
						if (outcome5.IgnoreGlobalModifiers)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetIgnoreGlobalModifiers(outcome5.IgnoreGlobalModifiers);
						}
						if (outcome5.SuccessRateBaseLevel != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSuccessRateBaseLevel(outcome5.SuccessRateBaseLevel);
						}
						if (outcome5.SuccessRate != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSuccessRate(outcome5.SuccessRate);
						}
						if (outcome5.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetRandomSeedType(outcome5.RandomSeedType);
						}
						if (outcome5.InteractionSkinGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetInteractionSkinGUID(outcome5.InteractionSkinGUID);
						}
						if (outcome5.Notification != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetNotification(outcome5.Notification);
						}
						if (outcome5.IgnoreNonHouseholdCharacters)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetIgnoreNonHouseholdCharacters(outcome5.IgnoreNonHouseholdCharacters);
						}
						if (outcome5.NotificationNoMoreSkins != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetNotificationNoMoreSkins(outcome5.NotificationNoMoreSkins);
						}
						if (outcome5.NotificationAlreadyKnown != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetNotificationAlreadyKnown(outcome5.NotificationAlreadyKnown);
						}
						if (outcome5.PrefabGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetPrefabGUID(outcome5.PrefabGUID);
						}
						if (outcome5.CatalogueItemGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCatalogueItemGUID(outcome5.CatalogueItemGUID);
						}
						if (outcome5.DoNotAttemptToAddDataItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetDoNotAttemptToAddDataItem(outcome5.DoNotAttemptToAddDataItem);
						}
						if (outcome5.ShowNotification)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetShowNotification(outcome5.ShowNotification);
						}
						if (outcome5.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCatalogueItemSkinnedByTag(outcome5.CatalogueItemSkinnedByTag);
						}
						if (outcome5.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome5.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome5.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCatalogueItemSkinnedByTagStepState(outcome5.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome5.CatalogueItemFurtherSkinned)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCatalogueItemFurtherSkinned(outcome5.CatalogueItemFurtherSkinned);
						}
						if (outcome5.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome5.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome5.CatalogueItemTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCatalogueItemTag(outcome5.CatalogueItemTag);
						}
						if (outcome5.CopyItemStates)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCopyItemStates(outcome5.CopyItemStates);
						}
						if (outcome5.WholeNumberOnly)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetWholeNumberOnly(outcome5.WholeNumberOnly);
						}
						if (outcome5.CollectibleElement != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCollectibleElement(outcome5.CollectibleElement);
						}
						if (outcome5.ItemLocatorTagGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetItemLocatorTagGUID(outcome5.ItemLocatorTagGUID);
						}
						if (outcome5.Want != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetWant(outcome5.Want);
						}
						if (outcome5.WantIgnoresLimit)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetWantIgnoresLimit(outcome5.WantIgnoresLimit);
						}
						if (outcome5.IsGenericEmotion)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetIsGenericEmotion(outcome5.IsGenericEmotion);
						}
						if (outcome5.Emotion != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetEmotion(outcome5.Emotion);
						}
						if (outcome5.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetExperienceToLevelUpPercentage(outcome5.ExperienceToLevelUpPercentage);
						}
						if (outcome5.IsSkillRangeValues)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetIsSkillRangeValues(outcome5.IsSkillRangeValues);
						}
						if (outcome5.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSkillLevelRule(outcome5.SkillLevelRule);
						}
						if (outcome5.SkillLevelValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSkillLevelValue(outcome5.SkillLevelValue);
						}
						if (outcome5.StartSkillLevelValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetStartSkillLevelValue(outcome5.StartSkillLevelValue);
						}
						if (outcome5.EndSkillLevelValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetEndSkillLevelValue(outcome5.EndSkillLevelValue);
						}
						if (outcome5.EmotionType != EmotionsInControl.None)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetEmotionType(outcome5.EmotionType);
						}
						if (outcome5.ConsumeEmotionHasRules)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetConsumeEmotionHasRules(outcome5.ConsumeEmotionHasRules);
						}
						if (outcome5.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetConsumeEmotionRule(outcome5.ConsumeEmotionRule);
						}
						if (outcome5.ConsumeEmotionRuleValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetConsumeEmotionRuleValue(outcome5.ConsumeEmotionRuleValue);
						}
						if (outcome5.Secret != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSecret(outcome5.Secret);
						}
						if (outcome5.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetAffectedOccupation(outcome5.AffectedOccupation);
						}
						if (outcome5.Company != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCompany(outcome5.Company);
						}
						if (outcome5.Unlockable != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetUnlockable(outcome5.Unlockable);
						}
						if (outcome5.NumberOfVacationDays != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetNumberOfVacationDays(outcome5.NumberOfVacationDays);
						}
						if (outcome5.StayInCurrentInteraction)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetStayInCurrentInteraction(outcome5.StayInCurrentInteraction);
						}
						if (outcome5.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetItemTarget(outcome5.ItemTarget);
						}
						if (outcome5.GiveMoney)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetGiveMoney(outcome5.GiveMoney);
						}
						if (outcome5.BodyLocatorGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetBodyLocatorGUID(outcome5.BodyLocatorGUID);
						}
						if (outcome5.MakeTakenItemCreatedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetMakeTakenItemCreatedItem(outcome5.MakeTakenItemCreatedItem);
						}
						if (outcome5.InjectSkinFromItemIntoInteraction)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetInjectSkinFromItemIntoInteraction(outcome5.InjectSkinFromItemIntoInteraction);
						}
						if (outcome5.MakeItemPlacedOnClickedItem)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetMakeItemPlacedOnClickedItem(outcome5.MakeItemPlacedOnClickedItem);
						}
						if (outcome5.InjectSkinnedSkin)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetInjectSkinnedSkin(outcome5.InjectSkinnedSkin);
						}
						if (outcome5.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSkinPropertyTagToGrabSkinFrom(outcome5.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome5.Duration != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetDuration(outcome5.Duration);
						}
						if (outcome5.PullCovers)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetPullCovers(outcome5.PullCovers);
						}
						if (outcome5.RemoveFromDeformation)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetRemoveFromDeformation(outcome5.RemoveFromDeformation);
						}
						if (outcome5.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetItemDirtinessLogic(outcome5.ItemDirtinessLogic);
						}
						if (outcome5.SkinToInject != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSkinToInject(outcome5.SkinToInject);
						}
						if (outcome5.ItemSkinType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetItemSkinType(outcome5.ItemSkinType);
						}
						if (outcome5.SkinSkillRequirementProperty != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSkinSkillRequirementProperty(outcome5.SkinSkillRequirementProperty);
						}
						if (outcome5.AudioContainerSkinTag != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetAudioContainerSkinTag(outcome5.AudioContainerSkinTag);
						}
						if (outcome5.Equipment != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetEquipment(outcome5.Equipment);
						}
						if (outcome5.NeedToAffect != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetNeedToAffect(outcome5.NeedToAffect);
						}
						if (outcome5.StatusEffectGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetStatusEffectGUID(outcome5.StatusEffectGUID);
						}
						if (outcome5.StatusEffectHasOverrideDuration)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetStatusEffectHasOverrideDuration(outcome5.StatusEffectHasOverrideDuration);
						}
						if (outcome5.StatusEffectOverrideDuration != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetStatusEffectOverrideDuration(outcome5.StatusEffectOverrideDuration);
						}
						if (outcome5.ShowStatusEffectAdded)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetShowStatusEffectAdded(outcome5.ShowStatusEffectAdded);
						}
						if (outcome5.PersonalityExperienceGained != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetPersonalityExperienceGained(outcome5.PersonalityExperienceGained);
						}
						if (outcome5.BasedOnVariable)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetBasedOnVariable(outcome5.BasedOnVariable);
						}
						if (outcome5.Multiplier != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetMultiplier(outcome5.Multiplier);
						}
						if (outcome5.NeedDecayValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetNeedDecayValue(outcome5.NeedDecayValue);
						}
						if (outcome5.NeedReliefValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetNeedReliefValue(outcome5.NeedReliefValue);
						}
						if (outcome5.NeedValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetNeedValue(outcome5.NeedValue);
						}
						if (outcome5.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSkillPercentageValueToLevelUp(outcome5.SkillPercentageValueToLevelUp);
						}
						if (outcome5.FloatingTextProfile != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetFloatingTextProfile(outcome5.FloatingTextProfile);
						}
						if (outcome5.FloatingTextTranslationKey != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetFloatingTextTranslationKey(outcome5.FloatingTextTranslationKey);
						}
						if (outcome5.NumberOfPoints != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetNumberOfPoints(outcome5.NumberOfPoints);
						}
						if (outcome5.Domain != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetDomain(outcome5.Domain);
						}
						if (outcome5.Increment != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetIncrement(outcome5.Increment);
						}
						if (outcome5.UnlockableValue != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetUnlockableValue(outcome5.UnlockableValue);
						}
						if (outcome5.MakeTargetMainCharacter)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetMakeTargetMainCharacter(outcome5.MakeTargetMainCharacter);
						}
						if (outcome5.IgnoringSelf)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetIgnoringSelf(outcome5.IgnoringSelf);
						}
						if (outcome5.MinutesValue != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetMinutesValue(outcome5.MinutesValue);
						}
						if (outcome5.AngleOffset != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetAngleOffset(outcome5.AngleOffset);
						}
						if (outcome5.SpecialLot != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSpecialLot(outcome5.SpecialLot);
						}
						if (outcome5.ScrollingEnvironmentSquence != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetScrollingEnvironmentSquence(outcome5.ScrollingEnvironmentSquence);
						}
						if (outcome5.AchievementToTrigger != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetAchievementToTrigger(outcome5.AchievementToTrigger);
						}
						if (outcome5.Name != null)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetName(outcome5.Name);
						}
						if (outcome5.NormalizedPosition != 0f)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetNormalizedPosition(outcome5.NormalizedPosition);
						}
						if (outcome5.Storyboard != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetStoryboard(outcome5.Storyboard);
						}
						if (outcome5.OutfitType != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetOutfitType(outcome5.OutfitType);
						}
						if (outcome5.SpecificOutfit != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetSpecificOutfit(outcome5.SpecificOutfit);
						}
						if (outcome5.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetLimitedCharacterCreatorAccess(outcome5.LimitedCharacterCreatorAccess);
						}
						if (outcome5.Value != 0)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetValue(outcome5.Value);
						}
						if (outcome5.CalendarEvent != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCalendarEvent(outcome5.CalendarEvent);
						}
						if (outcome5.Goal != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetGoal(outcome5.Goal);
						}
						if (outcome5.Letter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetLetter(outcome5.Letter);
						}
						if (outcome5.Aura != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetAura(outcome5.Aura);
						}
						if (outcome5.AlsoUpdateInteraction)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetAlsoUpdateInteraction(outcome5.AlsoUpdateInteraction);
						}
						if (outcome5.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetItemPlacementSlotsTypeGUID(outcome5.ItemPlacementSlotsTypeGUID);
						}
						if (outcome5.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome5.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome5.PageToOpen != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetPageToOpen(outcome5.PageToOpen);
						}
						if (outcome5.AudioContainer != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetAudioContainer(outcome5.AudioContainer);
						}
						if (outcome5.TownAutonomyRule != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetTownAutonomyRule(outcome5.TownAutonomyRule);
						}
						if (outcome5.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetNotificationOnUserSelectedCharacter(outcome5.NotificationOnUserSelectedCharacter);
						}
						if (outcome5.DropOnFloor)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetDropOnFloor(outcome5.DropOnFloor);
						}
						if (outcome5.FastTravelMethod != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetFastTravelMethod(outcome5.FastTravelMethod);
						}
						if (outcome5.LotTypeToZoom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetLotTypeToZoom(outcome5.LotTypeToZoom);
						}
						if (outcome5.CompanyLotToZoom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCompanyLotToZoom(outcome5.CompanyLotToZoom);
						}
						if (outcome5.LotGUIDToZoom != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetLotGUIDToZoom(outcome5.LotGUIDToZoom);
						}
						if (outcome5.CameraShakeProfile != 0L)
						{
							Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).OutcomesToPerform_GetArrayElement(num30, gUID35)
								.SetCameraShakeProfile(outcome5.CameraShakeProfile);
						}
					}
				}
				if (outcome.IgnoringSelf)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetIgnoringSelf(outcome.IgnoringSelf);
				}
				if (outcome.MinutesValue != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetMinutesValue(outcome.MinutesValue);
				}
				if (outcome.AngleOffset != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetAngleOffset(outcome.AngleOffset);
				}
				if (outcome.SpecialLot != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSpecialLot(outcome.SpecialLot);
				}
				if (outcome.ScrollingEnvironmentSquence != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetScrollingEnvironmentSquence(outcome.ScrollingEnvironmentSquence);
				}
				if (outcome.AchievementToTrigger != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetAchievementToTrigger(outcome.AchievementToTrigger);
				}
				if (outcome.Name != null)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetName(outcome.Name);
				}
				if (outcome.NormalizedPosition != 0f)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetNormalizedPosition(outcome.NormalizedPosition);
				}
				if (outcome.Storyboard != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetStoryboard(outcome.Storyboard);
				}
				if (outcome.OutfitType != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetOutfitType(outcome.OutfitType);
				}
				if (outcome.SpecificOutfit != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetSpecificOutfit(outcome.SpecificOutfit);
				}
				if (outcome.LimitedCharacterCreatorAccess != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetLimitedCharacterCreatorAccess(outcome.LimitedCharacterCreatorAccess);
				}
				if (outcome.Value != 0)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetValue(outcome.Value);
				}
				if (outcome.CalendarEvent != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCalendarEvent(outcome.CalendarEvent);
				}
				if (outcome.Goal != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetGoal(outcome.Goal);
				}
				if (outcome.Letter != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetLetter(outcome.Letter);
				}
				if (outcome.Aura != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetAura(outcome.Aura);
				}
				if (outcome.AlsoUpdateInteraction)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetAlsoUpdateInteraction(outcome.AlsoUpdateInteraction);
				}
				if (outcome.ItemPlacementSlotsTypeGUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetItemPlacementSlotsTypeGUID(outcome.ItemPlacementSlotsTypeGUID);
				}
				if (outcome.PlaceItemOnTargetedItemPlacementSlot)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetPlaceItemOnTargetedItemPlacementSlot(outcome.PlaceItemOnTargetedItemPlacementSlot);
				}
				if (outcome.PageToOpen != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetPageToOpen(outcome.PageToOpen);
				}
				if (outcome.AudioContainer != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetAudioContainer(outcome.AudioContainer);
				}
				if (outcome.TownAutonomyRule != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetTownAutonomyRule(outcome.TownAutonomyRule);
				}
				if (outcome.NotificationOnUserSelectedCharacter != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetNotificationOnUserSelectedCharacter(outcome.NotificationOnUserSelectedCharacter);
				}
				if (outcome.DropOnFloor)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetDropOnFloor(outcome.DropOnFloor);
				}
				if (outcome.FastTravelMethod != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetFastTravelMethod(outcome.FastTravelMethod);
				}
				if (outcome.LotTypeToZoom != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetLotTypeToZoom(outcome.LotTypeToZoom);
				}
				if (outcome.CompanyLotToZoom != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCompanyLotToZoom(outcome.CompanyLotToZoom);
				}
				if (outcome.LotGUIDToZoom != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetLotGUIDToZoom(outcome.LotGUIDToZoom);
				}
				if (outcome.CameraShakeProfile != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num19, gUID24).SetCameraShakeProfile(outcome.CameraShakeProfile);
				}
			}
		}
		if (item.SuccessRateBaseLevel != 0f)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetSuccessRateBaseLevel(item.SuccessRateBaseLevel);
		}
		if (item.SuccessRateModifiers != null)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SuccessRateModifiers_SetArraySize(item.SuccessRateModifiers.Length);
			for (int num31 = 0; num31 < item.SuccessRateModifiers.Length; num31++)
			{
				UlongAndGuid ulongAndGuid21 = item.SuccessRateModifiers[num31];
				ulong gUID36 = ulongAndGuid21.GUID;
				if (ulongAndGuid21.GUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SuccessRateModifiers_GetArrayElement(num31, gUID36).SetGUID(ulongAndGuid21.GUID);
				}
				if (ulongAndGuid21.Value != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SuccessRateModifiers_GetArrayElement(num31, gUID36).SetValue(ulongAndGuid21.Value);
				}
			}
		}
		if (item.ActionSuccess != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetActionSuccess(item.ActionSuccess);
		}
		if (item.ActionFailure != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetActionFailure(item.ActionFailure);
		}
		if (item.SocialActivityType != SocialActivityType.Default)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetSocialActivityType(item.SocialActivityType);
		}
		if (item.LeaveGroupIfCantFindTarget)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetLeaveGroupIfCantFindTarget(item.LeaveGroupIfCantFindTarget);
		}
		if (item.HasToUseTheSameItem)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetHasToUseTheSameItem(item.HasToUseTheSameItem);
		}
		if (item.SocialActivityItemFinderRule != null)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SocialActivityItemFinderRule_SetArraySize(item.SocialActivityItemFinderRule.Length);
			for (int num32 = 0; num32 < item.SocialActivityItemFinderRule.Length; num32++)
			{
				UlongAndGuid ulongAndGuid22 = item.SocialActivityItemFinderRule[num32];
				ulong gUID37 = ulongAndGuid22.GUID;
				if (ulongAndGuid22.GUID != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SocialActivityItemFinderRule_GetArrayElement(num32, gUID37).SetGUID(ulongAndGuid22.GUID);
				}
				if (ulongAndGuid22.Value != 0L)
				{
					Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SocialActivityItemFinderRule_GetArrayElement(num32, gUID37).SetValue(ulongAndGuid22.Value);
				}
			}
		}
		if (item.KeepSocialActivityWhenAlone)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetKeepSocialActivityWhenAlone(item.KeepSocialActivityWhenAlone);
		}
		if (item.SocialClusterType != SocialClusterType.CreateNewSocialCluster)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetSocialClusterType(item.SocialClusterType);
		}
		if (item.SocialClusterRules != 0L)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetSocialClusterRules(item.SocialClusterRules);
		}
		if (item.SocialClusterInPositionCondition != SocialClusterInPositionCondition.StartWhenInPosition)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetSocialClusterInPositionCondition(item.SocialClusterInPositionCondition);
		}
		if (item.MinimumDistanceBetweenCharacters != 0f)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetMinimumDistanceBetweenCharacters(item.MinimumDistanceBetweenCharacters);
		}
		if (item.IgnoreSocialClusterRuleForGroupOf1)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetIgnoreSocialClusterRuleForGroupOf1(item.IgnoreSocialClusterRuleForGroupOf1);
		}
		if (item.CancelSocialClusterIfAnyoneLeave)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetCancelSocialClusterIfAnyoneLeave(item.CancelSocialClusterIfAnyoneLeave);
		}
		if (item.WaitForEveryoneToBeDone)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetWaitForEveryoneToBeDone(item.WaitForEveryoneToBeDone);
		}
		if (item.SocialTargetCharacterMovesAndTurn)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetSocialTargetCharacterMovesAndTurn(item.SocialTargetCharacterMovesAndTurn);
		}
		if (item.IgnoreTargetCharacterAsSocialTarget)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetIgnoreTargetCharacterAsSocialTarget(item.IgnoreTargetCharacterAsSocialTarget);
		}
		if (item.LeaveGroupOnStart)
		{
			Settings.ActionsSetterAPI.AllActions_GetArrayElement(num, newGUID).SetLeaveGroupOnStart(item.LeaveGroupOnStart);
		}
	}
}
