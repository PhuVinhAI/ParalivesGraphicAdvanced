using Setting;

public class WantDuplicator
{
	public static void Duplicate(Want item)
	{
		int num = Settings.Get<Wants>().AllWants.Length;
		Settings.WantsSetterAPI.AllWants_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetDisplayNameParameters(item.DisplayNameParameters);
		if (item.Icon != 0L)
		{
			Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetIcon(item.Icon);
		}
		if (item.WantType != WantTypes.Want)
		{
			Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetWantType(item.WantType);
		}
		if (item.Target != WantTarget.Self)
		{
			Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetTarget(item.Target);
		}
		if (item.ChainQuestTag != 0L)
		{
			Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetChainQuestTag(item.ChainQuestTag);
		}
		if (item.CanBeFailed)
		{
			Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetCanBeFailed(item.CanBeFailed);
		}
		if (item.FailRequirement != null)
		{
			if (item.FailRequirement.GUID != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetGUID(item.FailRequirement.GUID);
			}
			if (item.FailRequirement.Type != ContextRequirementType.Undefined)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetType(item.FailRequirement.Type);
			}
			if (item.FailRequirement.MultipleRequirements != null)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_SetArraySize(item.FailRequirement.MultipleRequirements.Length);
				for (int i = 0; i < item.FailRequirement.MultipleRequirements.Length; i++)
				{
					ContextRequirement contextRequirement = item.FailRequirement.MultipleRequirements[i];
					ulong gUID = contextRequirement.GUID;
					if (contextRequirement.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetGUID(contextRequirement.GUID);
					}
					if (contextRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetType(contextRequirement.Type);
					}
					if (contextRequirement.IgnoringSelf)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetIgnoringSelf(contextRequirement.IgnoringSelf);
					}
					if (contextRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetOneSideOfPairMustBeInHousehold(contextRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement.RecentAction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetRecentAction(contextRequirement.RecentAction);
					}
					if (contextRequirement.RelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetRelationshipLabel(contextRequirement.RelationshipLabel);
					}
					if (contextRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetRelationshipLabelUseEquivalences(contextRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement.WithRelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetWithRelationshipLabel(contextRequirement.WithRelationshipLabel);
					}
					if (contextRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetOtherCharacterMustBeInHousehold(contextRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetOtherCharacterMustNotBeInHousehold(contextRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement.Skill != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetSkill(contextRequirement.Skill);
					}
					if (contextRequirement.ItemSkinType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetItemSkinType(contextRequirement.ItemSkinType);
					}
					if (contextRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetSkinSkillRequirementProperty(contextRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement.InteractionSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetInteractionSkin(contextRequirement.InteractionSkin);
					}
					if (contextRequirement.IgnoreKnowledgeSkills)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetIgnoreKnowledgeSkills(contextRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement.WithLevelRequirement)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetWithLevelRequirement(contextRequirement.WithLevelRequirement);
					}
					if (contextRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetSkillLevelingRequirementRule(contextRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetSkillLevelingRequirementValue(contextRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement.Want != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetWant(contextRequirement.Want);
					}
					if (contextRequirement.Aura != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetAura(contextRequirement.Aura);
					}
					if (contextRequirement.Occupation != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetOccupation(contextRequirement.Occupation);
					}
					if (contextRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetOccupationType(contextRequirement.OccupationType);
					}
					if (contextRequirement.OccupationUnlockable != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetOccupationUnlockable(contextRequirement.OccupationUnlockable);
					}
					if (contextRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetIsUnlockableFromPresentOccupation(contextRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetOccupationFrom(contextRequirement.OccupationFrom);
					}
					if (contextRequirement.MinLevel != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetMinLevel(contextRequirement.MinLevel);
					}
					if (contextRequirement.CompanyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetCompanyTag(contextRequirement.CompanyTag);
					}
					if (contextRequirement.Company != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetCompany(contextRequirement.Company);
					}
					if (contextRequirement.Domain != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetDomain(contextRequirement.Domain);
					}
					if (contextRequirement.Interaction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetInteraction(contextRequirement.Interaction);
					}
					if (contextRequirement.InteractionGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetInteractionGroup(contextRequirement.InteractionGroup);
					}
					if (contextRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetInteractionGroupToIgnore(contextRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement.ItemState != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetItemState(contextRequirement.ItemState);
					}
					if (contextRequirement.PersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetPersonalityTrait(contextRequirement.PersonalityTrait);
					}
					if (contextRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetOtherPersonalityTrait(contextRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetPersonalityTraitCategory(contextRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement.LotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetLotType(contextRequirement.LotType);
					}
					if (contextRequirement.IsLotTypeForbidden)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetIsLotTypeForbidden(contextRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement.Need != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetNeed(contextRequirement.Need);
					}
					if (contextRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetRandomSeedType(contextRequirement.RandomSeedType);
					}
					if (contextRequirement.ValueFrom != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetValueFrom(contextRequirement.ValueFrom);
					}
					if (contextRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetNumberOfSkillsToHaveLeveled(contextRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement.Emotion != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetEmotion(contextRequirement.Emotion);
					}
					if (contextRequirement.PositiveEmotion)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetPositiveEmotion(contextRequirement.PositiveEmotion);
					}
					if (contextRequirement.BrainLogicGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetBrainLogicGUID(contextRequirement.BrainLogicGUID);
					}
					if (contextRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetEmotionsInControl(contextRequirement.EmotionsInControl);
					}
					if (contextRequirement.BodySlider != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetBodySlider(contextRequirement.BodySlider);
					}
					if (contextRequirement.TogetherCard != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetTogetherCard(contextRequirement.TogetherCard);
					}
					if (contextRequirement.TogetherCardCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetTogetherCardCategory(contextRequirement.TogetherCardCategory);
					}
					if (contextRequirement.CheckLevelValue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetCheckLevelValue(contextRequirement.CheckLevelValue);
					}
					if (contextRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetRule(contextRequirement.Rule);
					}
					if (contextRequirement.Value != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetValue(contextRequirement.Value);
					}
					if (contextRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetNumberOfItemsRule(contextRequirement.NumberOfItemsRule);
					}
					if (contextRequirement.NumberOfItemsValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetNumberOfItemsValue(contextRequirement.NumberOfItemsValue);
					}
					if (contextRequirement.MinutesValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetMinutesValue(contextRequirement.MinutesValue);
					}
					if (contextRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetTimeOfDayMinimum(contextRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetTimeOfDayMaximum(contextRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetMemoryType(contextRequirement.MemoryType);
					}
					if (contextRequirement.Interval != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetInterval(contextRequirement.Interval);
					}
					if (contextRequirement.CheckInside)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetCheckInside(contextRequirement.CheckInside);
					}
					if (contextRequirement.TargettingSpecificItemTag)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetTargettingSpecificItemTag(contextRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement.CatalogueItem != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetCatalogueItem(contextRequirement.CatalogueItem);
					}
					if (contextRequirement.CatalogueItemTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetCatalogueItemTag(contextRequirement.CatalogueItemTag);
					}
					if (contextRequirement.TargettingSpecificItemSkin)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetTargettingSpecificItemSkin(contextRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement.ItemSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetItemSkin(contextRequirement.ItemSkin);
					}
					if (contextRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetTargettingSpecificItemSkinProperty(contextRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement.SkinPropertyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetSkinPropertyTag(contextRequirement.SkinPropertyTag);
					}
					if (contextRequirement.Price != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetPrice(contextRequirement.Price);
					}
					if (contextRequirement.Equipment != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetEquipment(contextRequirement.Equipment);
					}
					if (contextRequirement.EquipmentTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetEquipmentTag(contextRequirement.EquipmentTag);
					}
					if (contextRequirement.NewspaperArticle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetNewspaperArticle(contextRequirement.NewspaperArticle);
					}
					if (contextRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetNumberOfIssuesSinceLastPublished(contextRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetTimePeriodSinceInMinutes(contextRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement.OnlyCheckActiveOccupations)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetOnlyCheckActiveOccupations(contextRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement.KnownInformation != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetKnownInformation(contextRequirement.KnownInformation);
					}
					if (contextRequirement.Letter != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetLetter(contextRequirement.Letter);
					}
					if (contextRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetSocialActivityCharacterState(contextRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetSocialClusterCharacterStatus(contextRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetSocialClusterStatus(contextRequirement.SocialClusterStatus);
					}
					if (contextRequirement.Secret != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetSecret(contextRequirement.Secret);
					}
					if (contextRequirement.StatusEffect != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetStatusEffect(contextRequirement.StatusEffect);
					}
					if (contextRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetOutcomeType(contextRequirement.OutcomeType);
					}
					if (contextRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetItemTarget(contextRequirement.ItemTarget);
					}
					if (contextRequirement.Goal != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetGoal(contextRequirement.Goal);
					}
					if (contextRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetCheckForAnyCharacterInHousehold(contextRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement.Score != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetScore(contextRequirement.Score);
					}
					if (contextRequirement.MaximumScoreValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetMaximumScoreValue(contextRequirement.MaximumScoreValue);
					}
					if (contextRequirement.CharacterRequirement != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetCharacterRequirement(contextRequirement.CharacterRequirement);
					}
					if (contextRequirement.ModelType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetModelType(contextRequirement.ModelType);
					}
					if (contextRequirement.LocatorTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetLocatorTag(contextRequirement.LocatorTag);
					}
					if (contextRequirement.LifeStage != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetLifeStage(contextRequirement.LifeStage);
					}
					if (contextRequirement.EmotionToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetEmotionToIgnore(contextRequirement.EmotionToIgnore);
					}
					if (contextRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetDays(contextRequirement.Days);
					}
					if (contextRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetSuccessRateBaseLevel(contextRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetCharacterConversationRole(contextRequirement.CharacterConversationRole);
					}
					if (contextRequirement.ConversationTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetConversationTag(contextRequirement.ConversationTag);
					}
					if (contextRequirement.CheckOnlyIdleCharacters)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetCheckOnlyIdleCharacters(contextRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement.MustBeDifferentActions)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetMustBeDifferentActions(contextRequirement.MustBeDifferentActions);
					}
					if (contextRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetMultipleRequirementConditionType(contextRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement.RandomValueMinIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetRandomValueMinIsDynamic(contextRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement.RandomValueMaxIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement.RandomValueMin != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetRandomValueMin(contextRequirement.RandomValueMin);
					}
					if (contextRequirement.RandomValueMax != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetRandomValueMax(contextRequirement.RandomValueMax);
					}
					if (contextRequirement.RandomValueWeighted)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetRandomValueWeighted(contextRequirement.RandomValueWeighted);
					}
					if (contextRequirement.RoundToInt)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetRoundToInt(contextRequirement.RoundToInt);
					}
					if (contextRequirement.TogetherCardMustSucceed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetTogetherCardMustSucceed(contextRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement.SpecialLot != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetSpecialLot(contextRequirement.SpecialLot);
					}
					if (contextRequirement.Gender != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetGender(contextRequirement.Gender);
					}
					if (contextRequirement.CommunityBundle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetCommunityBundle(contextRequirement.CommunityBundle);
					}
					if (contextRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetStorytellerBool(contextRequirement.StorytellerBool);
					}
					if (contextRequirement.Level != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetLevel(contextRequirement.Level);
					}
					if (contextRequirement.DoNotUseForTargetting)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetDoNotUseForTargetting(contextRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement.TownAutonomyRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetTownAutonomyRule(contextRequirement.TownAutonomyRule);
					}
					if (contextRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetTownAutonomyDestinationState(contextRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement.LotItemLayer != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetLotItemLayer(contextRequirement.LotItemLayer);
					}
					if (contextRequirement.FastTravelMethod != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetFastTravelMethod(contextRequirement.FastTravelMethod);
					}
					if (contextRequirement.ItemFinderRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetItemFinderRule(contextRequirement.ItemFinderRule);
					}
					if (contextRequirement.ItemSlotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetItemSlotType(contextRequirement.ItemSlotType);
					}
					if (contextRequirement.AllSlotMustBeAvailable)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetAllSlotMustBeAvailable(contextRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement.CharacterGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetCharacterGUID(contextRequirement.CharacterGUID);
					}
					if (contextRequirement.MustBeTrue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetMustBeTrue(contextRequirement.MustBeTrue);
					}
					if (contextRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetItemSpawnerGroup(contextRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement.FromCollection != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetFromCollection(contextRequirement.FromCollection);
					}
					if (contextRequirement.DistanceFromLot != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetDistanceFromLot(contextRequirement.DistanceFromLot);
					}
					if (contextRequirement.WithCurrentGroup)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetWithCurrentGroup(contextRequirement.WithCurrentGroup);
					}
					if (contextRequirement.WithAnyCharacter)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleRequirements_GetArrayElement(i, gUID).SetWithAnyCharacter(contextRequirement.WithAnyCharacter);
					}
				}
			}
			if (item.FailRequirement.Requirement != null)
			{
				if (item.FailRequirement.Requirement.GUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetGUID(item.FailRequirement.Requirement.GUID);
				}
				if (item.FailRequirement.Requirement.Type != ContextRequirementType.Undefined)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetType(item.FailRequirement.Requirement.Type);
				}
				if (item.FailRequirement.Requirement.IgnoringSelf)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetIgnoringSelf(item.FailRequirement.Requirement.IgnoringSelf);
				}
				if (item.FailRequirement.Requirement.OneSideOfPairMustBeInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetOneSideOfPairMustBeInHousehold(item.FailRequirement.Requirement.OneSideOfPairMustBeInHousehold);
				}
				if (item.FailRequirement.Requirement.RecentAction != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetRecentAction(item.FailRequirement.Requirement.RecentAction);
				}
				if (item.FailRequirement.Requirement.RelationshipLabel != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetRelationshipLabel(item.FailRequirement.Requirement.RelationshipLabel);
				}
				if (item.FailRequirement.Requirement.RelationshipLabelUseEquivalences)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetRelationshipLabelUseEquivalences(item.FailRequirement.Requirement.RelationshipLabelUseEquivalences);
				}
				if (item.FailRequirement.Requirement.WithRelationshipLabel != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetWithRelationshipLabel(item.FailRequirement.Requirement.WithRelationshipLabel);
				}
				if (item.FailRequirement.Requirement.OtherCharacterMustBeInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetOtherCharacterMustBeInHousehold(item.FailRequirement.Requirement.OtherCharacterMustBeInHousehold);
				}
				if (item.FailRequirement.Requirement.OtherCharacterMustNotBeInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetOtherCharacterMustNotBeInHousehold(item.FailRequirement.Requirement.OtherCharacterMustNotBeInHousehold);
				}
				if (item.FailRequirement.Requirement.Skill != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetSkill(item.FailRequirement.Requirement.Skill);
				}
				if (item.FailRequirement.Requirement.ItemSkinType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetItemSkinType(item.FailRequirement.Requirement.ItemSkinType);
				}
				if (item.FailRequirement.Requirement.SkinSkillRequirementProperty != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetSkinSkillRequirementProperty(item.FailRequirement.Requirement.SkinSkillRequirementProperty);
				}
				if (item.FailRequirement.Requirement.InteractionSkin != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetInteractionSkin(item.FailRequirement.Requirement.InteractionSkin);
				}
				if (item.FailRequirement.Requirement.IgnoreKnowledgeSkills)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetIgnoreKnowledgeSkills(item.FailRequirement.Requirement.IgnoreKnowledgeSkills);
				}
				if (item.FailRequirement.Requirement.WithLevelRequirement)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetWithLevelRequirement(item.FailRequirement.Requirement.WithLevelRequirement);
				}
				if (item.FailRequirement.Requirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetSkillLevelingRequirementRule(item.FailRequirement.Requirement.SkillLevelingRequirementRule);
				}
				if (item.FailRequirement.Requirement.SkillLevelingRequirementValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetSkillLevelingRequirementValue(item.FailRequirement.Requirement.SkillLevelingRequirementValue);
				}
				if (item.FailRequirement.Requirement.Want != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetWant(item.FailRequirement.Requirement.Want);
				}
				if (item.FailRequirement.Requirement.Aura != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetAura(item.FailRequirement.Requirement.Aura);
				}
				if (item.FailRequirement.Requirement.Occupation != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetOccupation(item.FailRequirement.Requirement.Occupation);
				}
				if (item.FailRequirement.Requirement.OccupationType != SchoolJobTypes.Job)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetOccupationType(item.FailRequirement.Requirement.OccupationType);
				}
				if (item.FailRequirement.Requirement.OccupationUnlockable != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetOccupationUnlockable(item.FailRequirement.Requirement.OccupationUnlockable);
				}
				if (item.FailRequirement.Requirement.IsUnlockableFromPresentOccupation)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetIsUnlockableFromPresentOccupation(item.FailRequirement.Requirement.IsUnlockableFromPresentOccupation);
				}
				if (item.FailRequirement.Requirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetOccupationFrom(item.FailRequirement.Requirement.OccupationFrom);
				}
				if (item.FailRequirement.Requirement.MinLevel != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetMinLevel(item.FailRequirement.Requirement.MinLevel);
				}
				if (item.FailRequirement.Requirement.CompanyTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetCompanyTag(item.FailRequirement.Requirement.CompanyTag);
				}
				if (item.FailRequirement.Requirement.Company != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetCompany(item.FailRequirement.Requirement.Company);
				}
				if (item.FailRequirement.Requirement.Domain != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetDomain(item.FailRequirement.Requirement.Domain);
				}
				if (item.FailRequirement.Requirement.Interaction != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetInteraction(item.FailRequirement.Requirement.Interaction);
				}
				if (item.FailRequirement.Requirement.InteractionGroup != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetInteractionGroup(item.FailRequirement.Requirement.InteractionGroup);
				}
				if (item.FailRequirement.Requirement.InteractionGroupToIgnore != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetInteractionGroupToIgnore(item.FailRequirement.Requirement.InteractionGroupToIgnore);
				}
				if (item.FailRequirement.Requirement.ItemState != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetItemState(item.FailRequirement.Requirement.ItemState);
				}
				if (item.FailRequirement.Requirement.PersonalityTrait != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetPersonalityTrait(item.FailRequirement.Requirement.PersonalityTrait);
				}
				if (item.FailRequirement.Requirement.OtherPersonalityTrait != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetOtherPersonalityTrait(item.FailRequirement.Requirement.OtherPersonalityTrait);
				}
				if (item.FailRequirement.Requirement.PersonalityTraitCategory != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetPersonalityTraitCategory(item.FailRequirement.Requirement.PersonalityTraitCategory);
				}
				if (item.FailRequirement.Requirement.LotType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetLotType(item.FailRequirement.Requirement.LotType);
				}
				if (item.FailRequirement.Requirement.IsLotTypeForbidden)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetIsLotTypeForbidden(item.FailRequirement.Requirement.IsLotTypeForbidden);
				}
				if (item.FailRequirement.Requirement.Need != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetNeed(item.FailRequirement.Requirement.Need);
				}
				if (item.FailRequirement.Requirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetRandomSeedType(item.FailRequirement.Requirement.RandomSeedType);
				}
				if (item.FailRequirement.Requirement.ValueFrom != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetValueFrom(item.FailRequirement.Requirement.ValueFrom);
				}
				if (item.FailRequirement.Requirement.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetNumberOfSkillsToHaveLeveled(item.FailRequirement.Requirement.NumberOfSkillsToHaveLeveled);
				}
				if (item.FailRequirement.Requirement.Emotion != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetEmotion(item.FailRequirement.Requirement.Emotion);
				}
				if (item.FailRequirement.Requirement.PositiveEmotion)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetPositiveEmotion(item.FailRequirement.Requirement.PositiveEmotion);
				}
				if (item.FailRequirement.Requirement.BrainLogicGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetBrainLogicGUID(item.FailRequirement.Requirement.BrainLogicGUID);
				}
				if (item.FailRequirement.Requirement.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetEmotionsInControl(item.FailRequirement.Requirement.EmotionsInControl);
				}
				if (item.FailRequirement.Requirement.BodySlider != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetBodySlider(item.FailRequirement.Requirement.BodySlider);
				}
				if (item.FailRequirement.Requirement.TogetherCard != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetTogetherCard(item.FailRequirement.Requirement.TogetherCard);
				}
				if (item.FailRequirement.Requirement.TogetherCardCategory != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetTogetherCardCategory(item.FailRequirement.Requirement.TogetherCardCategory);
				}
				if (item.FailRequirement.Requirement.CheckLevelValue)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetCheckLevelValue(item.FailRequirement.Requirement.CheckLevelValue);
				}
				if (item.FailRequirement.Requirement.Rule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetRule(item.FailRequirement.Requirement.Rule);
				}
				if (item.FailRequirement.Requirement.Value != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetValue(item.FailRequirement.Requirement.Value);
				}
				if (item.FailRequirement.Requirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetNumberOfItemsRule(item.FailRequirement.Requirement.NumberOfItemsRule);
				}
				if (item.FailRequirement.Requirement.NumberOfItemsValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetNumberOfItemsValue(item.FailRequirement.Requirement.NumberOfItemsValue);
				}
				if (item.FailRequirement.Requirement.MinutesValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetMinutesValue(item.FailRequirement.Requirement.MinutesValue);
				}
				if (item.FailRequirement.Requirement.TimeOfDayMinimum != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetTimeOfDayMinimum(item.FailRequirement.Requirement.TimeOfDayMinimum);
				}
				if (item.FailRequirement.Requirement.TimeOfDayMaximum != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetTimeOfDayMaximum(item.FailRequirement.Requirement.TimeOfDayMaximum);
				}
				if (item.FailRequirement.Requirement.MemoryType != MemoryLogType.Action)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetMemoryType(item.FailRequirement.Requirement.MemoryType);
				}
				if (item.FailRequirement.Requirement.Interval != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetInterval(item.FailRequirement.Requirement.Interval);
				}
				if (item.FailRequirement.Requirement.CheckInside)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetCheckInside(item.FailRequirement.Requirement.CheckInside);
				}
				if (item.FailRequirement.Requirement.TargettingSpecificItemTag)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetTargettingSpecificItemTag(item.FailRequirement.Requirement.TargettingSpecificItemTag);
				}
				if (item.FailRequirement.Requirement.CatalogueItem != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetCatalogueItem(item.FailRequirement.Requirement.CatalogueItem);
				}
				if (item.FailRequirement.Requirement.CatalogueItemTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetCatalogueItemTag(item.FailRequirement.Requirement.CatalogueItemTag);
				}
				if (item.FailRequirement.Requirement.TargettingSpecificItemSkin)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetTargettingSpecificItemSkin(item.FailRequirement.Requirement.TargettingSpecificItemSkin);
				}
				if (item.FailRequirement.Requirement.ItemSkin != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetItemSkin(item.FailRequirement.Requirement.ItemSkin);
				}
				if (item.FailRequirement.Requirement.TargettingSpecificItemSkinProperty)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetTargettingSpecificItemSkinProperty(item.FailRequirement.Requirement.TargettingSpecificItemSkinProperty);
				}
				if (item.FailRequirement.Requirement.SkinPropertyTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetSkinPropertyTag(item.FailRequirement.Requirement.SkinPropertyTag);
				}
				if (item.FailRequirement.Requirement.Price != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetPrice(item.FailRequirement.Requirement.Price);
				}
				if (item.FailRequirement.Requirement.Equipment != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetEquipment(item.FailRequirement.Requirement.Equipment);
				}
				if (item.FailRequirement.Requirement.EquipmentTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetEquipmentTag(item.FailRequirement.Requirement.EquipmentTag);
				}
				if (item.FailRequirement.Requirement.NewspaperArticle != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetNewspaperArticle(item.FailRequirement.Requirement.NewspaperArticle);
				}
				if (item.FailRequirement.Requirement.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetNumberOfIssuesSinceLastPublished(item.FailRequirement.Requirement.NumberOfIssuesSinceLastPublished);
				}
				if (item.FailRequirement.Requirement.TimePeriodSinceInMinutes != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetTimePeriodSinceInMinutes(item.FailRequirement.Requirement.TimePeriodSinceInMinutes);
				}
				if (item.FailRequirement.Requirement.OnlyCheckActiveOccupations)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetOnlyCheckActiveOccupations(item.FailRequirement.Requirement.OnlyCheckActiveOccupations);
				}
				if (item.FailRequirement.Requirement.KnownInformation != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetKnownInformation(item.FailRequirement.Requirement.KnownInformation);
				}
				if (item.FailRequirement.Requirement.Letter != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetLetter(item.FailRequirement.Requirement.Letter);
				}
				if (item.FailRequirement.Requirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetSocialActivityCharacterState(item.FailRequirement.Requirement.SocialActivityCharacterState);
				}
				if (item.FailRequirement.Requirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetSocialClusterCharacterStatus(item.FailRequirement.Requirement.SocialClusterCharacterStatus);
				}
				if (item.FailRequirement.Requirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetSocialClusterStatus(item.FailRequirement.Requirement.SocialClusterStatus);
				}
				if (item.FailRequirement.Requirement.Secret != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetSecret(item.FailRequirement.Requirement.Secret);
				}
				if (item.FailRequirement.Requirement.StatusEffect != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetStatusEffect(item.FailRequirement.Requirement.StatusEffect);
				}
				if (item.FailRequirement.Requirement.OutcomeType != OutcomeType.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetOutcomeType(item.FailRequirement.Requirement.OutcomeType);
				}
				if (item.FailRequirement.Requirement.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetItemTarget(item.FailRequirement.Requirement.ItemTarget);
				}
				if (item.FailRequirement.Requirement.Goal != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetGoal(item.FailRequirement.Requirement.Goal);
				}
				if (item.FailRequirement.Requirement.CheckForAnyCharacterInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetCheckForAnyCharacterInHousehold(item.FailRequirement.Requirement.CheckForAnyCharacterInHousehold);
				}
				if (item.FailRequirement.Requirement.Score != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetScore(item.FailRequirement.Requirement.Score);
				}
				if (item.FailRequirement.Requirement.MaximumScoreValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetMaximumScoreValue(item.FailRequirement.Requirement.MaximumScoreValue);
				}
				if (item.FailRequirement.Requirement.CharacterRequirement != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetCharacterRequirement(item.FailRequirement.Requirement.CharacterRequirement);
				}
				if (item.FailRequirement.Requirement.ModelType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetModelType(item.FailRequirement.Requirement.ModelType);
				}
				if (item.FailRequirement.Requirement.LocatorTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetLocatorTag(item.FailRequirement.Requirement.LocatorTag);
				}
				if (item.FailRequirement.Requirement.LifeStage != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetLifeStage(item.FailRequirement.Requirement.LifeStage);
				}
				if (item.FailRequirement.Requirement.EmotionToIgnore != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetEmotionToIgnore(item.FailRequirement.Requirement.EmotionToIgnore);
				}
				if (item.FailRequirement.Requirement.Days != ScheduleDaysOfWeek.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetDays(item.FailRequirement.Requirement.Days);
				}
				if (item.FailRequirement.Requirement.SuccessRateBaseLevel != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetSuccessRateBaseLevel(item.FailRequirement.Requirement.SuccessRateBaseLevel);
				}
				if (item.FailRequirement.Requirement.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetCharacterConversationRole(item.FailRequirement.Requirement.CharacterConversationRole);
				}
				if (item.FailRequirement.Requirement.ConversationTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetConversationTag(item.FailRequirement.Requirement.ConversationTag);
				}
				if (item.FailRequirement.Requirement.CheckOnlyIdleCharacters)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetCheckOnlyIdleCharacters(item.FailRequirement.Requirement.CheckOnlyIdleCharacters);
				}
				if (item.FailRequirement.Requirement.MustBeDifferentActions)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetMustBeDifferentActions(item.FailRequirement.Requirement.MustBeDifferentActions);
				}
				if (item.FailRequirement.Requirement.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetMultipleRequirementConditionType(item.FailRequirement.Requirement.MultipleRequirementConditionType);
				}
				if (item.FailRequirement.Requirement.RandomValueMinIsDynamic)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetRandomValueMinIsDynamic(item.FailRequirement.Requirement.RandomValueMinIsDynamic);
				}
				if (item.FailRequirement.Requirement.RandomValueMaxIsDynamic)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetRandomValueMaxIsDynamic(item.FailRequirement.Requirement.RandomValueMaxIsDynamic);
				}
				if (item.FailRequirement.Requirement.RandomValueMin != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetRandomValueMin(item.FailRequirement.Requirement.RandomValueMin);
				}
				if (item.FailRequirement.Requirement.RandomValueMax != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetRandomValueMax(item.FailRequirement.Requirement.RandomValueMax);
				}
				if (item.FailRequirement.Requirement.RandomValueWeighted)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetRandomValueWeighted(item.FailRequirement.Requirement.RandomValueWeighted);
				}
				if (item.FailRequirement.Requirement.RoundToInt)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetRoundToInt(item.FailRequirement.Requirement.RoundToInt);
				}
				if (item.FailRequirement.Requirement.TogetherCardMustSucceed)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetTogetherCardMustSucceed(item.FailRequirement.Requirement.TogetherCardMustSucceed);
				}
				if (item.FailRequirement.Requirement.SpecialLot != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetSpecialLot(item.FailRequirement.Requirement.SpecialLot);
				}
				if (item.FailRequirement.Requirement.Gender != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetGender(item.FailRequirement.Requirement.Gender);
				}
				if (item.FailRequirement.Requirement.CommunityBundle != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetCommunityBundle(item.FailRequirement.Requirement.CommunityBundle);
				}
				if (item.FailRequirement.Requirement.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetStorytellerBool(item.FailRequirement.Requirement.StorytellerBool);
				}
				if (item.FailRequirement.Requirement.Level != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetLevel(item.FailRequirement.Requirement.Level);
				}
				if (item.FailRequirement.Requirement.DoNotUseForTargetting)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetDoNotUseForTargetting(item.FailRequirement.Requirement.DoNotUseForTargetting);
				}
				if (item.FailRequirement.Requirement.TownAutonomyRule != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetTownAutonomyRule(item.FailRequirement.Requirement.TownAutonomyRule);
				}
				if (item.FailRequirement.Requirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetTownAutonomyDestinationState(item.FailRequirement.Requirement.TownAutonomyDestinationState);
				}
				if (item.FailRequirement.Requirement.LotItemLayer != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetLotItemLayer(item.FailRequirement.Requirement.LotItemLayer);
				}
				if (item.FailRequirement.Requirement.FastTravelMethod != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetFastTravelMethod(item.FailRequirement.Requirement.FastTravelMethod);
				}
				if (item.FailRequirement.Requirement.ItemFinderRule != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetItemFinderRule(item.FailRequirement.Requirement.ItemFinderRule);
				}
				if (item.FailRequirement.Requirement.ItemSlotType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetItemSlotType(item.FailRequirement.Requirement.ItemSlotType);
				}
				if (item.FailRequirement.Requirement.AllSlotMustBeAvailable)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetAllSlotMustBeAvailable(item.FailRequirement.Requirement.AllSlotMustBeAvailable);
				}
				if (item.FailRequirement.Requirement.CharacterGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetCharacterGUID(item.FailRequirement.Requirement.CharacterGUID);
				}
				if (item.FailRequirement.Requirement.MustBeTrue)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetMustBeTrue(item.FailRequirement.Requirement.MustBeTrue);
				}
				if (item.FailRequirement.Requirement.ItemSpawnerGroup != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetItemSpawnerGroup(item.FailRequirement.Requirement.ItemSpawnerGroup);
				}
				if (item.FailRequirement.Requirement.FromCollection != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetFromCollection(item.FailRequirement.Requirement.FromCollection);
				}
				if (item.FailRequirement.Requirement.DistanceFromLot != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetDistanceFromLot(item.FailRequirement.Requirement.DistanceFromLot);
				}
				if (item.FailRequirement.Requirement.WithCurrentGroup)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetWithCurrentGroup(item.FailRequirement.Requirement.WithCurrentGroup);
				}
				if (item.FailRequirement.Requirement.WithAnyCharacter)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.Requirement.SetWithAnyCharacter(item.FailRequirement.Requirement.WithAnyCharacter);
				}
			}
			if (item.FailRequirement.IgnoringSelf)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetIgnoringSelf(item.FailRequirement.IgnoringSelf);
			}
			if (item.FailRequirement.OneSideOfPairMustBeInHousehold)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetOneSideOfPairMustBeInHousehold(item.FailRequirement.OneSideOfPairMustBeInHousehold);
			}
			if (item.FailRequirement.RecentAction != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetRecentAction(item.FailRequirement.RecentAction);
			}
			if (item.FailRequirement.RecentActions != null)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RecentActions_SetArraySize(item.FailRequirement.RecentActions.Length);
				for (int j = 0; j < item.FailRequirement.RecentActions.Length; j++)
				{
					UlongAndGuid ulongAndGuid = item.FailRequirement.RecentActions[j];
					ulong gUID2 = ulongAndGuid.GUID;
					if (ulongAndGuid.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RecentActions_GetArrayElement(j, gUID2).SetGUID(ulongAndGuid.GUID);
					}
					if (ulongAndGuid.Value != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RecentActions_GetArrayElement(j, gUID2).SetValue(ulongAndGuid.Value);
					}
				}
			}
			if (item.FailRequirement.RelationshipLabel != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetRelationshipLabel(item.FailRequirement.RelationshipLabel);
			}
			if (item.FailRequirement.RelationshipLabelUseEquivalences)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetRelationshipLabelUseEquivalences(item.FailRequirement.RelationshipLabelUseEquivalences);
			}
			if (item.FailRequirement.WithRelationshipLabel != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetWithRelationshipLabel(item.FailRequirement.WithRelationshipLabel);
			}
			if (item.FailRequirement.OtherCharacterMustBeInHousehold)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetOtherCharacterMustBeInHousehold(item.FailRequirement.OtherCharacterMustBeInHousehold);
			}
			if (item.FailRequirement.OtherCharacterMustNotBeInHousehold)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetOtherCharacterMustNotBeInHousehold(item.FailRequirement.OtherCharacterMustNotBeInHousehold);
			}
			if (item.FailRequirement.MustHaveAtLeastOneOfTheseLabels != null)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MustHaveAtLeastOneOfTheseLabels_SetArraySize(item.FailRequirement.MustHaveAtLeastOneOfTheseLabels.Length);
				for (int k = 0; k < item.FailRequirement.MustHaveAtLeastOneOfTheseLabels.Length; k++)
				{
					UlongAndGuid ulongAndGuid2 = item.FailRequirement.MustHaveAtLeastOneOfTheseLabels[k];
					ulong gUID3 = ulongAndGuid2.GUID;
					if (ulongAndGuid2.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MustHaveAtLeastOneOfTheseLabels_GetArrayElement(k, gUID3).SetGUID(ulongAndGuid2.GUID);
					}
					if (ulongAndGuid2.Value != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MustHaveAtLeastOneOfTheseLabels_GetArrayElement(k, gUID3).SetValue(ulongAndGuid2.Value);
					}
				}
			}
			if (item.FailRequirement.Skill != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetSkill(item.FailRequirement.Skill);
			}
			if (item.FailRequirement.ItemSkinType != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetItemSkinType(item.FailRequirement.ItemSkinType);
			}
			if (item.FailRequirement.SkinSkillRequirementProperty != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetSkinSkillRequirementProperty(item.FailRequirement.SkinSkillRequirementProperty);
			}
			if (item.FailRequirement.InteractionSkin != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetInteractionSkin(item.FailRequirement.InteractionSkin);
			}
			if (item.FailRequirement.IgnoreKnowledgeSkills)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetIgnoreKnowledgeSkills(item.FailRequirement.IgnoreKnowledgeSkills);
			}
			if (item.FailRequirement.WithLevelRequirement)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetWithLevelRequirement(item.FailRequirement.WithLevelRequirement);
			}
			if (item.FailRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetSkillLevelingRequirementRule(item.FailRequirement.SkillLevelingRequirementRule);
			}
			if (item.FailRequirement.SkillLevelingRequirementValue != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetSkillLevelingRequirementValue(item.FailRequirement.SkillLevelingRequirementValue);
			}
			if (item.FailRequirement.Want != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetWant(item.FailRequirement.Want);
			}
			if (item.FailRequirement.Aura != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetAura(item.FailRequirement.Aura);
			}
			if (item.FailRequirement.Occupation != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetOccupation(item.FailRequirement.Occupation);
			}
			if (item.FailRequirement.OccupationType != SchoolJobTypes.Job)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetOccupationType(item.FailRequirement.OccupationType);
			}
			if (item.FailRequirement.OccupationUnlockable != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetOccupationUnlockable(item.FailRequirement.OccupationUnlockable);
			}
			if (item.FailRequirement.IsUnlockableFromPresentOccupation)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetIsUnlockableFromPresentOccupation(item.FailRequirement.IsUnlockableFromPresentOccupation);
			}
			if (item.FailRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetOccupationFrom(item.FailRequirement.OccupationFrom);
			}
			if (item.FailRequirement.MinLevel != 0)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetMinLevel(item.FailRequirement.MinLevel);
			}
			if (item.FailRequirement.CompanyTag != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetCompanyTag(item.FailRequirement.CompanyTag);
			}
			if (item.FailRequirement.Company != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetCompany(item.FailRequirement.Company);
			}
			if (item.FailRequirement.Domain != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetDomain(item.FailRequirement.Domain);
			}
			if (item.FailRequirement.Interaction != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetInteraction(item.FailRequirement.Interaction);
			}
			if (item.FailRequirement.MultipleInteractions != null)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleInteractions_SetArraySize(item.FailRequirement.MultipleInteractions.Length);
				for (int l = 0; l < item.FailRequirement.MultipleInteractions.Length; l++)
				{
					UlongAndGuid ulongAndGuid3 = item.FailRequirement.MultipleInteractions[l];
					ulong gUID4 = ulongAndGuid3.GUID;
					if (ulongAndGuid3.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleInteractions_GetArrayElement(l, gUID4).SetGUID(ulongAndGuid3.GUID);
					}
					if (ulongAndGuid3.Value != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.MultipleInteractions_GetArrayElement(l, gUID4).SetValue(ulongAndGuid3.Value);
					}
				}
			}
			if (item.FailRequirement.InteractionGroup != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetInteractionGroup(item.FailRequirement.InteractionGroup);
			}
			if (item.FailRequirement.InteractionGroupToIgnore != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetInteractionGroupToIgnore(item.FailRequirement.InteractionGroupToIgnore);
			}
			if (item.FailRequirement.ItemState != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetItemState(item.FailRequirement.ItemState);
			}
			if (item.FailRequirement.PersonalityTrait != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetPersonalityTrait(item.FailRequirement.PersonalityTrait);
			}
			if (item.FailRequirement.OtherPersonalityTrait != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetOtherPersonalityTrait(item.FailRequirement.OtherPersonalityTrait);
			}
			if (item.FailRequirement.PersonalityTraitCategory != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetPersonalityTraitCategory(item.FailRequirement.PersonalityTraitCategory);
			}
			if (item.FailRequirement.LotType != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetLotType(item.FailRequirement.LotType);
			}
			if (item.FailRequirement.IsLotTypeForbidden)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetIsLotTypeForbidden(item.FailRequirement.IsLotTypeForbidden);
			}
			if (item.FailRequirement.Need != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetNeed(item.FailRequirement.Need);
			}
			if (item.FailRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetRandomSeedType(item.FailRequirement.RandomSeedType);
			}
			if (item.FailRequirement.ValueFrom != 0)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetValueFrom(item.FailRequirement.ValueFrom);
			}
			if (item.FailRequirement.NumberOfSkillsToHaveLeveled != 0)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetNumberOfSkillsToHaveLeveled(item.FailRequirement.NumberOfSkillsToHaveLeveled);
			}
			if (item.FailRequirement.Emotion != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetEmotion(item.FailRequirement.Emotion);
			}
			if (item.FailRequirement.PositiveEmotion)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetPositiveEmotion(item.FailRequirement.PositiveEmotion);
			}
			if (item.FailRequirement.BrainLogicGUID != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetBrainLogicGUID(item.FailRequirement.BrainLogicGUID);
			}
			if (item.FailRequirement.EmotionsInControl != EmotionsInControl.None)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetEmotionsInControl(item.FailRequirement.EmotionsInControl);
			}
			if (item.FailRequirement.StatusEffectsToIgnore != null)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.StatusEffectsToIgnore_SetArraySize(item.FailRequirement.StatusEffectsToIgnore.Length);
				for (int m = 0; m < item.FailRequirement.StatusEffectsToIgnore.Length; m++)
				{
					UlongAndGuid ulongAndGuid4 = item.FailRequirement.StatusEffectsToIgnore[m];
					ulong gUID5 = ulongAndGuid4.GUID;
					if (ulongAndGuid4.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.StatusEffectsToIgnore_GetArrayElement(m, gUID5).SetGUID(ulongAndGuid4.GUID);
					}
					if (ulongAndGuid4.Value != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.StatusEffectsToIgnore_GetArrayElement(m, gUID5).SetValue(ulongAndGuid4.Value);
					}
				}
			}
			if (item.FailRequirement.BodySlider != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetBodySlider(item.FailRequirement.BodySlider);
			}
			if (item.FailRequirement.TogetherCard != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetTogetherCard(item.FailRequirement.TogetherCard);
			}
			if (item.FailRequirement.TogetherCardCategory != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetTogetherCardCategory(item.FailRequirement.TogetherCardCategory);
			}
			if (item.FailRequirement.CheckLevelValue)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetCheckLevelValue(item.FailRequirement.CheckLevelValue);
			}
			if (item.FailRequirement.Rule != ComparaisonOperator.LessThan)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetRule(item.FailRequirement.Rule);
			}
			if (item.FailRequirement.Value != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetValue(item.FailRequirement.Value);
			}
			if (item.FailRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetNumberOfItemsRule(item.FailRequirement.NumberOfItemsRule);
			}
			if (item.FailRequirement.NumberOfItemsValue != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetNumberOfItemsValue(item.FailRequirement.NumberOfItemsValue);
			}
			if (item.FailRequirement.MinutesValue != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetMinutesValue(item.FailRequirement.MinutesValue);
			}
			if (item.FailRequirement.TimeOfDayMinimum != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetTimeOfDayMinimum(item.FailRequirement.TimeOfDayMinimum);
			}
			if (item.FailRequirement.TimeOfDayMaximum != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetTimeOfDayMaximum(item.FailRequirement.TimeOfDayMaximum);
			}
			if (item.FailRequirement.MemoryType != MemoryLogType.Action)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetMemoryType(item.FailRequirement.MemoryType);
			}
			if (item.FailRequirement.Interval != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetInterval(item.FailRequirement.Interval);
			}
			if (item.FailRequirement.CheckInside)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetCheckInside(item.FailRequirement.CheckInside);
			}
			if (item.FailRequirement.TargettingSpecificItemTag)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetTargettingSpecificItemTag(item.FailRequirement.TargettingSpecificItemTag);
			}
			if (item.FailRequirement.CatalogueItem != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetCatalogueItem(item.FailRequirement.CatalogueItem);
			}
			if (item.FailRequirement.CatalogueItemTag != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetCatalogueItemTag(item.FailRequirement.CatalogueItemTag);
			}
			if (item.FailRequirement.TargettingSpecificItemSkin)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetTargettingSpecificItemSkin(item.FailRequirement.TargettingSpecificItemSkin);
			}
			if (item.FailRequirement.ItemSkin != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetItemSkin(item.FailRequirement.ItemSkin);
			}
			if (item.FailRequirement.ItemSkins != null)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.ItemSkins_SetArraySize(item.FailRequirement.ItemSkins.Length);
				for (int n = 0; n < item.FailRequirement.ItemSkins.Length; n++)
				{
					UlongAndGuid ulongAndGuid5 = item.FailRequirement.ItemSkins[n];
					ulong gUID6 = ulongAndGuid5.GUID;
					if (ulongAndGuid5.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.ItemSkins_GetArrayElement(n, gUID6).SetGUID(ulongAndGuid5.GUID);
					}
					if (ulongAndGuid5.Value != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.ItemSkins_GetArrayElement(n, gUID6).SetValue(ulongAndGuid5.Value);
					}
				}
			}
			if (item.FailRequirement.TargettingSpecificItemSkinProperty)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetTargettingSpecificItemSkinProperty(item.FailRequirement.TargettingSpecificItemSkinProperty);
			}
			if (item.FailRequirement.SkinPropertyTag != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetSkinPropertyTag(item.FailRequirement.SkinPropertyTag);
			}
			if (item.FailRequirement.Price != 0)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetPrice(item.FailRequirement.Price);
			}
			if (item.FailRequirement.Equipment != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetEquipment(item.FailRequirement.Equipment);
			}
			if (item.FailRequirement.EquipmentTag != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetEquipmentTag(item.FailRequirement.EquipmentTag);
			}
			if (item.FailRequirement.NewspaperArticle != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetNewspaperArticle(item.FailRequirement.NewspaperArticle);
			}
			if (item.FailRequirement.NumberOfIssuesSinceLastPublished != 0)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetNumberOfIssuesSinceLastPublished(item.FailRequirement.NumberOfIssuesSinceLastPublished);
			}
			if (item.FailRequirement.TimePeriodSinceInMinutes != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetTimePeriodSinceInMinutes(item.FailRequirement.TimePeriodSinceInMinutes);
			}
			if (item.FailRequirement.OnlyCheckActiveOccupations)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetOnlyCheckActiveOccupations(item.FailRequirement.OnlyCheckActiveOccupations);
			}
			if (item.FailRequirement.WithOccupationRequirements != null)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_SetArraySize(item.FailRequirement.WithOccupationRequirements.Length);
				for (int num2 = 0; num2 < item.FailRequirement.WithOccupationRequirements.Length; num2++)
				{
					ContextRequirement contextRequirement2 = item.FailRequirement.WithOccupationRequirements[num2];
					ulong gUID7 = contextRequirement2.GUID;
					if (contextRequirement2.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetGUID(contextRequirement2.GUID);
					}
					if (contextRequirement2.Type != ContextRequirementType.Undefined)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetType(contextRequirement2.Type);
					}
					if (contextRequirement2.IgnoringSelf)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetIgnoringSelf(contextRequirement2.IgnoringSelf);
					}
					if (contextRequirement2.OneSideOfPairMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetOneSideOfPairMustBeInHousehold(contextRequirement2.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement2.RecentAction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetRecentAction(contextRequirement2.RecentAction);
					}
					if (contextRequirement2.RelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetRelationshipLabel(contextRequirement2.RelationshipLabel);
					}
					if (contextRequirement2.RelationshipLabelUseEquivalences)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetRelationshipLabelUseEquivalences(contextRequirement2.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement2.WithRelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetWithRelationshipLabel(contextRequirement2.WithRelationshipLabel);
					}
					if (contextRequirement2.OtherCharacterMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetOtherCharacterMustBeInHousehold(contextRequirement2.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement2.OtherCharacterMustNotBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetOtherCharacterMustNotBeInHousehold(contextRequirement2.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement2.Skill != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetSkill(contextRequirement2.Skill);
					}
					if (contextRequirement2.ItemSkinType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetItemSkinType(contextRequirement2.ItemSkinType);
					}
					if (contextRequirement2.SkinSkillRequirementProperty != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetSkinSkillRequirementProperty(contextRequirement2.SkinSkillRequirementProperty);
					}
					if (contextRequirement2.InteractionSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetInteractionSkin(contextRequirement2.InteractionSkin);
					}
					if (contextRequirement2.IgnoreKnowledgeSkills)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetIgnoreKnowledgeSkills(contextRequirement2.IgnoreKnowledgeSkills);
					}
					if (contextRequirement2.WithLevelRequirement)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetWithLevelRequirement(contextRequirement2.WithLevelRequirement);
					}
					if (contextRequirement2.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetSkillLevelingRequirementRule(contextRequirement2.SkillLevelingRequirementRule);
					}
					if (contextRequirement2.SkillLevelingRequirementValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetSkillLevelingRequirementValue(contextRequirement2.SkillLevelingRequirementValue);
					}
					if (contextRequirement2.Want != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetWant(contextRequirement2.Want);
					}
					if (contextRequirement2.Aura != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetAura(contextRequirement2.Aura);
					}
					if (contextRequirement2.Occupation != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetOccupation(contextRequirement2.Occupation);
					}
					if (contextRequirement2.OccupationType != SchoolJobTypes.Job)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetOccupationType(contextRequirement2.OccupationType);
					}
					if (contextRequirement2.OccupationUnlockable != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetOccupationUnlockable(contextRequirement2.OccupationUnlockable);
					}
					if (contextRequirement2.IsUnlockableFromPresentOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetIsUnlockableFromPresentOccupation(contextRequirement2.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement2.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetOccupationFrom(contextRequirement2.OccupationFrom);
					}
					if (contextRequirement2.MinLevel != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetMinLevel(contextRequirement2.MinLevel);
					}
					if (contextRequirement2.CompanyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetCompanyTag(contextRequirement2.CompanyTag);
					}
					if (contextRequirement2.Company != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetCompany(contextRequirement2.Company);
					}
					if (contextRequirement2.Domain != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetDomain(contextRequirement2.Domain);
					}
					if (contextRequirement2.Interaction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetInteraction(contextRequirement2.Interaction);
					}
					if (contextRequirement2.InteractionGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetInteractionGroup(contextRequirement2.InteractionGroup);
					}
					if (contextRequirement2.InteractionGroupToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetInteractionGroupToIgnore(contextRequirement2.InteractionGroupToIgnore);
					}
					if (contextRequirement2.ItemState != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetItemState(contextRequirement2.ItemState);
					}
					if (contextRequirement2.PersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetPersonalityTrait(contextRequirement2.PersonalityTrait);
					}
					if (contextRequirement2.OtherPersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetOtherPersonalityTrait(contextRequirement2.OtherPersonalityTrait);
					}
					if (contextRequirement2.PersonalityTraitCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetPersonalityTraitCategory(contextRequirement2.PersonalityTraitCategory);
					}
					if (contextRequirement2.LotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetLotType(contextRequirement2.LotType);
					}
					if (contextRequirement2.IsLotTypeForbidden)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetIsLotTypeForbidden(contextRequirement2.IsLotTypeForbidden);
					}
					if (contextRequirement2.Need != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetNeed(contextRequirement2.Need);
					}
					if (contextRequirement2.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetRandomSeedType(contextRequirement2.RandomSeedType);
					}
					if (contextRequirement2.ValueFrom != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetValueFrom(contextRequirement2.ValueFrom);
					}
					if (contextRequirement2.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetNumberOfSkillsToHaveLeveled(contextRequirement2.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement2.Emotion != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetEmotion(contextRequirement2.Emotion);
					}
					if (contextRequirement2.PositiveEmotion)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetPositiveEmotion(contextRequirement2.PositiveEmotion);
					}
					if (contextRequirement2.BrainLogicGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetBrainLogicGUID(contextRequirement2.BrainLogicGUID);
					}
					if (contextRequirement2.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetEmotionsInControl(contextRequirement2.EmotionsInControl);
					}
					if (contextRequirement2.BodySlider != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetBodySlider(contextRequirement2.BodySlider);
					}
					if (contextRequirement2.TogetherCard != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetTogetherCard(contextRequirement2.TogetherCard);
					}
					if (contextRequirement2.TogetherCardCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetTogetherCardCategory(contextRequirement2.TogetherCardCategory);
					}
					if (contextRequirement2.CheckLevelValue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetCheckLevelValue(contextRequirement2.CheckLevelValue);
					}
					if (contextRequirement2.Rule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetRule(contextRequirement2.Rule);
					}
					if (contextRequirement2.Value != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetValue(contextRequirement2.Value);
					}
					if (contextRequirement2.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetNumberOfItemsRule(contextRequirement2.NumberOfItemsRule);
					}
					if (contextRequirement2.NumberOfItemsValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetNumberOfItemsValue(contextRequirement2.NumberOfItemsValue);
					}
					if (contextRequirement2.MinutesValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetMinutesValue(contextRequirement2.MinutesValue);
					}
					if (contextRequirement2.TimeOfDayMinimum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetTimeOfDayMinimum(contextRequirement2.TimeOfDayMinimum);
					}
					if (contextRequirement2.TimeOfDayMaximum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetTimeOfDayMaximum(contextRequirement2.TimeOfDayMaximum);
					}
					if (contextRequirement2.MemoryType != MemoryLogType.Action)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetMemoryType(contextRequirement2.MemoryType);
					}
					if (contextRequirement2.Interval != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetInterval(contextRequirement2.Interval);
					}
					if (contextRequirement2.CheckInside)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetCheckInside(contextRequirement2.CheckInside);
					}
					if (contextRequirement2.TargettingSpecificItemTag)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetTargettingSpecificItemTag(contextRequirement2.TargettingSpecificItemTag);
					}
					if (contextRequirement2.CatalogueItem != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetCatalogueItem(contextRequirement2.CatalogueItem);
					}
					if (contextRequirement2.CatalogueItemTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetCatalogueItemTag(contextRequirement2.CatalogueItemTag);
					}
					if (contextRequirement2.TargettingSpecificItemSkin)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetTargettingSpecificItemSkin(contextRequirement2.TargettingSpecificItemSkin);
					}
					if (contextRequirement2.ItemSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetItemSkin(contextRequirement2.ItemSkin);
					}
					if (contextRequirement2.TargettingSpecificItemSkinProperty)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetTargettingSpecificItemSkinProperty(contextRequirement2.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement2.SkinPropertyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetSkinPropertyTag(contextRequirement2.SkinPropertyTag);
					}
					if (contextRequirement2.Price != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetPrice(contextRequirement2.Price);
					}
					if (contextRequirement2.Equipment != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetEquipment(contextRequirement2.Equipment);
					}
					if (contextRequirement2.EquipmentTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetEquipmentTag(contextRequirement2.EquipmentTag);
					}
					if (contextRequirement2.NewspaperArticle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetNewspaperArticle(contextRequirement2.NewspaperArticle);
					}
					if (contextRequirement2.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetNumberOfIssuesSinceLastPublished(contextRequirement2.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement2.TimePeriodSinceInMinutes != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetTimePeriodSinceInMinutes(contextRequirement2.TimePeriodSinceInMinutes);
					}
					if (contextRequirement2.OnlyCheckActiveOccupations)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetOnlyCheckActiveOccupations(contextRequirement2.OnlyCheckActiveOccupations);
					}
					if (contextRequirement2.KnownInformation != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetKnownInformation(contextRequirement2.KnownInformation);
					}
					if (contextRequirement2.Letter != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetLetter(contextRequirement2.Letter);
					}
					if (contextRequirement2.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetSocialActivityCharacterState(contextRequirement2.SocialActivityCharacterState);
					}
					if (contextRequirement2.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetSocialClusterCharacterStatus(contextRequirement2.SocialClusterCharacterStatus);
					}
					if (contextRequirement2.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetSocialClusterStatus(contextRequirement2.SocialClusterStatus);
					}
					if (contextRequirement2.Secret != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetSecret(contextRequirement2.Secret);
					}
					if (contextRequirement2.StatusEffect != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetStatusEffect(contextRequirement2.StatusEffect);
					}
					if (contextRequirement2.OutcomeType != OutcomeType.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetOutcomeType(contextRequirement2.OutcomeType);
					}
					if (contextRequirement2.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetItemTarget(contextRequirement2.ItemTarget);
					}
					if (contextRequirement2.Goal != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetGoal(contextRequirement2.Goal);
					}
					if (contextRequirement2.CheckForAnyCharacterInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetCheckForAnyCharacterInHousehold(contextRequirement2.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement2.Score != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetScore(contextRequirement2.Score);
					}
					if (contextRequirement2.MaximumScoreValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetMaximumScoreValue(contextRequirement2.MaximumScoreValue);
					}
					if (contextRequirement2.CharacterRequirement != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetCharacterRequirement(contextRequirement2.CharacterRequirement);
					}
					if (contextRequirement2.ModelType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetModelType(contextRequirement2.ModelType);
					}
					if (contextRequirement2.LocatorTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetLocatorTag(contextRequirement2.LocatorTag);
					}
					if (contextRequirement2.LifeStage != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetLifeStage(contextRequirement2.LifeStage);
					}
					if (contextRequirement2.EmotionToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetEmotionToIgnore(contextRequirement2.EmotionToIgnore);
					}
					if (contextRequirement2.Days != ScheduleDaysOfWeek.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetDays(contextRequirement2.Days);
					}
					if (contextRequirement2.SuccessRateBaseLevel != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetSuccessRateBaseLevel(contextRequirement2.SuccessRateBaseLevel);
					}
					if (contextRequirement2.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetCharacterConversationRole(contextRequirement2.CharacterConversationRole);
					}
					if (contextRequirement2.ConversationTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetConversationTag(contextRequirement2.ConversationTag);
					}
					if (contextRequirement2.CheckOnlyIdleCharacters)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetCheckOnlyIdleCharacters(contextRequirement2.CheckOnlyIdleCharacters);
					}
					if (contextRequirement2.MustBeDifferentActions)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetMustBeDifferentActions(contextRequirement2.MustBeDifferentActions);
					}
					if (contextRequirement2.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetMultipleRequirementConditionType(contextRequirement2.MultipleRequirementConditionType);
					}
					if (contextRequirement2.RandomValueMinIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetRandomValueMinIsDynamic(contextRequirement2.RandomValueMinIsDynamic);
					}
					if (contextRequirement2.RandomValueMaxIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetRandomValueMaxIsDynamic(contextRequirement2.RandomValueMaxIsDynamic);
					}
					if (contextRequirement2.RandomValueMin != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetRandomValueMin(contextRequirement2.RandomValueMin);
					}
					if (contextRequirement2.RandomValueMax != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetRandomValueMax(contextRequirement2.RandomValueMax);
					}
					if (contextRequirement2.RandomValueWeighted)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetRandomValueWeighted(contextRequirement2.RandomValueWeighted);
					}
					if (contextRequirement2.RoundToInt)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetRoundToInt(contextRequirement2.RoundToInt);
					}
					if (contextRequirement2.TogetherCardMustSucceed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetTogetherCardMustSucceed(contextRequirement2.TogetherCardMustSucceed);
					}
					if (contextRequirement2.SpecialLot != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetSpecialLot(contextRequirement2.SpecialLot);
					}
					if (contextRequirement2.Gender != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetGender(contextRequirement2.Gender);
					}
					if (contextRequirement2.CommunityBundle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetCommunityBundle(contextRequirement2.CommunityBundle);
					}
					if (contextRequirement2.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetStorytellerBool(contextRequirement2.StorytellerBool);
					}
					if (contextRequirement2.Level != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetLevel(contextRequirement2.Level);
					}
					if (contextRequirement2.DoNotUseForTargetting)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetDoNotUseForTargetting(contextRequirement2.DoNotUseForTargetting);
					}
					if (contextRequirement2.TownAutonomyRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetTownAutonomyRule(contextRequirement2.TownAutonomyRule);
					}
					if (contextRequirement2.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetTownAutonomyDestinationState(contextRequirement2.TownAutonomyDestinationState);
					}
					if (contextRequirement2.LotItemLayer != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetLotItemLayer(contextRequirement2.LotItemLayer);
					}
					if (contextRequirement2.FastTravelMethod != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetFastTravelMethod(contextRequirement2.FastTravelMethod);
					}
					if (contextRequirement2.ItemFinderRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetItemFinderRule(contextRequirement2.ItemFinderRule);
					}
					if (contextRequirement2.ItemSlotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetItemSlotType(contextRequirement2.ItemSlotType);
					}
					if (contextRequirement2.AllSlotMustBeAvailable)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetAllSlotMustBeAvailable(contextRequirement2.AllSlotMustBeAvailable);
					}
					if (contextRequirement2.CharacterGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetCharacterGUID(contextRequirement2.CharacterGUID);
					}
					if (contextRequirement2.MustBeTrue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetMustBeTrue(contextRequirement2.MustBeTrue);
					}
					if (contextRequirement2.ItemSpawnerGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetItemSpawnerGroup(contextRequirement2.ItemSpawnerGroup);
					}
					if (contextRequirement2.FromCollection != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetFromCollection(contextRequirement2.FromCollection);
					}
					if (contextRequirement2.DistanceFromLot != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetDistanceFromLot(contextRequirement2.DistanceFromLot);
					}
					if (contextRequirement2.WithCurrentGroup)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetWithCurrentGroup(contextRequirement2.WithCurrentGroup);
					}
					if (contextRequirement2.WithAnyCharacter)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.WithOccupationRequirements_GetArrayElement(num2, gUID7).SetWithAnyCharacter(contextRequirement2.WithAnyCharacter);
					}
				}
			}
			if (item.FailRequirement.KnownInformation != 0)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetKnownInformation(item.FailRequirement.KnownInformation);
			}
			if (item.FailRequirement.Letter != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetLetter(item.FailRequirement.Letter);
			}
			if (item.FailRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetSocialActivityCharacterState(item.FailRequirement.SocialActivityCharacterState);
			}
			if (item.FailRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetSocialClusterCharacterStatus(item.FailRequirement.SocialClusterCharacterStatus);
			}
			if (item.FailRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetSocialClusterStatus(item.FailRequirement.SocialClusterStatus);
			}
			if (item.FailRequirement.Secret != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetSecret(item.FailRequirement.Secret);
			}
			if (item.FailRequirement.StatusEffect != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetStatusEffect(item.FailRequirement.StatusEffect);
			}
			if (item.FailRequirement.OutcomeType != OutcomeType.None)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetOutcomeType(item.FailRequirement.OutcomeType);
			}
			if (item.FailRequirement.ItemTarget != ItemTargetType.ClickedItem)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetItemTarget(item.FailRequirement.ItemTarget);
			}
			if (item.FailRequirement.Goal != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetGoal(item.FailRequirement.Goal);
			}
			if (item.FailRequirement.CheckForAnyCharacterInHousehold)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetCheckForAnyCharacterInHousehold(item.FailRequirement.CheckForAnyCharacterInHousehold);
			}
			if (item.FailRequirement.Score != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetScore(item.FailRequirement.Score);
			}
			if (item.FailRequirement.MaximumScoreValue != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetMaximumScoreValue(item.FailRequirement.MaximumScoreValue);
			}
			if (item.FailRequirement.CharacterRequirement != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetCharacterRequirement(item.FailRequirement.CharacterRequirement);
			}
			if (item.FailRequirement.ModelType != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetModelType(item.FailRequirement.ModelType);
			}
			if (item.FailRequirement.LocatorTag != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetLocatorTag(item.FailRequirement.LocatorTag);
			}
			if (item.FailRequirement.LifeStage != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetLifeStage(item.FailRequirement.LifeStage);
			}
			if (item.FailRequirement.EmotionToIgnore != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetEmotionToIgnore(item.FailRequirement.EmotionToIgnore);
			}
			if (item.FailRequirement.Days != ScheduleDaysOfWeek.None)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetDays(item.FailRequirement.Days);
			}
			if (item.FailRequirement.SuccessRateBaseLevel != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetSuccessRateBaseLevel(item.FailRequirement.SuccessRateBaseLevel);
			}
			if (item.FailRequirement.SuccessRateModifiers != null)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SuccessRateModifiers_SetArraySize(item.FailRequirement.SuccessRateModifiers.Length);
				for (int num3 = 0; num3 < item.FailRequirement.SuccessRateModifiers.Length; num3++)
				{
					UlongAndGuid ulongAndGuid6 = item.FailRequirement.SuccessRateModifiers[num3];
					ulong gUID8 = ulongAndGuid6.GUID;
					if (ulongAndGuid6.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SuccessRateModifiers_GetArrayElement(num3, gUID8).SetGUID(ulongAndGuid6.GUID);
					}
					if (ulongAndGuid6.Value != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SuccessRateModifiers_GetArrayElement(num3, gUID8).SetValue(ulongAndGuid6.Value);
					}
				}
			}
			if (item.FailRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetCharacterConversationRole(item.FailRequirement.CharacterConversationRole);
			}
			if (item.FailRequirement.ConversationTag != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetConversationTag(item.FailRequirement.ConversationTag);
			}
			if (item.FailRequirement.CheckOnlyIdleCharacters)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetCheckOnlyIdleCharacters(item.FailRequirement.CheckOnlyIdleCharacters);
			}
			if (item.FailRequirement.MustBeDifferentActions)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetMustBeDifferentActions(item.FailRequirement.MustBeDifferentActions);
			}
			if (item.FailRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetMultipleRequirementConditionType(item.FailRequirement.MultipleRequirementConditionType);
			}
			if (item.FailRequirement.RandomValueMinIsDynamic)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetRandomValueMinIsDynamic(item.FailRequirement.RandomValueMinIsDynamic);
			}
			if (item.FailRequirement.RandomValueMaxIsDynamic)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetRandomValueMaxIsDynamic(item.FailRequirement.RandomValueMaxIsDynamic);
			}
			if (item.FailRequirement.RandomValueMin != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetRandomValueMin(item.FailRequirement.RandomValueMin);
			}
			if (item.FailRequirement.RandomValueMax != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetRandomValueMax(item.FailRequirement.RandomValueMax);
			}
			if (item.FailRequirement.RandomValueMinDynamicRequirement != null)
			{
				if (item.FailRequirement.RandomValueMinDynamicRequirement.GUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetGUID(item.FailRequirement.RandomValueMinDynamicRequirement.GUID);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Type != ContextRequirementType.Undefined)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetType(item.FailRequirement.RandomValueMinDynamicRequirement.Type);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.IgnoringSelf)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetIgnoringSelf(item.FailRequirement.RandomValueMinDynamicRequirement.IgnoringSelf);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetOneSideOfPairMustBeInHousehold(item.FailRequirement.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.RecentAction != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetRecentAction(item.FailRequirement.RandomValueMinDynamicRequirement.RecentAction);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.RelationshipLabel != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetRelationshipLabel(item.FailRequirement.RandomValueMinDynamicRequirement.RelationshipLabel);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetRelationshipLabelUseEquivalences(item.FailRequirement.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.WithRelationshipLabel != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetWithRelationshipLabel(item.FailRequirement.RandomValueMinDynamicRequirement.WithRelationshipLabel);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetOtherCharacterMustBeInHousehold(item.FailRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(item.FailRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Skill != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetSkill(item.FailRequirement.RandomValueMinDynamicRequirement.Skill);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.ItemSkinType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetItemSkinType(item.FailRequirement.RandomValueMinDynamicRequirement.ItemSkinType);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetSkinSkillRequirementProperty(item.FailRequirement.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.InteractionSkin != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetInteractionSkin(item.FailRequirement.RandomValueMinDynamicRequirement.InteractionSkin);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetIgnoreKnowledgeSkills(item.FailRequirement.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.WithLevelRequirement)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetWithLevelRequirement(item.FailRequirement.RandomValueMinDynamicRequirement.WithLevelRequirement);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetSkillLevelingRequirementRule(item.FailRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetSkillLevelingRequirementValue(item.FailRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Want != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetWant(item.FailRequirement.RandomValueMinDynamicRequirement.Want);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Aura != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetAura(item.FailRequirement.RandomValueMinDynamicRequirement.Aura);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Occupation != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetOccupation(item.FailRequirement.RandomValueMinDynamicRequirement.Occupation);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.OccupationType != SchoolJobTypes.Job)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetOccupationType(item.FailRequirement.RandomValueMinDynamicRequirement.OccupationType);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.OccupationUnlockable != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetOccupationUnlockable(item.FailRequirement.RandomValueMinDynamicRequirement.OccupationUnlockable);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetIsUnlockableFromPresentOccupation(item.FailRequirement.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetOccupationFrom(item.FailRequirement.RandomValueMinDynamicRequirement.OccupationFrom);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.MinLevel != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetMinLevel(item.FailRequirement.RandomValueMinDynamicRequirement.MinLevel);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.CompanyTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetCompanyTag(item.FailRequirement.RandomValueMinDynamicRequirement.CompanyTag);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Company != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetCompany(item.FailRequirement.RandomValueMinDynamicRequirement.Company);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Domain != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetDomain(item.FailRequirement.RandomValueMinDynamicRequirement.Domain);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Interaction != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetInteraction(item.FailRequirement.RandomValueMinDynamicRequirement.Interaction);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.InteractionGroup != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetInteractionGroup(item.FailRequirement.RandomValueMinDynamicRequirement.InteractionGroup);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.InteractionGroupToIgnore != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetInteractionGroupToIgnore(item.FailRequirement.RandomValueMinDynamicRequirement.InteractionGroupToIgnore);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.ItemState != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetItemState(item.FailRequirement.RandomValueMinDynamicRequirement.ItemState);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.PersonalityTrait != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetPersonalityTrait(item.FailRequirement.RandomValueMinDynamicRequirement.PersonalityTrait);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.OtherPersonalityTrait != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetOtherPersonalityTrait(item.FailRequirement.RandomValueMinDynamicRequirement.OtherPersonalityTrait);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.PersonalityTraitCategory != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetPersonalityTraitCategory(item.FailRequirement.RandomValueMinDynamicRequirement.PersonalityTraitCategory);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.LotType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetLotType(item.FailRequirement.RandomValueMinDynamicRequirement.LotType);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.IsLotTypeForbidden)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetIsLotTypeForbidden(item.FailRequirement.RandomValueMinDynamicRequirement.IsLotTypeForbidden);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Need != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetNeed(item.FailRequirement.RandomValueMinDynamicRequirement.Need);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetRandomSeedType(item.FailRequirement.RandomValueMinDynamicRequirement.RandomSeedType);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.ValueFrom != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetValueFrom(item.FailRequirement.RandomValueMinDynamicRequirement.ValueFrom);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetNumberOfSkillsToHaveLeveled(item.FailRequirement.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Emotion != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetEmotion(item.FailRequirement.RandomValueMinDynamicRequirement.Emotion);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.PositiveEmotion)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetPositiveEmotion(item.FailRequirement.RandomValueMinDynamicRequirement.PositiveEmotion);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.BrainLogicGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetBrainLogicGUID(item.FailRequirement.RandomValueMinDynamicRequirement.BrainLogicGUID);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetEmotionsInControl(item.FailRequirement.RandomValueMinDynamicRequirement.EmotionsInControl);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.BodySlider != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetBodySlider(item.FailRequirement.RandomValueMinDynamicRequirement.BodySlider);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.TogetherCard != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetTogetherCard(item.FailRequirement.RandomValueMinDynamicRequirement.TogetherCard);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.TogetherCardCategory != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetTogetherCardCategory(item.FailRequirement.RandomValueMinDynamicRequirement.TogetherCardCategory);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.CheckLevelValue)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetCheckLevelValue(item.FailRequirement.RandomValueMinDynamicRequirement.CheckLevelValue);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Rule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetRule(item.FailRequirement.RandomValueMinDynamicRequirement.Rule);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Value != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetValue(item.FailRequirement.RandomValueMinDynamicRequirement.Value);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetNumberOfItemsRule(item.FailRequirement.RandomValueMinDynamicRequirement.NumberOfItemsRule);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.NumberOfItemsValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetNumberOfItemsValue(item.FailRequirement.RandomValueMinDynamicRequirement.NumberOfItemsValue);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.MinutesValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetMinutesValue(item.FailRequirement.RandomValueMinDynamicRequirement.MinutesValue);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.TimeOfDayMinimum != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetTimeOfDayMinimum(item.FailRequirement.RandomValueMinDynamicRequirement.TimeOfDayMinimum);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.TimeOfDayMaximum != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetTimeOfDayMaximum(item.FailRequirement.RandomValueMinDynamicRequirement.TimeOfDayMaximum);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.MemoryType != MemoryLogType.Action)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetMemoryType(item.FailRequirement.RandomValueMinDynamicRequirement.MemoryType);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Interval != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetInterval(item.FailRequirement.RandomValueMinDynamicRequirement.Interval);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.CheckInside)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetCheckInside(item.FailRequirement.RandomValueMinDynamicRequirement.CheckInside);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemTag)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetTargettingSpecificItemTag(item.FailRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemTag);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.CatalogueItem != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetCatalogueItem(item.FailRequirement.RandomValueMinDynamicRequirement.CatalogueItem);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.CatalogueItemTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetCatalogueItemTag(item.FailRequirement.RandomValueMinDynamicRequirement.CatalogueItemTag);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkin(item.FailRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.ItemSkin != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetItemSkin(item.FailRequirement.RandomValueMinDynamicRequirement.ItemSkin);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkinProperty(item.FailRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.SkinPropertyTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetSkinPropertyTag(item.FailRequirement.RandomValueMinDynamicRequirement.SkinPropertyTag);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Price != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetPrice(item.FailRequirement.RandomValueMinDynamicRequirement.Price);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Equipment != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetEquipment(item.FailRequirement.RandomValueMinDynamicRequirement.Equipment);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.EquipmentTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetEquipmentTag(item.FailRequirement.RandomValueMinDynamicRequirement.EquipmentTag);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.NewspaperArticle != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetNewspaperArticle(item.FailRequirement.RandomValueMinDynamicRequirement.NewspaperArticle);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetNumberOfIssuesSinceLastPublished(item.FailRequirement.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetTimePeriodSinceInMinutes(item.FailRequirement.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetOnlyCheckActiveOccupations(item.FailRequirement.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.KnownInformation != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetKnownInformation(item.FailRequirement.RandomValueMinDynamicRequirement.KnownInformation);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Letter != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetLetter(item.FailRequirement.RandomValueMinDynamicRequirement.Letter);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetSocialActivityCharacterState(item.FailRequirement.RandomValueMinDynamicRequirement.SocialActivityCharacterState);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetSocialClusterCharacterStatus(item.FailRequirement.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetSocialClusterStatus(item.FailRequirement.RandomValueMinDynamicRequirement.SocialClusterStatus);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Secret != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetSecret(item.FailRequirement.RandomValueMinDynamicRequirement.Secret);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.StatusEffect != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetStatusEffect(item.FailRequirement.RandomValueMinDynamicRequirement.StatusEffect);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.OutcomeType != OutcomeType.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetOutcomeType(item.FailRequirement.RandomValueMinDynamicRequirement.OutcomeType);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetItemTarget(item.FailRequirement.RandomValueMinDynamicRequirement.ItemTarget);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Goal != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetGoal(item.FailRequirement.RandomValueMinDynamicRequirement.Goal);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetCheckForAnyCharacterInHousehold(item.FailRequirement.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Score != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetScore(item.FailRequirement.RandomValueMinDynamicRequirement.Score);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.MaximumScoreValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetMaximumScoreValue(item.FailRequirement.RandomValueMinDynamicRequirement.MaximumScoreValue);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.CharacterRequirement != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetCharacterRequirement(item.FailRequirement.RandomValueMinDynamicRequirement.CharacterRequirement);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.ModelType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetModelType(item.FailRequirement.RandomValueMinDynamicRequirement.ModelType);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.LocatorTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetLocatorTag(item.FailRequirement.RandomValueMinDynamicRequirement.LocatorTag);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.LifeStage != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetLifeStage(item.FailRequirement.RandomValueMinDynamicRequirement.LifeStage);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.EmotionToIgnore != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetEmotionToIgnore(item.FailRequirement.RandomValueMinDynamicRequirement.EmotionToIgnore);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Days != ScheduleDaysOfWeek.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetDays(item.FailRequirement.RandomValueMinDynamicRequirement.Days);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.SuccessRateBaseLevel != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetSuccessRateBaseLevel(item.FailRequirement.RandomValueMinDynamicRequirement.SuccessRateBaseLevel);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetCharacterConversationRole(item.FailRequirement.RandomValueMinDynamicRequirement.CharacterConversationRole);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.ConversationTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetConversationTag(item.FailRequirement.RandomValueMinDynamicRequirement.ConversationTag);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetCheckOnlyIdleCharacters(item.FailRequirement.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.MustBeDifferentActions)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetMustBeDifferentActions(item.FailRequirement.RandomValueMinDynamicRequirement.MustBeDifferentActions);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetMultipleRequirementConditionType(item.FailRequirement.RandomValueMinDynamicRequirement.MultipleRequirementConditionType);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetRandomValueMinIsDynamic(item.FailRequirement.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetRandomValueMaxIsDynamic(item.FailRequirement.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.RandomValueMin != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetRandomValueMin(item.FailRequirement.RandomValueMinDynamicRequirement.RandomValueMin);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.RandomValueMax != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetRandomValueMax(item.FailRequirement.RandomValueMinDynamicRequirement.RandomValueMax);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.RandomValueWeighted)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetRandomValueWeighted(item.FailRequirement.RandomValueMinDynamicRequirement.RandomValueWeighted);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.RoundToInt)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetRoundToInt(item.FailRequirement.RandomValueMinDynamicRequirement.RoundToInt);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.TogetherCardMustSucceed)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetTogetherCardMustSucceed(item.FailRequirement.RandomValueMinDynamicRequirement.TogetherCardMustSucceed);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.SpecialLot != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetSpecialLot(item.FailRequirement.RandomValueMinDynamicRequirement.SpecialLot);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Gender != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetGender(item.FailRequirement.RandomValueMinDynamicRequirement.Gender);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.CommunityBundle != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetCommunityBundle(item.FailRequirement.RandomValueMinDynamicRequirement.CommunityBundle);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetStorytellerBool(item.FailRequirement.RandomValueMinDynamicRequirement.StorytellerBool);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.Level != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetLevel(item.FailRequirement.RandomValueMinDynamicRequirement.Level);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.DoNotUseForTargetting)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetDoNotUseForTargetting(item.FailRequirement.RandomValueMinDynamicRequirement.DoNotUseForTargetting);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.TownAutonomyRule != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetTownAutonomyRule(item.FailRequirement.RandomValueMinDynamicRequirement.TownAutonomyRule);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetTownAutonomyDestinationState(item.FailRequirement.RandomValueMinDynamicRequirement.TownAutonomyDestinationState);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.LotItemLayer != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetLotItemLayer(item.FailRequirement.RandomValueMinDynamicRequirement.LotItemLayer);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.FastTravelMethod != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetFastTravelMethod(item.FailRequirement.RandomValueMinDynamicRequirement.FastTravelMethod);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.ItemFinderRule != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetItemFinderRule(item.FailRequirement.RandomValueMinDynamicRequirement.ItemFinderRule);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.ItemSlotType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetItemSlotType(item.FailRequirement.RandomValueMinDynamicRequirement.ItemSlotType);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetAllSlotMustBeAvailable(item.FailRequirement.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.CharacterGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetCharacterGUID(item.FailRequirement.RandomValueMinDynamicRequirement.CharacterGUID);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.MustBeTrue)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetMustBeTrue(item.FailRequirement.RandomValueMinDynamicRequirement.MustBeTrue);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.ItemSpawnerGroup != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetItemSpawnerGroup(item.FailRequirement.RandomValueMinDynamicRequirement.ItemSpawnerGroup);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.FromCollection != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetFromCollection(item.FailRequirement.RandomValueMinDynamicRequirement.FromCollection);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.DistanceFromLot != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetDistanceFromLot(item.FailRequirement.RandomValueMinDynamicRequirement.DistanceFromLot);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.WithCurrentGroup)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetWithCurrentGroup(item.FailRequirement.RandomValueMinDynamicRequirement.WithCurrentGroup);
				}
				if (item.FailRequirement.RandomValueMinDynamicRequirement.WithAnyCharacter)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMinDynamicRequirement.SetWithAnyCharacter(item.FailRequirement.RandomValueMinDynamicRequirement.WithAnyCharacter);
				}
			}
			if (item.FailRequirement.RandomValueMaxDynamicRequirement != null)
			{
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.GUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetGUID(item.FailRequirement.RandomValueMaxDynamicRequirement.GUID);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Type != ContextRequirementType.Undefined)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetType(item.FailRequirement.RandomValueMaxDynamicRequirement.Type);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.IgnoringSelf)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetIgnoringSelf(item.FailRequirement.RandomValueMaxDynamicRequirement.IgnoringSelf);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetOneSideOfPairMustBeInHousehold(item.FailRequirement.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.RecentAction != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetRecentAction(item.FailRequirement.RandomValueMaxDynamicRequirement.RecentAction);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.RelationshipLabel != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetRelationshipLabel(item.FailRequirement.RandomValueMaxDynamicRequirement.RelationshipLabel);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetRelationshipLabelUseEquivalences(item.FailRequirement.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.WithRelationshipLabel != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetWithRelationshipLabel(item.FailRequirement.RandomValueMaxDynamicRequirement.WithRelationshipLabel);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetOtherCharacterMustBeInHousehold(item.FailRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(item.FailRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Skill != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetSkill(item.FailRequirement.RandomValueMaxDynamicRequirement.Skill);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.ItemSkinType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetItemSkinType(item.FailRequirement.RandomValueMaxDynamicRequirement.ItemSkinType);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetSkinSkillRequirementProperty(item.FailRequirement.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.InteractionSkin != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetInteractionSkin(item.FailRequirement.RandomValueMaxDynamicRequirement.InteractionSkin);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetIgnoreKnowledgeSkills(item.FailRequirement.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.WithLevelRequirement)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetWithLevelRequirement(item.FailRequirement.RandomValueMaxDynamicRequirement.WithLevelRequirement);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementRule(item.FailRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementValue(item.FailRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Want != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetWant(item.FailRequirement.RandomValueMaxDynamicRequirement.Want);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Aura != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetAura(item.FailRequirement.RandomValueMaxDynamicRequirement.Aura);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Occupation != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetOccupation(item.FailRequirement.RandomValueMaxDynamicRequirement.Occupation);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.OccupationType != SchoolJobTypes.Job)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetOccupationType(item.FailRequirement.RandomValueMaxDynamicRequirement.OccupationType);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.OccupationUnlockable != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetOccupationUnlockable(item.FailRequirement.RandomValueMaxDynamicRequirement.OccupationUnlockable);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetIsUnlockableFromPresentOccupation(item.FailRequirement.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetOccupationFrom(item.FailRequirement.RandomValueMaxDynamicRequirement.OccupationFrom);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.MinLevel != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetMinLevel(item.FailRequirement.RandomValueMaxDynamicRequirement.MinLevel);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.CompanyTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetCompanyTag(item.FailRequirement.RandomValueMaxDynamicRequirement.CompanyTag);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Company != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetCompany(item.FailRequirement.RandomValueMaxDynamicRequirement.Company);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Domain != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetDomain(item.FailRequirement.RandomValueMaxDynamicRequirement.Domain);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Interaction != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetInteraction(item.FailRequirement.RandomValueMaxDynamicRequirement.Interaction);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.InteractionGroup != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetInteractionGroup(item.FailRequirement.RandomValueMaxDynamicRequirement.InteractionGroup);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetInteractionGroupToIgnore(item.FailRequirement.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.ItemState != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetItemState(item.FailRequirement.RandomValueMaxDynamicRequirement.ItemState);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.PersonalityTrait != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetPersonalityTrait(item.FailRequirement.RandomValueMaxDynamicRequirement.PersonalityTrait);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.OtherPersonalityTrait != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetOtherPersonalityTrait(item.FailRequirement.RandomValueMaxDynamicRequirement.OtherPersonalityTrait);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.PersonalityTraitCategory != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetPersonalityTraitCategory(item.FailRequirement.RandomValueMaxDynamicRequirement.PersonalityTraitCategory);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.LotType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetLotType(item.FailRequirement.RandomValueMaxDynamicRequirement.LotType);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.IsLotTypeForbidden)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetIsLotTypeForbidden(item.FailRequirement.RandomValueMaxDynamicRequirement.IsLotTypeForbidden);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Need != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetNeed(item.FailRequirement.RandomValueMaxDynamicRequirement.Need);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetRandomSeedType(item.FailRequirement.RandomValueMaxDynamicRequirement.RandomSeedType);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.ValueFrom != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetValueFrom(item.FailRequirement.RandomValueMaxDynamicRequirement.ValueFrom);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetNumberOfSkillsToHaveLeveled(item.FailRequirement.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Emotion != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetEmotion(item.FailRequirement.RandomValueMaxDynamicRequirement.Emotion);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.PositiveEmotion)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetPositiveEmotion(item.FailRequirement.RandomValueMaxDynamicRequirement.PositiveEmotion);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.BrainLogicGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetBrainLogicGUID(item.FailRequirement.RandomValueMaxDynamicRequirement.BrainLogicGUID);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetEmotionsInControl(item.FailRequirement.RandomValueMaxDynamicRequirement.EmotionsInControl);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.BodySlider != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetBodySlider(item.FailRequirement.RandomValueMaxDynamicRequirement.BodySlider);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.TogetherCard != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetTogetherCard(item.FailRequirement.RandomValueMaxDynamicRequirement.TogetherCard);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.TogetherCardCategory != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetTogetherCardCategory(item.FailRequirement.RandomValueMaxDynamicRequirement.TogetherCardCategory);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.CheckLevelValue)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetCheckLevelValue(item.FailRequirement.RandomValueMaxDynamicRequirement.CheckLevelValue);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Rule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetRule(item.FailRequirement.RandomValueMaxDynamicRequirement.Rule);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Value != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetValue(item.FailRequirement.RandomValueMaxDynamicRequirement.Value);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetNumberOfItemsRule(item.FailRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsRule);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetNumberOfItemsValue(item.FailRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsValue);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.MinutesValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetMinutesValue(item.FailRequirement.RandomValueMaxDynamicRequirement.MinutesValue);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMinimum != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetTimeOfDayMinimum(item.FailRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMinimum);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMaximum != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetTimeOfDayMaximum(item.FailRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMaximum);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.MemoryType != MemoryLogType.Action)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetMemoryType(item.FailRequirement.RandomValueMaxDynamicRequirement.MemoryType);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Interval != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetInterval(item.FailRequirement.RandomValueMaxDynamicRequirement.Interval);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.CheckInside)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetCheckInside(item.FailRequirement.RandomValueMaxDynamicRequirement.CheckInside);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetTargettingSpecificItemTag(item.FailRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.CatalogueItem != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetCatalogueItem(item.FailRequirement.RandomValueMaxDynamicRequirement.CatalogueItem);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.CatalogueItemTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetCatalogueItemTag(item.FailRequirement.RandomValueMaxDynamicRequirement.CatalogueItemTag);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkin(item.FailRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.ItemSkin != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetItemSkin(item.FailRequirement.RandomValueMaxDynamicRequirement.ItemSkin);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkinProperty(item.FailRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.SkinPropertyTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetSkinPropertyTag(item.FailRequirement.RandomValueMaxDynamicRequirement.SkinPropertyTag);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Price != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetPrice(item.FailRequirement.RandomValueMaxDynamicRequirement.Price);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Equipment != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetEquipment(item.FailRequirement.RandomValueMaxDynamicRequirement.Equipment);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.EquipmentTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetEquipmentTag(item.FailRequirement.RandomValueMaxDynamicRequirement.EquipmentTag);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.NewspaperArticle != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetNewspaperArticle(item.FailRequirement.RandomValueMaxDynamicRequirement.NewspaperArticle);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetNumberOfIssuesSinceLastPublished(item.FailRequirement.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetTimePeriodSinceInMinutes(item.FailRequirement.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetOnlyCheckActiveOccupations(item.FailRequirement.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.KnownInformation != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetKnownInformation(item.FailRequirement.RandomValueMaxDynamicRequirement.KnownInformation);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Letter != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetLetter(item.FailRequirement.RandomValueMaxDynamicRequirement.Letter);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetSocialActivityCharacterState(item.FailRequirement.RandomValueMaxDynamicRequirement.SocialActivityCharacterState);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetSocialClusterCharacterStatus(item.FailRequirement.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetSocialClusterStatus(item.FailRequirement.RandomValueMaxDynamicRequirement.SocialClusterStatus);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Secret != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetSecret(item.FailRequirement.RandomValueMaxDynamicRequirement.Secret);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.StatusEffect != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetStatusEffect(item.FailRequirement.RandomValueMaxDynamicRequirement.StatusEffect);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.OutcomeType != OutcomeType.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetOutcomeType(item.FailRequirement.RandomValueMaxDynamicRequirement.OutcomeType);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetItemTarget(item.FailRequirement.RandomValueMaxDynamicRequirement.ItemTarget);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Goal != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetGoal(item.FailRequirement.RandomValueMaxDynamicRequirement.Goal);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetCheckForAnyCharacterInHousehold(item.FailRequirement.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Score != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetScore(item.FailRequirement.RandomValueMaxDynamicRequirement.Score);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.MaximumScoreValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetMaximumScoreValue(item.FailRequirement.RandomValueMaxDynamicRequirement.MaximumScoreValue);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.CharacterRequirement != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetCharacterRequirement(item.FailRequirement.RandomValueMaxDynamicRequirement.CharacterRequirement);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.ModelType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetModelType(item.FailRequirement.RandomValueMaxDynamicRequirement.ModelType);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.LocatorTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetLocatorTag(item.FailRequirement.RandomValueMaxDynamicRequirement.LocatorTag);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.LifeStage != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetLifeStage(item.FailRequirement.RandomValueMaxDynamicRequirement.LifeStage);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.EmotionToIgnore != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetEmotionToIgnore(item.FailRequirement.RandomValueMaxDynamicRequirement.EmotionToIgnore);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Days != ScheduleDaysOfWeek.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetDays(item.FailRequirement.RandomValueMaxDynamicRequirement.Days);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetSuccessRateBaseLevel(item.FailRequirement.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetCharacterConversationRole(item.FailRequirement.RandomValueMaxDynamicRequirement.CharacterConversationRole);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.ConversationTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetConversationTag(item.FailRequirement.RandomValueMaxDynamicRequirement.ConversationTag);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetCheckOnlyIdleCharacters(item.FailRequirement.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.MustBeDifferentActions)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetMustBeDifferentActions(item.FailRequirement.RandomValueMaxDynamicRequirement.MustBeDifferentActions);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetMultipleRequirementConditionType(item.FailRequirement.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetRandomValueMinIsDynamic(item.FailRequirement.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetRandomValueMaxIsDynamic(item.FailRequirement.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.RandomValueMin != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetRandomValueMin(item.FailRequirement.RandomValueMaxDynamicRequirement.RandomValueMin);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.RandomValueMax != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetRandomValueMax(item.FailRequirement.RandomValueMaxDynamicRequirement.RandomValueMax);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.RandomValueWeighted)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetRandomValueWeighted(item.FailRequirement.RandomValueMaxDynamicRequirement.RandomValueWeighted);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.RoundToInt)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetRoundToInt(item.FailRequirement.RandomValueMaxDynamicRequirement.RoundToInt);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetTogetherCardMustSucceed(item.FailRequirement.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.SpecialLot != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetSpecialLot(item.FailRequirement.RandomValueMaxDynamicRequirement.SpecialLot);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Gender != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetGender(item.FailRequirement.RandomValueMaxDynamicRequirement.Gender);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.CommunityBundle != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetCommunityBundle(item.FailRequirement.RandomValueMaxDynamicRequirement.CommunityBundle);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetStorytellerBool(item.FailRequirement.RandomValueMaxDynamicRequirement.StorytellerBool);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.Level != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetLevel(item.FailRequirement.RandomValueMaxDynamicRequirement.Level);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.DoNotUseForTargetting)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetDoNotUseForTargetting(item.FailRequirement.RandomValueMaxDynamicRequirement.DoNotUseForTargetting);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.TownAutonomyRule != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetTownAutonomyRule(item.FailRequirement.RandomValueMaxDynamicRequirement.TownAutonomyRule);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetTownAutonomyDestinationState(item.FailRequirement.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.LotItemLayer != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetLotItemLayer(item.FailRequirement.RandomValueMaxDynamicRequirement.LotItemLayer);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.FastTravelMethod != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetFastTravelMethod(item.FailRequirement.RandomValueMaxDynamicRequirement.FastTravelMethod);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.ItemFinderRule != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetItemFinderRule(item.FailRequirement.RandomValueMaxDynamicRequirement.ItemFinderRule);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.ItemSlotType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetItemSlotType(item.FailRequirement.RandomValueMaxDynamicRequirement.ItemSlotType);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetAllSlotMustBeAvailable(item.FailRequirement.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.CharacterGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetCharacterGUID(item.FailRequirement.RandomValueMaxDynamicRequirement.CharacterGUID);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.MustBeTrue)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetMustBeTrue(item.FailRequirement.RandomValueMaxDynamicRequirement.MustBeTrue);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.ItemSpawnerGroup != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetItemSpawnerGroup(item.FailRequirement.RandomValueMaxDynamicRequirement.ItemSpawnerGroup);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.FromCollection != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetFromCollection(item.FailRequirement.RandomValueMaxDynamicRequirement.FromCollection);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.DistanceFromLot != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetDistanceFromLot(item.FailRequirement.RandomValueMaxDynamicRequirement.DistanceFromLot);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.WithCurrentGroup)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetWithCurrentGroup(item.FailRequirement.RandomValueMaxDynamicRequirement.WithCurrentGroup);
				}
				if (item.FailRequirement.RandomValueMaxDynamicRequirement.WithAnyCharacter)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.RandomValueMaxDynamicRequirement.SetWithAnyCharacter(item.FailRequirement.RandomValueMaxDynamicRequirement.WithAnyCharacter);
				}
			}
			if (item.FailRequirement.RandomValueWeighted)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetRandomValueWeighted(item.FailRequirement.RandomValueWeighted);
			}
			if (item.FailRequirement.RoundToInt)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetRoundToInt(item.FailRequirement.RoundToInt);
			}
			if (item.FailRequirement.TogetherCardMustSucceed)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetTogetherCardMustSucceed(item.FailRequirement.TogetherCardMustSucceed);
			}
			if (item.FailRequirement.SpecialLot != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetSpecialLot(item.FailRequirement.SpecialLot);
			}
			if (item.FailRequirement.Gender != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetGender(item.FailRequirement.Gender);
			}
			if (item.FailRequirement.AutonomyTags != null)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.AutonomyTags_SetArraySize(item.FailRequirement.AutonomyTags.Length);
				for (int num4 = 0; num4 < item.FailRequirement.AutonomyTags.Length; num4++)
				{
					UlongAndGuid ulongAndGuid7 = item.FailRequirement.AutonomyTags[num4];
					ulong gUID9 = ulongAndGuid7.GUID;
					if (ulongAndGuid7.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.AutonomyTags_GetArrayElement(num4, gUID9).SetGUID(ulongAndGuid7.GUID);
					}
					if (ulongAndGuid7.Value != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.AutonomyTags_GetArrayElement(num4, gUID9).SetValue(ulongAndGuid7.Value);
					}
				}
			}
			if (item.FailRequirement.CommunityBundle != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetCommunityBundle(item.FailRequirement.CommunityBundle);
			}
			if (item.FailRequirement.StorytellerBool != StorytellerBools.EatAtWork)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetStorytellerBool(item.FailRequirement.StorytellerBool);
			}
			if (item.FailRequirement.Level != 0)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetLevel(item.FailRequirement.Level);
			}
			if (item.FailRequirement.DoNotUseForTargetting)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetDoNotUseForTargetting(item.FailRequirement.DoNotUseForTargetting);
			}
			if (item.FailRequirement.TownAutonomyRule != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetTownAutonomyRule(item.FailRequirement.TownAutonomyRule);
			}
			if (item.FailRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetTownAutonomyDestinationState(item.FailRequirement.TownAutonomyDestinationState);
			}
			if (item.FailRequirement.LotItemLayer != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetLotItemLayer(item.FailRequirement.LotItemLayer);
			}
			if (item.FailRequirement.FastTravelMethod != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetFastTravelMethod(item.FailRequirement.FastTravelMethod);
			}
			if (item.FailRequirement.ItemFinderRule != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetItemFinderRule(item.FailRequirement.ItemFinderRule);
			}
			if (item.FailRequirement.ItemSlotType != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetItemSlotType(item.FailRequirement.ItemSlotType);
			}
			if (item.FailRequirement.AllSlotMustBeAvailable)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetAllSlotMustBeAvailable(item.FailRequirement.AllSlotMustBeAvailable);
			}
			if (item.FailRequirement.CharacterGUID != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetCharacterGUID(item.FailRequirement.CharacterGUID);
			}
			if (item.FailRequirement.MustBeTrue)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetMustBeTrue(item.FailRequirement.MustBeTrue);
			}
			if (item.FailRequirement.ItemSpawnerGroup != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetItemSpawnerGroup(item.FailRequirement.ItemSpawnerGroup);
			}
			if (item.FailRequirement.FromCollection != 0L)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetFromCollection(item.FailRequirement.FromCollection);
			}
			if (item.FailRequirement.DistanceFromLot != 0f)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetDistanceFromLot(item.FailRequirement.DistanceFromLot);
			}
			if (item.FailRequirement.WithCurrentGroup)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetWithCurrentGroup(item.FailRequirement.WithCurrentGroup);
			}
			if (item.FailRequirement.WithAnyCharacter)
			{
				Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FailRequirement.SetWithAnyCharacter(item.FailRequirement.WithAnyCharacter);
			}
		}
		if (item.OverrideCooldown)
		{
			Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetOverrideCooldown(item.OverrideCooldown);
		}
		if (item.UseCooldown != 0f)
		{
			Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetUseCooldown(item.UseCooldown);
		}
		if (item.AbilityUsesBrainLogicCooldown)
		{
			Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetAbilityUsesBrainLogicCooldown(item.AbilityUsesBrainLogicCooldown);
		}
		if (item.FulfillmentRequirements != null)
		{
			Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_SetArraySize(item.FulfillmentRequirements.Length);
			for (int num5 = 0; num5 < item.FulfillmentRequirements.Length; num5++)
			{
				ContextRequirement contextRequirement3 = item.FulfillmentRequirements[num5];
				ulong gUID10 = contextRequirement3.GUID;
				if (contextRequirement3.GUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetGUID(contextRequirement3.GUID);
				}
				if (contextRequirement3.Type != ContextRequirementType.Undefined)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetType(contextRequirement3.Type);
				}
				if (contextRequirement3.MultipleRequirements != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_SetArraySize(contextRequirement3.MultipleRequirements.Length);
					for (int num6 = 0; num6 < contextRequirement3.MultipleRequirements.Length; num6++)
					{
						ContextRequirement contextRequirement4 = contextRequirement3.MultipleRequirements[num6];
						ulong gUID11 = contextRequirement4.GUID;
						if (contextRequirement4.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetGUID(contextRequirement4.GUID);
						}
						if (contextRequirement4.Type != ContextRequirementType.Undefined)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetType(contextRequirement4.Type);
						}
						if (contextRequirement4.IgnoringSelf)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetIgnoringSelf(contextRequirement4.IgnoringSelf);
						}
						if (contextRequirement4.OneSideOfPairMustBeInHousehold)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement4.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement4.RecentAction != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetRecentAction(contextRequirement4.RecentAction);
						}
						if (contextRequirement4.RelationshipLabel != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetRelationshipLabel(contextRequirement4.RelationshipLabel);
						}
						if (contextRequirement4.RelationshipLabelUseEquivalences)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetRelationshipLabelUseEquivalences(contextRequirement4.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement4.WithRelationshipLabel != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetWithRelationshipLabel(contextRequirement4.WithRelationshipLabel);
						}
						if (contextRequirement4.OtherCharacterMustBeInHousehold)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetOtherCharacterMustBeInHousehold(contextRequirement4.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement4.OtherCharacterMustNotBeInHousehold)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement4.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement4.Skill != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetSkill(contextRequirement4.Skill);
						}
						if (contextRequirement4.ItemSkinType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetItemSkinType(contextRequirement4.ItemSkinType);
						}
						if (contextRequirement4.SkinSkillRequirementProperty != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetSkinSkillRequirementProperty(contextRequirement4.SkinSkillRequirementProperty);
						}
						if (contextRequirement4.InteractionSkin != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetInteractionSkin(contextRequirement4.InteractionSkin);
						}
						if (contextRequirement4.IgnoreKnowledgeSkills)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetIgnoreKnowledgeSkills(contextRequirement4.IgnoreKnowledgeSkills);
						}
						if (contextRequirement4.WithLevelRequirement)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetWithLevelRequirement(contextRequirement4.WithLevelRequirement);
						}
						if (contextRequirement4.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetSkillLevelingRequirementRule(contextRequirement4.SkillLevelingRequirementRule);
						}
						if (contextRequirement4.SkillLevelingRequirementValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetSkillLevelingRequirementValue(contextRequirement4.SkillLevelingRequirementValue);
						}
						if (contextRequirement4.Want != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetWant(contextRequirement4.Want);
						}
						if (contextRequirement4.Aura != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetAura(contextRequirement4.Aura);
						}
						if (contextRequirement4.Occupation != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetOccupation(contextRequirement4.Occupation);
						}
						if (contextRequirement4.OccupationType != SchoolJobTypes.Job)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetOccupationType(contextRequirement4.OccupationType);
						}
						if (contextRequirement4.OccupationUnlockable != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetOccupationUnlockable(contextRequirement4.OccupationUnlockable);
						}
						if (contextRequirement4.IsUnlockableFromPresentOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetIsUnlockableFromPresentOccupation(contextRequirement4.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement4.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetOccupationFrom(contextRequirement4.OccupationFrom);
						}
						if (contextRequirement4.MinLevel != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetMinLevel(contextRequirement4.MinLevel);
						}
						if (contextRequirement4.CompanyTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetCompanyTag(contextRequirement4.CompanyTag);
						}
						if (contextRequirement4.Company != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetCompany(contextRequirement4.Company);
						}
						if (contextRequirement4.Domain != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetDomain(contextRequirement4.Domain);
						}
						if (contextRequirement4.Interaction != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetInteraction(contextRequirement4.Interaction);
						}
						if (contextRequirement4.InteractionGroup != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetInteractionGroup(contextRequirement4.InteractionGroup);
						}
						if (contextRequirement4.InteractionGroupToIgnore != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetInteractionGroupToIgnore(contextRequirement4.InteractionGroupToIgnore);
						}
						if (contextRequirement4.ItemState != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetItemState(contextRequirement4.ItemState);
						}
						if (contextRequirement4.PersonalityTrait != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetPersonalityTrait(contextRequirement4.PersonalityTrait);
						}
						if (contextRequirement4.OtherPersonalityTrait != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetOtherPersonalityTrait(contextRequirement4.OtherPersonalityTrait);
						}
						if (contextRequirement4.PersonalityTraitCategory != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetPersonalityTraitCategory(contextRequirement4.PersonalityTraitCategory);
						}
						if (contextRequirement4.LotType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetLotType(contextRequirement4.LotType);
						}
						if (contextRequirement4.IsLotTypeForbidden)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetIsLotTypeForbidden(contextRequirement4.IsLotTypeForbidden);
						}
						if (contextRequirement4.Need != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetNeed(contextRequirement4.Need);
						}
						if (contextRequirement4.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetRandomSeedType(contextRequirement4.RandomSeedType);
						}
						if (contextRequirement4.ValueFrom != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetValueFrom(contextRequirement4.ValueFrom);
						}
						if (contextRequirement4.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement4.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement4.Emotion != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetEmotion(contextRequirement4.Emotion);
						}
						if (contextRequirement4.PositiveEmotion)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetPositiveEmotion(contextRequirement4.PositiveEmotion);
						}
						if (contextRequirement4.BrainLogicGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetBrainLogicGUID(contextRequirement4.BrainLogicGUID);
						}
						if (contextRequirement4.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetEmotionsInControl(contextRequirement4.EmotionsInControl);
						}
						if (contextRequirement4.BodySlider != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetBodySlider(contextRequirement4.BodySlider);
						}
						if (contextRequirement4.TogetherCard != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetTogetherCard(contextRequirement4.TogetherCard);
						}
						if (contextRequirement4.TogetherCardCategory != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetTogetherCardCategory(contextRequirement4.TogetherCardCategory);
						}
						if (contextRequirement4.CheckLevelValue)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetCheckLevelValue(contextRequirement4.CheckLevelValue);
						}
						if (contextRequirement4.Rule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetRule(contextRequirement4.Rule);
						}
						if (contextRequirement4.Value != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetValue(contextRequirement4.Value);
						}
						if (contextRequirement4.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetNumberOfItemsRule(contextRequirement4.NumberOfItemsRule);
						}
						if (contextRequirement4.NumberOfItemsValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetNumberOfItemsValue(contextRequirement4.NumberOfItemsValue);
						}
						if (contextRequirement4.MinutesValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetMinutesValue(contextRequirement4.MinutesValue);
						}
						if (contextRequirement4.TimeOfDayMinimum != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetTimeOfDayMinimum(contextRequirement4.TimeOfDayMinimum);
						}
						if (contextRequirement4.TimeOfDayMaximum != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetTimeOfDayMaximum(contextRequirement4.TimeOfDayMaximum);
						}
						if (contextRequirement4.MemoryType != MemoryLogType.Action)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetMemoryType(contextRequirement4.MemoryType);
						}
						if (contextRequirement4.Interval != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetInterval(contextRequirement4.Interval);
						}
						if (contextRequirement4.CheckInside)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetCheckInside(contextRequirement4.CheckInside);
						}
						if (contextRequirement4.TargettingSpecificItemTag)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetTargettingSpecificItemTag(contextRequirement4.TargettingSpecificItemTag);
						}
						if (contextRequirement4.CatalogueItem != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetCatalogueItem(contextRequirement4.CatalogueItem);
						}
						if (contextRequirement4.CatalogueItemTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetCatalogueItemTag(contextRequirement4.CatalogueItemTag);
						}
						if (contextRequirement4.TargettingSpecificItemSkin)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetTargettingSpecificItemSkin(contextRequirement4.TargettingSpecificItemSkin);
						}
						if (contextRequirement4.ItemSkin != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetItemSkin(contextRequirement4.ItemSkin);
						}
						if (contextRequirement4.TargettingSpecificItemSkinProperty)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetTargettingSpecificItemSkinProperty(contextRequirement4.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement4.SkinPropertyTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetSkinPropertyTag(contextRequirement4.SkinPropertyTag);
						}
						if (contextRequirement4.Price != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetPrice(contextRequirement4.Price);
						}
						if (contextRequirement4.Equipment != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetEquipment(contextRequirement4.Equipment);
						}
						if (contextRequirement4.EquipmentTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetEquipmentTag(contextRequirement4.EquipmentTag);
						}
						if (contextRequirement4.NewspaperArticle != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetNewspaperArticle(contextRequirement4.NewspaperArticle);
						}
						if (contextRequirement4.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement4.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement4.TimePeriodSinceInMinutes != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetTimePeriodSinceInMinutes(contextRequirement4.TimePeriodSinceInMinutes);
						}
						if (contextRequirement4.OnlyCheckActiveOccupations)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetOnlyCheckActiveOccupations(contextRequirement4.OnlyCheckActiveOccupations);
						}
						if (contextRequirement4.KnownInformation != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetKnownInformation(contextRequirement4.KnownInformation);
						}
						if (contextRequirement4.Letter != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetLetter(contextRequirement4.Letter);
						}
						if (contextRequirement4.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetSocialActivityCharacterState(contextRequirement4.SocialActivityCharacterState);
						}
						if (contextRequirement4.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetSocialClusterCharacterStatus(contextRequirement4.SocialClusterCharacterStatus);
						}
						if (contextRequirement4.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetSocialClusterStatus(contextRequirement4.SocialClusterStatus);
						}
						if (contextRequirement4.Secret != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetSecret(contextRequirement4.Secret);
						}
						if (contextRequirement4.StatusEffect != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetStatusEffect(contextRequirement4.StatusEffect);
						}
						if (contextRequirement4.OutcomeType != OutcomeType.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetOutcomeType(contextRequirement4.OutcomeType);
						}
						if (contextRequirement4.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetItemTarget(contextRequirement4.ItemTarget);
						}
						if (contextRequirement4.Goal != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetGoal(contextRequirement4.Goal);
						}
						if (contextRequirement4.CheckForAnyCharacterInHousehold)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetCheckForAnyCharacterInHousehold(contextRequirement4.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement4.Score != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetScore(contextRequirement4.Score);
						}
						if (contextRequirement4.MaximumScoreValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetMaximumScoreValue(contextRequirement4.MaximumScoreValue);
						}
						if (contextRequirement4.CharacterRequirement != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetCharacterRequirement(contextRequirement4.CharacterRequirement);
						}
						if (contextRequirement4.ModelType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetModelType(contextRequirement4.ModelType);
						}
						if (contextRequirement4.LocatorTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetLocatorTag(contextRequirement4.LocatorTag);
						}
						if (contextRequirement4.LifeStage != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetLifeStage(contextRequirement4.LifeStage);
						}
						if (contextRequirement4.EmotionToIgnore != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetEmotionToIgnore(contextRequirement4.EmotionToIgnore);
						}
						if (contextRequirement4.Days != ScheduleDaysOfWeek.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetDays(contextRequirement4.Days);
						}
						if (contextRequirement4.SuccessRateBaseLevel != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetSuccessRateBaseLevel(contextRequirement4.SuccessRateBaseLevel);
						}
						if (contextRequirement4.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetCharacterConversationRole(contextRequirement4.CharacterConversationRole);
						}
						if (contextRequirement4.ConversationTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetConversationTag(contextRequirement4.ConversationTag);
						}
						if (contextRequirement4.CheckOnlyIdleCharacters)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetCheckOnlyIdleCharacters(contextRequirement4.CheckOnlyIdleCharacters);
						}
						if (contextRequirement4.MustBeDifferentActions)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetMustBeDifferentActions(contextRequirement4.MustBeDifferentActions);
						}
						if (contextRequirement4.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetMultipleRequirementConditionType(contextRequirement4.MultipleRequirementConditionType);
						}
						if (contextRequirement4.RandomValueMinIsDynamic)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetRandomValueMinIsDynamic(contextRequirement4.RandomValueMinIsDynamic);
						}
						if (contextRequirement4.RandomValueMaxIsDynamic)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetRandomValueMaxIsDynamic(contextRequirement4.RandomValueMaxIsDynamic);
						}
						if (contextRequirement4.RandomValueMin != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetRandomValueMin(contextRequirement4.RandomValueMin);
						}
						if (contextRequirement4.RandomValueMax != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetRandomValueMax(contextRequirement4.RandomValueMax);
						}
						if (contextRequirement4.RandomValueWeighted)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetRandomValueWeighted(contextRequirement4.RandomValueWeighted);
						}
						if (contextRequirement4.RoundToInt)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetRoundToInt(contextRequirement4.RoundToInt);
						}
						if (contextRequirement4.TogetherCardMustSucceed)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetTogetherCardMustSucceed(contextRequirement4.TogetherCardMustSucceed);
						}
						if (contextRequirement4.SpecialLot != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetSpecialLot(contextRequirement4.SpecialLot);
						}
						if (contextRequirement4.Gender != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetGender(contextRequirement4.Gender);
						}
						if (contextRequirement4.CommunityBundle != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetCommunityBundle(contextRequirement4.CommunityBundle);
						}
						if (contextRequirement4.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetStorytellerBool(contextRequirement4.StorytellerBool);
						}
						if (contextRequirement4.Level != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetLevel(contextRequirement4.Level);
						}
						if (contextRequirement4.DoNotUseForTargetting)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetDoNotUseForTargetting(contextRequirement4.DoNotUseForTargetting);
						}
						if (contextRequirement4.TownAutonomyRule != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetTownAutonomyRule(contextRequirement4.TownAutonomyRule);
						}
						if (contextRequirement4.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetTownAutonomyDestinationState(contextRequirement4.TownAutonomyDestinationState);
						}
						if (contextRequirement4.LotItemLayer != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetLotItemLayer(contextRequirement4.LotItemLayer);
						}
						if (contextRequirement4.FastTravelMethod != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetFastTravelMethod(contextRequirement4.FastTravelMethod);
						}
						if (contextRequirement4.ItemFinderRule != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetItemFinderRule(contextRequirement4.ItemFinderRule);
						}
						if (contextRequirement4.ItemSlotType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetItemSlotType(contextRequirement4.ItemSlotType);
						}
						if (contextRequirement4.AllSlotMustBeAvailable)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetAllSlotMustBeAvailable(contextRequirement4.AllSlotMustBeAvailable);
						}
						if (contextRequirement4.CharacterGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetCharacterGUID(contextRequirement4.CharacterGUID);
						}
						if (contextRequirement4.MustBeTrue)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetMustBeTrue(contextRequirement4.MustBeTrue);
						}
						if (contextRequirement4.ItemSpawnerGroup != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetItemSpawnerGroup(contextRequirement4.ItemSpawnerGroup);
						}
						if (contextRequirement4.FromCollection != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetFromCollection(contextRequirement4.FromCollection);
						}
						if (contextRequirement4.DistanceFromLot != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetDistanceFromLot(contextRequirement4.DistanceFromLot);
						}
						if (contextRequirement4.WithCurrentGroup)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetWithCurrentGroup(contextRequirement4.WithCurrentGroup);
						}
						if (contextRequirement4.WithAnyCharacter)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleRequirements_GetArrayElement(num6, gUID11)
								.SetWithAnyCharacter(contextRequirement4.WithAnyCharacter);
						}
					}
				}
				if (contextRequirement3.Requirement != null)
				{
					if (contextRequirement3.Requirement.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetGUID(contextRequirement3.Requirement.GUID);
					}
					if (contextRequirement3.Requirement.Type != ContextRequirementType.Undefined)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetType(contextRequirement3.Requirement.Type);
					}
					if (contextRequirement3.Requirement.IgnoringSelf)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetIgnoringSelf(contextRequirement3.Requirement.IgnoringSelf);
					}
					if (contextRequirement3.Requirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetOneSideOfPairMustBeInHousehold(contextRequirement3.Requirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement3.Requirement.RecentAction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetRecentAction(contextRequirement3.Requirement.RecentAction);
					}
					if (contextRequirement3.Requirement.RelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetRelationshipLabel(contextRequirement3.Requirement.RelationshipLabel);
					}
					if (contextRequirement3.Requirement.RelationshipLabelUseEquivalences)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetRelationshipLabelUseEquivalences(contextRequirement3.Requirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement3.Requirement.WithRelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetWithRelationshipLabel(contextRequirement3.Requirement.WithRelationshipLabel);
					}
					if (contextRequirement3.Requirement.OtherCharacterMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetOtherCharacterMustBeInHousehold(contextRequirement3.Requirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement3.Requirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement3.Requirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement3.Requirement.Skill != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetSkill(contextRequirement3.Requirement.Skill);
					}
					if (contextRequirement3.Requirement.ItemSkinType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetItemSkinType(contextRequirement3.Requirement.ItemSkinType);
					}
					if (contextRequirement3.Requirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetSkinSkillRequirementProperty(contextRequirement3.Requirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement3.Requirement.InteractionSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetInteractionSkin(contextRequirement3.Requirement.InteractionSkin);
					}
					if (contextRequirement3.Requirement.IgnoreKnowledgeSkills)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetIgnoreKnowledgeSkills(contextRequirement3.Requirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement3.Requirement.WithLevelRequirement)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetWithLevelRequirement(contextRequirement3.Requirement.WithLevelRequirement);
					}
					if (contextRequirement3.Requirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetSkillLevelingRequirementRule(contextRequirement3.Requirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement3.Requirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetSkillLevelingRequirementValue(contextRequirement3.Requirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement3.Requirement.Want != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetWant(contextRequirement3.Requirement.Want);
					}
					if (contextRequirement3.Requirement.Aura != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetAura(contextRequirement3.Requirement.Aura);
					}
					if (contextRequirement3.Requirement.Occupation != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetOccupation(contextRequirement3.Requirement.Occupation);
					}
					if (contextRequirement3.Requirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetOccupationType(contextRequirement3.Requirement.OccupationType);
					}
					if (contextRequirement3.Requirement.OccupationUnlockable != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetOccupationUnlockable(contextRequirement3.Requirement.OccupationUnlockable);
					}
					if (contextRequirement3.Requirement.IsUnlockableFromPresentOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetIsUnlockableFromPresentOccupation(contextRequirement3.Requirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement3.Requirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetOccupationFrom(contextRequirement3.Requirement.OccupationFrom);
					}
					if (contextRequirement3.Requirement.MinLevel != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetMinLevel(contextRequirement3.Requirement.MinLevel);
					}
					if (contextRequirement3.Requirement.CompanyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetCompanyTag(contextRequirement3.Requirement.CompanyTag);
					}
					if (contextRequirement3.Requirement.Company != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetCompany(contextRequirement3.Requirement.Company);
					}
					if (contextRequirement3.Requirement.Domain != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetDomain(contextRequirement3.Requirement.Domain);
					}
					if (contextRequirement3.Requirement.Interaction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetInteraction(contextRequirement3.Requirement.Interaction);
					}
					if (contextRequirement3.Requirement.InteractionGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetInteractionGroup(contextRequirement3.Requirement.InteractionGroup);
					}
					if (contextRequirement3.Requirement.InteractionGroupToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetInteractionGroupToIgnore(contextRequirement3.Requirement.InteractionGroupToIgnore);
					}
					if (contextRequirement3.Requirement.ItemState != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetItemState(contextRequirement3.Requirement.ItemState);
					}
					if (contextRequirement3.Requirement.PersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetPersonalityTrait(contextRequirement3.Requirement.PersonalityTrait);
					}
					if (contextRequirement3.Requirement.OtherPersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetOtherPersonalityTrait(contextRequirement3.Requirement.OtherPersonalityTrait);
					}
					if (contextRequirement3.Requirement.PersonalityTraitCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetPersonalityTraitCategory(contextRequirement3.Requirement.PersonalityTraitCategory);
					}
					if (contextRequirement3.Requirement.LotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetLotType(contextRequirement3.Requirement.LotType);
					}
					if (contextRequirement3.Requirement.IsLotTypeForbidden)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetIsLotTypeForbidden(contextRequirement3.Requirement.IsLotTypeForbidden);
					}
					if (contextRequirement3.Requirement.Need != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetNeed(contextRequirement3.Requirement.Need);
					}
					if (contextRequirement3.Requirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetRandomSeedType(contextRequirement3.Requirement.RandomSeedType);
					}
					if (contextRequirement3.Requirement.ValueFrom != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetValueFrom(contextRequirement3.Requirement.ValueFrom);
					}
					if (contextRequirement3.Requirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetNumberOfSkillsToHaveLeveled(contextRequirement3.Requirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement3.Requirement.Emotion != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetEmotion(contextRequirement3.Requirement.Emotion);
					}
					if (contextRequirement3.Requirement.PositiveEmotion)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetPositiveEmotion(contextRequirement3.Requirement.PositiveEmotion);
					}
					if (contextRequirement3.Requirement.BrainLogicGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetBrainLogicGUID(contextRequirement3.Requirement.BrainLogicGUID);
					}
					if (contextRequirement3.Requirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetEmotionsInControl(contextRequirement3.Requirement.EmotionsInControl);
					}
					if (contextRequirement3.Requirement.BodySlider != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetBodySlider(contextRequirement3.Requirement.BodySlider);
					}
					if (contextRequirement3.Requirement.TogetherCard != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetTogetherCard(contextRequirement3.Requirement.TogetherCard);
					}
					if (contextRequirement3.Requirement.TogetherCardCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetTogetherCardCategory(contextRequirement3.Requirement.TogetherCardCategory);
					}
					if (contextRequirement3.Requirement.CheckLevelValue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetCheckLevelValue(contextRequirement3.Requirement.CheckLevelValue);
					}
					if (contextRequirement3.Requirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetRule(contextRequirement3.Requirement.Rule);
					}
					if (contextRequirement3.Requirement.Value != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetValue(contextRequirement3.Requirement.Value);
					}
					if (contextRequirement3.Requirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetNumberOfItemsRule(contextRequirement3.Requirement.NumberOfItemsRule);
					}
					if (contextRequirement3.Requirement.NumberOfItemsValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetNumberOfItemsValue(contextRequirement3.Requirement.NumberOfItemsValue);
					}
					if (contextRequirement3.Requirement.MinutesValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetMinutesValue(contextRequirement3.Requirement.MinutesValue);
					}
					if (contextRequirement3.Requirement.TimeOfDayMinimum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetTimeOfDayMinimum(contextRequirement3.Requirement.TimeOfDayMinimum);
					}
					if (contextRequirement3.Requirement.TimeOfDayMaximum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetTimeOfDayMaximum(contextRequirement3.Requirement.TimeOfDayMaximum);
					}
					if (contextRequirement3.Requirement.MemoryType != MemoryLogType.Action)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetMemoryType(contextRequirement3.Requirement.MemoryType);
					}
					if (contextRequirement3.Requirement.Interval != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetInterval(contextRequirement3.Requirement.Interval);
					}
					if (contextRequirement3.Requirement.CheckInside)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetCheckInside(contextRequirement3.Requirement.CheckInside);
					}
					if (contextRequirement3.Requirement.TargettingSpecificItemTag)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetTargettingSpecificItemTag(contextRequirement3.Requirement.TargettingSpecificItemTag);
					}
					if (contextRequirement3.Requirement.CatalogueItem != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetCatalogueItem(contextRequirement3.Requirement.CatalogueItem);
					}
					if (contextRequirement3.Requirement.CatalogueItemTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetCatalogueItemTag(contextRequirement3.Requirement.CatalogueItemTag);
					}
					if (contextRequirement3.Requirement.TargettingSpecificItemSkin)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetTargettingSpecificItemSkin(contextRequirement3.Requirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement3.Requirement.ItemSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetItemSkin(contextRequirement3.Requirement.ItemSkin);
					}
					if (contextRequirement3.Requirement.TargettingSpecificItemSkinProperty)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetTargettingSpecificItemSkinProperty(contextRequirement3.Requirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement3.Requirement.SkinPropertyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetSkinPropertyTag(contextRequirement3.Requirement.SkinPropertyTag);
					}
					if (contextRequirement3.Requirement.Price != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetPrice(contextRequirement3.Requirement.Price);
					}
					if (contextRequirement3.Requirement.Equipment != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetEquipment(contextRequirement3.Requirement.Equipment);
					}
					if (contextRequirement3.Requirement.EquipmentTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetEquipmentTag(contextRequirement3.Requirement.EquipmentTag);
					}
					if (contextRequirement3.Requirement.NewspaperArticle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetNewspaperArticle(contextRequirement3.Requirement.NewspaperArticle);
					}
					if (contextRequirement3.Requirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetNumberOfIssuesSinceLastPublished(contextRequirement3.Requirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement3.Requirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetTimePeriodSinceInMinutes(contextRequirement3.Requirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement3.Requirement.OnlyCheckActiveOccupations)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetOnlyCheckActiveOccupations(contextRequirement3.Requirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement3.Requirement.KnownInformation != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetKnownInformation(contextRequirement3.Requirement.KnownInformation);
					}
					if (contextRequirement3.Requirement.Letter != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetLetter(contextRequirement3.Requirement.Letter);
					}
					if (contextRequirement3.Requirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetSocialActivityCharacterState(contextRequirement3.Requirement.SocialActivityCharacterState);
					}
					if (contextRequirement3.Requirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetSocialClusterCharacterStatus(contextRequirement3.Requirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement3.Requirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetSocialClusterStatus(contextRequirement3.Requirement.SocialClusterStatus);
					}
					if (contextRequirement3.Requirement.Secret != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetSecret(contextRequirement3.Requirement.Secret);
					}
					if (contextRequirement3.Requirement.StatusEffect != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetStatusEffect(contextRequirement3.Requirement.StatusEffect);
					}
					if (contextRequirement3.Requirement.OutcomeType != OutcomeType.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetOutcomeType(contextRequirement3.Requirement.OutcomeType);
					}
					if (contextRequirement3.Requirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetItemTarget(contextRequirement3.Requirement.ItemTarget);
					}
					if (contextRequirement3.Requirement.Goal != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetGoal(contextRequirement3.Requirement.Goal);
					}
					if (contextRequirement3.Requirement.CheckForAnyCharacterInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetCheckForAnyCharacterInHousehold(contextRequirement3.Requirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement3.Requirement.Score != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetScore(contextRequirement3.Requirement.Score);
					}
					if (contextRequirement3.Requirement.MaximumScoreValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetMaximumScoreValue(contextRequirement3.Requirement.MaximumScoreValue);
					}
					if (contextRequirement3.Requirement.CharacterRequirement != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetCharacterRequirement(contextRequirement3.Requirement.CharacterRequirement);
					}
					if (contextRequirement3.Requirement.ModelType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetModelType(contextRequirement3.Requirement.ModelType);
					}
					if (contextRequirement3.Requirement.LocatorTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetLocatorTag(contextRequirement3.Requirement.LocatorTag);
					}
					if (contextRequirement3.Requirement.LifeStage != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetLifeStage(contextRequirement3.Requirement.LifeStage);
					}
					if (contextRequirement3.Requirement.EmotionToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetEmotionToIgnore(contextRequirement3.Requirement.EmotionToIgnore);
					}
					if (contextRequirement3.Requirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetDays(contextRequirement3.Requirement.Days);
					}
					if (contextRequirement3.Requirement.SuccessRateBaseLevel != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetSuccessRateBaseLevel(contextRequirement3.Requirement.SuccessRateBaseLevel);
					}
					if (contextRequirement3.Requirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetCharacterConversationRole(contextRequirement3.Requirement.CharacterConversationRole);
					}
					if (contextRequirement3.Requirement.ConversationTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetConversationTag(contextRequirement3.Requirement.ConversationTag);
					}
					if (contextRequirement3.Requirement.CheckOnlyIdleCharacters)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetCheckOnlyIdleCharacters(contextRequirement3.Requirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement3.Requirement.MustBeDifferentActions)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetMustBeDifferentActions(contextRequirement3.Requirement.MustBeDifferentActions);
					}
					if (contextRequirement3.Requirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetMultipleRequirementConditionType(contextRequirement3.Requirement.MultipleRequirementConditionType);
					}
					if (contextRequirement3.Requirement.RandomValueMinIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetRandomValueMinIsDynamic(contextRequirement3.Requirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement3.Requirement.RandomValueMaxIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetRandomValueMaxIsDynamic(contextRequirement3.Requirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement3.Requirement.RandomValueMin != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetRandomValueMin(contextRequirement3.Requirement.RandomValueMin);
					}
					if (contextRequirement3.Requirement.RandomValueMax != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetRandomValueMax(contextRequirement3.Requirement.RandomValueMax);
					}
					if (contextRequirement3.Requirement.RandomValueWeighted)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetRandomValueWeighted(contextRequirement3.Requirement.RandomValueWeighted);
					}
					if (contextRequirement3.Requirement.RoundToInt)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetRoundToInt(contextRequirement3.Requirement.RoundToInt);
					}
					if (contextRequirement3.Requirement.TogetherCardMustSucceed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetTogetherCardMustSucceed(contextRequirement3.Requirement.TogetherCardMustSucceed);
					}
					if (contextRequirement3.Requirement.SpecialLot != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetSpecialLot(contextRequirement3.Requirement.SpecialLot);
					}
					if (contextRequirement3.Requirement.Gender != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetGender(contextRequirement3.Requirement.Gender);
					}
					if (contextRequirement3.Requirement.CommunityBundle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetCommunityBundle(contextRequirement3.Requirement.CommunityBundle);
					}
					if (contextRequirement3.Requirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetStorytellerBool(contextRequirement3.Requirement.StorytellerBool);
					}
					if (contextRequirement3.Requirement.Level != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetLevel(contextRequirement3.Requirement.Level);
					}
					if (contextRequirement3.Requirement.DoNotUseForTargetting)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetDoNotUseForTargetting(contextRequirement3.Requirement.DoNotUseForTargetting);
					}
					if (contextRequirement3.Requirement.TownAutonomyRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetTownAutonomyRule(contextRequirement3.Requirement.TownAutonomyRule);
					}
					if (contextRequirement3.Requirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetTownAutonomyDestinationState(contextRequirement3.Requirement.TownAutonomyDestinationState);
					}
					if (contextRequirement3.Requirement.LotItemLayer != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetLotItemLayer(contextRequirement3.Requirement.LotItemLayer);
					}
					if (contextRequirement3.Requirement.FastTravelMethod != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetFastTravelMethod(contextRequirement3.Requirement.FastTravelMethod);
					}
					if (contextRequirement3.Requirement.ItemFinderRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetItemFinderRule(contextRequirement3.Requirement.ItemFinderRule);
					}
					if (contextRequirement3.Requirement.ItemSlotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetItemSlotType(contextRequirement3.Requirement.ItemSlotType);
					}
					if (contextRequirement3.Requirement.AllSlotMustBeAvailable)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetAllSlotMustBeAvailable(contextRequirement3.Requirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement3.Requirement.CharacterGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetCharacterGUID(contextRequirement3.Requirement.CharacterGUID);
					}
					if (contextRequirement3.Requirement.MustBeTrue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetMustBeTrue(contextRequirement3.Requirement.MustBeTrue);
					}
					if (contextRequirement3.Requirement.ItemSpawnerGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetItemSpawnerGroup(contextRequirement3.Requirement.ItemSpawnerGroup);
					}
					if (contextRequirement3.Requirement.FromCollection != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetFromCollection(contextRequirement3.Requirement.FromCollection);
					}
					if (contextRequirement3.Requirement.DistanceFromLot != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetDistanceFromLot(contextRequirement3.Requirement.DistanceFromLot);
					}
					if (contextRequirement3.Requirement.WithCurrentGroup)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetWithCurrentGroup(contextRequirement3.Requirement.WithCurrentGroup);
					}
					if (contextRequirement3.Requirement.WithAnyCharacter)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).Requirement.SetWithAnyCharacter(contextRequirement3.Requirement.WithAnyCharacter);
					}
				}
				if (contextRequirement3.IgnoringSelf)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetIgnoringSelf(contextRequirement3.IgnoringSelf);
				}
				if (contextRequirement3.OneSideOfPairMustBeInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetOneSideOfPairMustBeInHousehold(contextRequirement3.OneSideOfPairMustBeInHousehold);
				}
				if (contextRequirement3.RecentAction != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetRecentAction(contextRequirement3.RecentAction);
				}
				if (contextRequirement3.RecentActions != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RecentActions_SetArraySize(contextRequirement3.RecentActions.Length);
					for (int num7 = 0; num7 < contextRequirement3.RecentActions.Length; num7++)
					{
						UlongAndGuid ulongAndGuid8 = contextRequirement3.RecentActions[num7];
						ulong gUID12 = ulongAndGuid8.GUID;
						if (ulongAndGuid8.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RecentActions_GetArrayElement(num7, gUID12)
								.SetGUID(ulongAndGuid8.GUID);
						}
						if (ulongAndGuid8.Value != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RecentActions_GetArrayElement(num7, gUID12)
								.SetValue(ulongAndGuid8.Value);
						}
					}
				}
				if (contextRequirement3.RelationshipLabel != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetRelationshipLabel(contextRequirement3.RelationshipLabel);
				}
				if (contextRequirement3.RelationshipLabelUseEquivalences)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetRelationshipLabelUseEquivalences(contextRequirement3.RelationshipLabelUseEquivalences);
				}
				if (contextRequirement3.WithRelationshipLabel != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetWithRelationshipLabel(contextRequirement3.WithRelationshipLabel);
				}
				if (contextRequirement3.OtherCharacterMustBeInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetOtherCharacterMustBeInHousehold(contextRequirement3.OtherCharacterMustBeInHousehold);
				}
				if (contextRequirement3.OtherCharacterMustNotBeInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetOtherCharacterMustNotBeInHousehold(contextRequirement3.OtherCharacterMustNotBeInHousehold);
				}
				if (contextRequirement3.MustHaveAtLeastOneOfTheseLabels != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MustHaveAtLeastOneOfTheseLabels_SetArraySize(contextRequirement3.MustHaveAtLeastOneOfTheseLabels.Length);
					for (int num8 = 0; num8 < contextRequirement3.MustHaveAtLeastOneOfTheseLabels.Length; num8++)
					{
						UlongAndGuid ulongAndGuid9 = contextRequirement3.MustHaveAtLeastOneOfTheseLabels[num8];
						ulong gUID13 = ulongAndGuid9.GUID;
						if (ulongAndGuid9.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MustHaveAtLeastOneOfTheseLabels_GetArrayElement(num8, gUID13)
								.SetGUID(ulongAndGuid9.GUID);
						}
						if (ulongAndGuid9.Value != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MustHaveAtLeastOneOfTheseLabels_GetArrayElement(num8, gUID13)
								.SetValue(ulongAndGuid9.Value);
						}
					}
				}
				if (contextRequirement3.Skill != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetSkill(contextRequirement3.Skill);
				}
				if (contextRequirement3.ItemSkinType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetItemSkinType(contextRequirement3.ItemSkinType);
				}
				if (contextRequirement3.SkinSkillRequirementProperty != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetSkinSkillRequirementProperty(contextRequirement3.SkinSkillRequirementProperty);
				}
				if (contextRequirement3.InteractionSkin != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetInteractionSkin(contextRequirement3.InteractionSkin);
				}
				if (contextRequirement3.IgnoreKnowledgeSkills)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetIgnoreKnowledgeSkills(contextRequirement3.IgnoreKnowledgeSkills);
				}
				if (contextRequirement3.WithLevelRequirement)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetWithLevelRequirement(contextRequirement3.WithLevelRequirement);
				}
				if (contextRequirement3.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetSkillLevelingRequirementRule(contextRequirement3.SkillLevelingRequirementRule);
				}
				if (contextRequirement3.SkillLevelingRequirementValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetSkillLevelingRequirementValue(contextRequirement3.SkillLevelingRequirementValue);
				}
				if (contextRequirement3.Want != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetWant(contextRequirement3.Want);
				}
				if (contextRequirement3.Aura != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetAura(contextRequirement3.Aura);
				}
				if (contextRequirement3.Occupation != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetOccupation(contextRequirement3.Occupation);
				}
				if (contextRequirement3.OccupationType != SchoolJobTypes.Job)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetOccupationType(contextRequirement3.OccupationType);
				}
				if (contextRequirement3.OccupationUnlockable != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetOccupationUnlockable(contextRequirement3.OccupationUnlockable);
				}
				if (contextRequirement3.IsUnlockableFromPresentOccupation)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetIsUnlockableFromPresentOccupation(contextRequirement3.IsUnlockableFromPresentOccupation);
				}
				if (contextRequirement3.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetOccupationFrom(contextRequirement3.OccupationFrom);
				}
				if (contextRequirement3.MinLevel != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetMinLevel(contextRequirement3.MinLevel);
				}
				if (contextRequirement3.CompanyTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetCompanyTag(contextRequirement3.CompanyTag);
				}
				if (contextRequirement3.Company != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetCompany(contextRequirement3.Company);
				}
				if (contextRequirement3.Domain != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetDomain(contextRequirement3.Domain);
				}
				if (contextRequirement3.Interaction != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetInteraction(contextRequirement3.Interaction);
				}
				if (contextRequirement3.MultipleInteractions != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleInteractions_SetArraySize(contextRequirement3.MultipleInteractions.Length);
					for (int num9 = 0; num9 < contextRequirement3.MultipleInteractions.Length; num9++)
					{
						UlongAndGuid ulongAndGuid10 = contextRequirement3.MultipleInteractions[num9];
						ulong gUID14 = ulongAndGuid10.GUID;
						if (ulongAndGuid10.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleInteractions_GetArrayElement(num9, gUID14)
								.SetGUID(ulongAndGuid10.GUID);
						}
						if (ulongAndGuid10.Value != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).MultipleInteractions_GetArrayElement(num9, gUID14)
								.SetValue(ulongAndGuid10.Value);
						}
					}
				}
				if (contextRequirement3.InteractionGroup != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetInteractionGroup(contextRequirement3.InteractionGroup);
				}
				if (contextRequirement3.InteractionGroupToIgnore != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetInteractionGroupToIgnore(contextRequirement3.InteractionGroupToIgnore);
				}
				if (contextRequirement3.ItemState != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetItemState(contextRequirement3.ItemState);
				}
				if (contextRequirement3.PersonalityTrait != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetPersonalityTrait(contextRequirement3.PersonalityTrait);
				}
				if (contextRequirement3.OtherPersonalityTrait != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetOtherPersonalityTrait(contextRequirement3.OtherPersonalityTrait);
				}
				if (contextRequirement3.PersonalityTraitCategory != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetPersonalityTraitCategory(contextRequirement3.PersonalityTraitCategory);
				}
				if (contextRequirement3.LotType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetLotType(contextRequirement3.LotType);
				}
				if (contextRequirement3.IsLotTypeForbidden)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetIsLotTypeForbidden(contextRequirement3.IsLotTypeForbidden);
				}
				if (contextRequirement3.Need != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetNeed(contextRequirement3.Need);
				}
				if (contextRequirement3.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetRandomSeedType(contextRequirement3.RandomSeedType);
				}
				if (contextRequirement3.ValueFrom != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetValueFrom(contextRequirement3.ValueFrom);
				}
				if (contextRequirement3.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetNumberOfSkillsToHaveLeveled(contextRequirement3.NumberOfSkillsToHaveLeveled);
				}
				if (contextRequirement3.Emotion != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetEmotion(contextRequirement3.Emotion);
				}
				if (contextRequirement3.PositiveEmotion)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetPositiveEmotion(contextRequirement3.PositiveEmotion);
				}
				if (contextRequirement3.BrainLogicGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetBrainLogicGUID(contextRequirement3.BrainLogicGUID);
				}
				if (contextRequirement3.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetEmotionsInControl(contextRequirement3.EmotionsInControl);
				}
				if (contextRequirement3.StatusEffectsToIgnore != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).StatusEffectsToIgnore_SetArraySize(contextRequirement3.StatusEffectsToIgnore.Length);
					for (int num10 = 0; num10 < contextRequirement3.StatusEffectsToIgnore.Length; num10++)
					{
						UlongAndGuid ulongAndGuid11 = contextRequirement3.StatusEffectsToIgnore[num10];
						ulong gUID15 = ulongAndGuid11.GUID;
						if (ulongAndGuid11.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).StatusEffectsToIgnore_GetArrayElement(num10, gUID15)
								.SetGUID(ulongAndGuid11.GUID);
						}
						if (ulongAndGuid11.Value != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).StatusEffectsToIgnore_GetArrayElement(num10, gUID15)
								.SetValue(ulongAndGuid11.Value);
						}
					}
				}
				if (contextRequirement3.BodySlider != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetBodySlider(contextRequirement3.BodySlider);
				}
				if (contextRequirement3.TogetherCard != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetTogetherCard(contextRequirement3.TogetherCard);
				}
				if (contextRequirement3.TogetherCardCategory != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetTogetherCardCategory(contextRequirement3.TogetherCardCategory);
				}
				if (contextRequirement3.CheckLevelValue)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetCheckLevelValue(contextRequirement3.CheckLevelValue);
				}
				if (contextRequirement3.Rule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetRule(contextRequirement3.Rule);
				}
				if (contextRequirement3.Value != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetValue(contextRequirement3.Value);
				}
				if (contextRequirement3.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetNumberOfItemsRule(contextRequirement3.NumberOfItemsRule);
				}
				if (contextRequirement3.NumberOfItemsValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetNumberOfItemsValue(contextRequirement3.NumberOfItemsValue);
				}
				if (contextRequirement3.MinutesValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetMinutesValue(contextRequirement3.MinutesValue);
				}
				if (contextRequirement3.TimeOfDayMinimum != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetTimeOfDayMinimum(contextRequirement3.TimeOfDayMinimum);
				}
				if (contextRequirement3.TimeOfDayMaximum != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetTimeOfDayMaximum(contextRequirement3.TimeOfDayMaximum);
				}
				if (contextRequirement3.MemoryType != MemoryLogType.Action)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetMemoryType(contextRequirement3.MemoryType);
				}
				if (contextRequirement3.Interval != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetInterval(contextRequirement3.Interval);
				}
				if (contextRequirement3.CheckInside)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetCheckInside(contextRequirement3.CheckInside);
				}
				if (contextRequirement3.TargettingSpecificItemTag)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetTargettingSpecificItemTag(contextRequirement3.TargettingSpecificItemTag);
				}
				if (contextRequirement3.CatalogueItem != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetCatalogueItem(contextRequirement3.CatalogueItem);
				}
				if (contextRequirement3.CatalogueItemTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetCatalogueItemTag(contextRequirement3.CatalogueItemTag);
				}
				if (contextRequirement3.TargettingSpecificItemSkin)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetTargettingSpecificItemSkin(contextRequirement3.TargettingSpecificItemSkin);
				}
				if (contextRequirement3.ItemSkin != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetItemSkin(contextRequirement3.ItemSkin);
				}
				if (contextRequirement3.ItemSkins != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).ItemSkins_SetArraySize(contextRequirement3.ItemSkins.Length);
					for (int num11 = 0; num11 < contextRequirement3.ItemSkins.Length; num11++)
					{
						UlongAndGuid ulongAndGuid12 = contextRequirement3.ItemSkins[num11];
						ulong gUID16 = ulongAndGuid12.GUID;
						if (ulongAndGuid12.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).ItemSkins_GetArrayElement(num11, gUID16)
								.SetGUID(ulongAndGuid12.GUID);
						}
						if (ulongAndGuid12.Value != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).ItemSkins_GetArrayElement(num11, gUID16)
								.SetValue(ulongAndGuid12.Value);
						}
					}
				}
				if (contextRequirement3.TargettingSpecificItemSkinProperty)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetTargettingSpecificItemSkinProperty(contextRequirement3.TargettingSpecificItemSkinProperty);
				}
				if (contextRequirement3.SkinPropertyTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetSkinPropertyTag(contextRequirement3.SkinPropertyTag);
				}
				if (contextRequirement3.Price != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetPrice(contextRequirement3.Price);
				}
				if (contextRequirement3.Equipment != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetEquipment(contextRequirement3.Equipment);
				}
				if (contextRequirement3.EquipmentTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetEquipmentTag(contextRequirement3.EquipmentTag);
				}
				if (contextRequirement3.NewspaperArticle != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetNewspaperArticle(contextRequirement3.NewspaperArticle);
				}
				if (contextRequirement3.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetNumberOfIssuesSinceLastPublished(contextRequirement3.NumberOfIssuesSinceLastPublished);
				}
				if (contextRequirement3.TimePeriodSinceInMinutes != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetTimePeriodSinceInMinutes(contextRequirement3.TimePeriodSinceInMinutes);
				}
				if (contextRequirement3.OnlyCheckActiveOccupations)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetOnlyCheckActiveOccupations(contextRequirement3.OnlyCheckActiveOccupations);
				}
				if (contextRequirement3.WithOccupationRequirements != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_SetArraySize(contextRequirement3.WithOccupationRequirements.Length);
					for (int num12 = 0; num12 < contextRequirement3.WithOccupationRequirements.Length; num12++)
					{
						ContextRequirement contextRequirement5 = contextRequirement3.WithOccupationRequirements[num12];
						ulong gUID17 = contextRequirement5.GUID;
						if (contextRequirement5.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetGUID(contextRequirement5.GUID);
						}
						if (contextRequirement5.Type != ContextRequirementType.Undefined)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetType(contextRequirement5.Type);
						}
						if (contextRequirement5.IgnoringSelf)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetIgnoringSelf(contextRequirement5.IgnoringSelf);
						}
						if (contextRequirement5.OneSideOfPairMustBeInHousehold)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement5.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement5.RecentAction != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetRecentAction(contextRequirement5.RecentAction);
						}
						if (contextRequirement5.RelationshipLabel != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetRelationshipLabel(contextRequirement5.RelationshipLabel);
						}
						if (contextRequirement5.RelationshipLabelUseEquivalences)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetRelationshipLabelUseEquivalences(contextRequirement5.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement5.WithRelationshipLabel != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetWithRelationshipLabel(contextRequirement5.WithRelationshipLabel);
						}
						if (contextRequirement5.OtherCharacterMustBeInHousehold)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetOtherCharacterMustBeInHousehold(contextRequirement5.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement5.OtherCharacterMustNotBeInHousehold)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement5.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement5.Skill != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetSkill(contextRequirement5.Skill);
						}
						if (contextRequirement5.ItemSkinType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetItemSkinType(contextRequirement5.ItemSkinType);
						}
						if (contextRequirement5.SkinSkillRequirementProperty != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetSkinSkillRequirementProperty(contextRequirement5.SkinSkillRequirementProperty);
						}
						if (contextRequirement5.InteractionSkin != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetInteractionSkin(contextRequirement5.InteractionSkin);
						}
						if (contextRequirement5.IgnoreKnowledgeSkills)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetIgnoreKnowledgeSkills(contextRequirement5.IgnoreKnowledgeSkills);
						}
						if (contextRequirement5.WithLevelRequirement)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetWithLevelRequirement(contextRequirement5.WithLevelRequirement);
						}
						if (contextRequirement5.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetSkillLevelingRequirementRule(contextRequirement5.SkillLevelingRequirementRule);
						}
						if (contextRequirement5.SkillLevelingRequirementValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetSkillLevelingRequirementValue(contextRequirement5.SkillLevelingRequirementValue);
						}
						if (contextRequirement5.Want != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetWant(contextRequirement5.Want);
						}
						if (contextRequirement5.Aura != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetAura(contextRequirement5.Aura);
						}
						if (contextRequirement5.Occupation != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetOccupation(contextRequirement5.Occupation);
						}
						if (contextRequirement5.OccupationType != SchoolJobTypes.Job)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetOccupationType(contextRequirement5.OccupationType);
						}
						if (contextRequirement5.OccupationUnlockable != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetOccupationUnlockable(contextRequirement5.OccupationUnlockable);
						}
						if (contextRequirement5.IsUnlockableFromPresentOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetIsUnlockableFromPresentOccupation(contextRequirement5.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement5.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetOccupationFrom(contextRequirement5.OccupationFrom);
						}
						if (contextRequirement5.MinLevel != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetMinLevel(contextRequirement5.MinLevel);
						}
						if (contextRequirement5.CompanyTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetCompanyTag(contextRequirement5.CompanyTag);
						}
						if (contextRequirement5.Company != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetCompany(contextRequirement5.Company);
						}
						if (contextRequirement5.Domain != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetDomain(contextRequirement5.Domain);
						}
						if (contextRequirement5.Interaction != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetInteraction(contextRequirement5.Interaction);
						}
						if (contextRequirement5.InteractionGroup != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetInteractionGroup(contextRequirement5.InteractionGroup);
						}
						if (contextRequirement5.InteractionGroupToIgnore != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetInteractionGroupToIgnore(contextRequirement5.InteractionGroupToIgnore);
						}
						if (contextRequirement5.ItemState != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetItemState(contextRequirement5.ItemState);
						}
						if (contextRequirement5.PersonalityTrait != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetPersonalityTrait(contextRequirement5.PersonalityTrait);
						}
						if (contextRequirement5.OtherPersonalityTrait != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetOtherPersonalityTrait(contextRequirement5.OtherPersonalityTrait);
						}
						if (contextRequirement5.PersonalityTraitCategory != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetPersonalityTraitCategory(contextRequirement5.PersonalityTraitCategory);
						}
						if (contextRequirement5.LotType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetLotType(contextRequirement5.LotType);
						}
						if (contextRequirement5.IsLotTypeForbidden)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetIsLotTypeForbidden(contextRequirement5.IsLotTypeForbidden);
						}
						if (contextRequirement5.Need != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetNeed(contextRequirement5.Need);
						}
						if (contextRequirement5.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetRandomSeedType(contextRequirement5.RandomSeedType);
						}
						if (contextRequirement5.ValueFrom != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetValueFrom(contextRequirement5.ValueFrom);
						}
						if (contextRequirement5.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement5.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement5.Emotion != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetEmotion(contextRequirement5.Emotion);
						}
						if (contextRequirement5.PositiveEmotion)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetPositiveEmotion(contextRequirement5.PositiveEmotion);
						}
						if (contextRequirement5.BrainLogicGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetBrainLogicGUID(contextRequirement5.BrainLogicGUID);
						}
						if (contextRequirement5.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetEmotionsInControl(contextRequirement5.EmotionsInControl);
						}
						if (contextRequirement5.BodySlider != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetBodySlider(contextRequirement5.BodySlider);
						}
						if (contextRequirement5.TogetherCard != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetTogetherCard(contextRequirement5.TogetherCard);
						}
						if (contextRequirement5.TogetherCardCategory != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetTogetherCardCategory(contextRequirement5.TogetherCardCategory);
						}
						if (contextRequirement5.CheckLevelValue)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetCheckLevelValue(contextRequirement5.CheckLevelValue);
						}
						if (contextRequirement5.Rule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetRule(contextRequirement5.Rule);
						}
						if (contextRequirement5.Value != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetValue(contextRequirement5.Value);
						}
						if (contextRequirement5.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetNumberOfItemsRule(contextRequirement5.NumberOfItemsRule);
						}
						if (contextRequirement5.NumberOfItemsValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetNumberOfItemsValue(contextRequirement5.NumberOfItemsValue);
						}
						if (contextRequirement5.MinutesValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetMinutesValue(contextRequirement5.MinutesValue);
						}
						if (contextRequirement5.TimeOfDayMinimum != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetTimeOfDayMinimum(contextRequirement5.TimeOfDayMinimum);
						}
						if (contextRequirement5.TimeOfDayMaximum != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetTimeOfDayMaximum(contextRequirement5.TimeOfDayMaximum);
						}
						if (contextRequirement5.MemoryType != MemoryLogType.Action)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetMemoryType(contextRequirement5.MemoryType);
						}
						if (contextRequirement5.Interval != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetInterval(contextRequirement5.Interval);
						}
						if (contextRequirement5.CheckInside)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetCheckInside(contextRequirement5.CheckInside);
						}
						if (contextRequirement5.TargettingSpecificItemTag)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetTargettingSpecificItemTag(contextRequirement5.TargettingSpecificItemTag);
						}
						if (contextRequirement5.CatalogueItem != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetCatalogueItem(contextRequirement5.CatalogueItem);
						}
						if (contextRequirement5.CatalogueItemTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetCatalogueItemTag(contextRequirement5.CatalogueItemTag);
						}
						if (contextRequirement5.TargettingSpecificItemSkin)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetTargettingSpecificItemSkin(contextRequirement5.TargettingSpecificItemSkin);
						}
						if (contextRequirement5.ItemSkin != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetItemSkin(contextRequirement5.ItemSkin);
						}
						if (contextRequirement5.TargettingSpecificItemSkinProperty)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetTargettingSpecificItemSkinProperty(contextRequirement5.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement5.SkinPropertyTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetSkinPropertyTag(contextRequirement5.SkinPropertyTag);
						}
						if (contextRequirement5.Price != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetPrice(contextRequirement5.Price);
						}
						if (contextRequirement5.Equipment != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetEquipment(contextRequirement5.Equipment);
						}
						if (contextRequirement5.EquipmentTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetEquipmentTag(contextRequirement5.EquipmentTag);
						}
						if (contextRequirement5.NewspaperArticle != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetNewspaperArticle(contextRequirement5.NewspaperArticle);
						}
						if (contextRequirement5.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement5.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement5.TimePeriodSinceInMinutes != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetTimePeriodSinceInMinutes(contextRequirement5.TimePeriodSinceInMinutes);
						}
						if (contextRequirement5.OnlyCheckActiveOccupations)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetOnlyCheckActiveOccupations(contextRequirement5.OnlyCheckActiveOccupations);
						}
						if (contextRequirement5.KnownInformation != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetKnownInformation(contextRequirement5.KnownInformation);
						}
						if (contextRequirement5.Letter != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetLetter(contextRequirement5.Letter);
						}
						if (contextRequirement5.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetSocialActivityCharacterState(contextRequirement5.SocialActivityCharacterState);
						}
						if (contextRequirement5.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetSocialClusterCharacterStatus(contextRequirement5.SocialClusterCharacterStatus);
						}
						if (contextRequirement5.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetSocialClusterStatus(contextRequirement5.SocialClusterStatus);
						}
						if (contextRequirement5.Secret != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetSecret(contextRequirement5.Secret);
						}
						if (contextRequirement5.StatusEffect != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetStatusEffect(contextRequirement5.StatusEffect);
						}
						if (contextRequirement5.OutcomeType != OutcomeType.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetOutcomeType(contextRequirement5.OutcomeType);
						}
						if (contextRequirement5.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetItemTarget(contextRequirement5.ItemTarget);
						}
						if (contextRequirement5.Goal != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetGoal(contextRequirement5.Goal);
						}
						if (contextRequirement5.CheckForAnyCharacterInHousehold)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetCheckForAnyCharacterInHousehold(contextRequirement5.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement5.Score != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetScore(contextRequirement5.Score);
						}
						if (contextRequirement5.MaximumScoreValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetMaximumScoreValue(contextRequirement5.MaximumScoreValue);
						}
						if (contextRequirement5.CharacterRequirement != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetCharacterRequirement(contextRequirement5.CharacterRequirement);
						}
						if (contextRequirement5.ModelType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetModelType(contextRequirement5.ModelType);
						}
						if (contextRequirement5.LocatorTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetLocatorTag(contextRequirement5.LocatorTag);
						}
						if (contextRequirement5.LifeStage != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetLifeStage(contextRequirement5.LifeStage);
						}
						if (contextRequirement5.EmotionToIgnore != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetEmotionToIgnore(contextRequirement5.EmotionToIgnore);
						}
						if (contextRequirement5.Days != ScheduleDaysOfWeek.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetDays(contextRequirement5.Days);
						}
						if (contextRequirement5.SuccessRateBaseLevel != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetSuccessRateBaseLevel(contextRequirement5.SuccessRateBaseLevel);
						}
						if (contextRequirement5.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetCharacterConversationRole(contextRequirement5.CharacterConversationRole);
						}
						if (contextRequirement5.ConversationTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetConversationTag(contextRequirement5.ConversationTag);
						}
						if (contextRequirement5.CheckOnlyIdleCharacters)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetCheckOnlyIdleCharacters(contextRequirement5.CheckOnlyIdleCharacters);
						}
						if (contextRequirement5.MustBeDifferentActions)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetMustBeDifferentActions(contextRequirement5.MustBeDifferentActions);
						}
						if (contextRequirement5.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetMultipleRequirementConditionType(contextRequirement5.MultipleRequirementConditionType);
						}
						if (contextRequirement5.RandomValueMinIsDynamic)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetRandomValueMinIsDynamic(contextRequirement5.RandomValueMinIsDynamic);
						}
						if (contextRequirement5.RandomValueMaxIsDynamic)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetRandomValueMaxIsDynamic(contextRequirement5.RandomValueMaxIsDynamic);
						}
						if (contextRequirement5.RandomValueMin != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetRandomValueMin(contextRequirement5.RandomValueMin);
						}
						if (contextRequirement5.RandomValueMax != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetRandomValueMax(contextRequirement5.RandomValueMax);
						}
						if (contextRequirement5.RandomValueWeighted)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetRandomValueWeighted(contextRequirement5.RandomValueWeighted);
						}
						if (contextRequirement5.RoundToInt)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetRoundToInt(contextRequirement5.RoundToInt);
						}
						if (contextRequirement5.TogetherCardMustSucceed)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetTogetherCardMustSucceed(contextRequirement5.TogetherCardMustSucceed);
						}
						if (contextRequirement5.SpecialLot != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetSpecialLot(contextRequirement5.SpecialLot);
						}
						if (contextRequirement5.Gender != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetGender(contextRequirement5.Gender);
						}
						if (contextRequirement5.CommunityBundle != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetCommunityBundle(contextRequirement5.CommunityBundle);
						}
						if (contextRequirement5.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetStorytellerBool(contextRequirement5.StorytellerBool);
						}
						if (contextRequirement5.Level != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetLevel(contextRequirement5.Level);
						}
						if (contextRequirement5.DoNotUseForTargetting)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetDoNotUseForTargetting(contextRequirement5.DoNotUseForTargetting);
						}
						if (contextRequirement5.TownAutonomyRule != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetTownAutonomyRule(contextRequirement5.TownAutonomyRule);
						}
						if (contextRequirement5.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetTownAutonomyDestinationState(contextRequirement5.TownAutonomyDestinationState);
						}
						if (contextRequirement5.LotItemLayer != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetLotItemLayer(contextRequirement5.LotItemLayer);
						}
						if (contextRequirement5.FastTravelMethod != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetFastTravelMethod(contextRequirement5.FastTravelMethod);
						}
						if (contextRequirement5.ItemFinderRule != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetItemFinderRule(contextRequirement5.ItemFinderRule);
						}
						if (contextRequirement5.ItemSlotType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetItemSlotType(contextRequirement5.ItemSlotType);
						}
						if (contextRequirement5.AllSlotMustBeAvailable)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetAllSlotMustBeAvailable(contextRequirement5.AllSlotMustBeAvailable);
						}
						if (contextRequirement5.CharacterGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetCharacterGUID(contextRequirement5.CharacterGUID);
						}
						if (contextRequirement5.MustBeTrue)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetMustBeTrue(contextRequirement5.MustBeTrue);
						}
						if (contextRequirement5.ItemSpawnerGroup != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetItemSpawnerGroup(contextRequirement5.ItemSpawnerGroup);
						}
						if (contextRequirement5.FromCollection != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetFromCollection(contextRequirement5.FromCollection);
						}
						if (contextRequirement5.DistanceFromLot != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetDistanceFromLot(contextRequirement5.DistanceFromLot);
						}
						if (contextRequirement5.WithCurrentGroup)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetWithCurrentGroup(contextRequirement5.WithCurrentGroup);
						}
						if (contextRequirement5.WithAnyCharacter)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).WithOccupationRequirements_GetArrayElement(num12, gUID17)
								.SetWithAnyCharacter(contextRequirement5.WithAnyCharacter);
						}
					}
				}
				if (contextRequirement3.KnownInformation != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetKnownInformation(contextRequirement3.KnownInformation);
				}
				if (contextRequirement3.Letter != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetLetter(contextRequirement3.Letter);
				}
				if (contextRequirement3.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetSocialActivityCharacterState(contextRequirement3.SocialActivityCharacterState);
				}
				if (contextRequirement3.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetSocialClusterCharacterStatus(contextRequirement3.SocialClusterCharacterStatus);
				}
				if (contextRequirement3.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetSocialClusterStatus(contextRequirement3.SocialClusterStatus);
				}
				if (contextRequirement3.Secret != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetSecret(contextRequirement3.Secret);
				}
				if (contextRequirement3.StatusEffect != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetStatusEffect(contextRequirement3.StatusEffect);
				}
				if (contextRequirement3.OutcomeType != OutcomeType.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetOutcomeType(contextRequirement3.OutcomeType);
				}
				if (contextRequirement3.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetItemTarget(contextRequirement3.ItemTarget);
				}
				if (contextRequirement3.Goal != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetGoal(contextRequirement3.Goal);
				}
				if (contextRequirement3.CheckForAnyCharacterInHousehold)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetCheckForAnyCharacterInHousehold(contextRequirement3.CheckForAnyCharacterInHousehold);
				}
				if (contextRequirement3.Score != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetScore(contextRequirement3.Score);
				}
				if (contextRequirement3.MaximumScoreValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetMaximumScoreValue(contextRequirement3.MaximumScoreValue);
				}
				if (contextRequirement3.CharacterRequirement != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetCharacterRequirement(contextRequirement3.CharacterRequirement);
				}
				if (contextRequirement3.ModelType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetModelType(contextRequirement3.ModelType);
				}
				if (contextRequirement3.LocatorTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetLocatorTag(contextRequirement3.LocatorTag);
				}
				if (contextRequirement3.LifeStage != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetLifeStage(contextRequirement3.LifeStage);
				}
				if (contextRequirement3.EmotionToIgnore != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetEmotionToIgnore(contextRequirement3.EmotionToIgnore);
				}
				if (contextRequirement3.Days != ScheduleDaysOfWeek.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetDays(contextRequirement3.Days);
				}
				if (contextRequirement3.SuccessRateBaseLevel != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetSuccessRateBaseLevel(contextRequirement3.SuccessRateBaseLevel);
				}
				if (contextRequirement3.SuccessRateModifiers != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SuccessRateModifiers_SetArraySize(contextRequirement3.SuccessRateModifiers.Length);
					for (int num13 = 0; num13 < contextRequirement3.SuccessRateModifiers.Length; num13++)
					{
						UlongAndGuid ulongAndGuid13 = contextRequirement3.SuccessRateModifiers[num13];
						ulong gUID18 = ulongAndGuid13.GUID;
						if (ulongAndGuid13.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SuccessRateModifiers_GetArrayElement(num13, gUID18)
								.SetGUID(ulongAndGuid13.GUID);
						}
						if (ulongAndGuid13.Value != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SuccessRateModifiers_GetArrayElement(num13, gUID18)
								.SetValue(ulongAndGuid13.Value);
						}
					}
				}
				if (contextRequirement3.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetCharacterConversationRole(contextRequirement3.CharacterConversationRole);
				}
				if (contextRequirement3.ConversationTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetConversationTag(contextRequirement3.ConversationTag);
				}
				if (contextRequirement3.CheckOnlyIdleCharacters)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetCheckOnlyIdleCharacters(contextRequirement3.CheckOnlyIdleCharacters);
				}
				if (contextRequirement3.MustBeDifferentActions)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetMustBeDifferentActions(contextRequirement3.MustBeDifferentActions);
				}
				if (contextRequirement3.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetMultipleRequirementConditionType(contextRequirement3.MultipleRequirementConditionType);
				}
				if (contextRequirement3.RandomValueMinIsDynamic)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetRandomValueMinIsDynamic(contextRequirement3.RandomValueMinIsDynamic);
				}
				if (contextRequirement3.RandomValueMaxIsDynamic)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetRandomValueMaxIsDynamic(contextRequirement3.RandomValueMaxIsDynamic);
				}
				if (contextRequirement3.RandomValueMin != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetRandomValueMin(contextRequirement3.RandomValueMin);
				}
				if (contextRequirement3.RandomValueMax != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetRandomValueMax(contextRequirement3.RandomValueMax);
				}
				if (contextRequirement3.RandomValueMinDynamicRequirement != null)
				{
					if (contextRequirement3.RandomValueMinDynamicRequirement.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetGUID(contextRequirement3.RandomValueMinDynamicRequirement.GUID);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetType(contextRequirement3.RandomValueMinDynamicRequirement.Type);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.IgnoringSelf)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetIgnoringSelf(contextRequirement3.RandomValueMinDynamicRequirement.IgnoringSelf);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetOneSideOfPairMustBeInHousehold(contextRequirement3.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.RecentAction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetRecentAction(contextRequirement3.RandomValueMinDynamicRequirement.RecentAction);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.RelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetRelationshipLabel(contextRequirement3.RandomValueMinDynamicRequirement.RelationshipLabel);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetRelationshipLabelUseEquivalences(contextRequirement3.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.WithRelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetWithRelationshipLabel(contextRequirement3.RandomValueMinDynamicRequirement.WithRelationshipLabel);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetOtherCharacterMustBeInHousehold(contextRequirement3.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement3.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Skill != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetSkill(contextRequirement3.RandomValueMinDynamicRequirement.Skill);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.ItemSkinType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetItemSkinType(contextRequirement3.RandomValueMinDynamicRequirement.ItemSkinType);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetSkinSkillRequirementProperty(contextRequirement3.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.InteractionSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetInteractionSkin(contextRequirement3.RandomValueMinDynamicRequirement.InteractionSkin);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetIgnoreKnowledgeSkills(contextRequirement3.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.WithLevelRequirement)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetWithLevelRequirement(contextRequirement3.RandomValueMinDynamicRequirement.WithLevelRequirement);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetSkillLevelingRequirementRule(contextRequirement3.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetSkillLevelingRequirementValue(contextRequirement3.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Want != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetWant(contextRequirement3.RandomValueMinDynamicRequirement.Want);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Aura != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetAura(contextRequirement3.RandomValueMinDynamicRequirement.Aura);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Occupation != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetOccupation(contextRequirement3.RandomValueMinDynamicRequirement.Occupation);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetOccupationType(contextRequirement3.RandomValueMinDynamicRequirement.OccupationType);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.OccupationUnlockable != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetOccupationUnlockable(contextRequirement3.RandomValueMinDynamicRequirement.OccupationUnlockable);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetIsUnlockableFromPresentOccupation(contextRequirement3.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetOccupationFrom(contextRequirement3.RandomValueMinDynamicRequirement.OccupationFrom);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.MinLevel != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetMinLevel(contextRequirement3.RandomValueMinDynamicRequirement.MinLevel);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.CompanyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetCompanyTag(contextRequirement3.RandomValueMinDynamicRequirement.CompanyTag);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Company != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetCompany(contextRequirement3.RandomValueMinDynamicRequirement.Company);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Domain != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetDomain(contextRequirement3.RandomValueMinDynamicRequirement.Domain);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Interaction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetInteraction(contextRequirement3.RandomValueMinDynamicRequirement.Interaction);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.InteractionGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetInteractionGroup(contextRequirement3.RandomValueMinDynamicRequirement.InteractionGroup);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetInteractionGroupToIgnore(contextRequirement3.RandomValueMinDynamicRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.ItemState != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetItemState(contextRequirement3.RandomValueMinDynamicRequirement.ItemState);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.PersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetPersonalityTrait(contextRequirement3.RandomValueMinDynamicRequirement.PersonalityTrait);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetOtherPersonalityTrait(contextRequirement3.RandomValueMinDynamicRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetPersonalityTraitCategory(contextRequirement3.RandomValueMinDynamicRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.LotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetLotType(contextRequirement3.RandomValueMinDynamicRequirement.LotType);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.IsLotTypeForbidden)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetIsLotTypeForbidden(contextRequirement3.RandomValueMinDynamicRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Need != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetNeed(contextRequirement3.RandomValueMinDynamicRequirement.Need);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetRandomSeedType(contextRequirement3.RandomValueMinDynamicRequirement.RandomSeedType);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.ValueFrom != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetValueFrom(contextRequirement3.RandomValueMinDynamicRequirement.ValueFrom);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetNumberOfSkillsToHaveLeveled(contextRequirement3.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Emotion != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetEmotion(contextRequirement3.RandomValueMinDynamicRequirement.Emotion);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.PositiveEmotion)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetPositiveEmotion(contextRequirement3.RandomValueMinDynamicRequirement.PositiveEmotion);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.BrainLogicGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetBrainLogicGUID(contextRequirement3.RandomValueMinDynamicRequirement.BrainLogicGUID);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetEmotionsInControl(contextRequirement3.RandomValueMinDynamicRequirement.EmotionsInControl);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.BodySlider != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetBodySlider(contextRequirement3.RandomValueMinDynamicRequirement.BodySlider);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.TogetherCard != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetTogetherCard(contextRequirement3.RandomValueMinDynamicRequirement.TogetherCard);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.TogetherCardCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetTogetherCardCategory(contextRequirement3.RandomValueMinDynamicRequirement.TogetherCardCategory);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.CheckLevelValue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetCheckLevelValue(contextRequirement3.RandomValueMinDynamicRequirement.CheckLevelValue);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetRule(contextRequirement3.RandomValueMinDynamicRequirement.Rule);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Value != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetValue(contextRequirement3.RandomValueMinDynamicRequirement.Value);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetNumberOfItemsRule(contextRequirement3.RandomValueMinDynamicRequirement.NumberOfItemsRule);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.NumberOfItemsValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetNumberOfItemsValue(contextRequirement3.RandomValueMinDynamicRequirement.NumberOfItemsValue);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.MinutesValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetMinutesValue(contextRequirement3.RandomValueMinDynamicRequirement.MinutesValue);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetTimeOfDayMinimum(contextRequirement3.RandomValueMinDynamicRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetTimeOfDayMaximum(contextRequirement3.RandomValueMinDynamicRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetMemoryType(contextRequirement3.RandomValueMinDynamicRequirement.MemoryType);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Interval != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetInterval(contextRequirement3.RandomValueMinDynamicRequirement.Interval);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.CheckInside)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetCheckInside(contextRequirement3.RandomValueMinDynamicRequirement.CheckInside);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.TargettingSpecificItemTag)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetTargettingSpecificItemTag(contextRequirement3.RandomValueMinDynamicRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.CatalogueItem != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetCatalogueItem(contextRequirement3.RandomValueMinDynamicRequirement.CatalogueItem);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.CatalogueItemTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetCatalogueItemTag(contextRequirement3.RandomValueMinDynamicRequirement.CatalogueItemTag);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkin(contextRequirement3.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.ItemSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetItemSkin(contextRequirement3.RandomValueMinDynamicRequirement.ItemSkin);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkinProperty(contextRequirement3.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.SkinPropertyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetSkinPropertyTag(contextRequirement3.RandomValueMinDynamicRequirement.SkinPropertyTag);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Price != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetPrice(contextRequirement3.RandomValueMinDynamicRequirement.Price);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Equipment != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetEquipment(contextRequirement3.RandomValueMinDynamicRequirement.Equipment);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.EquipmentTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetEquipmentTag(contextRequirement3.RandomValueMinDynamicRequirement.EquipmentTag);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.NewspaperArticle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetNewspaperArticle(contextRequirement3.RandomValueMinDynamicRequirement.NewspaperArticle);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetNumberOfIssuesSinceLastPublished(contextRequirement3.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetTimePeriodSinceInMinutes(contextRequirement3.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetOnlyCheckActiveOccupations(contextRequirement3.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.KnownInformation != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetKnownInformation(contextRequirement3.RandomValueMinDynamicRequirement.KnownInformation);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Letter != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetLetter(contextRequirement3.RandomValueMinDynamicRequirement.Letter);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetSocialActivityCharacterState(contextRequirement3.RandomValueMinDynamicRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetSocialClusterCharacterStatus(contextRequirement3.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetSocialClusterStatus(contextRequirement3.RandomValueMinDynamicRequirement.SocialClusterStatus);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Secret != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetSecret(contextRequirement3.RandomValueMinDynamicRequirement.Secret);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.StatusEffect != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetStatusEffect(contextRequirement3.RandomValueMinDynamicRequirement.StatusEffect);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetOutcomeType(contextRequirement3.RandomValueMinDynamicRequirement.OutcomeType);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetItemTarget(contextRequirement3.RandomValueMinDynamicRequirement.ItemTarget);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Goal != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetGoal(contextRequirement3.RandomValueMinDynamicRequirement.Goal);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetCheckForAnyCharacterInHousehold(contextRequirement3.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Score != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetScore(contextRequirement3.RandomValueMinDynamicRequirement.Score);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.MaximumScoreValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetMaximumScoreValue(contextRequirement3.RandomValueMinDynamicRequirement.MaximumScoreValue);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.CharacterRequirement != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetCharacterRequirement(contextRequirement3.RandomValueMinDynamicRequirement.CharacterRequirement);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.ModelType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetModelType(contextRequirement3.RandomValueMinDynamicRequirement.ModelType);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.LocatorTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetLocatorTag(contextRequirement3.RandomValueMinDynamicRequirement.LocatorTag);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.LifeStage != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetLifeStage(contextRequirement3.RandomValueMinDynamicRequirement.LifeStage);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.EmotionToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetEmotionToIgnore(contextRequirement3.RandomValueMinDynamicRequirement.EmotionToIgnore);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetDays(contextRequirement3.RandomValueMinDynamicRequirement.Days);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetSuccessRateBaseLevel(contextRequirement3.RandomValueMinDynamicRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetCharacterConversationRole(contextRequirement3.RandomValueMinDynamicRequirement.CharacterConversationRole);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.ConversationTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetConversationTag(contextRequirement3.RandomValueMinDynamicRequirement.ConversationTag);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetCheckOnlyIdleCharacters(contextRequirement3.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.MustBeDifferentActions)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetMustBeDifferentActions(contextRequirement3.RandomValueMinDynamicRequirement.MustBeDifferentActions);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetMultipleRequirementConditionType(contextRequirement3.RandomValueMinDynamicRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetRandomValueMinIsDynamic(contextRequirement3.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetRandomValueMaxIsDynamic(contextRequirement3.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.RandomValueMin != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetRandomValueMin(contextRequirement3.RandomValueMinDynamicRequirement.RandomValueMin);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.RandomValueMax != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetRandomValueMax(contextRequirement3.RandomValueMinDynamicRequirement.RandomValueMax);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.RandomValueWeighted)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetRandomValueWeighted(contextRequirement3.RandomValueMinDynamicRequirement.RandomValueWeighted);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.RoundToInt)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetRoundToInt(contextRequirement3.RandomValueMinDynamicRequirement.RoundToInt);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.TogetherCardMustSucceed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetTogetherCardMustSucceed(contextRequirement3.RandomValueMinDynamicRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.SpecialLot != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetSpecialLot(contextRequirement3.RandomValueMinDynamicRequirement.SpecialLot);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Gender != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetGender(contextRequirement3.RandomValueMinDynamicRequirement.Gender);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.CommunityBundle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetCommunityBundle(contextRequirement3.RandomValueMinDynamicRequirement.CommunityBundle);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetStorytellerBool(contextRequirement3.RandomValueMinDynamicRequirement.StorytellerBool);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.Level != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetLevel(contextRequirement3.RandomValueMinDynamicRequirement.Level);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.DoNotUseForTargetting)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetDoNotUseForTargetting(contextRequirement3.RandomValueMinDynamicRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.TownAutonomyRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetTownAutonomyRule(contextRequirement3.RandomValueMinDynamicRequirement.TownAutonomyRule);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetTownAutonomyDestinationState(contextRequirement3.RandomValueMinDynamicRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.LotItemLayer != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetLotItemLayer(contextRequirement3.RandomValueMinDynamicRequirement.LotItemLayer);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.FastTravelMethod != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetFastTravelMethod(contextRequirement3.RandomValueMinDynamicRequirement.FastTravelMethod);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.ItemFinderRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetItemFinderRule(contextRequirement3.RandomValueMinDynamicRequirement.ItemFinderRule);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.ItemSlotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetItemSlotType(contextRequirement3.RandomValueMinDynamicRequirement.ItemSlotType);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetAllSlotMustBeAvailable(contextRequirement3.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.CharacterGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetCharacterGUID(contextRequirement3.RandomValueMinDynamicRequirement.CharacterGUID);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.MustBeTrue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetMustBeTrue(contextRequirement3.RandomValueMinDynamicRequirement.MustBeTrue);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetItemSpawnerGroup(contextRequirement3.RandomValueMinDynamicRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.FromCollection != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetFromCollection(contextRequirement3.RandomValueMinDynamicRequirement.FromCollection);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.DistanceFromLot != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetDistanceFromLot(contextRequirement3.RandomValueMinDynamicRequirement.DistanceFromLot);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.WithCurrentGroup)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetWithCurrentGroup(contextRequirement3.RandomValueMinDynamicRequirement.WithCurrentGroup);
					}
					if (contextRequirement3.RandomValueMinDynamicRequirement.WithAnyCharacter)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMinDynamicRequirement.SetWithAnyCharacter(contextRequirement3.RandomValueMinDynamicRequirement.WithAnyCharacter);
					}
				}
				if (contextRequirement3.RandomValueMaxDynamicRequirement != null)
				{
					if (contextRequirement3.RandomValueMaxDynamicRequirement.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetGUID(contextRequirement3.RandomValueMaxDynamicRequirement.GUID);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetType(contextRequirement3.RandomValueMaxDynamicRequirement.Type);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.IgnoringSelf)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetIgnoringSelf(contextRequirement3.RandomValueMaxDynamicRequirement.IgnoringSelf);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetOneSideOfPairMustBeInHousehold(contextRequirement3.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.RecentAction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetRecentAction(contextRequirement3.RandomValueMaxDynamicRequirement.RecentAction);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.RelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetRelationshipLabel(contextRequirement3.RandomValueMaxDynamicRequirement.RelationshipLabel);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetRelationshipLabelUseEquivalences(contextRequirement3.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.WithRelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetWithRelationshipLabel(contextRequirement3.RandomValueMaxDynamicRequirement.WithRelationshipLabel);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetOtherCharacterMustBeInHousehold(contextRequirement3.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement3.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Skill != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetSkill(contextRequirement3.RandomValueMaxDynamicRequirement.Skill);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.ItemSkinType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetItemSkinType(contextRequirement3.RandomValueMaxDynamicRequirement.ItemSkinType);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetSkinSkillRequirementProperty(contextRequirement3.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.InteractionSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetInteractionSkin(contextRequirement3.RandomValueMaxDynamicRequirement.InteractionSkin);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetIgnoreKnowledgeSkills(contextRequirement3.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.WithLevelRequirement)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetWithLevelRequirement(contextRequirement3.RandomValueMaxDynamicRequirement.WithLevelRequirement);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementRule(contextRequirement3.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementValue(contextRequirement3.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Want != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetWant(contextRequirement3.RandomValueMaxDynamicRequirement.Want);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Aura != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetAura(contextRequirement3.RandomValueMaxDynamicRequirement.Aura);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Occupation != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetOccupation(contextRequirement3.RandomValueMaxDynamicRequirement.Occupation);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetOccupationType(contextRequirement3.RandomValueMaxDynamicRequirement.OccupationType);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.OccupationUnlockable != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetOccupationUnlockable(contextRequirement3.RandomValueMaxDynamicRequirement.OccupationUnlockable);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetIsUnlockableFromPresentOccupation(contextRequirement3.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetOccupationFrom(contextRequirement3.RandomValueMaxDynamicRequirement.OccupationFrom);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.MinLevel != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetMinLevel(contextRequirement3.RandomValueMaxDynamicRequirement.MinLevel);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.CompanyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetCompanyTag(contextRequirement3.RandomValueMaxDynamicRequirement.CompanyTag);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Company != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetCompany(contextRequirement3.RandomValueMaxDynamicRequirement.Company);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Domain != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetDomain(contextRequirement3.RandomValueMaxDynamicRequirement.Domain);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Interaction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetInteraction(contextRequirement3.RandomValueMaxDynamicRequirement.Interaction);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.InteractionGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetInteractionGroup(contextRequirement3.RandomValueMaxDynamicRequirement.InteractionGroup);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetInteractionGroupToIgnore(contextRequirement3.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.ItemState != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetItemState(contextRequirement3.RandomValueMaxDynamicRequirement.ItemState);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.PersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetPersonalityTrait(contextRequirement3.RandomValueMaxDynamicRequirement.PersonalityTrait);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetOtherPersonalityTrait(contextRequirement3.RandomValueMaxDynamicRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetPersonalityTraitCategory(contextRequirement3.RandomValueMaxDynamicRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.LotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetLotType(contextRequirement3.RandomValueMaxDynamicRequirement.LotType);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.IsLotTypeForbidden)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetIsLotTypeForbidden(contextRequirement3.RandomValueMaxDynamicRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Need != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetNeed(contextRequirement3.RandomValueMaxDynamicRequirement.Need);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetRandomSeedType(contextRequirement3.RandomValueMaxDynamicRequirement.RandomSeedType);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.ValueFrom != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetValueFrom(contextRequirement3.RandomValueMaxDynamicRequirement.ValueFrom);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetNumberOfSkillsToHaveLeveled(contextRequirement3.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Emotion != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetEmotion(contextRequirement3.RandomValueMaxDynamicRequirement.Emotion);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.PositiveEmotion)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetPositiveEmotion(contextRequirement3.RandomValueMaxDynamicRequirement.PositiveEmotion);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.BrainLogicGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetBrainLogicGUID(contextRequirement3.RandomValueMaxDynamicRequirement.BrainLogicGUID);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetEmotionsInControl(contextRequirement3.RandomValueMaxDynamicRequirement.EmotionsInControl);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.BodySlider != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetBodySlider(contextRequirement3.RandomValueMaxDynamicRequirement.BodySlider);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.TogetherCard != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetTogetherCard(contextRequirement3.RandomValueMaxDynamicRequirement.TogetherCard);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.TogetherCardCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetTogetherCardCategory(contextRequirement3.RandomValueMaxDynamicRequirement.TogetherCardCategory);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.CheckLevelValue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetCheckLevelValue(contextRequirement3.RandomValueMaxDynamicRequirement.CheckLevelValue);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetRule(contextRequirement3.RandomValueMaxDynamicRequirement.Rule);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Value != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetValue(contextRequirement3.RandomValueMaxDynamicRequirement.Value);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetNumberOfItemsRule(contextRequirement3.RandomValueMaxDynamicRequirement.NumberOfItemsRule);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.NumberOfItemsValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetNumberOfItemsValue(contextRequirement3.RandomValueMaxDynamicRequirement.NumberOfItemsValue);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.MinutesValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetMinutesValue(contextRequirement3.RandomValueMaxDynamicRequirement.MinutesValue);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetTimeOfDayMinimum(contextRequirement3.RandomValueMaxDynamicRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetTimeOfDayMaximum(contextRequirement3.RandomValueMaxDynamicRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetMemoryType(contextRequirement3.RandomValueMaxDynamicRequirement.MemoryType);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Interval != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetInterval(contextRequirement3.RandomValueMaxDynamicRequirement.Interval);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.CheckInside)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetCheckInside(contextRequirement3.RandomValueMaxDynamicRequirement.CheckInside);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemTag(contextRequirement3.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.CatalogueItem != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetCatalogueItem(contextRequirement3.RandomValueMaxDynamicRequirement.CatalogueItem);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.CatalogueItemTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetCatalogueItemTag(contextRequirement3.RandomValueMaxDynamicRequirement.CatalogueItemTag);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkin(contextRequirement3.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.ItemSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetItemSkin(contextRequirement3.RandomValueMaxDynamicRequirement.ItemSkin);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkinProperty(contextRequirement3.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.SkinPropertyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetSkinPropertyTag(contextRequirement3.RandomValueMaxDynamicRequirement.SkinPropertyTag);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Price != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetPrice(contextRequirement3.RandomValueMaxDynamicRequirement.Price);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Equipment != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetEquipment(contextRequirement3.RandomValueMaxDynamicRequirement.Equipment);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.EquipmentTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetEquipmentTag(contextRequirement3.RandomValueMaxDynamicRequirement.EquipmentTag);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.NewspaperArticle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetNewspaperArticle(contextRequirement3.RandomValueMaxDynamicRequirement.NewspaperArticle);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetNumberOfIssuesSinceLastPublished(contextRequirement3.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetTimePeriodSinceInMinutes(contextRequirement3.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetOnlyCheckActiveOccupations(contextRequirement3.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.KnownInformation != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetKnownInformation(contextRequirement3.RandomValueMaxDynamicRequirement.KnownInformation);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Letter != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetLetter(contextRequirement3.RandomValueMaxDynamicRequirement.Letter);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetSocialActivityCharacterState(contextRequirement3.RandomValueMaxDynamicRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetSocialClusterCharacterStatus(contextRequirement3.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetSocialClusterStatus(contextRequirement3.RandomValueMaxDynamicRequirement.SocialClusterStatus);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Secret != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetSecret(contextRequirement3.RandomValueMaxDynamicRequirement.Secret);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.StatusEffect != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetStatusEffect(contextRequirement3.RandomValueMaxDynamicRequirement.StatusEffect);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetOutcomeType(contextRequirement3.RandomValueMaxDynamicRequirement.OutcomeType);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetItemTarget(contextRequirement3.RandomValueMaxDynamicRequirement.ItemTarget);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Goal != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetGoal(contextRequirement3.RandomValueMaxDynamicRequirement.Goal);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetCheckForAnyCharacterInHousehold(contextRequirement3.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Score != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetScore(contextRequirement3.RandomValueMaxDynamicRequirement.Score);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.MaximumScoreValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetMaximumScoreValue(contextRequirement3.RandomValueMaxDynamicRequirement.MaximumScoreValue);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.CharacterRequirement != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetCharacterRequirement(contextRequirement3.RandomValueMaxDynamicRequirement.CharacterRequirement);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.ModelType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetModelType(contextRequirement3.RandomValueMaxDynamicRequirement.ModelType);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.LocatorTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetLocatorTag(contextRequirement3.RandomValueMaxDynamicRequirement.LocatorTag);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.LifeStage != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetLifeStage(contextRequirement3.RandomValueMaxDynamicRequirement.LifeStage);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.EmotionToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetEmotionToIgnore(contextRequirement3.RandomValueMaxDynamicRequirement.EmotionToIgnore);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetDays(contextRequirement3.RandomValueMaxDynamicRequirement.Days);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetSuccessRateBaseLevel(contextRequirement3.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetCharacterConversationRole(contextRequirement3.RandomValueMaxDynamicRequirement.CharacterConversationRole);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.ConversationTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetConversationTag(contextRequirement3.RandomValueMaxDynamicRequirement.ConversationTag);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetCheckOnlyIdleCharacters(contextRequirement3.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.MustBeDifferentActions)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetMustBeDifferentActions(contextRequirement3.RandomValueMaxDynamicRequirement.MustBeDifferentActions);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetMultipleRequirementConditionType(contextRequirement3.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetRandomValueMinIsDynamic(contextRequirement3.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetRandomValueMaxIsDynamic(contextRequirement3.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.RandomValueMin != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetRandomValueMin(contextRequirement3.RandomValueMaxDynamicRequirement.RandomValueMin);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.RandomValueMax != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetRandomValueMax(contextRequirement3.RandomValueMaxDynamicRequirement.RandomValueMax);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.RandomValueWeighted)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetRandomValueWeighted(contextRequirement3.RandomValueMaxDynamicRequirement.RandomValueWeighted);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.RoundToInt)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetRoundToInt(contextRequirement3.RandomValueMaxDynamicRequirement.RoundToInt);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetTogetherCardMustSucceed(contextRequirement3.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.SpecialLot != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetSpecialLot(contextRequirement3.RandomValueMaxDynamicRequirement.SpecialLot);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Gender != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetGender(contextRequirement3.RandomValueMaxDynamicRequirement.Gender);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.CommunityBundle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetCommunityBundle(contextRequirement3.RandomValueMaxDynamicRequirement.CommunityBundle);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetStorytellerBool(contextRequirement3.RandomValueMaxDynamicRequirement.StorytellerBool);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.Level != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetLevel(contextRequirement3.RandomValueMaxDynamicRequirement.Level);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.DoNotUseForTargetting)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetDoNotUseForTargetting(contextRequirement3.RandomValueMaxDynamicRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.TownAutonomyRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetTownAutonomyRule(contextRequirement3.RandomValueMaxDynamicRequirement.TownAutonomyRule);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetTownAutonomyDestinationState(contextRequirement3.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.LotItemLayer != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetLotItemLayer(contextRequirement3.RandomValueMaxDynamicRequirement.LotItemLayer);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.FastTravelMethod != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetFastTravelMethod(contextRequirement3.RandomValueMaxDynamicRequirement.FastTravelMethod);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.ItemFinderRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetItemFinderRule(contextRequirement3.RandomValueMaxDynamicRequirement.ItemFinderRule);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.ItemSlotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetItemSlotType(contextRequirement3.RandomValueMaxDynamicRequirement.ItemSlotType);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetAllSlotMustBeAvailable(contextRequirement3.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.CharacterGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetCharacterGUID(contextRequirement3.RandomValueMaxDynamicRequirement.CharacterGUID);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.MustBeTrue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetMustBeTrue(contextRequirement3.RandomValueMaxDynamicRequirement.MustBeTrue);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetItemSpawnerGroup(contextRequirement3.RandomValueMaxDynamicRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.FromCollection != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetFromCollection(contextRequirement3.RandomValueMaxDynamicRequirement.FromCollection);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.DistanceFromLot != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetDistanceFromLot(contextRequirement3.RandomValueMaxDynamicRequirement.DistanceFromLot);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.WithCurrentGroup)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetWithCurrentGroup(contextRequirement3.RandomValueMaxDynamicRequirement.WithCurrentGroup);
					}
					if (contextRequirement3.RandomValueMaxDynamicRequirement.WithAnyCharacter)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).RandomValueMaxDynamicRequirement.SetWithAnyCharacter(contextRequirement3.RandomValueMaxDynamicRequirement.WithAnyCharacter);
					}
				}
				if (contextRequirement3.RandomValueWeighted)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetRandomValueWeighted(contextRequirement3.RandomValueWeighted);
				}
				if (contextRequirement3.RoundToInt)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetRoundToInt(contextRequirement3.RoundToInt);
				}
				if (contextRequirement3.TogetherCardMustSucceed)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetTogetherCardMustSucceed(contextRequirement3.TogetherCardMustSucceed);
				}
				if (contextRequirement3.SpecialLot != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetSpecialLot(contextRequirement3.SpecialLot);
				}
				if (contextRequirement3.Gender != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetGender(contextRequirement3.Gender);
				}
				if (contextRequirement3.AutonomyTags != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).AutonomyTags_SetArraySize(contextRequirement3.AutonomyTags.Length);
					for (int num14 = 0; num14 < contextRequirement3.AutonomyTags.Length; num14++)
					{
						UlongAndGuid ulongAndGuid14 = contextRequirement3.AutonomyTags[num14];
						ulong gUID19 = ulongAndGuid14.GUID;
						if (ulongAndGuid14.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).AutonomyTags_GetArrayElement(num14, gUID19)
								.SetGUID(ulongAndGuid14.GUID);
						}
						if (ulongAndGuid14.Value != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).AutonomyTags_GetArrayElement(num14, gUID19)
								.SetValue(ulongAndGuid14.Value);
						}
					}
				}
				if (contextRequirement3.CommunityBundle != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetCommunityBundle(contextRequirement3.CommunityBundle);
				}
				if (contextRequirement3.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetStorytellerBool(contextRequirement3.StorytellerBool);
				}
				if (contextRequirement3.Level != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetLevel(contextRequirement3.Level);
				}
				if (contextRequirement3.DoNotUseForTargetting)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetDoNotUseForTargetting(contextRequirement3.DoNotUseForTargetting);
				}
				if (contextRequirement3.TownAutonomyRule != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetTownAutonomyRule(contextRequirement3.TownAutonomyRule);
				}
				if (contextRequirement3.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetTownAutonomyDestinationState(contextRequirement3.TownAutonomyDestinationState);
				}
				if (contextRequirement3.LotItemLayer != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetLotItemLayer(contextRequirement3.LotItemLayer);
				}
				if (contextRequirement3.FastTravelMethod != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetFastTravelMethod(contextRequirement3.FastTravelMethod);
				}
				if (contextRequirement3.ItemFinderRule != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetItemFinderRule(contextRequirement3.ItemFinderRule);
				}
				if (contextRequirement3.ItemSlotType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetItemSlotType(contextRequirement3.ItemSlotType);
				}
				if (contextRequirement3.AllSlotMustBeAvailable)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetAllSlotMustBeAvailable(contextRequirement3.AllSlotMustBeAvailable);
				}
				if (contextRequirement3.CharacterGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetCharacterGUID(contextRequirement3.CharacterGUID);
				}
				if (contextRequirement3.MustBeTrue)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetMustBeTrue(contextRequirement3.MustBeTrue);
				}
				if (contextRequirement3.ItemSpawnerGroup != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetItemSpawnerGroup(contextRequirement3.ItemSpawnerGroup);
				}
				if (contextRequirement3.FromCollection != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetFromCollection(contextRequirement3.FromCollection);
				}
				if (contextRequirement3.DistanceFromLot != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetDistanceFromLot(contextRequirement3.DistanceFromLot);
				}
				if (contextRequirement3.WithCurrentGroup)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetWithCurrentGroup(contextRequirement3.WithCurrentGroup);
				}
				if (contextRequirement3.WithAnyCharacter)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).FulfillmentRequirements_GetArrayElement(num5, gUID10).SetWithAnyCharacter(contextRequirement3.WithAnyCharacter);
				}
			}
		}
		if (item.RequirementsCondition != ConditionEvaluation.All)
		{
			Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetRequirementsCondition(item.RequirementsCondition);
		}
		if (item.OutcomesAfterFulfillment != null)
		{
			Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_SetArraySize(item.OutcomesAfterFulfillment.Length);
			for (int num15 = 0; num15 < item.OutcomesAfterFulfillment.Length; num15++)
			{
				Outcome outcome = item.OutcomesAfterFulfillment[num15];
				ulong gUID20 = outcome.GUID;
				if (outcome.GUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetGUID(outcome.GUID);
				}
				if (outcome.Type != OutcomeType.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetType(outcome.Type);
				}
				if (outcome.Timing != ActionTiming.Start)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetTiming(outcome.Timing);
				}
				if (outcome.Skill != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSkill(outcome.Skill);
				}
				if (outcome.SkillLevelToSet != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSkillLevelToSet(outcome.SkillLevelToSet);
				}
				if (outcome.SkillExperienceGained != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSkillExperienceGained(outcome.SkillExperienceGained);
				}
				if (outcome.AmongSkillsAlreadyPractised)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetAmongSkillsAlreadyPractised(outcome.AmongSkillsAlreadyPractised);
				}
				if (outcome.AmongSkillsUsefulForOccupation)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetAmongSkillsUsefulForOccupation(outcome.AmongSkillsUsefulForOccupation);
				}
				if (outcome.AmongSkillsWorkedOnToday)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetAmongSkillsWorkedOnToday(outcome.AmongSkillsWorkedOnToday);
				}
				if (outcome.PreventSkillLevelUp)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetPreventSkillLevelUp(outcome.PreventSkillLevelUp);
				}
				if (outcome.MessageToCall != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetMessageToCall(outcome.MessageToCall);
				}
				if (outcome.CheatToCall != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCheatToCall(outcome.CheatToCall);
				}
				if (outcome.LabelToAffect != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetLabelToAffect(outcome.LabelToAffect);
				}
				if (outcome.LabelToImprove != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetLabelToImprove(outcome.LabelToImprove);
				}
				if (outcome.InformationToGet != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetInformationToGet(outcome.InformationToGet);
				}
				if (outcome.Occupation != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetOccupation(outcome.Occupation);
				}
				if (outcome.TargetsSpecificCharacter)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetTargetsSpecificCharacter(outcome.TargetsSpecificCharacter);
				}
				if (outcome.CharacterIndex != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCharacterIndex(outcome.CharacterIndex);
				}
				if (outcome.BillableElement != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetBillableElement(outcome.BillableElement);
				}
				if (outcome.UsageAmount != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetUsageAmount(outcome.UsageAmount);
				}
				if (outcome.MoneyAmount != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetMoneyAmount(outcome.MoneyAmount);
				}
				if (outcome.MoneyAmounts != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).MoneyAmounts_SetArraySize(outcome.MoneyAmounts.Length);
					for (int num16 = 0; num16 < outcome.MoneyAmounts.Length; num16++)
					{
						IntAndGuid intAndGuid = outcome.MoneyAmounts[num16];
						ulong gUID21 = intAndGuid.GUID;
						if (intAndGuid.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).MoneyAmounts_GetArrayElement(num16, gUID21)
								.SetGUID(intAndGuid.GUID);
						}
						if (intAndGuid.Value != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).MoneyAmounts_GetArrayElement(num16, gUID21)
								.SetValue(intAndGuid.Value);
						}
					}
				}
				if (outcome.MoneyOdds != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).MoneyOdds_SetArraySize(outcome.MoneyOdds.Length);
					for (int num17 = 0; num17 < outcome.MoneyOdds.Length; num17++)
					{
						IntAndGuid intAndGuid2 = outcome.MoneyOdds[num17];
						ulong gUID22 = intAndGuid2.GUID;
						if (intAndGuid2.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).MoneyOdds_GetArrayElement(num17, gUID22)
								.SetGUID(intAndGuid2.GUID);
						}
						if (intAndGuid2.Value != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).MoneyOdds_GetArrayElement(num17, gUID22)
								.SetValue(intAndGuid2.Value);
						}
					}
				}
				if (outcome.SkinMoneyProperty != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSkinMoneyProperty(outcome.SkinMoneyProperty);
				}
				if (outcome.StanceChangeValue != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetStanceChangeValue(outcome.StanceChangeValue);
				}
				if (outcome.OutcomesSuccess != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_SetArraySize(outcome.OutcomesSuccess.Length);
					for (int num18 = 0; num18 < outcome.OutcomesSuccess.Length; num18++)
					{
						Outcome outcome2 = outcome.OutcomesSuccess[num18];
						ulong gUID23 = outcome2.GUID;
						if (outcome2.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetGUID(outcome2.GUID);
						}
						if (outcome2.Type != OutcomeType.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetType(outcome2.Type);
						}
						if (outcome2.Timing != ActionTiming.Start)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetTiming(outcome2.Timing);
						}
						if (outcome2.Skill != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSkill(outcome2.Skill);
						}
						if (outcome2.SkillLevelToSet != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSkillLevelToSet(outcome2.SkillLevelToSet);
						}
						if (outcome2.SkillExperienceGained != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSkillExperienceGained(outcome2.SkillExperienceGained);
						}
						if (outcome2.AmongSkillsAlreadyPractised)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetAmongSkillsAlreadyPractised(outcome2.AmongSkillsAlreadyPractised);
						}
						if (outcome2.AmongSkillsUsefulForOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetAmongSkillsUsefulForOccupation(outcome2.AmongSkillsUsefulForOccupation);
						}
						if (outcome2.AmongSkillsWorkedOnToday)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetAmongSkillsWorkedOnToday(outcome2.AmongSkillsWorkedOnToday);
						}
						if (outcome2.PreventSkillLevelUp)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetPreventSkillLevelUp(outcome2.PreventSkillLevelUp);
						}
						if (outcome2.MessageToCall != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetMessageToCall(outcome2.MessageToCall);
						}
						if (outcome2.CheatToCall != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCheatToCall(outcome2.CheatToCall);
						}
						if (outcome2.LabelToAffect != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetLabelToAffect(outcome2.LabelToAffect);
						}
						if (outcome2.LabelToImprove != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetLabelToImprove(outcome2.LabelToImprove);
						}
						if (outcome2.InformationToGet != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetInformationToGet(outcome2.InformationToGet);
						}
						if (outcome2.Occupation != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetOccupation(outcome2.Occupation);
						}
						if (outcome2.TargetsSpecificCharacter)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetTargetsSpecificCharacter(outcome2.TargetsSpecificCharacter);
						}
						if (outcome2.CharacterIndex != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCharacterIndex(outcome2.CharacterIndex);
						}
						if (outcome2.BillableElement != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetBillableElement(outcome2.BillableElement);
						}
						if (outcome2.UsageAmount != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetUsageAmount(outcome2.UsageAmount);
						}
						if (outcome2.MoneyAmount != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetMoneyAmount(outcome2.MoneyAmount);
						}
						if (outcome2.SkinMoneyProperty != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSkinMoneyProperty(outcome2.SkinMoneyProperty);
						}
						if (outcome2.StanceChangeValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetStanceChangeValue(outcome2.StanceChangeValue);
						}
						if (outcome2.UsesStaticSuccessRate)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetUsesStaticSuccessRate(outcome2.UsesStaticSuccessRate);
						}
						if (outcome2.IgnoreGlobalModifiers)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetIgnoreGlobalModifiers(outcome2.IgnoreGlobalModifiers);
						}
						if (outcome2.SuccessRateBaseLevel != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSuccessRateBaseLevel(outcome2.SuccessRateBaseLevel);
						}
						if (outcome2.SuccessRate != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSuccessRate(outcome2.SuccessRate);
						}
						if (outcome2.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetRandomSeedType(outcome2.RandomSeedType);
						}
						if (outcome2.InteractionSkinGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetInteractionSkinGUID(outcome2.InteractionSkinGUID);
						}
						if (outcome2.Notification != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetNotification(outcome2.Notification);
						}
						if (outcome2.IgnoreNonHouseholdCharacters)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetIgnoreNonHouseholdCharacters(outcome2.IgnoreNonHouseholdCharacters);
						}
						if (outcome2.NotificationNoMoreSkins != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetNotificationNoMoreSkins(outcome2.NotificationNoMoreSkins);
						}
						if (outcome2.NotificationAlreadyKnown != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetNotificationAlreadyKnown(outcome2.NotificationAlreadyKnown);
						}
						if (outcome2.PrefabGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetPrefabGUID(outcome2.PrefabGUID);
						}
						if (outcome2.CatalogueItemGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCatalogueItemGUID(outcome2.CatalogueItemGUID);
						}
						if (outcome2.DoNotAttemptToAddDataItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetDoNotAttemptToAddDataItem(outcome2.DoNotAttemptToAddDataItem);
						}
						if (outcome2.ShowNotification)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetShowNotification(outcome2.ShowNotification);
						}
						if (outcome2.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCatalogueItemSkinnedByTag(outcome2.CatalogueItemSkinnedByTag);
						}
						if (outcome2.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome2.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome2.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCatalogueItemSkinnedByTagStepState(outcome2.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome2.CatalogueItemFurtherSkinned)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCatalogueItemFurtherSkinned(outcome2.CatalogueItemFurtherSkinned);
						}
						if (outcome2.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome2.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome2.CatalogueItemTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCatalogueItemTag(outcome2.CatalogueItemTag);
						}
						if (outcome2.CopyItemStates)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCopyItemStates(outcome2.CopyItemStates);
						}
						if (outcome2.WholeNumberOnly)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetWholeNumberOnly(outcome2.WholeNumberOnly);
						}
						if (outcome2.CollectibleElement != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCollectibleElement(outcome2.CollectibleElement);
						}
						if (outcome2.ItemLocatorTagGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetItemLocatorTagGUID(outcome2.ItemLocatorTagGUID);
						}
						if (outcome2.Want != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetWant(outcome2.Want);
						}
						if (outcome2.WantIgnoresLimit)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetWantIgnoresLimit(outcome2.WantIgnoresLimit);
						}
						if (outcome2.IsGenericEmotion)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetIsGenericEmotion(outcome2.IsGenericEmotion);
						}
						if (outcome2.Emotion != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetEmotion(outcome2.Emotion);
						}
						if (outcome2.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetExperienceToLevelUpPercentage(outcome2.ExperienceToLevelUpPercentage);
						}
						if (outcome2.IsSkillRangeValues)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetIsSkillRangeValues(outcome2.IsSkillRangeValues);
						}
						if (outcome2.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSkillLevelRule(outcome2.SkillLevelRule);
						}
						if (outcome2.SkillLevelValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSkillLevelValue(outcome2.SkillLevelValue);
						}
						if (outcome2.StartSkillLevelValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetStartSkillLevelValue(outcome2.StartSkillLevelValue);
						}
						if (outcome2.EndSkillLevelValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetEndSkillLevelValue(outcome2.EndSkillLevelValue);
						}
						if (outcome2.EmotionType != EmotionsInControl.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetEmotionType(outcome2.EmotionType);
						}
						if (outcome2.ConsumeEmotionHasRules)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetConsumeEmotionHasRules(outcome2.ConsumeEmotionHasRules);
						}
						if (outcome2.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetConsumeEmotionRule(outcome2.ConsumeEmotionRule);
						}
						if (outcome2.ConsumeEmotionRuleValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetConsumeEmotionRuleValue(outcome2.ConsumeEmotionRuleValue);
						}
						if (outcome2.Secret != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSecret(outcome2.Secret);
						}
						if (outcome2.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetAffectedOccupation(outcome2.AffectedOccupation);
						}
						if (outcome2.Company != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCompany(outcome2.Company);
						}
						if (outcome2.Unlockable != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetUnlockable(outcome2.Unlockable);
						}
						if (outcome2.NumberOfVacationDays != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetNumberOfVacationDays(outcome2.NumberOfVacationDays);
						}
						if (outcome2.StayInCurrentInteraction)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetStayInCurrentInteraction(outcome2.StayInCurrentInteraction);
						}
						if (outcome2.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetItemTarget(outcome2.ItemTarget);
						}
						if (outcome2.GiveMoney)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetGiveMoney(outcome2.GiveMoney);
						}
						if (outcome2.BodyLocatorGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetBodyLocatorGUID(outcome2.BodyLocatorGUID);
						}
						if (outcome2.MakeTakenItemCreatedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetMakeTakenItemCreatedItem(outcome2.MakeTakenItemCreatedItem);
						}
						if (outcome2.InjectSkinFromItemIntoInteraction)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetInjectSkinFromItemIntoInteraction(outcome2.InjectSkinFromItemIntoInteraction);
						}
						if (outcome2.MakeItemPlacedOnClickedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetMakeItemPlacedOnClickedItem(outcome2.MakeItemPlacedOnClickedItem);
						}
						if (outcome2.InjectSkinnedSkin)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetInjectSkinnedSkin(outcome2.InjectSkinnedSkin);
						}
						if (outcome2.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSkinPropertyTagToGrabSkinFrom(outcome2.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome2.Duration != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetDuration(outcome2.Duration);
						}
						if (outcome2.PullCovers)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetPullCovers(outcome2.PullCovers);
						}
						if (outcome2.RemoveFromDeformation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetRemoveFromDeformation(outcome2.RemoveFromDeformation);
						}
						if (outcome2.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetItemDirtinessLogic(outcome2.ItemDirtinessLogic);
						}
						if (outcome2.SkinToInject != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSkinToInject(outcome2.SkinToInject);
						}
						if (outcome2.ItemSkinType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetItemSkinType(outcome2.ItemSkinType);
						}
						if (outcome2.SkinSkillRequirementProperty != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSkinSkillRequirementProperty(outcome2.SkinSkillRequirementProperty);
						}
						if (outcome2.AudioContainerSkinTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetAudioContainerSkinTag(outcome2.AudioContainerSkinTag);
						}
						if (outcome2.Equipment != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetEquipment(outcome2.Equipment);
						}
						if (outcome2.NeedToAffect != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetNeedToAffect(outcome2.NeedToAffect);
						}
						if (outcome2.StatusEffectGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetStatusEffectGUID(outcome2.StatusEffectGUID);
						}
						if (outcome2.StatusEffectHasOverrideDuration)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetStatusEffectHasOverrideDuration(outcome2.StatusEffectHasOverrideDuration);
						}
						if (outcome2.StatusEffectOverrideDuration != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetStatusEffectOverrideDuration(outcome2.StatusEffectOverrideDuration);
						}
						if (outcome2.ShowStatusEffectAdded)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetShowStatusEffectAdded(outcome2.ShowStatusEffectAdded);
						}
						if (outcome2.PersonalityExperienceGained != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetPersonalityExperienceGained(outcome2.PersonalityExperienceGained);
						}
						if (outcome2.BasedOnVariable)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetBasedOnVariable(outcome2.BasedOnVariable);
						}
						if (outcome2.Multiplier != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetMultiplier(outcome2.Multiplier);
						}
						if (outcome2.NeedDecayValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetNeedDecayValue(outcome2.NeedDecayValue);
						}
						if (outcome2.NeedReliefValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetNeedReliefValue(outcome2.NeedReliefValue);
						}
						if (outcome2.NeedValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetNeedValue(outcome2.NeedValue);
						}
						if (outcome2.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSkillPercentageValueToLevelUp(outcome2.SkillPercentageValueToLevelUp);
						}
						if (outcome2.FloatingTextProfile != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetFloatingTextProfile(outcome2.FloatingTextProfile);
						}
						if (outcome2.FloatingTextTranslationKey != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetFloatingTextTranslationKey(outcome2.FloatingTextTranslationKey);
						}
						if (outcome2.NumberOfPoints != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetNumberOfPoints(outcome2.NumberOfPoints);
						}
						if (outcome2.Domain != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetDomain(outcome2.Domain);
						}
						if (outcome2.Increment != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetIncrement(outcome2.Increment);
						}
						if (outcome2.UnlockableValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetUnlockableValue(outcome2.UnlockableValue);
						}
						if (outcome2.MakeTargetMainCharacter)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetMakeTargetMainCharacter(outcome2.MakeTargetMainCharacter);
						}
						if (outcome2.IgnoringSelf)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetIgnoringSelf(outcome2.IgnoringSelf);
						}
						if (outcome2.MinutesValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetMinutesValue(outcome2.MinutesValue);
						}
						if (outcome2.AngleOffset != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetAngleOffset(outcome2.AngleOffset);
						}
						if (outcome2.SpecialLot != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSpecialLot(outcome2.SpecialLot);
						}
						if (outcome2.ScrollingEnvironmentSquence != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetScrollingEnvironmentSquence(outcome2.ScrollingEnvironmentSquence);
						}
						if (outcome2.AchievementToTrigger != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetAchievementToTrigger(outcome2.AchievementToTrigger);
						}
						if (outcome2.Name != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetName(outcome2.Name);
						}
						if (outcome2.NormalizedPosition != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetNormalizedPosition(outcome2.NormalizedPosition);
						}
						if (outcome2.Storyboard != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetStoryboard(outcome2.Storyboard);
						}
						if (outcome2.OutfitType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetOutfitType(outcome2.OutfitType);
						}
						if (outcome2.SpecificOutfit != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetSpecificOutfit(outcome2.SpecificOutfit);
						}
						if (outcome2.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetLimitedCharacterCreatorAccess(outcome2.LimitedCharacterCreatorAccess);
						}
						if (outcome2.Value != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetValue(outcome2.Value);
						}
						if (outcome2.CalendarEvent != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCalendarEvent(outcome2.CalendarEvent);
						}
						if (outcome2.Goal != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetGoal(outcome2.Goal);
						}
						if (outcome2.Letter != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetLetter(outcome2.Letter);
						}
						if (outcome2.Aura != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetAura(outcome2.Aura);
						}
						if (outcome2.AlsoUpdateInteraction)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetAlsoUpdateInteraction(outcome2.AlsoUpdateInteraction);
						}
						if (outcome2.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetItemPlacementSlotsTypeGUID(outcome2.ItemPlacementSlotsTypeGUID);
						}
						if (outcome2.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome2.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome2.PageToOpen != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetPageToOpen(outcome2.PageToOpen);
						}
						if (outcome2.AudioContainer != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetAudioContainer(outcome2.AudioContainer);
						}
						if (outcome2.TownAutonomyRule != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetTownAutonomyRule(outcome2.TownAutonomyRule);
						}
						if (outcome2.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetNotificationOnUserSelectedCharacter(outcome2.NotificationOnUserSelectedCharacter);
						}
						if (outcome2.DropOnFloor)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetDropOnFloor(outcome2.DropOnFloor);
						}
						if (outcome2.FastTravelMethod != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetFastTravelMethod(outcome2.FastTravelMethod);
						}
						if (outcome2.LotTypeToZoom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetLotTypeToZoom(outcome2.LotTypeToZoom);
						}
						if (outcome2.CompanyLotToZoom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCompanyLotToZoom(outcome2.CompanyLotToZoom);
						}
						if (outcome2.LotGUIDToZoom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetLotGUIDToZoom(outcome2.LotGUIDToZoom);
						}
						if (outcome2.CameraShakeProfile != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesSuccess_GetArrayElement(num18, gUID23)
								.SetCameraShakeProfile(outcome2.CameraShakeProfile);
						}
					}
				}
				if (outcome.OutcomesFailure != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_SetArraySize(outcome.OutcomesFailure.Length);
					for (int num19 = 0; num19 < outcome.OutcomesFailure.Length; num19++)
					{
						Outcome outcome3 = outcome.OutcomesFailure[num19];
						ulong gUID24 = outcome3.GUID;
						if (outcome3.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetGUID(outcome3.GUID);
						}
						if (outcome3.Type != OutcomeType.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetType(outcome3.Type);
						}
						if (outcome3.Timing != ActionTiming.Start)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetTiming(outcome3.Timing);
						}
						if (outcome3.Skill != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSkill(outcome3.Skill);
						}
						if (outcome3.SkillLevelToSet != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSkillLevelToSet(outcome3.SkillLevelToSet);
						}
						if (outcome3.SkillExperienceGained != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSkillExperienceGained(outcome3.SkillExperienceGained);
						}
						if (outcome3.AmongSkillsAlreadyPractised)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetAmongSkillsAlreadyPractised(outcome3.AmongSkillsAlreadyPractised);
						}
						if (outcome3.AmongSkillsUsefulForOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetAmongSkillsUsefulForOccupation(outcome3.AmongSkillsUsefulForOccupation);
						}
						if (outcome3.AmongSkillsWorkedOnToday)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetAmongSkillsWorkedOnToday(outcome3.AmongSkillsWorkedOnToday);
						}
						if (outcome3.PreventSkillLevelUp)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetPreventSkillLevelUp(outcome3.PreventSkillLevelUp);
						}
						if (outcome3.MessageToCall != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetMessageToCall(outcome3.MessageToCall);
						}
						if (outcome3.CheatToCall != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCheatToCall(outcome3.CheatToCall);
						}
						if (outcome3.LabelToAffect != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetLabelToAffect(outcome3.LabelToAffect);
						}
						if (outcome3.LabelToImprove != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetLabelToImprove(outcome3.LabelToImprove);
						}
						if (outcome3.InformationToGet != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetInformationToGet(outcome3.InformationToGet);
						}
						if (outcome3.Occupation != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetOccupation(outcome3.Occupation);
						}
						if (outcome3.TargetsSpecificCharacter)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetTargetsSpecificCharacter(outcome3.TargetsSpecificCharacter);
						}
						if (outcome3.CharacterIndex != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCharacterIndex(outcome3.CharacterIndex);
						}
						if (outcome3.BillableElement != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetBillableElement(outcome3.BillableElement);
						}
						if (outcome3.UsageAmount != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetUsageAmount(outcome3.UsageAmount);
						}
						if (outcome3.MoneyAmount != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetMoneyAmount(outcome3.MoneyAmount);
						}
						if (outcome3.SkinMoneyProperty != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSkinMoneyProperty(outcome3.SkinMoneyProperty);
						}
						if (outcome3.StanceChangeValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetStanceChangeValue(outcome3.StanceChangeValue);
						}
						if (outcome3.UsesStaticSuccessRate)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetUsesStaticSuccessRate(outcome3.UsesStaticSuccessRate);
						}
						if (outcome3.IgnoreGlobalModifiers)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetIgnoreGlobalModifiers(outcome3.IgnoreGlobalModifiers);
						}
						if (outcome3.SuccessRateBaseLevel != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSuccessRateBaseLevel(outcome3.SuccessRateBaseLevel);
						}
						if (outcome3.SuccessRate != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSuccessRate(outcome3.SuccessRate);
						}
						if (outcome3.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetRandomSeedType(outcome3.RandomSeedType);
						}
						if (outcome3.InteractionSkinGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetInteractionSkinGUID(outcome3.InteractionSkinGUID);
						}
						if (outcome3.Notification != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetNotification(outcome3.Notification);
						}
						if (outcome3.IgnoreNonHouseholdCharacters)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetIgnoreNonHouseholdCharacters(outcome3.IgnoreNonHouseholdCharacters);
						}
						if (outcome3.NotificationNoMoreSkins != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetNotificationNoMoreSkins(outcome3.NotificationNoMoreSkins);
						}
						if (outcome3.NotificationAlreadyKnown != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetNotificationAlreadyKnown(outcome3.NotificationAlreadyKnown);
						}
						if (outcome3.PrefabGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetPrefabGUID(outcome3.PrefabGUID);
						}
						if (outcome3.CatalogueItemGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCatalogueItemGUID(outcome3.CatalogueItemGUID);
						}
						if (outcome3.DoNotAttemptToAddDataItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetDoNotAttemptToAddDataItem(outcome3.DoNotAttemptToAddDataItem);
						}
						if (outcome3.ShowNotification)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetShowNotification(outcome3.ShowNotification);
						}
						if (outcome3.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCatalogueItemSkinnedByTag(outcome3.CatalogueItemSkinnedByTag);
						}
						if (outcome3.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome3.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome3.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCatalogueItemSkinnedByTagStepState(outcome3.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome3.CatalogueItemFurtherSkinned)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCatalogueItemFurtherSkinned(outcome3.CatalogueItemFurtherSkinned);
						}
						if (outcome3.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome3.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome3.CatalogueItemTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCatalogueItemTag(outcome3.CatalogueItemTag);
						}
						if (outcome3.CopyItemStates)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCopyItemStates(outcome3.CopyItemStates);
						}
						if (outcome3.WholeNumberOnly)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetWholeNumberOnly(outcome3.WholeNumberOnly);
						}
						if (outcome3.CollectibleElement != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCollectibleElement(outcome3.CollectibleElement);
						}
						if (outcome3.ItemLocatorTagGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetItemLocatorTagGUID(outcome3.ItemLocatorTagGUID);
						}
						if (outcome3.Want != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetWant(outcome3.Want);
						}
						if (outcome3.WantIgnoresLimit)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetWantIgnoresLimit(outcome3.WantIgnoresLimit);
						}
						if (outcome3.IsGenericEmotion)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetIsGenericEmotion(outcome3.IsGenericEmotion);
						}
						if (outcome3.Emotion != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetEmotion(outcome3.Emotion);
						}
						if (outcome3.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetExperienceToLevelUpPercentage(outcome3.ExperienceToLevelUpPercentage);
						}
						if (outcome3.IsSkillRangeValues)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetIsSkillRangeValues(outcome3.IsSkillRangeValues);
						}
						if (outcome3.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSkillLevelRule(outcome3.SkillLevelRule);
						}
						if (outcome3.SkillLevelValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSkillLevelValue(outcome3.SkillLevelValue);
						}
						if (outcome3.StartSkillLevelValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetStartSkillLevelValue(outcome3.StartSkillLevelValue);
						}
						if (outcome3.EndSkillLevelValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetEndSkillLevelValue(outcome3.EndSkillLevelValue);
						}
						if (outcome3.EmotionType != EmotionsInControl.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetEmotionType(outcome3.EmotionType);
						}
						if (outcome3.ConsumeEmotionHasRules)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetConsumeEmotionHasRules(outcome3.ConsumeEmotionHasRules);
						}
						if (outcome3.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetConsumeEmotionRule(outcome3.ConsumeEmotionRule);
						}
						if (outcome3.ConsumeEmotionRuleValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetConsumeEmotionRuleValue(outcome3.ConsumeEmotionRuleValue);
						}
						if (outcome3.Secret != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSecret(outcome3.Secret);
						}
						if (outcome3.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetAffectedOccupation(outcome3.AffectedOccupation);
						}
						if (outcome3.Company != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCompany(outcome3.Company);
						}
						if (outcome3.Unlockable != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetUnlockable(outcome3.Unlockable);
						}
						if (outcome3.NumberOfVacationDays != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetNumberOfVacationDays(outcome3.NumberOfVacationDays);
						}
						if (outcome3.StayInCurrentInteraction)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetStayInCurrentInteraction(outcome3.StayInCurrentInteraction);
						}
						if (outcome3.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetItemTarget(outcome3.ItemTarget);
						}
						if (outcome3.GiveMoney)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetGiveMoney(outcome3.GiveMoney);
						}
						if (outcome3.BodyLocatorGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetBodyLocatorGUID(outcome3.BodyLocatorGUID);
						}
						if (outcome3.MakeTakenItemCreatedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetMakeTakenItemCreatedItem(outcome3.MakeTakenItemCreatedItem);
						}
						if (outcome3.InjectSkinFromItemIntoInteraction)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetInjectSkinFromItemIntoInteraction(outcome3.InjectSkinFromItemIntoInteraction);
						}
						if (outcome3.MakeItemPlacedOnClickedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetMakeItemPlacedOnClickedItem(outcome3.MakeItemPlacedOnClickedItem);
						}
						if (outcome3.InjectSkinnedSkin)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetInjectSkinnedSkin(outcome3.InjectSkinnedSkin);
						}
						if (outcome3.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSkinPropertyTagToGrabSkinFrom(outcome3.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome3.Duration != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetDuration(outcome3.Duration);
						}
						if (outcome3.PullCovers)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetPullCovers(outcome3.PullCovers);
						}
						if (outcome3.RemoveFromDeformation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetRemoveFromDeformation(outcome3.RemoveFromDeformation);
						}
						if (outcome3.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetItemDirtinessLogic(outcome3.ItemDirtinessLogic);
						}
						if (outcome3.SkinToInject != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSkinToInject(outcome3.SkinToInject);
						}
						if (outcome3.ItemSkinType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetItemSkinType(outcome3.ItemSkinType);
						}
						if (outcome3.SkinSkillRequirementProperty != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSkinSkillRequirementProperty(outcome3.SkinSkillRequirementProperty);
						}
						if (outcome3.AudioContainerSkinTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetAudioContainerSkinTag(outcome3.AudioContainerSkinTag);
						}
						if (outcome3.Equipment != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetEquipment(outcome3.Equipment);
						}
						if (outcome3.NeedToAffect != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetNeedToAffect(outcome3.NeedToAffect);
						}
						if (outcome3.StatusEffectGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetStatusEffectGUID(outcome3.StatusEffectGUID);
						}
						if (outcome3.StatusEffectHasOverrideDuration)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetStatusEffectHasOverrideDuration(outcome3.StatusEffectHasOverrideDuration);
						}
						if (outcome3.StatusEffectOverrideDuration != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetStatusEffectOverrideDuration(outcome3.StatusEffectOverrideDuration);
						}
						if (outcome3.ShowStatusEffectAdded)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetShowStatusEffectAdded(outcome3.ShowStatusEffectAdded);
						}
						if (outcome3.PersonalityExperienceGained != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetPersonalityExperienceGained(outcome3.PersonalityExperienceGained);
						}
						if (outcome3.BasedOnVariable)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetBasedOnVariable(outcome3.BasedOnVariable);
						}
						if (outcome3.Multiplier != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetMultiplier(outcome3.Multiplier);
						}
						if (outcome3.NeedDecayValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetNeedDecayValue(outcome3.NeedDecayValue);
						}
						if (outcome3.NeedReliefValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetNeedReliefValue(outcome3.NeedReliefValue);
						}
						if (outcome3.NeedValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetNeedValue(outcome3.NeedValue);
						}
						if (outcome3.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSkillPercentageValueToLevelUp(outcome3.SkillPercentageValueToLevelUp);
						}
						if (outcome3.FloatingTextProfile != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetFloatingTextProfile(outcome3.FloatingTextProfile);
						}
						if (outcome3.FloatingTextTranslationKey != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetFloatingTextTranslationKey(outcome3.FloatingTextTranslationKey);
						}
						if (outcome3.NumberOfPoints != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetNumberOfPoints(outcome3.NumberOfPoints);
						}
						if (outcome3.Domain != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetDomain(outcome3.Domain);
						}
						if (outcome3.Increment != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetIncrement(outcome3.Increment);
						}
						if (outcome3.UnlockableValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetUnlockableValue(outcome3.UnlockableValue);
						}
						if (outcome3.MakeTargetMainCharacter)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetMakeTargetMainCharacter(outcome3.MakeTargetMainCharacter);
						}
						if (outcome3.IgnoringSelf)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetIgnoringSelf(outcome3.IgnoringSelf);
						}
						if (outcome3.MinutesValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetMinutesValue(outcome3.MinutesValue);
						}
						if (outcome3.AngleOffset != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetAngleOffset(outcome3.AngleOffset);
						}
						if (outcome3.SpecialLot != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSpecialLot(outcome3.SpecialLot);
						}
						if (outcome3.ScrollingEnvironmentSquence != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetScrollingEnvironmentSquence(outcome3.ScrollingEnvironmentSquence);
						}
						if (outcome3.AchievementToTrigger != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetAchievementToTrigger(outcome3.AchievementToTrigger);
						}
						if (outcome3.Name != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetName(outcome3.Name);
						}
						if (outcome3.NormalizedPosition != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetNormalizedPosition(outcome3.NormalizedPosition);
						}
						if (outcome3.Storyboard != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetStoryboard(outcome3.Storyboard);
						}
						if (outcome3.OutfitType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetOutfitType(outcome3.OutfitType);
						}
						if (outcome3.SpecificOutfit != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetSpecificOutfit(outcome3.SpecificOutfit);
						}
						if (outcome3.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetLimitedCharacterCreatorAccess(outcome3.LimitedCharacterCreatorAccess);
						}
						if (outcome3.Value != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetValue(outcome3.Value);
						}
						if (outcome3.CalendarEvent != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCalendarEvent(outcome3.CalendarEvent);
						}
						if (outcome3.Goal != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetGoal(outcome3.Goal);
						}
						if (outcome3.Letter != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetLetter(outcome3.Letter);
						}
						if (outcome3.Aura != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetAura(outcome3.Aura);
						}
						if (outcome3.AlsoUpdateInteraction)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetAlsoUpdateInteraction(outcome3.AlsoUpdateInteraction);
						}
						if (outcome3.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetItemPlacementSlotsTypeGUID(outcome3.ItemPlacementSlotsTypeGUID);
						}
						if (outcome3.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome3.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome3.PageToOpen != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetPageToOpen(outcome3.PageToOpen);
						}
						if (outcome3.AudioContainer != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetAudioContainer(outcome3.AudioContainer);
						}
						if (outcome3.TownAutonomyRule != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetTownAutonomyRule(outcome3.TownAutonomyRule);
						}
						if (outcome3.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetNotificationOnUserSelectedCharacter(outcome3.NotificationOnUserSelectedCharacter);
						}
						if (outcome3.DropOnFloor)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetDropOnFloor(outcome3.DropOnFloor);
						}
						if (outcome3.FastTravelMethod != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetFastTravelMethod(outcome3.FastTravelMethod);
						}
						if (outcome3.LotTypeToZoom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetLotTypeToZoom(outcome3.LotTypeToZoom);
						}
						if (outcome3.CompanyLotToZoom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCompanyLotToZoom(outcome3.CompanyLotToZoom);
						}
						if (outcome3.LotGUIDToZoom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetLotGUIDToZoom(outcome3.LotGUIDToZoom);
						}
						if (outcome3.CameraShakeProfile != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesFailure_GetArrayElement(num19, gUID24)
								.SetCameraShakeProfile(outcome3.CameraShakeProfile);
						}
					}
				}
				if (outcome.UsesStaticSuccessRate)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetUsesStaticSuccessRate(outcome.UsesStaticSuccessRate);
				}
				if (outcome.IgnoreGlobalModifiers)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetIgnoreGlobalModifiers(outcome.IgnoreGlobalModifiers);
				}
				if (outcome.SuccessRateBaseLevel != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSuccessRateBaseLevel(outcome.SuccessRateBaseLevel);
				}
				if (outcome.SuccessRate != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSuccessRate(outcome.SuccessRate);
				}
				if (outcome.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetRandomSeedType(outcome.RandomSeedType);
				}
				if (outcome.SuccessRateModifiers != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SuccessRateModifiers_SetArraySize(outcome.SuccessRateModifiers.Length);
					for (int num20 = 0; num20 < outcome.SuccessRateModifiers.Length; num20++)
					{
						UlongAndGuid ulongAndGuid15 = outcome.SuccessRateModifiers[num20];
						ulong gUID25 = ulongAndGuid15.GUID;
						if (ulongAndGuid15.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SuccessRateModifiers_GetArrayElement(num20, gUID25)
								.SetGUID(ulongAndGuid15.GUID);
						}
						if (ulongAndGuid15.Value != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SuccessRateModifiers_GetArrayElement(num20, gUID25)
								.SetValue(ulongAndGuid15.Value);
						}
					}
				}
				if (outcome.InjectedInteraction != null)
				{
					if (outcome.InjectedInteraction.InjectedInteraction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).InjectedInteraction.SetInjectedInteraction(outcome.InjectedInteraction.InjectedInteraction);
					}
					if (outcome.InjectedInteraction.Priority != InjectionPriority.CancelAllActions)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).InjectedInteraction.SetPriority(outcome.InjectedInteraction.Priority);
					}
					if (outcome.InjectedInteraction.TargetPosition != TargetPositionOfInjectedInteraction.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).InjectedInteraction.SetTargetPosition(outcome.InjectedInteraction.TargetPosition);
					}
					if (outcome.InjectedInteraction.TargetOtherCharacter != TargetOtherCharacterOfInjectedInteraction.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).InjectedInteraction.SetTargetOtherCharacter(outcome.InjectedInteraction.TargetOtherCharacter);
					}
					if (outcome.InjectedInteraction.InjectToFirstCharacterOnly)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).InjectedInteraction.SetInjectToFirstCharacterOnly(outcome.InjectedInteraction.InjectToFirstCharacterOnly);
					}
					if (outcome.InjectedInteraction.InjectItemSlotAsTargetItem)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).InjectedInteraction.SetInjectItemSlotAsTargetItem(outcome.InjectedInteraction.InjectItemSlotAsTargetItem);
					}
					if (outcome.InjectedInteraction.InjectOtherCharacterAsTargetCharacter)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).InjectedInteraction.SetInjectOtherCharacterAsTargetCharacter(outcome.InjectedInteraction.InjectOtherCharacterAsTargetCharacter);
					}
				}
				if (outcome.InteractionSkinGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetInteractionSkinGUID(outcome.InteractionSkinGUID);
				}
				if (outcome.Notification != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetNotification(outcome.Notification);
				}
				if (outcome.IgnoreNonHouseholdCharacters)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetIgnoreNonHouseholdCharacters(outcome.IgnoreNonHouseholdCharacters);
				}
				if (outcome.NotificationNoMoreSkins != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetNotificationNoMoreSkins(outcome.NotificationNoMoreSkins);
				}
				if (outcome.NotificationAlreadyKnown != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetNotificationAlreadyKnown(outcome.NotificationAlreadyKnown);
				}
				if (outcome.ChangeStateEffect != null)
				{
					if (outcome.ChangeStateEffect.Duration != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).ChangeStateEffect.SetDuration(outcome.ChangeStateEffect.Duration);
					}
					if (outcome.ChangeStateEffect.Instant)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).ChangeStateEffect.SetInstant(outcome.ChangeStateEffect.Instant);
					}
					if (outcome.ChangeStateEffect.State != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).ChangeStateEffect.SetState(outcome.ChangeStateEffect.State);
					}
					if (outcome.ChangeStateEffect.StateEffect != StateRuleEffect.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).ChangeStateEffect.SetStateEffect(outcome.ChangeStateEffect.StateEffect);
					}
					if (outcome.ChangeStateEffect.Value != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).ChangeStateEffect.SetValue(outcome.ChangeStateEffect.Value);
					}
				}
				if (outcome.PrefabGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetPrefabGUID(outcome.PrefabGUID);
				}
				if (outcome.CatalogueItemGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCatalogueItemGUID(outcome.CatalogueItemGUID);
				}
				if (outcome.DoNotAttemptToAddDataItem)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetDoNotAttemptToAddDataItem(outcome.DoNotAttemptToAddDataItem);
				}
				if (outcome.ShowNotification)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetShowNotification(outcome.ShowNotification);
				}
				if (outcome.CatalogueItemSkinnedByTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCatalogueItemSkinnedByTag(outcome.CatalogueItemSkinnedByTag);
				}
				if (outcome.CatalogueItemSkinnedByTagHasSteps)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCatalogueItemSkinnedByTagHasSteps(outcome.CatalogueItemSkinnedByTagHasSteps);
				}
				if (outcome.CatalogueItemSkinnedByTagStepState != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCatalogueItemSkinnedByTagStepState(outcome.CatalogueItemSkinnedByTagStepState);
				}
				if (outcome.CatalogueItemFurtherSkinned)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCatalogueItemFurtherSkinned(outcome.CatalogueItemFurtherSkinned);
				}
				if (outcome.CatalogueItemFurtherSkinnedByTagStepState != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCatalogueItemFurtherSkinnedByTagStepState(outcome.CatalogueItemFurtherSkinnedByTagStepState);
				}
				if (outcome.CatalogueItemTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCatalogueItemTag(outcome.CatalogueItemTag);
				}
				if (outcome.CopyItemStates)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCopyItemStates(outcome.CopyItemStates);
				}
				if (outcome.WholeNumberOnly)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetWholeNumberOnly(outcome.WholeNumberOnly);
				}
				if (outcome.CollectibleElement != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCollectibleElement(outcome.CollectibleElement);
				}
				if (outcome.ItemLocatorTagGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetItemLocatorTagGUID(outcome.ItemLocatorTagGUID);
				}
				if (outcome.PriorityLocatorTag != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).PriorityLocatorTag_SetArraySize(outcome.PriorityLocatorTag.Length);
					for (int num21 = 0; num21 < outcome.PriorityLocatorTag.Length; num21++)
					{
						UlongAndGuid ulongAndGuid16 = outcome.PriorityLocatorTag[num21];
						ulong gUID26 = ulongAndGuid16.GUID;
						if (ulongAndGuid16.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).PriorityLocatorTag_GetArrayElement(num21, gUID26)
								.SetGUID(ulongAndGuid16.GUID);
						}
						if (ulongAndGuid16.Value != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).PriorityLocatorTag_GetArrayElement(num21, gUID26)
								.SetValue(ulongAndGuid16.Value);
						}
					}
				}
				if (outcome.Want != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetWant(outcome.Want);
				}
				if (outcome.WantIgnoresLimit)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetWantIgnoresLimit(outcome.WantIgnoresLimit);
				}
				if (outcome.TargettedCharacterRequirement != null)
				{
					if (outcome.TargettedCharacterRequirement.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetGUID(outcome.TargettedCharacterRequirement.GUID);
					}
					if (outcome.TargettedCharacterRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetType(outcome.TargettedCharacterRequirement.Type);
					}
					if (outcome.TargettedCharacterRequirement.IgnoringSelf)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetIgnoringSelf(outcome.TargettedCharacterRequirement.IgnoringSelf);
					}
					if (outcome.TargettedCharacterRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetOneSideOfPairMustBeInHousehold(outcome.TargettedCharacterRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (outcome.TargettedCharacterRequirement.RecentAction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetRecentAction(outcome.TargettedCharacterRequirement.RecentAction);
					}
					if (outcome.TargettedCharacterRequirement.RelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetRelationshipLabel(outcome.TargettedCharacterRequirement.RelationshipLabel);
					}
					if (outcome.TargettedCharacterRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetRelationshipLabelUseEquivalences(outcome.TargettedCharacterRequirement.RelationshipLabelUseEquivalences);
					}
					if (outcome.TargettedCharacterRequirement.WithRelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetWithRelationshipLabel(outcome.TargettedCharacterRequirement.WithRelationshipLabel);
					}
					if (outcome.TargettedCharacterRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetOtherCharacterMustBeInHousehold(outcome.TargettedCharacterRequirement.OtherCharacterMustBeInHousehold);
					}
					if (outcome.TargettedCharacterRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetOtherCharacterMustNotBeInHousehold(outcome.TargettedCharacterRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (outcome.TargettedCharacterRequirement.Skill != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetSkill(outcome.TargettedCharacterRequirement.Skill);
					}
					if (outcome.TargettedCharacterRequirement.ItemSkinType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetItemSkinType(outcome.TargettedCharacterRequirement.ItemSkinType);
					}
					if (outcome.TargettedCharacterRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetSkinSkillRequirementProperty(outcome.TargettedCharacterRequirement.SkinSkillRequirementProperty);
					}
					if (outcome.TargettedCharacterRequirement.InteractionSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetInteractionSkin(outcome.TargettedCharacterRequirement.InteractionSkin);
					}
					if (outcome.TargettedCharacterRequirement.IgnoreKnowledgeSkills)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetIgnoreKnowledgeSkills(outcome.TargettedCharacterRequirement.IgnoreKnowledgeSkills);
					}
					if (outcome.TargettedCharacterRequirement.WithLevelRequirement)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetWithLevelRequirement(outcome.TargettedCharacterRequirement.WithLevelRequirement);
					}
					if (outcome.TargettedCharacterRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetSkillLevelingRequirementRule(outcome.TargettedCharacterRequirement.SkillLevelingRequirementRule);
					}
					if (outcome.TargettedCharacterRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetSkillLevelingRequirementValue(outcome.TargettedCharacterRequirement.SkillLevelingRequirementValue);
					}
					if (outcome.TargettedCharacterRequirement.Want != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetWant(outcome.TargettedCharacterRequirement.Want);
					}
					if (outcome.TargettedCharacterRequirement.Aura != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetAura(outcome.TargettedCharacterRequirement.Aura);
					}
					if (outcome.TargettedCharacterRequirement.Occupation != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetOccupation(outcome.TargettedCharacterRequirement.Occupation);
					}
					if (outcome.TargettedCharacterRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetOccupationType(outcome.TargettedCharacterRequirement.OccupationType);
					}
					if (outcome.TargettedCharacterRequirement.OccupationUnlockable != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetOccupationUnlockable(outcome.TargettedCharacterRequirement.OccupationUnlockable);
					}
					if (outcome.TargettedCharacterRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetIsUnlockableFromPresentOccupation(outcome.TargettedCharacterRequirement.IsUnlockableFromPresentOccupation);
					}
					if (outcome.TargettedCharacterRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetOccupationFrom(outcome.TargettedCharacterRequirement.OccupationFrom);
					}
					if (outcome.TargettedCharacterRequirement.MinLevel != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetMinLevel(outcome.TargettedCharacterRequirement.MinLevel);
					}
					if (outcome.TargettedCharacterRequirement.CompanyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetCompanyTag(outcome.TargettedCharacterRequirement.CompanyTag);
					}
					if (outcome.TargettedCharacterRequirement.Company != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetCompany(outcome.TargettedCharacterRequirement.Company);
					}
					if (outcome.TargettedCharacterRequirement.Domain != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetDomain(outcome.TargettedCharacterRequirement.Domain);
					}
					if (outcome.TargettedCharacterRequirement.Interaction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetInteraction(outcome.TargettedCharacterRequirement.Interaction);
					}
					if (outcome.TargettedCharacterRequirement.InteractionGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetInteractionGroup(outcome.TargettedCharacterRequirement.InteractionGroup);
					}
					if (outcome.TargettedCharacterRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetInteractionGroupToIgnore(outcome.TargettedCharacterRequirement.InteractionGroupToIgnore);
					}
					if (outcome.TargettedCharacterRequirement.ItemState != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetItemState(outcome.TargettedCharacterRequirement.ItemState);
					}
					if (outcome.TargettedCharacterRequirement.PersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetPersonalityTrait(outcome.TargettedCharacterRequirement.PersonalityTrait);
					}
					if (outcome.TargettedCharacterRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetOtherPersonalityTrait(outcome.TargettedCharacterRequirement.OtherPersonalityTrait);
					}
					if (outcome.TargettedCharacterRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetPersonalityTraitCategory(outcome.TargettedCharacterRequirement.PersonalityTraitCategory);
					}
					if (outcome.TargettedCharacterRequirement.LotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetLotType(outcome.TargettedCharacterRequirement.LotType);
					}
					if (outcome.TargettedCharacterRequirement.IsLotTypeForbidden)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetIsLotTypeForbidden(outcome.TargettedCharacterRequirement.IsLotTypeForbidden);
					}
					if (outcome.TargettedCharacterRequirement.Need != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetNeed(outcome.TargettedCharacterRequirement.Need);
					}
					if (outcome.TargettedCharacterRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetRandomSeedType(outcome.TargettedCharacterRequirement.RandomSeedType);
					}
					if (outcome.TargettedCharacterRequirement.ValueFrom != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetValueFrom(outcome.TargettedCharacterRequirement.ValueFrom);
					}
					if (outcome.TargettedCharacterRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetNumberOfSkillsToHaveLeveled(outcome.TargettedCharacterRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (outcome.TargettedCharacterRequirement.Emotion != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetEmotion(outcome.TargettedCharacterRequirement.Emotion);
					}
					if (outcome.TargettedCharacterRequirement.PositiveEmotion)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetPositiveEmotion(outcome.TargettedCharacterRequirement.PositiveEmotion);
					}
					if (outcome.TargettedCharacterRequirement.BrainLogicGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetBrainLogicGUID(outcome.TargettedCharacterRequirement.BrainLogicGUID);
					}
					if (outcome.TargettedCharacterRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetEmotionsInControl(outcome.TargettedCharacterRequirement.EmotionsInControl);
					}
					if (outcome.TargettedCharacterRequirement.BodySlider != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetBodySlider(outcome.TargettedCharacterRequirement.BodySlider);
					}
					if (outcome.TargettedCharacterRequirement.TogetherCard != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetTogetherCard(outcome.TargettedCharacterRequirement.TogetherCard);
					}
					if (outcome.TargettedCharacterRequirement.TogetherCardCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetTogetherCardCategory(outcome.TargettedCharacterRequirement.TogetherCardCategory);
					}
					if (outcome.TargettedCharacterRequirement.CheckLevelValue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetCheckLevelValue(outcome.TargettedCharacterRequirement.CheckLevelValue);
					}
					if (outcome.TargettedCharacterRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetRule(outcome.TargettedCharacterRequirement.Rule);
					}
					if (outcome.TargettedCharacterRequirement.Value != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetValue(outcome.TargettedCharacterRequirement.Value);
					}
					if (outcome.TargettedCharacterRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetNumberOfItemsRule(outcome.TargettedCharacterRequirement.NumberOfItemsRule);
					}
					if (outcome.TargettedCharacterRequirement.NumberOfItemsValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetNumberOfItemsValue(outcome.TargettedCharacterRequirement.NumberOfItemsValue);
					}
					if (outcome.TargettedCharacterRequirement.MinutesValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetMinutesValue(outcome.TargettedCharacterRequirement.MinutesValue);
					}
					if (outcome.TargettedCharacterRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetTimeOfDayMinimum(outcome.TargettedCharacterRequirement.TimeOfDayMinimum);
					}
					if (outcome.TargettedCharacterRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetTimeOfDayMaximum(outcome.TargettedCharacterRequirement.TimeOfDayMaximum);
					}
					if (outcome.TargettedCharacterRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetMemoryType(outcome.TargettedCharacterRequirement.MemoryType);
					}
					if (outcome.TargettedCharacterRequirement.Interval != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetInterval(outcome.TargettedCharacterRequirement.Interval);
					}
					if (outcome.TargettedCharacterRequirement.CheckInside)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetCheckInside(outcome.TargettedCharacterRequirement.CheckInside);
					}
					if (outcome.TargettedCharacterRequirement.TargettingSpecificItemTag)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetTargettingSpecificItemTag(outcome.TargettedCharacterRequirement.TargettingSpecificItemTag);
					}
					if (outcome.TargettedCharacterRequirement.CatalogueItem != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetCatalogueItem(outcome.TargettedCharacterRequirement.CatalogueItem);
					}
					if (outcome.TargettedCharacterRequirement.CatalogueItemTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetCatalogueItemTag(outcome.TargettedCharacterRequirement.CatalogueItemTag);
					}
					if (outcome.TargettedCharacterRequirement.TargettingSpecificItemSkin)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetTargettingSpecificItemSkin(outcome.TargettedCharacterRequirement.TargettingSpecificItemSkin);
					}
					if (outcome.TargettedCharacterRequirement.ItemSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetItemSkin(outcome.TargettedCharacterRequirement.ItemSkin);
					}
					if (outcome.TargettedCharacterRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetTargettingSpecificItemSkinProperty(outcome.TargettedCharacterRequirement.TargettingSpecificItemSkinProperty);
					}
					if (outcome.TargettedCharacterRequirement.SkinPropertyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetSkinPropertyTag(outcome.TargettedCharacterRequirement.SkinPropertyTag);
					}
					if (outcome.TargettedCharacterRequirement.Price != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetPrice(outcome.TargettedCharacterRequirement.Price);
					}
					if (outcome.TargettedCharacterRequirement.Equipment != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetEquipment(outcome.TargettedCharacterRequirement.Equipment);
					}
					if (outcome.TargettedCharacterRequirement.EquipmentTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetEquipmentTag(outcome.TargettedCharacterRequirement.EquipmentTag);
					}
					if (outcome.TargettedCharacterRequirement.NewspaperArticle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetNewspaperArticle(outcome.TargettedCharacterRequirement.NewspaperArticle);
					}
					if (outcome.TargettedCharacterRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetNumberOfIssuesSinceLastPublished(outcome.TargettedCharacterRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (outcome.TargettedCharacterRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetTimePeriodSinceInMinutes(outcome.TargettedCharacterRequirement.TimePeriodSinceInMinutes);
					}
					if (outcome.TargettedCharacterRequirement.OnlyCheckActiveOccupations)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetOnlyCheckActiveOccupations(outcome.TargettedCharacterRequirement.OnlyCheckActiveOccupations);
					}
					if (outcome.TargettedCharacterRequirement.KnownInformation != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetKnownInformation(outcome.TargettedCharacterRequirement.KnownInformation);
					}
					if (outcome.TargettedCharacterRequirement.Letter != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetLetter(outcome.TargettedCharacterRequirement.Letter);
					}
					if (outcome.TargettedCharacterRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetSocialActivityCharacterState(outcome.TargettedCharacterRequirement.SocialActivityCharacterState);
					}
					if (outcome.TargettedCharacterRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetSocialClusterCharacterStatus(outcome.TargettedCharacterRequirement.SocialClusterCharacterStatus);
					}
					if (outcome.TargettedCharacterRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetSocialClusterStatus(outcome.TargettedCharacterRequirement.SocialClusterStatus);
					}
					if (outcome.TargettedCharacterRequirement.Secret != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetSecret(outcome.TargettedCharacterRequirement.Secret);
					}
					if (outcome.TargettedCharacterRequirement.StatusEffect != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetStatusEffect(outcome.TargettedCharacterRequirement.StatusEffect);
					}
					if (outcome.TargettedCharacterRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetOutcomeType(outcome.TargettedCharacterRequirement.OutcomeType);
					}
					if (outcome.TargettedCharacterRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetItemTarget(outcome.TargettedCharacterRequirement.ItemTarget);
					}
					if (outcome.TargettedCharacterRequirement.Goal != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetGoal(outcome.TargettedCharacterRequirement.Goal);
					}
					if (outcome.TargettedCharacterRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetCheckForAnyCharacterInHousehold(outcome.TargettedCharacterRequirement.CheckForAnyCharacterInHousehold);
					}
					if (outcome.TargettedCharacterRequirement.Score != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetScore(outcome.TargettedCharacterRequirement.Score);
					}
					if (outcome.TargettedCharacterRequirement.MaximumScoreValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetMaximumScoreValue(outcome.TargettedCharacterRequirement.MaximumScoreValue);
					}
					if (outcome.TargettedCharacterRequirement.CharacterRequirement != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetCharacterRequirement(outcome.TargettedCharacterRequirement.CharacterRequirement);
					}
					if (outcome.TargettedCharacterRequirement.ModelType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetModelType(outcome.TargettedCharacterRequirement.ModelType);
					}
					if (outcome.TargettedCharacterRequirement.LocatorTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetLocatorTag(outcome.TargettedCharacterRequirement.LocatorTag);
					}
					if (outcome.TargettedCharacterRequirement.LifeStage != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetLifeStage(outcome.TargettedCharacterRequirement.LifeStage);
					}
					if (outcome.TargettedCharacterRequirement.EmotionToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetEmotionToIgnore(outcome.TargettedCharacterRequirement.EmotionToIgnore);
					}
					if (outcome.TargettedCharacterRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetDays(outcome.TargettedCharacterRequirement.Days);
					}
					if (outcome.TargettedCharacterRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetSuccessRateBaseLevel(outcome.TargettedCharacterRequirement.SuccessRateBaseLevel);
					}
					if (outcome.TargettedCharacterRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetCharacterConversationRole(outcome.TargettedCharacterRequirement.CharacterConversationRole);
					}
					if (outcome.TargettedCharacterRequirement.ConversationTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetConversationTag(outcome.TargettedCharacterRequirement.ConversationTag);
					}
					if (outcome.TargettedCharacterRequirement.CheckOnlyIdleCharacters)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetCheckOnlyIdleCharacters(outcome.TargettedCharacterRequirement.CheckOnlyIdleCharacters);
					}
					if (outcome.TargettedCharacterRequirement.MustBeDifferentActions)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetMustBeDifferentActions(outcome.TargettedCharacterRequirement.MustBeDifferentActions);
					}
					if (outcome.TargettedCharacterRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetMultipleRequirementConditionType(outcome.TargettedCharacterRequirement.MultipleRequirementConditionType);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueMinIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetRandomValueMinIsDynamic(outcome.TargettedCharacterRequirement.RandomValueMinIsDynamic);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueMaxIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetRandomValueMaxIsDynamic(outcome.TargettedCharacterRequirement.RandomValueMaxIsDynamic);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueMin != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetRandomValueMin(outcome.TargettedCharacterRequirement.RandomValueMin);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueMax != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetRandomValueMax(outcome.TargettedCharacterRequirement.RandomValueMax);
					}
					if (outcome.TargettedCharacterRequirement.RandomValueWeighted)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetRandomValueWeighted(outcome.TargettedCharacterRequirement.RandomValueWeighted);
					}
					if (outcome.TargettedCharacterRequirement.RoundToInt)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetRoundToInt(outcome.TargettedCharacterRequirement.RoundToInt);
					}
					if (outcome.TargettedCharacterRequirement.TogetherCardMustSucceed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetTogetherCardMustSucceed(outcome.TargettedCharacterRequirement.TogetherCardMustSucceed);
					}
					if (outcome.TargettedCharacterRequirement.SpecialLot != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetSpecialLot(outcome.TargettedCharacterRequirement.SpecialLot);
					}
					if (outcome.TargettedCharacterRequirement.Gender != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetGender(outcome.TargettedCharacterRequirement.Gender);
					}
					if (outcome.TargettedCharacterRequirement.CommunityBundle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetCommunityBundle(outcome.TargettedCharacterRequirement.CommunityBundle);
					}
					if (outcome.TargettedCharacterRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetStorytellerBool(outcome.TargettedCharacterRequirement.StorytellerBool);
					}
					if (outcome.TargettedCharacterRequirement.Level != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetLevel(outcome.TargettedCharacterRequirement.Level);
					}
					if (outcome.TargettedCharacterRequirement.DoNotUseForTargetting)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetDoNotUseForTargetting(outcome.TargettedCharacterRequirement.DoNotUseForTargetting);
					}
					if (outcome.TargettedCharacterRequirement.TownAutonomyRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetTownAutonomyRule(outcome.TargettedCharacterRequirement.TownAutonomyRule);
					}
					if (outcome.TargettedCharacterRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetTownAutonomyDestinationState(outcome.TargettedCharacterRequirement.TownAutonomyDestinationState);
					}
					if (outcome.TargettedCharacterRequirement.LotItemLayer != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetLotItemLayer(outcome.TargettedCharacterRequirement.LotItemLayer);
					}
					if (outcome.TargettedCharacterRequirement.FastTravelMethod != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetFastTravelMethod(outcome.TargettedCharacterRequirement.FastTravelMethod);
					}
					if (outcome.TargettedCharacterRequirement.ItemFinderRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetItemFinderRule(outcome.TargettedCharacterRequirement.ItemFinderRule);
					}
					if (outcome.TargettedCharacterRequirement.ItemSlotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetItemSlotType(outcome.TargettedCharacterRequirement.ItemSlotType);
					}
					if (outcome.TargettedCharacterRequirement.AllSlotMustBeAvailable)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetAllSlotMustBeAvailable(outcome.TargettedCharacterRequirement.AllSlotMustBeAvailable);
					}
					if (outcome.TargettedCharacterRequirement.CharacterGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetCharacterGUID(outcome.TargettedCharacterRequirement.CharacterGUID);
					}
					if (outcome.TargettedCharacterRequirement.MustBeTrue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetMustBeTrue(outcome.TargettedCharacterRequirement.MustBeTrue);
					}
					if (outcome.TargettedCharacterRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetItemSpawnerGroup(outcome.TargettedCharacterRequirement.ItemSpawnerGroup);
					}
					if (outcome.TargettedCharacterRequirement.FromCollection != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetFromCollection(outcome.TargettedCharacterRequirement.FromCollection);
					}
					if (outcome.TargettedCharacterRequirement.DistanceFromLot != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetDistanceFromLot(outcome.TargettedCharacterRequirement.DistanceFromLot);
					}
					if (outcome.TargettedCharacterRequirement.WithCurrentGroup)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetWithCurrentGroup(outcome.TargettedCharacterRequirement.WithCurrentGroup);
					}
					if (outcome.TargettedCharacterRequirement.WithAnyCharacter)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).TargettedCharacterRequirement.SetWithAnyCharacter(outcome.TargettedCharacterRequirement.WithAnyCharacter);
					}
				}
				if (outcome.IsGenericEmotion)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetIsGenericEmotion(outcome.IsGenericEmotion);
				}
				if (outcome.Emotion != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetEmotion(outcome.Emotion);
				}
				if (outcome.ExperienceToLevelUpPercentage != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetExperienceToLevelUpPercentage(outcome.ExperienceToLevelUpPercentage);
				}
				if (outcome.IsSkillRangeValues)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetIsSkillRangeValues(outcome.IsSkillRangeValues);
				}
				if (outcome.SkillLevelRule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSkillLevelRule(outcome.SkillLevelRule);
				}
				if (outcome.SkillLevelValue != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSkillLevelValue(outcome.SkillLevelValue);
				}
				if (outcome.StartSkillLevelValue != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetStartSkillLevelValue(outcome.StartSkillLevelValue);
				}
				if (outcome.EndSkillLevelValue != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetEndSkillLevelValue(outcome.EndSkillLevelValue);
				}
				if (outcome.EmotionType != EmotionsInControl.None)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetEmotionType(outcome.EmotionType);
				}
				if (outcome.ConsumeEmotionHasRules)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetConsumeEmotionHasRules(outcome.ConsumeEmotionHasRules);
				}
				if (outcome.ConsumeEmotionRule != ComparaisonOperator.LessThan)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetConsumeEmotionRule(outcome.ConsumeEmotionRule);
				}
				if (outcome.ConsumeEmotionRuleValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetConsumeEmotionRuleValue(outcome.ConsumeEmotionRuleValue);
				}
				if (outcome.Secret != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSecret(outcome.Secret);
				}
				if (outcome.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetAffectedOccupation(outcome.AffectedOccupation);
				}
				if (outcome.AffectedOccupationRequirements != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_SetArraySize(outcome.AffectedOccupationRequirements.Length);
					for (int num22 = 0; num22 < outcome.AffectedOccupationRequirements.Length; num22++)
					{
						ContextRequirement contextRequirement6 = outcome.AffectedOccupationRequirements[num22];
						ulong gUID27 = contextRequirement6.GUID;
						if (contextRequirement6.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetGUID(contextRequirement6.GUID);
						}
						if (contextRequirement6.Type != ContextRequirementType.Undefined)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetType(contextRequirement6.Type);
						}
						if (contextRequirement6.IgnoringSelf)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetIgnoringSelf(contextRequirement6.IgnoringSelf);
						}
						if (contextRequirement6.OneSideOfPairMustBeInHousehold)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement6.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement6.RecentAction != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetRecentAction(contextRequirement6.RecentAction);
						}
						if (contextRequirement6.RelationshipLabel != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetRelationshipLabel(contextRequirement6.RelationshipLabel);
						}
						if (contextRequirement6.RelationshipLabelUseEquivalences)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetRelationshipLabelUseEquivalences(contextRequirement6.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement6.WithRelationshipLabel != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetWithRelationshipLabel(contextRequirement6.WithRelationshipLabel);
						}
						if (contextRequirement6.OtherCharacterMustBeInHousehold)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetOtherCharacterMustBeInHousehold(contextRequirement6.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement6.OtherCharacterMustNotBeInHousehold)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement6.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement6.Skill != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetSkill(contextRequirement6.Skill);
						}
						if (contextRequirement6.ItemSkinType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetItemSkinType(contextRequirement6.ItemSkinType);
						}
						if (contextRequirement6.SkinSkillRequirementProperty != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetSkinSkillRequirementProperty(contextRequirement6.SkinSkillRequirementProperty);
						}
						if (contextRequirement6.InteractionSkin != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetInteractionSkin(contextRequirement6.InteractionSkin);
						}
						if (contextRequirement6.IgnoreKnowledgeSkills)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetIgnoreKnowledgeSkills(contextRequirement6.IgnoreKnowledgeSkills);
						}
						if (contextRequirement6.WithLevelRequirement)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetWithLevelRequirement(contextRequirement6.WithLevelRequirement);
						}
						if (contextRequirement6.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetSkillLevelingRequirementRule(contextRequirement6.SkillLevelingRequirementRule);
						}
						if (contextRequirement6.SkillLevelingRequirementValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetSkillLevelingRequirementValue(contextRequirement6.SkillLevelingRequirementValue);
						}
						if (contextRequirement6.Want != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetWant(contextRequirement6.Want);
						}
						if (contextRequirement6.Aura != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetAura(contextRequirement6.Aura);
						}
						if (contextRequirement6.Occupation != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetOccupation(contextRequirement6.Occupation);
						}
						if (contextRequirement6.OccupationType != SchoolJobTypes.Job)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetOccupationType(contextRequirement6.OccupationType);
						}
						if (contextRequirement6.OccupationUnlockable != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetOccupationUnlockable(contextRequirement6.OccupationUnlockable);
						}
						if (contextRequirement6.IsUnlockableFromPresentOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetIsUnlockableFromPresentOccupation(contextRequirement6.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement6.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetOccupationFrom(contextRequirement6.OccupationFrom);
						}
						if (contextRequirement6.MinLevel != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetMinLevel(contextRequirement6.MinLevel);
						}
						if (contextRequirement6.CompanyTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetCompanyTag(contextRequirement6.CompanyTag);
						}
						if (contextRequirement6.Company != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetCompany(contextRequirement6.Company);
						}
						if (contextRequirement6.Domain != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetDomain(contextRequirement6.Domain);
						}
						if (contextRequirement6.Interaction != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetInteraction(contextRequirement6.Interaction);
						}
						if (contextRequirement6.InteractionGroup != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetInteractionGroup(contextRequirement6.InteractionGroup);
						}
						if (contextRequirement6.InteractionGroupToIgnore != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetInteractionGroupToIgnore(contextRequirement6.InteractionGroupToIgnore);
						}
						if (contextRequirement6.ItemState != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetItemState(contextRequirement6.ItemState);
						}
						if (contextRequirement6.PersonalityTrait != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetPersonalityTrait(contextRequirement6.PersonalityTrait);
						}
						if (contextRequirement6.OtherPersonalityTrait != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetOtherPersonalityTrait(contextRequirement6.OtherPersonalityTrait);
						}
						if (contextRequirement6.PersonalityTraitCategory != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetPersonalityTraitCategory(contextRequirement6.PersonalityTraitCategory);
						}
						if (contextRequirement6.LotType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetLotType(contextRequirement6.LotType);
						}
						if (contextRequirement6.IsLotTypeForbidden)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetIsLotTypeForbidden(contextRequirement6.IsLotTypeForbidden);
						}
						if (contextRequirement6.Need != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetNeed(contextRequirement6.Need);
						}
						if (contextRequirement6.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetRandomSeedType(contextRequirement6.RandomSeedType);
						}
						if (contextRequirement6.ValueFrom != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetValueFrom(contextRequirement6.ValueFrom);
						}
						if (contextRequirement6.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement6.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement6.Emotion != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetEmotion(contextRequirement6.Emotion);
						}
						if (contextRequirement6.PositiveEmotion)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetPositiveEmotion(contextRequirement6.PositiveEmotion);
						}
						if (contextRequirement6.BrainLogicGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetBrainLogicGUID(contextRequirement6.BrainLogicGUID);
						}
						if (contextRequirement6.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetEmotionsInControl(contextRequirement6.EmotionsInControl);
						}
						if (contextRequirement6.BodySlider != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetBodySlider(contextRequirement6.BodySlider);
						}
						if (contextRequirement6.TogetherCard != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetTogetherCard(contextRequirement6.TogetherCard);
						}
						if (contextRequirement6.TogetherCardCategory != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetTogetherCardCategory(contextRequirement6.TogetherCardCategory);
						}
						if (contextRequirement6.CheckLevelValue)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetCheckLevelValue(contextRequirement6.CheckLevelValue);
						}
						if (contextRequirement6.Rule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetRule(contextRequirement6.Rule);
						}
						if (contextRequirement6.Value != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetValue(contextRequirement6.Value);
						}
						if (contextRequirement6.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetNumberOfItemsRule(contextRequirement6.NumberOfItemsRule);
						}
						if (contextRequirement6.NumberOfItemsValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetNumberOfItemsValue(contextRequirement6.NumberOfItemsValue);
						}
						if (contextRequirement6.MinutesValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetMinutesValue(contextRequirement6.MinutesValue);
						}
						if (contextRequirement6.TimeOfDayMinimum != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetTimeOfDayMinimum(contextRequirement6.TimeOfDayMinimum);
						}
						if (contextRequirement6.TimeOfDayMaximum != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetTimeOfDayMaximum(contextRequirement6.TimeOfDayMaximum);
						}
						if (contextRequirement6.MemoryType != MemoryLogType.Action)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetMemoryType(contextRequirement6.MemoryType);
						}
						if (contextRequirement6.Interval != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetInterval(contextRequirement6.Interval);
						}
						if (contextRequirement6.CheckInside)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetCheckInside(contextRequirement6.CheckInside);
						}
						if (contextRequirement6.TargettingSpecificItemTag)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetTargettingSpecificItemTag(contextRequirement6.TargettingSpecificItemTag);
						}
						if (contextRequirement6.CatalogueItem != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetCatalogueItem(contextRequirement6.CatalogueItem);
						}
						if (contextRequirement6.CatalogueItemTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetCatalogueItemTag(contextRequirement6.CatalogueItemTag);
						}
						if (contextRequirement6.TargettingSpecificItemSkin)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetTargettingSpecificItemSkin(contextRequirement6.TargettingSpecificItemSkin);
						}
						if (contextRequirement6.ItemSkin != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetItemSkin(contextRequirement6.ItemSkin);
						}
						if (contextRequirement6.TargettingSpecificItemSkinProperty)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetTargettingSpecificItemSkinProperty(contextRequirement6.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement6.SkinPropertyTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetSkinPropertyTag(contextRequirement6.SkinPropertyTag);
						}
						if (contextRequirement6.Price != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetPrice(contextRequirement6.Price);
						}
						if (contextRequirement6.Equipment != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetEquipment(contextRequirement6.Equipment);
						}
						if (contextRequirement6.EquipmentTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetEquipmentTag(contextRequirement6.EquipmentTag);
						}
						if (contextRequirement6.NewspaperArticle != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetNewspaperArticle(contextRequirement6.NewspaperArticle);
						}
						if (contextRequirement6.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement6.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement6.TimePeriodSinceInMinutes != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetTimePeriodSinceInMinutes(contextRequirement6.TimePeriodSinceInMinutes);
						}
						if (contextRequirement6.OnlyCheckActiveOccupations)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetOnlyCheckActiveOccupations(contextRequirement6.OnlyCheckActiveOccupations);
						}
						if (contextRequirement6.KnownInformation != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetKnownInformation(contextRequirement6.KnownInformation);
						}
						if (contextRequirement6.Letter != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetLetter(contextRequirement6.Letter);
						}
						if (contextRequirement6.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetSocialActivityCharacterState(contextRequirement6.SocialActivityCharacterState);
						}
						if (contextRequirement6.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetSocialClusterCharacterStatus(contextRequirement6.SocialClusterCharacterStatus);
						}
						if (contextRequirement6.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetSocialClusterStatus(contextRequirement6.SocialClusterStatus);
						}
						if (contextRequirement6.Secret != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetSecret(contextRequirement6.Secret);
						}
						if (contextRequirement6.StatusEffect != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetStatusEffect(contextRequirement6.StatusEffect);
						}
						if (contextRequirement6.OutcomeType != OutcomeType.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetOutcomeType(contextRequirement6.OutcomeType);
						}
						if (contextRequirement6.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetItemTarget(contextRequirement6.ItemTarget);
						}
						if (contextRequirement6.Goal != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetGoal(contextRequirement6.Goal);
						}
						if (contextRequirement6.CheckForAnyCharacterInHousehold)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetCheckForAnyCharacterInHousehold(contextRequirement6.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement6.Score != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetScore(contextRequirement6.Score);
						}
						if (contextRequirement6.MaximumScoreValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetMaximumScoreValue(contextRequirement6.MaximumScoreValue);
						}
						if (contextRequirement6.CharacterRequirement != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetCharacterRequirement(contextRequirement6.CharacterRequirement);
						}
						if (contextRequirement6.ModelType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetModelType(contextRequirement6.ModelType);
						}
						if (contextRequirement6.LocatorTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetLocatorTag(contextRequirement6.LocatorTag);
						}
						if (contextRequirement6.LifeStage != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetLifeStage(contextRequirement6.LifeStage);
						}
						if (contextRequirement6.EmotionToIgnore != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetEmotionToIgnore(contextRequirement6.EmotionToIgnore);
						}
						if (contextRequirement6.Days != ScheduleDaysOfWeek.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetDays(contextRequirement6.Days);
						}
						if (contextRequirement6.SuccessRateBaseLevel != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetSuccessRateBaseLevel(contextRequirement6.SuccessRateBaseLevel);
						}
						if (contextRequirement6.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetCharacterConversationRole(contextRequirement6.CharacterConversationRole);
						}
						if (contextRequirement6.ConversationTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetConversationTag(contextRequirement6.ConversationTag);
						}
						if (contextRequirement6.CheckOnlyIdleCharacters)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetCheckOnlyIdleCharacters(contextRequirement6.CheckOnlyIdleCharacters);
						}
						if (contextRequirement6.MustBeDifferentActions)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetMustBeDifferentActions(contextRequirement6.MustBeDifferentActions);
						}
						if (contextRequirement6.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetMultipleRequirementConditionType(contextRequirement6.MultipleRequirementConditionType);
						}
						if (contextRequirement6.RandomValueMinIsDynamic)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetRandomValueMinIsDynamic(contextRequirement6.RandomValueMinIsDynamic);
						}
						if (contextRequirement6.RandomValueMaxIsDynamic)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetRandomValueMaxIsDynamic(contextRequirement6.RandomValueMaxIsDynamic);
						}
						if (contextRequirement6.RandomValueMin != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetRandomValueMin(contextRequirement6.RandomValueMin);
						}
						if (contextRequirement6.RandomValueMax != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetRandomValueMax(contextRequirement6.RandomValueMax);
						}
						if (contextRequirement6.RandomValueWeighted)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetRandomValueWeighted(contextRequirement6.RandomValueWeighted);
						}
						if (contextRequirement6.RoundToInt)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetRoundToInt(contextRequirement6.RoundToInt);
						}
						if (contextRequirement6.TogetherCardMustSucceed)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetTogetherCardMustSucceed(contextRequirement6.TogetherCardMustSucceed);
						}
						if (contextRequirement6.SpecialLot != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetSpecialLot(contextRequirement6.SpecialLot);
						}
						if (contextRequirement6.Gender != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetGender(contextRequirement6.Gender);
						}
						if (contextRequirement6.CommunityBundle != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetCommunityBundle(contextRequirement6.CommunityBundle);
						}
						if (contextRequirement6.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetStorytellerBool(contextRequirement6.StorytellerBool);
						}
						if (contextRequirement6.Level != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetLevel(contextRequirement6.Level);
						}
						if (contextRequirement6.DoNotUseForTargetting)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetDoNotUseForTargetting(contextRequirement6.DoNotUseForTargetting);
						}
						if (contextRequirement6.TownAutonomyRule != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetTownAutonomyRule(contextRequirement6.TownAutonomyRule);
						}
						if (contextRequirement6.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetTownAutonomyDestinationState(contextRequirement6.TownAutonomyDestinationState);
						}
						if (contextRequirement6.LotItemLayer != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetLotItemLayer(contextRequirement6.LotItemLayer);
						}
						if (contextRequirement6.FastTravelMethod != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetFastTravelMethod(contextRequirement6.FastTravelMethod);
						}
						if (contextRequirement6.ItemFinderRule != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetItemFinderRule(contextRequirement6.ItemFinderRule);
						}
						if (contextRequirement6.ItemSlotType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetItemSlotType(contextRequirement6.ItemSlotType);
						}
						if (contextRequirement6.AllSlotMustBeAvailable)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetAllSlotMustBeAvailable(contextRequirement6.AllSlotMustBeAvailable);
						}
						if (contextRequirement6.CharacterGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetCharacterGUID(contextRequirement6.CharacterGUID);
						}
						if (contextRequirement6.MustBeTrue)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetMustBeTrue(contextRequirement6.MustBeTrue);
						}
						if (contextRequirement6.ItemSpawnerGroup != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetItemSpawnerGroup(contextRequirement6.ItemSpawnerGroup);
						}
						if (contextRequirement6.FromCollection != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetFromCollection(contextRequirement6.FromCollection);
						}
						if (contextRequirement6.DistanceFromLot != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetDistanceFromLot(contextRequirement6.DistanceFromLot);
						}
						if (contextRequirement6.WithCurrentGroup)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetWithCurrentGroup(contextRequirement6.WithCurrentGroup);
						}
						if (contextRequirement6.WithAnyCharacter)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).AffectedOccupationRequirements_GetArrayElement(num22, gUID27)
								.SetWithAnyCharacter(contextRequirement6.WithAnyCharacter);
						}
					}
				}
				if (outcome.OccupationOffers != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OccupationOffers_SetArraySize(outcome.OccupationOffers.Length);
					for (int num23 = 0; num23 < outcome.OccupationOffers.Length; num23++)
					{
						UlongAndGuid ulongAndGuid17 = outcome.OccupationOffers[num23];
						ulong gUID28 = ulongAndGuid17.GUID;
						if (ulongAndGuid17.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OccupationOffers_GetArrayElement(num23, gUID28)
								.SetGUID(ulongAndGuid17.GUID);
						}
						if (ulongAndGuid17.Value != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OccupationOffers_GetArrayElement(num23, gUID28)
								.SetValue(ulongAndGuid17.Value);
						}
					}
				}
				if (outcome.Company != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCompany(outcome.Company);
				}
				if (outcome.Unlockable != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetUnlockable(outcome.Unlockable);
				}
				if (outcome.NumberOfVacationDays != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetNumberOfVacationDays(outcome.NumberOfVacationDays);
				}
				if (outcome.StayInCurrentInteraction)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetStayInCurrentInteraction(outcome.StayInCurrentInteraction);
				}
				if (outcome.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetItemTarget(outcome.ItemTarget);
				}
				if (outcome.GiveMoney)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetGiveMoney(outcome.GiveMoney);
				}
				if (outcome.BodyLocatorGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetBodyLocatorGUID(outcome.BodyLocatorGUID);
				}
				if (outcome.MakeTakenItemCreatedItem)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetMakeTakenItemCreatedItem(outcome.MakeTakenItemCreatedItem);
				}
				if (outcome.InjectSkinFromItemIntoInteraction)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetInjectSkinFromItemIntoInteraction(outcome.InjectSkinFromItemIntoInteraction);
				}
				if (outcome.MakeItemPlacedOnClickedItem)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetMakeItemPlacedOnClickedItem(outcome.MakeItemPlacedOnClickedItem);
				}
				if (outcome.InjectSkinnedSkin)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetInjectSkinnedSkin(outcome.InjectSkinnedSkin);
				}
				if (outcome.SkinPropertyTagToGrabSkinFrom != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSkinPropertyTagToGrabSkinFrom(outcome.SkinPropertyTagToGrabSkinFrom);
				}
				if (outcome.Duration != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetDuration(outcome.Duration);
				}
				if (outcome.PullCovers)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetPullCovers(outcome.PullCovers);
				}
				if (outcome.RemoveFromDeformation)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetRemoveFromDeformation(outcome.RemoveFromDeformation);
				}
				if (outcome.ItemDirtinessLogic != ActionTiming.Start)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetItemDirtinessLogic(outcome.ItemDirtinessLogic);
				}
				if (outcome.SkinToInject != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSkinToInject(outcome.SkinToInject);
				}
				if (outcome.ItemSkinType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetItemSkinType(outcome.ItemSkinType);
				}
				if (outcome.SkinSkillRequirementProperty != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSkinSkillRequirementProperty(outcome.SkinSkillRequirementProperty);
				}
				if (outcome.AudioContainerSkinTag != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetAudioContainerSkinTag(outcome.AudioContainerSkinTag);
				}
				if (outcome.Equipment != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetEquipment(outcome.Equipment);
				}
				if (outcome.NeedToAffect != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetNeedToAffect(outcome.NeedToAffect);
				}
				if (outcome.NeedsToAffect != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).NeedsToAffect_SetArraySize(outcome.NeedsToAffect.Length);
					for (int num24 = 0; num24 < outcome.NeedsToAffect.Length; num24++)
					{
						UlongAndGuid ulongAndGuid18 = outcome.NeedsToAffect[num24];
						ulong gUID29 = ulongAndGuid18.GUID;
						if (ulongAndGuid18.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).NeedsToAffect_GetArrayElement(num24, gUID29)
								.SetGUID(ulongAndGuid18.GUID);
						}
						if (ulongAndGuid18.Value != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).NeedsToAffect_GetArrayElement(num24, gUID29)
								.SetValue(ulongAndGuid18.Value);
						}
					}
				}
				if (outcome.StatusEffectGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetStatusEffectGUID(outcome.StatusEffectGUID);
				}
				if (outcome.StatusEffectHasOverrideDuration)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetStatusEffectHasOverrideDuration(outcome.StatusEffectHasOverrideDuration);
				}
				if (outcome.StatusEffectOverrideDuration != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetStatusEffectOverrideDuration(outcome.StatusEffectOverrideDuration);
				}
				if (outcome.ShowStatusEffectAdded)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetShowStatusEffectAdded(outcome.ShowStatusEffectAdded);
				}
				if (outcome.PersonalityExperienceGained != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetPersonalityExperienceGained(outcome.PersonalityExperienceGained);
				}
				if (outcome.BasedOnVariable)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetBasedOnVariable(outcome.BasedOnVariable);
				}
				if (outcome.VariableRequirement != null)
				{
					if (outcome.VariableRequirement.GUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetGUID(outcome.VariableRequirement.GUID);
					}
					if (outcome.VariableRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetType(outcome.VariableRequirement.Type);
					}
					if (outcome.VariableRequirement.IgnoringSelf)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetIgnoringSelf(outcome.VariableRequirement.IgnoringSelf);
					}
					if (outcome.VariableRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetOneSideOfPairMustBeInHousehold(outcome.VariableRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (outcome.VariableRequirement.RecentAction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetRecentAction(outcome.VariableRequirement.RecentAction);
					}
					if (outcome.VariableRequirement.RelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetRelationshipLabel(outcome.VariableRequirement.RelationshipLabel);
					}
					if (outcome.VariableRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetRelationshipLabelUseEquivalences(outcome.VariableRequirement.RelationshipLabelUseEquivalences);
					}
					if (outcome.VariableRequirement.WithRelationshipLabel != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetWithRelationshipLabel(outcome.VariableRequirement.WithRelationshipLabel);
					}
					if (outcome.VariableRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetOtherCharacterMustBeInHousehold(outcome.VariableRequirement.OtherCharacterMustBeInHousehold);
					}
					if (outcome.VariableRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetOtherCharacterMustNotBeInHousehold(outcome.VariableRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (outcome.VariableRequirement.Skill != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetSkill(outcome.VariableRequirement.Skill);
					}
					if (outcome.VariableRequirement.ItemSkinType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetItemSkinType(outcome.VariableRequirement.ItemSkinType);
					}
					if (outcome.VariableRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetSkinSkillRequirementProperty(outcome.VariableRequirement.SkinSkillRequirementProperty);
					}
					if (outcome.VariableRequirement.InteractionSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetInteractionSkin(outcome.VariableRequirement.InteractionSkin);
					}
					if (outcome.VariableRequirement.IgnoreKnowledgeSkills)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetIgnoreKnowledgeSkills(outcome.VariableRequirement.IgnoreKnowledgeSkills);
					}
					if (outcome.VariableRequirement.WithLevelRequirement)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetWithLevelRequirement(outcome.VariableRequirement.WithLevelRequirement);
					}
					if (outcome.VariableRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetSkillLevelingRequirementRule(outcome.VariableRequirement.SkillLevelingRequirementRule);
					}
					if (outcome.VariableRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetSkillLevelingRequirementValue(outcome.VariableRequirement.SkillLevelingRequirementValue);
					}
					if (outcome.VariableRequirement.Want != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetWant(outcome.VariableRequirement.Want);
					}
					if (outcome.VariableRequirement.Aura != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetAura(outcome.VariableRequirement.Aura);
					}
					if (outcome.VariableRequirement.Occupation != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetOccupation(outcome.VariableRequirement.Occupation);
					}
					if (outcome.VariableRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetOccupationType(outcome.VariableRequirement.OccupationType);
					}
					if (outcome.VariableRequirement.OccupationUnlockable != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetOccupationUnlockable(outcome.VariableRequirement.OccupationUnlockable);
					}
					if (outcome.VariableRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetIsUnlockableFromPresentOccupation(outcome.VariableRequirement.IsUnlockableFromPresentOccupation);
					}
					if (outcome.VariableRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetOccupationFrom(outcome.VariableRequirement.OccupationFrom);
					}
					if (outcome.VariableRequirement.MinLevel != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetMinLevel(outcome.VariableRequirement.MinLevel);
					}
					if (outcome.VariableRequirement.CompanyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetCompanyTag(outcome.VariableRequirement.CompanyTag);
					}
					if (outcome.VariableRequirement.Company != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetCompany(outcome.VariableRequirement.Company);
					}
					if (outcome.VariableRequirement.Domain != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetDomain(outcome.VariableRequirement.Domain);
					}
					if (outcome.VariableRequirement.Interaction != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetInteraction(outcome.VariableRequirement.Interaction);
					}
					if (outcome.VariableRequirement.InteractionGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetInteractionGroup(outcome.VariableRequirement.InteractionGroup);
					}
					if (outcome.VariableRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetInteractionGroupToIgnore(outcome.VariableRequirement.InteractionGroupToIgnore);
					}
					if (outcome.VariableRequirement.ItemState != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetItemState(outcome.VariableRequirement.ItemState);
					}
					if (outcome.VariableRequirement.PersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetPersonalityTrait(outcome.VariableRequirement.PersonalityTrait);
					}
					if (outcome.VariableRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetOtherPersonalityTrait(outcome.VariableRequirement.OtherPersonalityTrait);
					}
					if (outcome.VariableRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetPersonalityTraitCategory(outcome.VariableRequirement.PersonalityTraitCategory);
					}
					if (outcome.VariableRequirement.LotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetLotType(outcome.VariableRequirement.LotType);
					}
					if (outcome.VariableRequirement.IsLotTypeForbidden)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetIsLotTypeForbidden(outcome.VariableRequirement.IsLotTypeForbidden);
					}
					if (outcome.VariableRequirement.Need != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetNeed(outcome.VariableRequirement.Need);
					}
					if (outcome.VariableRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetRandomSeedType(outcome.VariableRequirement.RandomSeedType);
					}
					if (outcome.VariableRequirement.ValueFrom != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetValueFrom(outcome.VariableRequirement.ValueFrom);
					}
					if (outcome.VariableRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetNumberOfSkillsToHaveLeveled(outcome.VariableRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (outcome.VariableRequirement.Emotion != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetEmotion(outcome.VariableRequirement.Emotion);
					}
					if (outcome.VariableRequirement.PositiveEmotion)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetPositiveEmotion(outcome.VariableRequirement.PositiveEmotion);
					}
					if (outcome.VariableRequirement.BrainLogicGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetBrainLogicGUID(outcome.VariableRequirement.BrainLogicGUID);
					}
					if (outcome.VariableRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetEmotionsInControl(outcome.VariableRequirement.EmotionsInControl);
					}
					if (outcome.VariableRequirement.BodySlider != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetBodySlider(outcome.VariableRequirement.BodySlider);
					}
					if (outcome.VariableRequirement.TogetherCard != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetTogetherCard(outcome.VariableRequirement.TogetherCard);
					}
					if (outcome.VariableRequirement.TogetherCardCategory != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetTogetherCardCategory(outcome.VariableRequirement.TogetherCardCategory);
					}
					if (outcome.VariableRequirement.CheckLevelValue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetCheckLevelValue(outcome.VariableRequirement.CheckLevelValue);
					}
					if (outcome.VariableRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetRule(outcome.VariableRequirement.Rule);
					}
					if (outcome.VariableRequirement.Value != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetValue(outcome.VariableRequirement.Value);
					}
					if (outcome.VariableRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetNumberOfItemsRule(outcome.VariableRequirement.NumberOfItemsRule);
					}
					if (outcome.VariableRequirement.NumberOfItemsValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetNumberOfItemsValue(outcome.VariableRequirement.NumberOfItemsValue);
					}
					if (outcome.VariableRequirement.MinutesValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetMinutesValue(outcome.VariableRequirement.MinutesValue);
					}
					if (outcome.VariableRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetTimeOfDayMinimum(outcome.VariableRequirement.TimeOfDayMinimum);
					}
					if (outcome.VariableRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetTimeOfDayMaximum(outcome.VariableRequirement.TimeOfDayMaximum);
					}
					if (outcome.VariableRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetMemoryType(outcome.VariableRequirement.MemoryType);
					}
					if (outcome.VariableRequirement.Interval != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetInterval(outcome.VariableRequirement.Interval);
					}
					if (outcome.VariableRequirement.CheckInside)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetCheckInside(outcome.VariableRequirement.CheckInside);
					}
					if (outcome.VariableRequirement.TargettingSpecificItemTag)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetTargettingSpecificItemTag(outcome.VariableRequirement.TargettingSpecificItemTag);
					}
					if (outcome.VariableRequirement.CatalogueItem != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetCatalogueItem(outcome.VariableRequirement.CatalogueItem);
					}
					if (outcome.VariableRequirement.CatalogueItemTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetCatalogueItemTag(outcome.VariableRequirement.CatalogueItemTag);
					}
					if (outcome.VariableRequirement.TargettingSpecificItemSkin)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetTargettingSpecificItemSkin(outcome.VariableRequirement.TargettingSpecificItemSkin);
					}
					if (outcome.VariableRequirement.ItemSkin != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetItemSkin(outcome.VariableRequirement.ItemSkin);
					}
					if (outcome.VariableRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetTargettingSpecificItemSkinProperty(outcome.VariableRequirement.TargettingSpecificItemSkinProperty);
					}
					if (outcome.VariableRequirement.SkinPropertyTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetSkinPropertyTag(outcome.VariableRequirement.SkinPropertyTag);
					}
					if (outcome.VariableRequirement.Price != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetPrice(outcome.VariableRequirement.Price);
					}
					if (outcome.VariableRequirement.Equipment != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetEquipment(outcome.VariableRequirement.Equipment);
					}
					if (outcome.VariableRequirement.EquipmentTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetEquipmentTag(outcome.VariableRequirement.EquipmentTag);
					}
					if (outcome.VariableRequirement.NewspaperArticle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetNewspaperArticle(outcome.VariableRequirement.NewspaperArticle);
					}
					if (outcome.VariableRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetNumberOfIssuesSinceLastPublished(outcome.VariableRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (outcome.VariableRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetTimePeriodSinceInMinutes(outcome.VariableRequirement.TimePeriodSinceInMinutes);
					}
					if (outcome.VariableRequirement.OnlyCheckActiveOccupations)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetOnlyCheckActiveOccupations(outcome.VariableRequirement.OnlyCheckActiveOccupations);
					}
					if (outcome.VariableRequirement.KnownInformation != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetKnownInformation(outcome.VariableRequirement.KnownInformation);
					}
					if (outcome.VariableRequirement.Letter != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetLetter(outcome.VariableRequirement.Letter);
					}
					if (outcome.VariableRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetSocialActivityCharacterState(outcome.VariableRequirement.SocialActivityCharacterState);
					}
					if (outcome.VariableRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetSocialClusterCharacterStatus(outcome.VariableRequirement.SocialClusterCharacterStatus);
					}
					if (outcome.VariableRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetSocialClusterStatus(outcome.VariableRequirement.SocialClusterStatus);
					}
					if (outcome.VariableRequirement.Secret != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetSecret(outcome.VariableRequirement.Secret);
					}
					if (outcome.VariableRequirement.StatusEffect != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetStatusEffect(outcome.VariableRequirement.StatusEffect);
					}
					if (outcome.VariableRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetOutcomeType(outcome.VariableRequirement.OutcomeType);
					}
					if (outcome.VariableRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetItemTarget(outcome.VariableRequirement.ItemTarget);
					}
					if (outcome.VariableRequirement.Goal != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetGoal(outcome.VariableRequirement.Goal);
					}
					if (outcome.VariableRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetCheckForAnyCharacterInHousehold(outcome.VariableRequirement.CheckForAnyCharacterInHousehold);
					}
					if (outcome.VariableRequirement.Score != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetScore(outcome.VariableRequirement.Score);
					}
					if (outcome.VariableRequirement.MaximumScoreValue != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetMaximumScoreValue(outcome.VariableRequirement.MaximumScoreValue);
					}
					if (outcome.VariableRequirement.CharacterRequirement != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetCharacterRequirement(outcome.VariableRequirement.CharacterRequirement);
					}
					if (outcome.VariableRequirement.ModelType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetModelType(outcome.VariableRequirement.ModelType);
					}
					if (outcome.VariableRequirement.LocatorTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetLocatorTag(outcome.VariableRequirement.LocatorTag);
					}
					if (outcome.VariableRequirement.LifeStage != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetLifeStage(outcome.VariableRequirement.LifeStage);
					}
					if (outcome.VariableRequirement.EmotionToIgnore != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetEmotionToIgnore(outcome.VariableRequirement.EmotionToIgnore);
					}
					if (outcome.VariableRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetDays(outcome.VariableRequirement.Days);
					}
					if (outcome.VariableRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetSuccessRateBaseLevel(outcome.VariableRequirement.SuccessRateBaseLevel);
					}
					if (outcome.VariableRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetCharacterConversationRole(outcome.VariableRequirement.CharacterConversationRole);
					}
					if (outcome.VariableRequirement.ConversationTag != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetConversationTag(outcome.VariableRequirement.ConversationTag);
					}
					if (outcome.VariableRequirement.CheckOnlyIdleCharacters)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetCheckOnlyIdleCharacters(outcome.VariableRequirement.CheckOnlyIdleCharacters);
					}
					if (outcome.VariableRequirement.MustBeDifferentActions)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetMustBeDifferentActions(outcome.VariableRequirement.MustBeDifferentActions);
					}
					if (outcome.VariableRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetMultipleRequirementConditionType(outcome.VariableRequirement.MultipleRequirementConditionType);
					}
					if (outcome.VariableRequirement.RandomValueMinIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetRandomValueMinIsDynamic(outcome.VariableRequirement.RandomValueMinIsDynamic);
					}
					if (outcome.VariableRequirement.RandomValueMaxIsDynamic)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetRandomValueMaxIsDynamic(outcome.VariableRequirement.RandomValueMaxIsDynamic);
					}
					if (outcome.VariableRequirement.RandomValueMin != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetRandomValueMin(outcome.VariableRequirement.RandomValueMin);
					}
					if (outcome.VariableRequirement.RandomValueMax != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetRandomValueMax(outcome.VariableRequirement.RandomValueMax);
					}
					if (outcome.VariableRequirement.RandomValueWeighted)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetRandomValueWeighted(outcome.VariableRequirement.RandomValueWeighted);
					}
					if (outcome.VariableRequirement.RoundToInt)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetRoundToInt(outcome.VariableRequirement.RoundToInt);
					}
					if (outcome.VariableRequirement.TogetherCardMustSucceed)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetTogetherCardMustSucceed(outcome.VariableRequirement.TogetherCardMustSucceed);
					}
					if (outcome.VariableRequirement.SpecialLot != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetSpecialLot(outcome.VariableRequirement.SpecialLot);
					}
					if (outcome.VariableRequirement.Gender != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetGender(outcome.VariableRequirement.Gender);
					}
					if (outcome.VariableRequirement.CommunityBundle != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetCommunityBundle(outcome.VariableRequirement.CommunityBundle);
					}
					if (outcome.VariableRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetStorytellerBool(outcome.VariableRequirement.StorytellerBool);
					}
					if (outcome.VariableRequirement.Level != 0)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetLevel(outcome.VariableRequirement.Level);
					}
					if (outcome.VariableRequirement.DoNotUseForTargetting)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetDoNotUseForTargetting(outcome.VariableRequirement.DoNotUseForTargetting);
					}
					if (outcome.VariableRequirement.TownAutonomyRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetTownAutonomyRule(outcome.VariableRequirement.TownAutonomyRule);
					}
					if (outcome.VariableRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetTownAutonomyDestinationState(outcome.VariableRequirement.TownAutonomyDestinationState);
					}
					if (outcome.VariableRequirement.LotItemLayer != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetLotItemLayer(outcome.VariableRequirement.LotItemLayer);
					}
					if (outcome.VariableRequirement.FastTravelMethod != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetFastTravelMethod(outcome.VariableRequirement.FastTravelMethod);
					}
					if (outcome.VariableRequirement.ItemFinderRule != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetItemFinderRule(outcome.VariableRequirement.ItemFinderRule);
					}
					if (outcome.VariableRequirement.ItemSlotType != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetItemSlotType(outcome.VariableRequirement.ItemSlotType);
					}
					if (outcome.VariableRequirement.AllSlotMustBeAvailable)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetAllSlotMustBeAvailable(outcome.VariableRequirement.AllSlotMustBeAvailable);
					}
					if (outcome.VariableRequirement.CharacterGUID != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetCharacterGUID(outcome.VariableRequirement.CharacterGUID);
					}
					if (outcome.VariableRequirement.MustBeTrue)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetMustBeTrue(outcome.VariableRequirement.MustBeTrue);
					}
					if (outcome.VariableRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetItemSpawnerGroup(outcome.VariableRequirement.ItemSpawnerGroup);
					}
					if (outcome.VariableRequirement.FromCollection != 0L)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetFromCollection(outcome.VariableRequirement.FromCollection);
					}
					if (outcome.VariableRequirement.DistanceFromLot != 0f)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetDistanceFromLot(outcome.VariableRequirement.DistanceFromLot);
					}
					if (outcome.VariableRequirement.WithCurrentGroup)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetWithCurrentGroup(outcome.VariableRequirement.WithCurrentGroup);
					}
					if (outcome.VariableRequirement.WithAnyCharacter)
					{
						Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).VariableRequirement.SetWithAnyCharacter(outcome.VariableRequirement.WithAnyCharacter);
					}
				}
				if (outcome.Multiplier != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetMultiplier(outcome.Multiplier);
				}
				if (outcome.NeedDecayValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetNeedDecayValue(outcome.NeedDecayValue);
				}
				if (outcome.NeedReliefValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetNeedReliefValue(outcome.NeedReliefValue);
				}
				if (outcome.NeedValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetNeedValue(outcome.NeedValue);
				}
				if (outcome.SkillPercentageValueToLevelUp != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSkillPercentageValueToLevelUp(outcome.SkillPercentageValueToLevelUp);
				}
				if (outcome.FloatingTextProfile != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetFloatingTextProfile(outcome.FloatingTextProfile);
				}
				if (outcome.FloatingTextTranslationKey != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetFloatingTextTranslationKey(outcome.FloatingTextTranslationKey);
				}
				if (outcome.NumberOfPoints != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetNumberOfPoints(outcome.NumberOfPoints);
				}
				if (outcome.Domain != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetDomain(outcome.Domain);
				}
				if (outcome.Increment != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetIncrement(outcome.Increment);
				}
				if (outcome.UnlockableValue != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetUnlockableValue(outcome.UnlockableValue);
				}
				if (outcome.OutcomesToPerformOnTargetCharacter != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_SetArraySize(outcome.OutcomesToPerformOnTargetCharacter.Length);
					for (int num25 = 0; num25 < outcome.OutcomesToPerformOnTargetCharacter.Length; num25++)
					{
						Outcome outcome4 = outcome.OutcomesToPerformOnTargetCharacter[num25];
						ulong gUID30 = outcome4.GUID;
						if (outcome4.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetGUID(outcome4.GUID);
						}
						if (outcome4.Type != OutcomeType.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetType(outcome4.Type);
						}
						if (outcome4.Timing != ActionTiming.Start)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetTiming(outcome4.Timing);
						}
						if (outcome4.Skill != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSkill(outcome4.Skill);
						}
						if (outcome4.SkillLevelToSet != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSkillLevelToSet(outcome4.SkillLevelToSet);
						}
						if (outcome4.SkillExperienceGained != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSkillExperienceGained(outcome4.SkillExperienceGained);
						}
						if (outcome4.AmongSkillsAlreadyPractised)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetAmongSkillsAlreadyPractised(outcome4.AmongSkillsAlreadyPractised);
						}
						if (outcome4.AmongSkillsUsefulForOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetAmongSkillsUsefulForOccupation(outcome4.AmongSkillsUsefulForOccupation);
						}
						if (outcome4.AmongSkillsWorkedOnToday)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetAmongSkillsWorkedOnToday(outcome4.AmongSkillsWorkedOnToday);
						}
						if (outcome4.PreventSkillLevelUp)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetPreventSkillLevelUp(outcome4.PreventSkillLevelUp);
						}
						if (outcome4.MessageToCall != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetMessageToCall(outcome4.MessageToCall);
						}
						if (outcome4.CheatToCall != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCheatToCall(outcome4.CheatToCall);
						}
						if (outcome4.LabelToAffect != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetLabelToAffect(outcome4.LabelToAffect);
						}
						if (outcome4.LabelToImprove != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetLabelToImprove(outcome4.LabelToImprove);
						}
						if (outcome4.InformationToGet != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetInformationToGet(outcome4.InformationToGet);
						}
						if (outcome4.Occupation != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetOccupation(outcome4.Occupation);
						}
						if (outcome4.TargetsSpecificCharacter)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetTargetsSpecificCharacter(outcome4.TargetsSpecificCharacter);
						}
						if (outcome4.CharacterIndex != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCharacterIndex(outcome4.CharacterIndex);
						}
						if (outcome4.BillableElement != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetBillableElement(outcome4.BillableElement);
						}
						if (outcome4.UsageAmount != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetUsageAmount(outcome4.UsageAmount);
						}
						if (outcome4.MoneyAmount != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetMoneyAmount(outcome4.MoneyAmount);
						}
						if (outcome4.SkinMoneyProperty != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSkinMoneyProperty(outcome4.SkinMoneyProperty);
						}
						if (outcome4.StanceChangeValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetStanceChangeValue(outcome4.StanceChangeValue);
						}
						if (outcome4.UsesStaticSuccessRate)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetUsesStaticSuccessRate(outcome4.UsesStaticSuccessRate);
						}
						if (outcome4.IgnoreGlobalModifiers)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetIgnoreGlobalModifiers(outcome4.IgnoreGlobalModifiers);
						}
						if (outcome4.SuccessRateBaseLevel != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSuccessRateBaseLevel(outcome4.SuccessRateBaseLevel);
						}
						if (outcome4.SuccessRate != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSuccessRate(outcome4.SuccessRate);
						}
						if (outcome4.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetRandomSeedType(outcome4.RandomSeedType);
						}
						if (outcome4.InteractionSkinGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetInteractionSkinGUID(outcome4.InteractionSkinGUID);
						}
						if (outcome4.Notification != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetNotification(outcome4.Notification);
						}
						if (outcome4.IgnoreNonHouseholdCharacters)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetIgnoreNonHouseholdCharacters(outcome4.IgnoreNonHouseholdCharacters);
						}
						if (outcome4.NotificationNoMoreSkins != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetNotificationNoMoreSkins(outcome4.NotificationNoMoreSkins);
						}
						if (outcome4.NotificationAlreadyKnown != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetNotificationAlreadyKnown(outcome4.NotificationAlreadyKnown);
						}
						if (outcome4.PrefabGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetPrefabGUID(outcome4.PrefabGUID);
						}
						if (outcome4.CatalogueItemGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCatalogueItemGUID(outcome4.CatalogueItemGUID);
						}
						if (outcome4.DoNotAttemptToAddDataItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetDoNotAttemptToAddDataItem(outcome4.DoNotAttemptToAddDataItem);
						}
						if (outcome4.ShowNotification)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetShowNotification(outcome4.ShowNotification);
						}
						if (outcome4.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCatalogueItemSkinnedByTag(outcome4.CatalogueItemSkinnedByTag);
						}
						if (outcome4.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome4.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome4.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCatalogueItemSkinnedByTagStepState(outcome4.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome4.CatalogueItemFurtherSkinned)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCatalogueItemFurtherSkinned(outcome4.CatalogueItemFurtherSkinned);
						}
						if (outcome4.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome4.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome4.CatalogueItemTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCatalogueItemTag(outcome4.CatalogueItemTag);
						}
						if (outcome4.CopyItemStates)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCopyItemStates(outcome4.CopyItemStates);
						}
						if (outcome4.WholeNumberOnly)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetWholeNumberOnly(outcome4.WholeNumberOnly);
						}
						if (outcome4.CollectibleElement != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCollectibleElement(outcome4.CollectibleElement);
						}
						if (outcome4.ItemLocatorTagGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetItemLocatorTagGUID(outcome4.ItemLocatorTagGUID);
						}
						if (outcome4.Want != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetWant(outcome4.Want);
						}
						if (outcome4.WantIgnoresLimit)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetWantIgnoresLimit(outcome4.WantIgnoresLimit);
						}
						if (outcome4.IsGenericEmotion)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetIsGenericEmotion(outcome4.IsGenericEmotion);
						}
						if (outcome4.Emotion != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetEmotion(outcome4.Emotion);
						}
						if (outcome4.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetExperienceToLevelUpPercentage(outcome4.ExperienceToLevelUpPercentage);
						}
						if (outcome4.IsSkillRangeValues)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetIsSkillRangeValues(outcome4.IsSkillRangeValues);
						}
						if (outcome4.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSkillLevelRule(outcome4.SkillLevelRule);
						}
						if (outcome4.SkillLevelValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSkillLevelValue(outcome4.SkillLevelValue);
						}
						if (outcome4.StartSkillLevelValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetStartSkillLevelValue(outcome4.StartSkillLevelValue);
						}
						if (outcome4.EndSkillLevelValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetEndSkillLevelValue(outcome4.EndSkillLevelValue);
						}
						if (outcome4.EmotionType != EmotionsInControl.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetEmotionType(outcome4.EmotionType);
						}
						if (outcome4.ConsumeEmotionHasRules)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetConsumeEmotionHasRules(outcome4.ConsumeEmotionHasRules);
						}
						if (outcome4.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetConsumeEmotionRule(outcome4.ConsumeEmotionRule);
						}
						if (outcome4.ConsumeEmotionRuleValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetConsumeEmotionRuleValue(outcome4.ConsumeEmotionRuleValue);
						}
						if (outcome4.Secret != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSecret(outcome4.Secret);
						}
						if (outcome4.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetAffectedOccupation(outcome4.AffectedOccupation);
						}
						if (outcome4.Company != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCompany(outcome4.Company);
						}
						if (outcome4.Unlockable != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetUnlockable(outcome4.Unlockable);
						}
						if (outcome4.NumberOfVacationDays != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetNumberOfVacationDays(outcome4.NumberOfVacationDays);
						}
						if (outcome4.StayInCurrentInteraction)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetStayInCurrentInteraction(outcome4.StayInCurrentInteraction);
						}
						if (outcome4.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetItemTarget(outcome4.ItemTarget);
						}
						if (outcome4.GiveMoney)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetGiveMoney(outcome4.GiveMoney);
						}
						if (outcome4.BodyLocatorGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetBodyLocatorGUID(outcome4.BodyLocatorGUID);
						}
						if (outcome4.MakeTakenItemCreatedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetMakeTakenItemCreatedItem(outcome4.MakeTakenItemCreatedItem);
						}
						if (outcome4.InjectSkinFromItemIntoInteraction)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetInjectSkinFromItemIntoInteraction(outcome4.InjectSkinFromItemIntoInteraction);
						}
						if (outcome4.MakeItemPlacedOnClickedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetMakeItemPlacedOnClickedItem(outcome4.MakeItemPlacedOnClickedItem);
						}
						if (outcome4.InjectSkinnedSkin)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetInjectSkinnedSkin(outcome4.InjectSkinnedSkin);
						}
						if (outcome4.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSkinPropertyTagToGrabSkinFrom(outcome4.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome4.Duration != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetDuration(outcome4.Duration);
						}
						if (outcome4.PullCovers)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetPullCovers(outcome4.PullCovers);
						}
						if (outcome4.RemoveFromDeformation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetRemoveFromDeformation(outcome4.RemoveFromDeformation);
						}
						if (outcome4.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetItemDirtinessLogic(outcome4.ItemDirtinessLogic);
						}
						if (outcome4.SkinToInject != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSkinToInject(outcome4.SkinToInject);
						}
						if (outcome4.ItemSkinType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetItemSkinType(outcome4.ItemSkinType);
						}
						if (outcome4.SkinSkillRequirementProperty != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSkinSkillRequirementProperty(outcome4.SkinSkillRequirementProperty);
						}
						if (outcome4.AudioContainerSkinTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetAudioContainerSkinTag(outcome4.AudioContainerSkinTag);
						}
						if (outcome4.Equipment != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetEquipment(outcome4.Equipment);
						}
						if (outcome4.NeedToAffect != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetNeedToAffect(outcome4.NeedToAffect);
						}
						if (outcome4.StatusEffectGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetStatusEffectGUID(outcome4.StatusEffectGUID);
						}
						if (outcome4.StatusEffectHasOverrideDuration)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetStatusEffectHasOverrideDuration(outcome4.StatusEffectHasOverrideDuration);
						}
						if (outcome4.StatusEffectOverrideDuration != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetStatusEffectOverrideDuration(outcome4.StatusEffectOverrideDuration);
						}
						if (outcome4.ShowStatusEffectAdded)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetShowStatusEffectAdded(outcome4.ShowStatusEffectAdded);
						}
						if (outcome4.PersonalityExperienceGained != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetPersonalityExperienceGained(outcome4.PersonalityExperienceGained);
						}
						if (outcome4.BasedOnVariable)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetBasedOnVariable(outcome4.BasedOnVariable);
						}
						if (outcome4.Multiplier != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetMultiplier(outcome4.Multiplier);
						}
						if (outcome4.NeedDecayValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetNeedDecayValue(outcome4.NeedDecayValue);
						}
						if (outcome4.NeedReliefValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetNeedReliefValue(outcome4.NeedReliefValue);
						}
						if (outcome4.NeedValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetNeedValue(outcome4.NeedValue);
						}
						if (outcome4.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSkillPercentageValueToLevelUp(outcome4.SkillPercentageValueToLevelUp);
						}
						if (outcome4.FloatingTextProfile != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetFloatingTextProfile(outcome4.FloatingTextProfile);
						}
						if (outcome4.FloatingTextTranslationKey != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetFloatingTextTranslationKey(outcome4.FloatingTextTranslationKey);
						}
						if (outcome4.NumberOfPoints != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetNumberOfPoints(outcome4.NumberOfPoints);
						}
						if (outcome4.Domain != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetDomain(outcome4.Domain);
						}
						if (outcome4.Increment != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetIncrement(outcome4.Increment);
						}
						if (outcome4.UnlockableValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetUnlockableValue(outcome4.UnlockableValue);
						}
						if (outcome4.MakeTargetMainCharacter)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetMakeTargetMainCharacter(outcome4.MakeTargetMainCharacter);
						}
						if (outcome4.IgnoringSelf)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetIgnoringSelf(outcome4.IgnoringSelf);
						}
						if (outcome4.MinutesValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetMinutesValue(outcome4.MinutesValue);
						}
						if (outcome4.AngleOffset != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetAngleOffset(outcome4.AngleOffset);
						}
						if (outcome4.SpecialLot != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSpecialLot(outcome4.SpecialLot);
						}
						if (outcome4.ScrollingEnvironmentSquence != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetScrollingEnvironmentSquence(outcome4.ScrollingEnvironmentSquence);
						}
						if (outcome4.AchievementToTrigger != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetAchievementToTrigger(outcome4.AchievementToTrigger);
						}
						if (outcome4.Name != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetName(outcome4.Name);
						}
						if (outcome4.NormalizedPosition != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetNormalizedPosition(outcome4.NormalizedPosition);
						}
						if (outcome4.Storyboard != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetStoryboard(outcome4.Storyboard);
						}
						if (outcome4.OutfitType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetOutfitType(outcome4.OutfitType);
						}
						if (outcome4.SpecificOutfit != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetSpecificOutfit(outcome4.SpecificOutfit);
						}
						if (outcome4.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetLimitedCharacterCreatorAccess(outcome4.LimitedCharacterCreatorAccess);
						}
						if (outcome4.Value != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetValue(outcome4.Value);
						}
						if (outcome4.CalendarEvent != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCalendarEvent(outcome4.CalendarEvent);
						}
						if (outcome4.Goal != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetGoal(outcome4.Goal);
						}
						if (outcome4.Letter != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetLetter(outcome4.Letter);
						}
						if (outcome4.Aura != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetAura(outcome4.Aura);
						}
						if (outcome4.AlsoUpdateInteraction)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetAlsoUpdateInteraction(outcome4.AlsoUpdateInteraction);
						}
						if (outcome4.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetItemPlacementSlotsTypeGUID(outcome4.ItemPlacementSlotsTypeGUID);
						}
						if (outcome4.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome4.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome4.PageToOpen != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetPageToOpen(outcome4.PageToOpen);
						}
						if (outcome4.AudioContainer != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetAudioContainer(outcome4.AudioContainer);
						}
						if (outcome4.TownAutonomyRule != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetTownAutonomyRule(outcome4.TownAutonomyRule);
						}
						if (outcome4.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetNotificationOnUserSelectedCharacter(outcome4.NotificationOnUserSelectedCharacter);
						}
						if (outcome4.DropOnFloor)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetDropOnFloor(outcome4.DropOnFloor);
						}
						if (outcome4.FastTravelMethod != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetFastTravelMethod(outcome4.FastTravelMethod);
						}
						if (outcome4.LotTypeToZoom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetLotTypeToZoom(outcome4.LotTypeToZoom);
						}
						if (outcome4.CompanyLotToZoom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCompanyLotToZoom(outcome4.CompanyLotToZoom);
						}
						if (outcome4.LotGUIDToZoom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetLotGUIDToZoom(outcome4.LotGUIDToZoom);
						}
						if (outcome4.CameraShakeProfile != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerformOnTargetCharacter_GetArrayElement(num25, gUID30)
								.SetCameraShakeProfile(outcome4.CameraShakeProfile);
						}
					}
				}
				if (outcome.MakeTargetMainCharacter)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetMakeTargetMainCharacter(outcome.MakeTargetMainCharacter);
				}
				if (outcome.OutcomesToPerform != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_SetArraySize(outcome.OutcomesToPerform.Length);
					for (int num26 = 0; num26 < outcome.OutcomesToPerform.Length; num26++)
					{
						Outcome outcome5 = outcome.OutcomesToPerform[num26];
						ulong gUID31 = outcome5.GUID;
						if (outcome5.GUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetGUID(outcome5.GUID);
						}
						if (outcome5.Type != OutcomeType.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetType(outcome5.Type);
						}
						if (outcome5.Timing != ActionTiming.Start)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetTiming(outcome5.Timing);
						}
						if (outcome5.Skill != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSkill(outcome5.Skill);
						}
						if (outcome5.SkillLevelToSet != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSkillLevelToSet(outcome5.SkillLevelToSet);
						}
						if (outcome5.SkillExperienceGained != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSkillExperienceGained(outcome5.SkillExperienceGained);
						}
						if (outcome5.AmongSkillsAlreadyPractised)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetAmongSkillsAlreadyPractised(outcome5.AmongSkillsAlreadyPractised);
						}
						if (outcome5.AmongSkillsUsefulForOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetAmongSkillsUsefulForOccupation(outcome5.AmongSkillsUsefulForOccupation);
						}
						if (outcome5.AmongSkillsWorkedOnToday)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetAmongSkillsWorkedOnToday(outcome5.AmongSkillsWorkedOnToday);
						}
						if (outcome5.PreventSkillLevelUp)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetPreventSkillLevelUp(outcome5.PreventSkillLevelUp);
						}
						if (outcome5.MessageToCall != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetMessageToCall(outcome5.MessageToCall);
						}
						if (outcome5.CheatToCall != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCheatToCall(outcome5.CheatToCall);
						}
						if (outcome5.LabelToAffect != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetLabelToAffect(outcome5.LabelToAffect);
						}
						if (outcome5.LabelToImprove != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetLabelToImprove(outcome5.LabelToImprove);
						}
						if (outcome5.InformationToGet != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetInformationToGet(outcome5.InformationToGet);
						}
						if (outcome5.Occupation != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetOccupation(outcome5.Occupation);
						}
						if (outcome5.TargetsSpecificCharacter)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetTargetsSpecificCharacter(outcome5.TargetsSpecificCharacter);
						}
						if (outcome5.CharacterIndex != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCharacterIndex(outcome5.CharacterIndex);
						}
						if (outcome5.BillableElement != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetBillableElement(outcome5.BillableElement);
						}
						if (outcome5.UsageAmount != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetUsageAmount(outcome5.UsageAmount);
						}
						if (outcome5.MoneyAmount != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetMoneyAmount(outcome5.MoneyAmount);
						}
						if (outcome5.SkinMoneyProperty != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSkinMoneyProperty(outcome5.SkinMoneyProperty);
						}
						if (outcome5.StanceChangeValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetStanceChangeValue(outcome5.StanceChangeValue);
						}
						if (outcome5.UsesStaticSuccessRate)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetUsesStaticSuccessRate(outcome5.UsesStaticSuccessRate);
						}
						if (outcome5.IgnoreGlobalModifiers)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetIgnoreGlobalModifiers(outcome5.IgnoreGlobalModifiers);
						}
						if (outcome5.SuccessRateBaseLevel != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSuccessRateBaseLevel(outcome5.SuccessRateBaseLevel);
						}
						if (outcome5.SuccessRate != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSuccessRate(outcome5.SuccessRate);
						}
						if (outcome5.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetRandomSeedType(outcome5.RandomSeedType);
						}
						if (outcome5.InteractionSkinGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetInteractionSkinGUID(outcome5.InteractionSkinGUID);
						}
						if (outcome5.Notification != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetNotification(outcome5.Notification);
						}
						if (outcome5.IgnoreNonHouseholdCharacters)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetIgnoreNonHouseholdCharacters(outcome5.IgnoreNonHouseholdCharacters);
						}
						if (outcome5.NotificationNoMoreSkins != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetNotificationNoMoreSkins(outcome5.NotificationNoMoreSkins);
						}
						if (outcome5.NotificationAlreadyKnown != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetNotificationAlreadyKnown(outcome5.NotificationAlreadyKnown);
						}
						if (outcome5.PrefabGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetPrefabGUID(outcome5.PrefabGUID);
						}
						if (outcome5.CatalogueItemGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCatalogueItemGUID(outcome5.CatalogueItemGUID);
						}
						if (outcome5.DoNotAttemptToAddDataItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetDoNotAttemptToAddDataItem(outcome5.DoNotAttemptToAddDataItem);
						}
						if (outcome5.ShowNotification)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetShowNotification(outcome5.ShowNotification);
						}
						if (outcome5.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCatalogueItemSkinnedByTag(outcome5.CatalogueItemSkinnedByTag);
						}
						if (outcome5.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome5.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome5.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCatalogueItemSkinnedByTagStepState(outcome5.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome5.CatalogueItemFurtherSkinned)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCatalogueItemFurtherSkinned(outcome5.CatalogueItemFurtherSkinned);
						}
						if (outcome5.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome5.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome5.CatalogueItemTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCatalogueItemTag(outcome5.CatalogueItemTag);
						}
						if (outcome5.CopyItemStates)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCopyItemStates(outcome5.CopyItemStates);
						}
						if (outcome5.WholeNumberOnly)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetWholeNumberOnly(outcome5.WholeNumberOnly);
						}
						if (outcome5.CollectibleElement != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCollectibleElement(outcome5.CollectibleElement);
						}
						if (outcome5.ItemLocatorTagGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetItemLocatorTagGUID(outcome5.ItemLocatorTagGUID);
						}
						if (outcome5.Want != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetWant(outcome5.Want);
						}
						if (outcome5.WantIgnoresLimit)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetWantIgnoresLimit(outcome5.WantIgnoresLimit);
						}
						if (outcome5.IsGenericEmotion)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetIsGenericEmotion(outcome5.IsGenericEmotion);
						}
						if (outcome5.Emotion != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetEmotion(outcome5.Emotion);
						}
						if (outcome5.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetExperienceToLevelUpPercentage(outcome5.ExperienceToLevelUpPercentage);
						}
						if (outcome5.IsSkillRangeValues)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetIsSkillRangeValues(outcome5.IsSkillRangeValues);
						}
						if (outcome5.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSkillLevelRule(outcome5.SkillLevelRule);
						}
						if (outcome5.SkillLevelValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSkillLevelValue(outcome5.SkillLevelValue);
						}
						if (outcome5.StartSkillLevelValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetStartSkillLevelValue(outcome5.StartSkillLevelValue);
						}
						if (outcome5.EndSkillLevelValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetEndSkillLevelValue(outcome5.EndSkillLevelValue);
						}
						if (outcome5.EmotionType != EmotionsInControl.None)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetEmotionType(outcome5.EmotionType);
						}
						if (outcome5.ConsumeEmotionHasRules)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetConsumeEmotionHasRules(outcome5.ConsumeEmotionHasRules);
						}
						if (outcome5.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetConsumeEmotionRule(outcome5.ConsumeEmotionRule);
						}
						if (outcome5.ConsumeEmotionRuleValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetConsumeEmotionRuleValue(outcome5.ConsumeEmotionRuleValue);
						}
						if (outcome5.Secret != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSecret(outcome5.Secret);
						}
						if (outcome5.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetAffectedOccupation(outcome5.AffectedOccupation);
						}
						if (outcome5.Company != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCompany(outcome5.Company);
						}
						if (outcome5.Unlockable != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetUnlockable(outcome5.Unlockable);
						}
						if (outcome5.NumberOfVacationDays != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetNumberOfVacationDays(outcome5.NumberOfVacationDays);
						}
						if (outcome5.StayInCurrentInteraction)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetStayInCurrentInteraction(outcome5.StayInCurrentInteraction);
						}
						if (outcome5.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetItemTarget(outcome5.ItemTarget);
						}
						if (outcome5.GiveMoney)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetGiveMoney(outcome5.GiveMoney);
						}
						if (outcome5.BodyLocatorGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetBodyLocatorGUID(outcome5.BodyLocatorGUID);
						}
						if (outcome5.MakeTakenItemCreatedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetMakeTakenItemCreatedItem(outcome5.MakeTakenItemCreatedItem);
						}
						if (outcome5.InjectSkinFromItemIntoInteraction)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetInjectSkinFromItemIntoInteraction(outcome5.InjectSkinFromItemIntoInteraction);
						}
						if (outcome5.MakeItemPlacedOnClickedItem)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetMakeItemPlacedOnClickedItem(outcome5.MakeItemPlacedOnClickedItem);
						}
						if (outcome5.InjectSkinnedSkin)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetInjectSkinnedSkin(outcome5.InjectSkinnedSkin);
						}
						if (outcome5.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSkinPropertyTagToGrabSkinFrom(outcome5.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome5.Duration != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetDuration(outcome5.Duration);
						}
						if (outcome5.PullCovers)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetPullCovers(outcome5.PullCovers);
						}
						if (outcome5.RemoveFromDeformation)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetRemoveFromDeformation(outcome5.RemoveFromDeformation);
						}
						if (outcome5.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetItemDirtinessLogic(outcome5.ItemDirtinessLogic);
						}
						if (outcome5.SkinToInject != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSkinToInject(outcome5.SkinToInject);
						}
						if (outcome5.ItemSkinType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetItemSkinType(outcome5.ItemSkinType);
						}
						if (outcome5.SkinSkillRequirementProperty != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSkinSkillRequirementProperty(outcome5.SkinSkillRequirementProperty);
						}
						if (outcome5.AudioContainerSkinTag != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetAudioContainerSkinTag(outcome5.AudioContainerSkinTag);
						}
						if (outcome5.Equipment != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetEquipment(outcome5.Equipment);
						}
						if (outcome5.NeedToAffect != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetNeedToAffect(outcome5.NeedToAffect);
						}
						if (outcome5.StatusEffectGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetStatusEffectGUID(outcome5.StatusEffectGUID);
						}
						if (outcome5.StatusEffectHasOverrideDuration)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetStatusEffectHasOverrideDuration(outcome5.StatusEffectHasOverrideDuration);
						}
						if (outcome5.StatusEffectOverrideDuration != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetStatusEffectOverrideDuration(outcome5.StatusEffectOverrideDuration);
						}
						if (outcome5.ShowStatusEffectAdded)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetShowStatusEffectAdded(outcome5.ShowStatusEffectAdded);
						}
						if (outcome5.PersonalityExperienceGained != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetPersonalityExperienceGained(outcome5.PersonalityExperienceGained);
						}
						if (outcome5.BasedOnVariable)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetBasedOnVariable(outcome5.BasedOnVariable);
						}
						if (outcome5.Multiplier != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetMultiplier(outcome5.Multiplier);
						}
						if (outcome5.NeedDecayValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetNeedDecayValue(outcome5.NeedDecayValue);
						}
						if (outcome5.NeedReliefValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetNeedReliefValue(outcome5.NeedReliefValue);
						}
						if (outcome5.NeedValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetNeedValue(outcome5.NeedValue);
						}
						if (outcome5.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSkillPercentageValueToLevelUp(outcome5.SkillPercentageValueToLevelUp);
						}
						if (outcome5.FloatingTextProfile != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetFloatingTextProfile(outcome5.FloatingTextProfile);
						}
						if (outcome5.FloatingTextTranslationKey != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetFloatingTextTranslationKey(outcome5.FloatingTextTranslationKey);
						}
						if (outcome5.NumberOfPoints != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetNumberOfPoints(outcome5.NumberOfPoints);
						}
						if (outcome5.Domain != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetDomain(outcome5.Domain);
						}
						if (outcome5.Increment != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetIncrement(outcome5.Increment);
						}
						if (outcome5.UnlockableValue != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetUnlockableValue(outcome5.UnlockableValue);
						}
						if (outcome5.MakeTargetMainCharacter)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetMakeTargetMainCharacter(outcome5.MakeTargetMainCharacter);
						}
						if (outcome5.IgnoringSelf)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetIgnoringSelf(outcome5.IgnoringSelf);
						}
						if (outcome5.MinutesValue != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetMinutesValue(outcome5.MinutesValue);
						}
						if (outcome5.AngleOffset != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetAngleOffset(outcome5.AngleOffset);
						}
						if (outcome5.SpecialLot != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSpecialLot(outcome5.SpecialLot);
						}
						if (outcome5.ScrollingEnvironmentSquence != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetScrollingEnvironmentSquence(outcome5.ScrollingEnvironmentSquence);
						}
						if (outcome5.AchievementToTrigger != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetAchievementToTrigger(outcome5.AchievementToTrigger);
						}
						if (outcome5.Name != null)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetName(outcome5.Name);
						}
						if (outcome5.NormalizedPosition != 0f)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetNormalizedPosition(outcome5.NormalizedPosition);
						}
						if (outcome5.Storyboard != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetStoryboard(outcome5.Storyboard);
						}
						if (outcome5.OutfitType != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetOutfitType(outcome5.OutfitType);
						}
						if (outcome5.SpecificOutfit != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetSpecificOutfit(outcome5.SpecificOutfit);
						}
						if (outcome5.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetLimitedCharacterCreatorAccess(outcome5.LimitedCharacterCreatorAccess);
						}
						if (outcome5.Value != 0)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetValue(outcome5.Value);
						}
						if (outcome5.CalendarEvent != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCalendarEvent(outcome5.CalendarEvent);
						}
						if (outcome5.Goal != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetGoal(outcome5.Goal);
						}
						if (outcome5.Letter != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetLetter(outcome5.Letter);
						}
						if (outcome5.Aura != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetAura(outcome5.Aura);
						}
						if (outcome5.AlsoUpdateInteraction)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetAlsoUpdateInteraction(outcome5.AlsoUpdateInteraction);
						}
						if (outcome5.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetItemPlacementSlotsTypeGUID(outcome5.ItemPlacementSlotsTypeGUID);
						}
						if (outcome5.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome5.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome5.PageToOpen != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetPageToOpen(outcome5.PageToOpen);
						}
						if (outcome5.AudioContainer != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetAudioContainer(outcome5.AudioContainer);
						}
						if (outcome5.TownAutonomyRule != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetTownAutonomyRule(outcome5.TownAutonomyRule);
						}
						if (outcome5.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetNotificationOnUserSelectedCharacter(outcome5.NotificationOnUserSelectedCharacter);
						}
						if (outcome5.DropOnFloor)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetDropOnFloor(outcome5.DropOnFloor);
						}
						if (outcome5.FastTravelMethod != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetFastTravelMethod(outcome5.FastTravelMethod);
						}
						if (outcome5.LotTypeToZoom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetLotTypeToZoom(outcome5.LotTypeToZoom);
						}
						if (outcome5.CompanyLotToZoom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCompanyLotToZoom(outcome5.CompanyLotToZoom);
						}
						if (outcome5.LotGUIDToZoom != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetLotGUIDToZoom(outcome5.LotGUIDToZoom);
						}
						if (outcome5.CameraShakeProfile != 0L)
						{
							Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).OutcomesToPerform_GetArrayElement(num26, gUID31)
								.SetCameraShakeProfile(outcome5.CameraShakeProfile);
						}
					}
				}
				if (outcome.IgnoringSelf)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetIgnoringSelf(outcome.IgnoringSelf);
				}
				if (outcome.MinutesValue != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetMinutesValue(outcome.MinutesValue);
				}
				if (outcome.AngleOffset != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetAngleOffset(outcome.AngleOffset);
				}
				if (outcome.SpecialLot != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSpecialLot(outcome.SpecialLot);
				}
				if (outcome.ScrollingEnvironmentSquence != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetScrollingEnvironmentSquence(outcome.ScrollingEnvironmentSquence);
				}
				if (outcome.AchievementToTrigger != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetAchievementToTrigger(outcome.AchievementToTrigger);
				}
				if (outcome.Name != null)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetName(outcome.Name);
				}
				if (outcome.NormalizedPosition != 0f)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetNormalizedPosition(outcome.NormalizedPosition);
				}
				if (outcome.Storyboard != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetStoryboard(outcome.Storyboard);
				}
				if (outcome.OutfitType != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetOutfitType(outcome.OutfitType);
				}
				if (outcome.SpecificOutfit != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetSpecificOutfit(outcome.SpecificOutfit);
				}
				if (outcome.LimitedCharacterCreatorAccess != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetLimitedCharacterCreatorAccess(outcome.LimitedCharacterCreatorAccess);
				}
				if (outcome.Value != 0)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetValue(outcome.Value);
				}
				if (outcome.CalendarEvent != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCalendarEvent(outcome.CalendarEvent);
				}
				if (outcome.Goal != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetGoal(outcome.Goal);
				}
				if (outcome.Letter != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetLetter(outcome.Letter);
				}
				if (outcome.Aura != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetAura(outcome.Aura);
				}
				if (outcome.AlsoUpdateInteraction)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetAlsoUpdateInteraction(outcome.AlsoUpdateInteraction);
				}
				if (outcome.ItemPlacementSlotsTypeGUID != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetItemPlacementSlotsTypeGUID(outcome.ItemPlacementSlotsTypeGUID);
				}
				if (outcome.PlaceItemOnTargetedItemPlacementSlot)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetPlaceItemOnTargetedItemPlacementSlot(outcome.PlaceItemOnTargetedItemPlacementSlot);
				}
				if (outcome.PageToOpen != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetPageToOpen(outcome.PageToOpen);
				}
				if (outcome.AudioContainer != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetAudioContainer(outcome.AudioContainer);
				}
				if (outcome.TownAutonomyRule != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetTownAutonomyRule(outcome.TownAutonomyRule);
				}
				if (outcome.NotificationOnUserSelectedCharacter != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetNotificationOnUserSelectedCharacter(outcome.NotificationOnUserSelectedCharacter);
				}
				if (outcome.DropOnFloor)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetDropOnFloor(outcome.DropOnFloor);
				}
				if (outcome.FastTravelMethod != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetFastTravelMethod(outcome.FastTravelMethod);
				}
				if (outcome.LotTypeToZoom != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetLotTypeToZoom(outcome.LotTypeToZoom);
				}
				if (outcome.CompanyLotToZoom != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCompanyLotToZoom(outcome.CompanyLotToZoom);
				}
				if (outcome.LotGUIDToZoom != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetLotGUIDToZoom(outcome.LotGUIDToZoom);
				}
				if (outcome.CameraShakeProfile != 0L)
				{
					Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).OutcomesAfterFulfillment_GetArrayElement(num15, gUID20).SetCameraShakeProfile(outcome.CameraShakeProfile);
				}
			}
		}
		if (item.PersonalityExperienceTier != 0L)
		{
			Settings.WantsSetterAPI.AllWants_GetArrayElement(num, newGUID).SetPersonalityExperienceTier(item.PersonalityExperienceTier);
		}
	}
}
