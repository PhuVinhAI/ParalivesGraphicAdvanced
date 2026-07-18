using Setting;

public class AnimationUnitDuplicator
{
	public static void Duplicate(AnimationUnit item)
	{
		int num = Settings.Get<Animations>().AllAnimations.Length;
		Settings.AnimationsSetterAPI.AllAnimations_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.CharacterModel != 0L)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetCharacterModel(item.CharacterModel);
		}
		if (item.Type != AnimationUnitType.PlaySingle)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetType(item.Type);
		}
		if (item.DistanceFromTarget != 0f)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetDistanceFromTarget(item.DistanceFromTarget);
		}
		if (item.AnimationAsset != 0L)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetAnimationAsset(item.AnimationAsset);
		}
		if (item.Container != null)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_SetArraySize(item.Container.Length);
			for (int i = 0; i < item.Container.Length; i++)
			{
				AnimationUnit animationUnit = item.Container[i];
				ulong gUID = animationUnit.GUID;
				if (animationUnit.GUID != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetGUID(animationUnit.GUID);
				}
				if (animationUnit.DisplayName != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetDisplayName(animationUnit.DisplayName);
				}
				if (animationUnit.CharacterModel != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetCharacterModel(animationUnit.CharacterModel);
				}
				if (animationUnit.Type != AnimationUnitType.PlaySingle)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetType(animationUnit.Type);
				}
				if (animationUnit.DistanceFromTarget != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetDistanceFromTarget(animationUnit.DistanceFromTarget);
				}
				if (animationUnit.AnimationAsset != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetAnimationAsset(animationUnit.AnimationAsset);
				}
				if (animationUnit.Container != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_SetArraySize(animationUnit.Container.Length);
					for (int j = 0; j < animationUnit.Container.Length; j++)
					{
						AnimationUnit animationUnit2 = animationUnit.Container[j];
						ulong gUID2 = animationUnit2.GUID;
						if (animationUnit2.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetGUID(animationUnit2.GUID);
						}
						if (animationUnit2.DisplayName != null)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetDisplayName(animationUnit2.DisplayName);
						}
						if (animationUnit2.CharacterModel != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetCharacterModel(animationUnit2.CharacterModel);
						}
						if (animationUnit2.Type != AnimationUnitType.PlaySingle)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetType(animationUnit2.Type);
						}
						if (animationUnit2.DistanceFromTarget != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetDistanceFromTarget(animationUnit2.DistanceFromTarget);
						}
						if (animationUnit2.AnimationAsset != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetAnimationAsset(animationUnit2.AnimationAsset);
						}
						if (animationUnit2.Condition != AnimationConditionTypes.Undefined)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetCondition(animationUnit2.Condition);
						}
						if (animationUnit2.ConsiderEquipmentHeightOffset)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetConsiderEquipmentHeightOffset(animationUnit2.ConsiderEquipmentHeightOffset);
						}
						if (animationUnit2.SkinTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetSkinTag(animationUnit2.SkinTag);
						}
						if (animationUnit2.LoopType != AnimationLoopType.PlayOnce)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetLoopType(animationUnit2.LoopType);
						}
						if (animationUnit2.LoopCount != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetLoopCount(animationUnit2.LoopCount);
						}
						if (animationUnit2.MinLoopCount != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetMinLoopCount(animationUnit2.MinLoopCount);
						}
						if (animationUnit2.MaxLoopCount != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetMaxLoopCount(animationUnit2.MaxLoopCount);
						}
						if (animationUnit2.Layer != AnimancerLayer.Base)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetLayer(animationUnit2.Layer);
						}
						if (animationUnit2.AnimationMaskingGroup != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetAnimationMaskingGroup(animationUnit2.AnimationMaskingGroup);
						}
						if (animationUnit2.LookAtTarget != LookAtTarget.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetLookAtTarget(animationUnit2.LookAtTarget);
						}
						if (animationUnit2.UseDefaultItemLocatorForLookAt)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetUseDefaultItemLocatorForLookAt(animationUnit2.UseDefaultItemLocatorForLookAt);
						}
						if (animationUnit2.ItemLocator != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetItemLocator(animationUnit2.ItemLocator);
						}
						if (animationUnit2.UseDefaultBodyLocatorForLookAt)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetUseDefaultBodyLocatorForLookAt(animationUnit2.UseDefaultBodyLocatorForLookAt);
						}
						if (animationUnit2.BodyLocator != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetBodyLocator(animationUnit2.BodyLocator);
						}
						if (animationUnit2.CanLookAtPasserBy)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetCanLookAtPasserBy(animationUnit2.CanLookAtPasserBy);
						}
						if (animationUnit2.Effects != AnimationEffects.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetEffects(animationUnit2.Effects);
						}
						if (animationUnit2.UseLocatorOfPreviousInteraction)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetUseLocatorOfPreviousInteraction(animationUnit2.UseLocatorOfPreviousInteraction);
						}
						if (animationUnit2.FadeInDuration != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetFadeInDuration(animationUnit2.FadeInDuration);
						}
						if (animationUnit2.ReferenceHeight != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetReferenceHeight(animationUnit2.ReferenceHeight);
						}
						if (animationUnit2.ReferenceTranslationSpeed != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetReferenceTranslationSpeed(animationUnit2.ReferenceTranslationSpeed);
						}
						if (animationUnit2.TranslationSpeed != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetTranslationSpeed(animationUnit2.TranslationSpeed);
						}
						if (animationUnit2.AnimationLocomotion != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetAnimationLocomotion(animationUnit2.AnimationLocomotion);
						}
						if (animationUnit2.ConsiderEquipmentHeight)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Container_GetArrayElement(j, gUID2)
								.SetConsiderEquipmentHeight(animationUnit2.ConsiderEquipmentHeight);
						}
					}
				}
				if (animationUnit.Condition != AnimationConditionTypes.Undefined)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetCondition(animationUnit.Condition);
				}
				if (animationUnit.ConditionValues != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ConditionValues_SetArraySize(animationUnit.ConditionValues.Length);
					for (int k = 0; k < animationUnit.ConditionValues.Length; k++)
					{
						FloatAndGuid floatAndGuid = animationUnit.ConditionValues[k];
						ulong gUID3 = floatAndGuid.GUID;
						if (floatAndGuid.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ConditionValues_GetArrayElement(k, gUID3)
								.SetGUID(floatAndGuid.GUID);
						}
						if (floatAndGuid.Value != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ConditionValues_GetArrayElement(k, gUID3)
								.SetValue(floatAndGuid.Value);
						}
					}
				}
				if (animationUnit.ConsiderEquipmentHeightOffset)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetConsiderEquipmentHeightOffset(animationUnit.ConsiderEquipmentHeightOffset);
				}
				if (animationUnit.ContextRequirements != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_SetArraySize(animationUnit.ContextRequirements.Length);
					for (int l = 0; l < animationUnit.ContextRequirements.Length; l++)
					{
						ContextRequirement contextRequirement = animationUnit.ContextRequirements[l];
						ulong gUID4 = contextRequirement.GUID;
						if (contextRequirement.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetGUID(contextRequirement.GUID);
						}
						if (contextRequirement.Type != ContextRequirementType.Undefined)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetType(contextRequirement.Type);
						}
						if (contextRequirement.IgnoringSelf)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetIgnoringSelf(contextRequirement.IgnoringSelf);
						}
						if (contextRequirement.OneSideOfPairMustBeInHousehold)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement.RecentAction != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetRecentAction(contextRequirement.RecentAction);
						}
						if (contextRequirement.RelationshipLabel != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetRelationshipLabel(contextRequirement.RelationshipLabel);
						}
						if (contextRequirement.RelationshipLabelUseEquivalences)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetRelationshipLabelUseEquivalences(contextRequirement.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement.WithRelationshipLabel != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetWithRelationshipLabel(contextRequirement.WithRelationshipLabel);
						}
						if (contextRequirement.OtherCharacterMustBeInHousehold)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetOtherCharacterMustBeInHousehold(contextRequirement.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement.OtherCharacterMustNotBeInHousehold)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement.Skill != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetSkill(contextRequirement.Skill);
						}
						if (contextRequirement.ItemSkinType != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetItemSkinType(contextRequirement.ItemSkinType);
						}
						if (contextRequirement.SkinSkillRequirementProperty != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetSkinSkillRequirementProperty(contextRequirement.SkinSkillRequirementProperty);
						}
						if (contextRequirement.InteractionSkin != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetInteractionSkin(contextRequirement.InteractionSkin);
						}
						if (contextRequirement.IgnoreKnowledgeSkills)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetIgnoreKnowledgeSkills(contextRequirement.IgnoreKnowledgeSkills);
						}
						if (contextRequirement.WithLevelRequirement)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetWithLevelRequirement(contextRequirement.WithLevelRequirement);
						}
						if (contextRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetSkillLevelingRequirementRule(contextRequirement.SkillLevelingRequirementRule);
						}
						if (contextRequirement.SkillLevelingRequirementValue != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetSkillLevelingRequirementValue(contextRequirement.SkillLevelingRequirementValue);
						}
						if (contextRequirement.Want != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetWant(contextRequirement.Want);
						}
						if (contextRequirement.Aura != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetAura(contextRequirement.Aura);
						}
						if (contextRequirement.Occupation != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetOccupation(contextRequirement.Occupation);
						}
						if (contextRequirement.OccupationType != SchoolJobTypes.Job)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetOccupationType(contextRequirement.OccupationType);
						}
						if (contextRequirement.OccupationUnlockable != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetOccupationUnlockable(contextRequirement.OccupationUnlockable);
						}
						if (contextRequirement.IsUnlockableFromPresentOccupation)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetIsUnlockableFromPresentOccupation(contextRequirement.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetOccupationFrom(contextRequirement.OccupationFrom);
						}
						if (contextRequirement.MinLevel != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetMinLevel(contextRequirement.MinLevel);
						}
						if (contextRequirement.CompanyTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetCompanyTag(contextRequirement.CompanyTag);
						}
						if (contextRequirement.Company != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetCompany(contextRequirement.Company);
						}
						if (contextRequirement.Domain != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetDomain(contextRequirement.Domain);
						}
						if (contextRequirement.Interaction != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetInteraction(contextRequirement.Interaction);
						}
						if (contextRequirement.InteractionGroup != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetInteractionGroup(contextRequirement.InteractionGroup);
						}
						if (contextRequirement.InteractionGroupToIgnore != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetInteractionGroupToIgnore(contextRequirement.InteractionGroupToIgnore);
						}
						if (contextRequirement.ItemState != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetItemState(contextRequirement.ItemState);
						}
						if (contextRequirement.PersonalityTrait != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetPersonalityTrait(contextRequirement.PersonalityTrait);
						}
						if (contextRequirement.OtherPersonalityTrait != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetOtherPersonalityTrait(contextRequirement.OtherPersonalityTrait);
						}
						if (contextRequirement.PersonalityTraitCategory != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetPersonalityTraitCategory(contextRequirement.PersonalityTraitCategory);
						}
						if (contextRequirement.LotType != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetLotType(contextRequirement.LotType);
						}
						if (contextRequirement.IsLotTypeForbidden)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetIsLotTypeForbidden(contextRequirement.IsLotTypeForbidden);
						}
						if (contextRequirement.Need != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetNeed(contextRequirement.Need);
						}
						if (contextRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetRandomSeedType(contextRequirement.RandomSeedType);
						}
						if (contextRequirement.ValueFrom != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetValueFrom(contextRequirement.ValueFrom);
						}
						if (contextRequirement.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement.Emotion != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetEmotion(contextRequirement.Emotion);
						}
						if (contextRequirement.PositiveEmotion)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetPositiveEmotion(contextRequirement.PositiveEmotion);
						}
						if (contextRequirement.BrainLogicGUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetBrainLogicGUID(contextRequirement.BrainLogicGUID);
						}
						if (contextRequirement.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetEmotionsInControl(contextRequirement.EmotionsInControl);
						}
						if (contextRequirement.BodySlider != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetBodySlider(contextRequirement.BodySlider);
						}
						if (contextRequirement.TogetherCard != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetTogetherCard(contextRequirement.TogetherCard);
						}
						if (contextRequirement.TogetherCardCategory != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetTogetherCardCategory(contextRequirement.TogetherCardCategory);
						}
						if (contextRequirement.CheckLevelValue)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetCheckLevelValue(contextRequirement.CheckLevelValue);
						}
						if (contextRequirement.Rule != ComparaisonOperator.LessThan)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetRule(contextRequirement.Rule);
						}
						if (contextRequirement.Value != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetValue(contextRequirement.Value);
						}
						if (contextRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetNumberOfItemsRule(contextRequirement.NumberOfItemsRule);
						}
						if (contextRequirement.NumberOfItemsValue != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetNumberOfItemsValue(contextRequirement.NumberOfItemsValue);
						}
						if (contextRequirement.MinutesValue != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetMinutesValue(contextRequirement.MinutesValue);
						}
						if (contextRequirement.TimeOfDayMinimum != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetTimeOfDayMinimum(contextRequirement.TimeOfDayMinimum);
						}
						if (contextRequirement.TimeOfDayMaximum != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetTimeOfDayMaximum(contextRequirement.TimeOfDayMaximum);
						}
						if (contextRequirement.MemoryType != MemoryLogType.Action)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetMemoryType(contextRequirement.MemoryType);
						}
						if (contextRequirement.Interval != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetInterval(contextRequirement.Interval);
						}
						if (contextRequirement.CheckInside)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetCheckInside(contextRequirement.CheckInside);
						}
						if (contextRequirement.TargettingSpecificItemTag)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetTargettingSpecificItemTag(contextRequirement.TargettingSpecificItemTag);
						}
						if (contextRequirement.CatalogueItem != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetCatalogueItem(contextRequirement.CatalogueItem);
						}
						if (contextRequirement.CatalogueItemTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetCatalogueItemTag(contextRequirement.CatalogueItemTag);
						}
						if (contextRequirement.TargettingSpecificItemSkin)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetTargettingSpecificItemSkin(contextRequirement.TargettingSpecificItemSkin);
						}
						if (contextRequirement.ItemSkin != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetItemSkin(contextRequirement.ItemSkin);
						}
						if (contextRequirement.TargettingSpecificItemSkinProperty)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetTargettingSpecificItemSkinProperty(contextRequirement.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement.SkinPropertyTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetSkinPropertyTag(contextRequirement.SkinPropertyTag);
						}
						if (contextRequirement.Price != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetPrice(contextRequirement.Price);
						}
						if (contextRequirement.Equipment != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetEquipment(contextRequirement.Equipment);
						}
						if (contextRequirement.EquipmentTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetEquipmentTag(contextRequirement.EquipmentTag);
						}
						if (contextRequirement.NewspaperArticle != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetNewspaperArticle(contextRequirement.NewspaperArticle);
						}
						if (contextRequirement.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement.TimePeriodSinceInMinutes != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetTimePeriodSinceInMinutes(contextRequirement.TimePeriodSinceInMinutes);
						}
						if (contextRequirement.OnlyCheckActiveOccupations)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetOnlyCheckActiveOccupations(contextRequirement.OnlyCheckActiveOccupations);
						}
						if (contextRequirement.KnownInformation != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetKnownInformation(contextRequirement.KnownInformation);
						}
						if (contextRequirement.Letter != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetLetter(contextRequirement.Letter);
						}
						if (contextRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetSocialActivityCharacterState(contextRequirement.SocialActivityCharacterState);
						}
						if (contextRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetSocialClusterCharacterStatus(contextRequirement.SocialClusterCharacterStatus);
						}
						if (contextRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetSocialClusterStatus(contextRequirement.SocialClusterStatus);
						}
						if (contextRequirement.Secret != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetSecret(contextRequirement.Secret);
						}
						if (contextRequirement.StatusEffect != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetStatusEffect(contextRequirement.StatusEffect);
						}
						if (contextRequirement.OutcomeType != OutcomeType.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetOutcomeType(contextRequirement.OutcomeType);
						}
						if (contextRequirement.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetItemTarget(contextRequirement.ItemTarget);
						}
						if (contextRequirement.Goal != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetGoal(contextRequirement.Goal);
						}
						if (contextRequirement.CheckForAnyCharacterInHousehold)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetCheckForAnyCharacterInHousehold(contextRequirement.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement.Score != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetScore(contextRequirement.Score);
						}
						if (contextRequirement.MaximumScoreValue != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetMaximumScoreValue(contextRequirement.MaximumScoreValue);
						}
						if (contextRequirement.CharacterRequirement != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetCharacterRequirement(contextRequirement.CharacterRequirement);
						}
						if (contextRequirement.ModelType != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetModelType(contextRequirement.ModelType);
						}
						if (contextRequirement.LocatorTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetLocatorTag(contextRequirement.LocatorTag);
						}
						if (contextRequirement.LifeStage != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetLifeStage(contextRequirement.LifeStage);
						}
						if (contextRequirement.EmotionToIgnore != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetEmotionToIgnore(contextRequirement.EmotionToIgnore);
						}
						if (contextRequirement.Days != ScheduleDaysOfWeek.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetDays(contextRequirement.Days);
						}
						if (contextRequirement.SuccessRateBaseLevel != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetSuccessRateBaseLevel(contextRequirement.SuccessRateBaseLevel);
						}
						if (contextRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetCharacterConversationRole(contextRequirement.CharacterConversationRole);
						}
						if (contextRequirement.ConversationTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetConversationTag(contextRequirement.ConversationTag);
						}
						if (contextRequirement.CheckOnlyIdleCharacters)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetCheckOnlyIdleCharacters(contextRequirement.CheckOnlyIdleCharacters);
						}
						if (contextRequirement.MustBeDifferentActions)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetMustBeDifferentActions(contextRequirement.MustBeDifferentActions);
						}
						if (contextRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetMultipleRequirementConditionType(contextRequirement.MultipleRequirementConditionType);
						}
						if (contextRequirement.RandomValueMinIsDynamic)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetRandomValueMinIsDynamic(contextRequirement.RandomValueMinIsDynamic);
						}
						if (contextRequirement.RandomValueMaxIsDynamic)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMaxIsDynamic);
						}
						if (contextRequirement.RandomValueMin != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetRandomValueMin(contextRequirement.RandomValueMin);
						}
						if (contextRequirement.RandomValueMax != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetRandomValueMax(contextRequirement.RandomValueMax);
						}
						if (contextRequirement.RandomValueWeighted)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetRandomValueWeighted(contextRequirement.RandomValueWeighted);
						}
						if (contextRequirement.RoundToInt)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetRoundToInt(contextRequirement.RoundToInt);
						}
						if (contextRequirement.TogetherCardMustSucceed)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetTogetherCardMustSucceed(contextRequirement.TogetherCardMustSucceed);
						}
						if (contextRequirement.SpecialLot != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetSpecialLot(contextRequirement.SpecialLot);
						}
						if (contextRequirement.Gender != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetGender(contextRequirement.Gender);
						}
						if (contextRequirement.CommunityBundle != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetCommunityBundle(contextRequirement.CommunityBundle);
						}
						if (contextRequirement.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetStorytellerBool(contextRequirement.StorytellerBool);
						}
						if (contextRequirement.Level != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetLevel(contextRequirement.Level);
						}
						if (contextRequirement.DoNotUseForTargetting)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetDoNotUseForTargetting(contextRequirement.DoNotUseForTargetting);
						}
						if (contextRequirement.TownAutonomyRule != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetTownAutonomyRule(contextRequirement.TownAutonomyRule);
						}
						if (contextRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetTownAutonomyDestinationState(contextRequirement.TownAutonomyDestinationState);
						}
						if (contextRequirement.LotItemLayer != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetLotItemLayer(contextRequirement.LotItemLayer);
						}
						if (contextRequirement.FastTravelMethod != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetFastTravelMethod(contextRequirement.FastTravelMethod);
						}
						if (contextRequirement.ItemFinderRule != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetItemFinderRule(contextRequirement.ItemFinderRule);
						}
						if (contextRequirement.ItemSlotType != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetItemSlotType(contextRequirement.ItemSlotType);
						}
						if (contextRequirement.AllSlotMustBeAvailable)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetAllSlotMustBeAvailable(contextRequirement.AllSlotMustBeAvailable);
						}
						if (contextRequirement.CharacterGUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetCharacterGUID(contextRequirement.CharacterGUID);
						}
						if (contextRequirement.MustBeTrue)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetMustBeTrue(contextRequirement.MustBeTrue);
						}
						if (contextRequirement.ItemSpawnerGroup != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetItemSpawnerGroup(contextRequirement.ItemSpawnerGroup);
						}
						if (contextRequirement.FromCollection != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetFromCollection(contextRequirement.FromCollection);
						}
						if (contextRequirement.DistanceFromLot != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetDistanceFromLot(contextRequirement.DistanceFromLot);
						}
						if (contextRequirement.WithCurrentGroup)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetWithCurrentGroup(contextRequirement.WithCurrentGroup);
						}
						if (contextRequirement.WithAnyCharacter)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ContextRequirements_GetArrayElement(l, gUID4)
								.SetWithAnyCharacter(contextRequirement.WithAnyCharacter);
						}
					}
				}
				if (animationUnit.SkinTag != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetSkinTag(animationUnit.SkinTag);
				}
				if (animationUnit.AnimationSkinTags != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).AnimationSkinTags_SetArraySize(animationUnit.AnimationSkinTags.Length);
					for (int m = 0; m < animationUnit.AnimationSkinTags.Length; m++)
					{
						UlongAndGuid ulongAndGuid = animationUnit.AnimationSkinTags[m];
						ulong gUID5 = ulongAndGuid.GUID;
						if (ulongAndGuid.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).AnimationSkinTags_GetArrayElement(m, gUID5)
								.SetGUID(ulongAndGuid.GUID);
						}
						if (ulongAndGuid.Value != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).AnimationSkinTags_GetArrayElement(m, gUID5)
								.SetValue(ulongAndGuid.Value);
						}
					}
				}
				if (animationUnit.Tags != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Tags_SetArraySize(animationUnit.Tags.Length);
					for (int n = 0; n < animationUnit.Tags.Length; n++)
					{
						UlongAndGuid ulongAndGuid2 = animationUnit.Tags[n];
						ulong gUID6 = ulongAndGuid2.GUID;
						if (ulongAndGuid2.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Tags_GetArrayElement(n, gUID6)
								.SetGUID(ulongAndGuid2.GUID);
						}
						if (ulongAndGuid2.Value != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Tags_GetArrayElement(n, gUID6)
								.SetValue(ulongAndGuid2.Value);
						}
					}
				}
				if (animationUnit.LoopType != AnimationLoopType.PlayOnce)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetLoopType(animationUnit.LoopType);
				}
				if (animationUnit.LoopCount != 0)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetLoopCount(animationUnit.LoopCount);
				}
				if (animationUnit.MinLoopCount != 0)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetMinLoopCount(animationUnit.MinLoopCount);
				}
				if (animationUnit.MaxLoopCount != 0)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetMaxLoopCount(animationUnit.MaxLoopCount);
				}
				if (animationUnit.Layer != AnimancerLayer.Base)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetLayer(animationUnit.Layer);
				}
				if (animationUnit.AnimationMaskingGroup != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetAnimationMaskingGroup(animationUnit.AnimationMaskingGroup);
				}
				if (animationUnit.LookAtTarget != LookAtTarget.None)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetLookAtTarget(animationUnit.LookAtTarget);
				}
				if (animationUnit.UseDefaultItemLocatorForLookAt)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetUseDefaultItemLocatorForLookAt(animationUnit.UseDefaultItemLocatorForLookAt);
				}
				if (animationUnit.ItemLocator != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetItemLocator(animationUnit.ItemLocator);
				}
				if (animationUnit.UseDefaultBodyLocatorForLookAt)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetUseDefaultBodyLocatorForLookAt(animationUnit.UseDefaultBodyLocatorForLookAt);
				}
				if (animationUnit.BodyLocator != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetBodyLocator(animationUnit.BodyLocator);
				}
				if (animationUnit.CanLookAtPasserBy)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetCanLookAtPasserBy(animationUnit.CanLookAtPasserBy);
				}
				if (animationUnit.Effects != AnimationEffects.None)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetEffects(animationUnit.Effects);
				}
				if (animationUnit.RiggingConstraints != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).RiggingConstraints_SetArraySize(animationUnit.RiggingConstraints.Length);
					for (int num2 = 0; num2 < animationUnit.RiggingConstraints.Length; num2++)
					{
						AnimationRiggingConstraints animationRiggingConstraints = animationUnit.RiggingConstraints[num2];
						ulong gUID7 = animationRiggingConstraints.GUID;
						if (animationRiggingConstraints.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).RiggingConstraints_GetArrayElement(num2, gUID7)
								.SetGUID(animationRiggingConstraints.GUID);
						}
						if (animationRiggingConstraints.ConstraintGroupGUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).RiggingConstraints_GetArrayElement(num2, gUID7)
								.SetConstraintGroupGUID(animationRiggingConstraints.ConstraintGroupGUID);
						}
					}
				}
				if (animationUnit.RiggingConstraintsWithWeights != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).RiggingConstraintsWithWeights_SetArraySize(animationUnit.RiggingConstraintsWithWeights.Length);
					for (int num3 = 0; num3 < animationUnit.RiggingConstraintsWithWeights.Length; num3++)
					{
						UlongAndGuid ulongAndGuid3 = animationUnit.RiggingConstraintsWithWeights[num3];
						ulong gUID8 = ulongAndGuid3.GUID;
						if (ulongAndGuid3.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).RiggingConstraintsWithWeights_GetArrayElement(num3, gUID8)
								.SetGUID(ulongAndGuid3.GUID);
						}
						if (ulongAndGuid3.Value != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).RiggingConstraintsWithWeights_GetArrayElement(num3, gUID8)
								.SetValue(ulongAndGuid3.Value);
						}
					}
				}
				if (animationUnit.UseLocatorOfPreviousInteraction)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetUseLocatorOfPreviousInteraction(animationUnit.UseLocatorOfPreviousInteraction);
				}
				if (animationUnit.PlaySpeed != null)
				{
					if (animationUnit.PlaySpeed.RandomizePlaySpeed)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).PlaySpeed.SetRandomizePlaySpeed(animationUnit.PlaySpeed.RandomizePlaySpeed);
					}
					if (animationUnit.PlaySpeed.PlaySpeed != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).PlaySpeed.SetPlaySpeed(animationUnit.PlaySpeed.PlaySpeed);
					}
					if (animationUnit.PlaySpeed.MinPlaySpeed != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).PlaySpeed.SetMinPlaySpeed(animationUnit.PlaySpeed.MinPlaySpeed);
					}
					if (animationUnit.PlaySpeed.MaxPlaySpeed != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).PlaySpeed.SetMaxPlaySpeed(animationUnit.PlaySpeed.MaxPlaySpeed);
					}
				}
				if (animationUnit.AudioTriggers != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).AudioTriggers_SetArraySize(animationUnit.AudioTriggers.Length);
					for (int num4 = 0; num4 < animationUnit.AudioTriggers.Length; num4++)
					{
						AnimationEffectAudioTrigger animationEffectAudioTrigger = animationUnit.AudioTriggers[num4];
						ulong gUID9 = animationEffectAudioTrigger.GUID;
						if (animationEffectAudioTrigger.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).AudioTriggers_GetArrayElement(num4, gUID9)
								.SetGUID(animationEffectAudioTrigger.GUID);
						}
						if (animationEffectAudioTrigger.StartTimePercentage != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).AudioTriggers_GetArrayElement(num4, gUID9)
								.SetStartTimePercentage(animationEffectAudioTrigger.StartTimePercentage);
						}
						if (animationEffectAudioTrigger.Skinnable)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).AudioTriggers_GetArrayElement(num4, gUID9)
								.SetSkinnable(animationEffectAudioTrigger.Skinnable);
						}
						if (animationEffectAudioTrigger.AudioContainer != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).AudioTriggers_GetArrayElement(num4, gUID9)
								.SetAudioContainer(animationEffectAudioTrigger.AudioContainer);
						}
						if (animationEffectAudioTrigger.SkinTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).AudioTriggers_GetArrayElement(num4, gUID9)
								.SetSkinTag(animationEffectAudioTrigger.SkinTag);
						}
						if (animationEffectAudioTrigger.StopAudioWhenActionStops)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).AudioTriggers_GetArrayElement(num4, gUID9)
								.SetStopAudioWhenActionStops(animationEffectAudioTrigger.StopAudioWhenActionStops);
						}
						if (animationEffectAudioTrigger.StopAudioWhenInteractionStops)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).AudioTriggers_GetArrayElement(num4, gUID9)
								.SetStopAudioWhenInteractionStops(animationEffectAudioTrigger.StopAudioWhenInteractionStops);
						}
					}
				}
				if (animationUnit.FadeInDuration != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetFadeInDuration(animationUnit.FadeInDuration);
				}
				if (animationUnit.ReferenceHeight != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetReferenceHeight(animationUnit.ReferenceHeight);
				}
				if (animationUnit.ReferenceTranslationSpeed != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetReferenceTranslationSpeed(animationUnit.ReferenceTranslationSpeed);
				}
				if (animationUnit.TranslationSpeed != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetTranslationSpeed(animationUnit.TranslationSpeed);
				}
				if (animationUnit.AnimationLocomotion != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetAnimationLocomotion(animationUnit.AnimationLocomotion);
				}
				if (animationUnit.ConsiderEquipmentHeight)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).SetConsiderEquipmentHeight(animationUnit.ConsiderEquipmentHeight);
				}
				if (animationUnit.CensoredRectangleOverlay != null)
				{
					if (animationUnit.CensoredRectangleOverlay.UseDefaultCensoredRendering)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).CensoredRectangleOverlay.SetUseDefaultCensoredRendering(animationUnit.CensoredRectangleOverlay.UseDefaultCensoredRendering);
					}
					if (animationUnit.CensoredRectangleOverlay.RenderingEffect != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).CensoredRectangleOverlay.SetRenderingEffect(animationUnit.CensoredRectangleOverlay.RenderingEffect);
					}
				}
				if (animationUnit.Outcomes != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Outcomes_SetArraySize(animationUnit.Outcomes.Length);
					for (int num5 = 0; num5 < animationUnit.Outcomes.Length; num5++)
					{
						AnimationOutcome animationOutcome = animationUnit.Outcomes[num5];
						ulong gUID10 = animationOutcome.GUID;
						if (animationOutcome.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Outcomes_GetArrayElement(num5, gUID10)
								.SetGUID(animationOutcome.GUID);
						}
						if (animationOutcome.StartTimePercentage != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Outcomes_GetArrayElement(num5, gUID10)
								.SetStartTimePercentage(animationOutcome.StartTimePercentage);
						}
						if (animationOutcome.EndTimePercentage != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Outcomes_GetArrayElement(num5, gUID10)
								.SetEndTimePercentage(animationOutcome.EndTimePercentage);
						}
						if (animationOutcome.Timing != ActionTiming.Start)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).Outcomes_GetArrayElement(num5, gUID10)
								.SetTiming(animationOutcome.Timing);
						}
					}
				}
				if (animationUnit.ItemsRequired == null)
				{
					continue;
				}
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ItemsRequired_SetArraySize(animationUnit.ItemsRequired.Length);
				for (int num6 = 0; num6 < animationUnit.ItemsRequired.Length; num6++)
				{
					AnimationItemRequired animationItemRequired = animationUnit.ItemsRequired[num6];
					ulong gUID11 = animationItemRequired.GUID;
					if (animationItemRequired.GUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ItemsRequired_GetArrayElement(num6, gUID11)
							.SetGUID(animationItemRequired.GUID);
					}
					if (animationItemRequired.TimeRequiredStart != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ItemsRequired_GetArrayElement(num6, gUID11)
							.SetTimeRequiredStart(animationItemRequired.TimeRequiredStart);
					}
					if (animationItemRequired.TimeRequiredEnd != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ItemsRequired_GetArrayElement(num6, gUID11)
							.SetTimeRequiredEnd(animationItemRequired.TimeRequiredEnd);
					}
					if (animationItemRequired.BodyLocatorGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ItemsRequired_GetArrayElement(num6, gUID11)
							.SetBodyLocatorGUID(animationItemRequired.BodyLocatorGUID);
					}
					if (animationItemRequired.ScaleItemToFitCharacterHeight)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ItemsRequired_GetArrayElement(num6, gUID11)
							.SetScaleItemToFitCharacterHeight(animationItemRequired.ScaleItemToFitCharacterHeight);
					}
					if (animationItemRequired.CatalogueSource != AnimationItemCatalogueSource.SelectItemCatalogue)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ItemsRequired_GetArrayElement(num6, gUID11)
							.SetCatalogueSource(animationItemRequired.CatalogueSource);
					}
					if (animationItemRequired.ItemCatalogueGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ItemsRequired_GetArrayElement(num6, gUID11)
							.SetItemCatalogueGUID(animationItemRequired.ItemCatalogueGUID);
					}
					if (animationItemRequired.TakeSwatchFromUsedItem)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ItemsRequired_GetArrayElement(num6, gUID11)
							.SetTakeSwatchFromUsedItem(animationItemRequired.TakeSwatchFromUsedItem);
					}
					if (animationItemRequired.SkinToInjectItem != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ItemsRequired_GetArrayElement(num6, gUID11)
							.SetSkinToInjectItem(animationItemRequired.SkinToInjectItem);
					}
					_ = animationItemRequired.OffsetTowardCharacterRotation;
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ItemsRequired_GetArrayElement(num6, gUID11)
						.SetOffsetTowardCharacterRotation(animationItemRequired.OffsetTowardCharacterRotation);
					_ = animationItemRequired.AngleOffset;
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Container_GetArrayElement(i, gUID).ItemsRequired_GetArrayElement(num6, gUID11)
						.SetAngleOffset(animationItemRequired.AngleOffset);
				}
			}
		}
		if (item.Condition != AnimationConditionTypes.Undefined)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetCondition(item.Condition);
		}
		if (item.ConditionValues != null)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ConditionValues_SetArraySize(item.ConditionValues.Length);
			for (int num7 = 0; num7 < item.ConditionValues.Length; num7++)
			{
				FloatAndGuid floatAndGuid2 = item.ConditionValues[num7];
				ulong gUID12 = floatAndGuid2.GUID;
				if (floatAndGuid2.GUID != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ConditionValues_GetArrayElement(num7, gUID12).SetGUID(floatAndGuid2.GUID);
				}
				if (floatAndGuid2.Value != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ConditionValues_GetArrayElement(num7, gUID12).SetValue(floatAndGuid2.Value);
				}
			}
		}
		if (item.ConsiderEquipmentHeightOffset)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetConsiderEquipmentHeightOffset(item.ConsiderEquipmentHeightOffset);
		}
		if (item.ContextRequirements != null)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_SetArraySize(item.ContextRequirements.Length);
			for (int num8 = 0; num8 < item.ContextRequirements.Length; num8++)
			{
				ContextRequirement contextRequirement2 = item.ContextRequirements[num8];
				ulong gUID13 = contextRequirement2.GUID;
				if (contextRequirement2.GUID != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetGUID(contextRequirement2.GUID);
				}
				if (contextRequirement2.Type != ContextRequirementType.Undefined)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetType(contextRequirement2.Type);
				}
				if (contextRequirement2.MultipleRequirements != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_SetArraySize(contextRequirement2.MultipleRequirements.Length);
					for (int num9 = 0; num9 < contextRequirement2.MultipleRequirements.Length; num9++)
					{
						ContextRequirement contextRequirement3 = contextRequirement2.MultipleRequirements[num9];
						ulong gUID14 = contextRequirement3.GUID;
						if (contextRequirement3.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetGUID(contextRequirement3.GUID);
						}
						if (contextRequirement3.Type != ContextRequirementType.Undefined)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetType(contextRequirement3.Type);
						}
						if (contextRequirement3.IgnoringSelf)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetIgnoringSelf(contextRequirement3.IgnoringSelf);
						}
						if (contextRequirement3.OneSideOfPairMustBeInHousehold)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement3.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement3.RecentAction != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetRecentAction(contextRequirement3.RecentAction);
						}
						if (contextRequirement3.RelationshipLabel != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetRelationshipLabel(contextRequirement3.RelationshipLabel);
						}
						if (contextRequirement3.RelationshipLabelUseEquivalences)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetRelationshipLabelUseEquivalences(contextRequirement3.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement3.WithRelationshipLabel != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetWithRelationshipLabel(contextRequirement3.WithRelationshipLabel);
						}
						if (contextRequirement3.OtherCharacterMustBeInHousehold)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetOtherCharacterMustBeInHousehold(contextRequirement3.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement3.OtherCharacterMustNotBeInHousehold)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement3.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement3.Skill != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetSkill(contextRequirement3.Skill);
						}
						if (contextRequirement3.ItemSkinType != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetItemSkinType(contextRequirement3.ItemSkinType);
						}
						if (contextRequirement3.SkinSkillRequirementProperty != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetSkinSkillRequirementProperty(contextRequirement3.SkinSkillRequirementProperty);
						}
						if (contextRequirement3.InteractionSkin != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetInteractionSkin(contextRequirement3.InteractionSkin);
						}
						if (contextRequirement3.IgnoreKnowledgeSkills)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetIgnoreKnowledgeSkills(contextRequirement3.IgnoreKnowledgeSkills);
						}
						if (contextRequirement3.WithLevelRequirement)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetWithLevelRequirement(contextRequirement3.WithLevelRequirement);
						}
						if (contextRequirement3.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetSkillLevelingRequirementRule(contextRequirement3.SkillLevelingRequirementRule);
						}
						if (contextRequirement3.SkillLevelingRequirementValue != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetSkillLevelingRequirementValue(contextRequirement3.SkillLevelingRequirementValue);
						}
						if (contextRequirement3.Want != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetWant(contextRequirement3.Want);
						}
						if (contextRequirement3.Aura != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetAura(contextRequirement3.Aura);
						}
						if (contextRequirement3.Occupation != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetOccupation(contextRequirement3.Occupation);
						}
						if (contextRequirement3.OccupationType != SchoolJobTypes.Job)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetOccupationType(contextRequirement3.OccupationType);
						}
						if (contextRequirement3.OccupationUnlockable != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetOccupationUnlockable(contextRequirement3.OccupationUnlockable);
						}
						if (contextRequirement3.IsUnlockableFromPresentOccupation)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetIsUnlockableFromPresentOccupation(contextRequirement3.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement3.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetOccupationFrom(contextRequirement3.OccupationFrom);
						}
						if (contextRequirement3.MinLevel != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetMinLevel(contextRequirement3.MinLevel);
						}
						if (contextRequirement3.CompanyTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetCompanyTag(contextRequirement3.CompanyTag);
						}
						if (contextRequirement3.Company != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetCompany(contextRequirement3.Company);
						}
						if (contextRequirement3.Domain != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetDomain(contextRequirement3.Domain);
						}
						if (contextRequirement3.Interaction != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetInteraction(contextRequirement3.Interaction);
						}
						if (contextRequirement3.InteractionGroup != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetInteractionGroup(contextRequirement3.InteractionGroup);
						}
						if (contextRequirement3.InteractionGroupToIgnore != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetInteractionGroupToIgnore(contextRequirement3.InteractionGroupToIgnore);
						}
						if (contextRequirement3.ItemState != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetItemState(contextRequirement3.ItemState);
						}
						if (contextRequirement3.PersonalityTrait != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetPersonalityTrait(contextRequirement3.PersonalityTrait);
						}
						if (contextRequirement3.OtherPersonalityTrait != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetOtherPersonalityTrait(contextRequirement3.OtherPersonalityTrait);
						}
						if (contextRequirement3.PersonalityTraitCategory != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetPersonalityTraitCategory(contextRequirement3.PersonalityTraitCategory);
						}
						if (contextRequirement3.LotType != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetLotType(contextRequirement3.LotType);
						}
						if (contextRequirement3.IsLotTypeForbidden)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetIsLotTypeForbidden(contextRequirement3.IsLotTypeForbidden);
						}
						if (contextRequirement3.Need != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetNeed(contextRequirement3.Need);
						}
						if (contextRequirement3.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetRandomSeedType(contextRequirement3.RandomSeedType);
						}
						if (contextRequirement3.ValueFrom != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetValueFrom(contextRequirement3.ValueFrom);
						}
						if (contextRequirement3.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement3.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement3.Emotion != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetEmotion(contextRequirement3.Emotion);
						}
						if (contextRequirement3.PositiveEmotion)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetPositiveEmotion(contextRequirement3.PositiveEmotion);
						}
						if (contextRequirement3.BrainLogicGUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetBrainLogicGUID(contextRequirement3.BrainLogicGUID);
						}
						if (contextRequirement3.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetEmotionsInControl(contextRequirement3.EmotionsInControl);
						}
						if (contextRequirement3.BodySlider != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetBodySlider(contextRequirement3.BodySlider);
						}
						if (contextRequirement3.TogetherCard != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetTogetherCard(contextRequirement3.TogetherCard);
						}
						if (contextRequirement3.TogetherCardCategory != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetTogetherCardCategory(contextRequirement3.TogetherCardCategory);
						}
						if (contextRequirement3.CheckLevelValue)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetCheckLevelValue(contextRequirement3.CheckLevelValue);
						}
						if (contextRequirement3.Rule != ComparaisonOperator.LessThan)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetRule(contextRequirement3.Rule);
						}
						if (contextRequirement3.Value != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetValue(contextRequirement3.Value);
						}
						if (contextRequirement3.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetNumberOfItemsRule(contextRequirement3.NumberOfItemsRule);
						}
						if (contextRequirement3.NumberOfItemsValue != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetNumberOfItemsValue(contextRequirement3.NumberOfItemsValue);
						}
						if (contextRequirement3.MinutesValue != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetMinutesValue(contextRequirement3.MinutesValue);
						}
						if (contextRequirement3.TimeOfDayMinimum != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetTimeOfDayMinimum(contextRequirement3.TimeOfDayMinimum);
						}
						if (contextRequirement3.TimeOfDayMaximum != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetTimeOfDayMaximum(contextRequirement3.TimeOfDayMaximum);
						}
						if (contextRequirement3.MemoryType != MemoryLogType.Action)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetMemoryType(contextRequirement3.MemoryType);
						}
						if (contextRequirement3.Interval != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetInterval(contextRequirement3.Interval);
						}
						if (contextRequirement3.CheckInside)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetCheckInside(contextRequirement3.CheckInside);
						}
						if (contextRequirement3.TargettingSpecificItemTag)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetTargettingSpecificItemTag(contextRequirement3.TargettingSpecificItemTag);
						}
						if (contextRequirement3.CatalogueItem != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetCatalogueItem(contextRequirement3.CatalogueItem);
						}
						if (contextRequirement3.CatalogueItemTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetCatalogueItemTag(contextRequirement3.CatalogueItemTag);
						}
						if (contextRequirement3.TargettingSpecificItemSkin)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetTargettingSpecificItemSkin(contextRequirement3.TargettingSpecificItemSkin);
						}
						if (contextRequirement3.ItemSkin != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetItemSkin(contextRequirement3.ItemSkin);
						}
						if (contextRequirement3.TargettingSpecificItemSkinProperty)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetTargettingSpecificItemSkinProperty(contextRequirement3.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement3.SkinPropertyTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetSkinPropertyTag(contextRequirement3.SkinPropertyTag);
						}
						if (contextRequirement3.Price != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetPrice(contextRequirement3.Price);
						}
						if (contextRequirement3.Equipment != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetEquipment(contextRequirement3.Equipment);
						}
						if (contextRequirement3.EquipmentTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetEquipmentTag(contextRequirement3.EquipmentTag);
						}
						if (contextRequirement3.NewspaperArticle != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetNewspaperArticle(contextRequirement3.NewspaperArticle);
						}
						if (contextRequirement3.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement3.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement3.TimePeriodSinceInMinutes != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetTimePeriodSinceInMinutes(contextRequirement3.TimePeriodSinceInMinutes);
						}
						if (contextRequirement3.OnlyCheckActiveOccupations)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetOnlyCheckActiveOccupations(contextRequirement3.OnlyCheckActiveOccupations);
						}
						if (contextRequirement3.KnownInformation != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetKnownInformation(contextRequirement3.KnownInformation);
						}
						if (contextRequirement3.Letter != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetLetter(contextRequirement3.Letter);
						}
						if (contextRequirement3.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetSocialActivityCharacterState(contextRequirement3.SocialActivityCharacterState);
						}
						if (contextRequirement3.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetSocialClusterCharacterStatus(contextRequirement3.SocialClusterCharacterStatus);
						}
						if (contextRequirement3.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetSocialClusterStatus(contextRequirement3.SocialClusterStatus);
						}
						if (contextRequirement3.Secret != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetSecret(contextRequirement3.Secret);
						}
						if (contextRequirement3.StatusEffect != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetStatusEffect(contextRequirement3.StatusEffect);
						}
						if (contextRequirement3.OutcomeType != OutcomeType.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetOutcomeType(contextRequirement3.OutcomeType);
						}
						if (contextRequirement3.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetItemTarget(contextRequirement3.ItemTarget);
						}
						if (contextRequirement3.Goal != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetGoal(contextRequirement3.Goal);
						}
						if (contextRequirement3.CheckForAnyCharacterInHousehold)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetCheckForAnyCharacterInHousehold(contextRequirement3.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement3.Score != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetScore(contextRequirement3.Score);
						}
						if (contextRequirement3.MaximumScoreValue != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetMaximumScoreValue(contextRequirement3.MaximumScoreValue);
						}
						if (contextRequirement3.CharacterRequirement != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetCharacterRequirement(contextRequirement3.CharacterRequirement);
						}
						if (contextRequirement3.ModelType != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetModelType(contextRequirement3.ModelType);
						}
						if (contextRequirement3.LocatorTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetLocatorTag(contextRequirement3.LocatorTag);
						}
						if (contextRequirement3.LifeStage != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetLifeStage(contextRequirement3.LifeStage);
						}
						if (contextRequirement3.EmotionToIgnore != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetEmotionToIgnore(contextRequirement3.EmotionToIgnore);
						}
						if (contextRequirement3.Days != ScheduleDaysOfWeek.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetDays(contextRequirement3.Days);
						}
						if (contextRequirement3.SuccessRateBaseLevel != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetSuccessRateBaseLevel(contextRequirement3.SuccessRateBaseLevel);
						}
						if (contextRequirement3.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetCharacterConversationRole(contextRequirement3.CharacterConversationRole);
						}
						if (contextRequirement3.ConversationTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetConversationTag(contextRequirement3.ConversationTag);
						}
						if (contextRequirement3.CheckOnlyIdleCharacters)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetCheckOnlyIdleCharacters(contextRequirement3.CheckOnlyIdleCharacters);
						}
						if (contextRequirement3.MustBeDifferentActions)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetMustBeDifferentActions(contextRequirement3.MustBeDifferentActions);
						}
						if (contextRequirement3.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetMultipleRequirementConditionType(contextRequirement3.MultipleRequirementConditionType);
						}
						if (contextRequirement3.RandomValueMinIsDynamic)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetRandomValueMinIsDynamic(contextRequirement3.RandomValueMinIsDynamic);
						}
						if (contextRequirement3.RandomValueMaxIsDynamic)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetRandomValueMaxIsDynamic(contextRequirement3.RandomValueMaxIsDynamic);
						}
						if (contextRequirement3.RandomValueMin != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetRandomValueMin(contextRequirement3.RandomValueMin);
						}
						if (contextRequirement3.RandomValueMax != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetRandomValueMax(contextRequirement3.RandomValueMax);
						}
						if (contextRequirement3.RandomValueWeighted)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetRandomValueWeighted(contextRequirement3.RandomValueWeighted);
						}
						if (contextRequirement3.RoundToInt)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetRoundToInt(contextRequirement3.RoundToInt);
						}
						if (contextRequirement3.TogetherCardMustSucceed)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetTogetherCardMustSucceed(contextRequirement3.TogetherCardMustSucceed);
						}
						if (contextRequirement3.SpecialLot != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetSpecialLot(contextRequirement3.SpecialLot);
						}
						if (contextRequirement3.Gender != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetGender(contextRequirement3.Gender);
						}
						if (contextRequirement3.CommunityBundle != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetCommunityBundle(contextRequirement3.CommunityBundle);
						}
						if (contextRequirement3.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetStorytellerBool(contextRequirement3.StorytellerBool);
						}
						if (contextRequirement3.Level != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetLevel(contextRequirement3.Level);
						}
						if (contextRequirement3.DoNotUseForTargetting)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetDoNotUseForTargetting(contextRequirement3.DoNotUseForTargetting);
						}
						if (contextRequirement3.TownAutonomyRule != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetTownAutonomyRule(contextRequirement3.TownAutonomyRule);
						}
						if (contextRequirement3.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetTownAutonomyDestinationState(contextRequirement3.TownAutonomyDestinationState);
						}
						if (contextRequirement3.LotItemLayer != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetLotItemLayer(contextRequirement3.LotItemLayer);
						}
						if (contextRequirement3.FastTravelMethod != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetFastTravelMethod(contextRequirement3.FastTravelMethod);
						}
						if (contextRequirement3.ItemFinderRule != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetItemFinderRule(contextRequirement3.ItemFinderRule);
						}
						if (contextRequirement3.ItemSlotType != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetItemSlotType(contextRequirement3.ItemSlotType);
						}
						if (contextRequirement3.AllSlotMustBeAvailable)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetAllSlotMustBeAvailable(contextRequirement3.AllSlotMustBeAvailable);
						}
						if (contextRequirement3.CharacterGUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetCharacterGUID(contextRequirement3.CharacterGUID);
						}
						if (contextRequirement3.MustBeTrue)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetMustBeTrue(contextRequirement3.MustBeTrue);
						}
						if (contextRequirement3.ItemSpawnerGroup != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetItemSpawnerGroup(contextRequirement3.ItemSpawnerGroup);
						}
						if (contextRequirement3.FromCollection != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetFromCollection(contextRequirement3.FromCollection);
						}
						if (contextRequirement3.DistanceFromLot != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetDistanceFromLot(contextRequirement3.DistanceFromLot);
						}
						if (contextRequirement3.WithCurrentGroup)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetWithCurrentGroup(contextRequirement3.WithCurrentGroup);
						}
						if (contextRequirement3.WithAnyCharacter)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleRequirements_GetArrayElement(num9, gUID14)
								.SetWithAnyCharacter(contextRequirement3.WithAnyCharacter);
						}
					}
				}
				if (contextRequirement2.Requirement != null)
				{
					if (contextRequirement2.Requirement.GUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetGUID(contextRequirement2.Requirement.GUID);
					}
					if (contextRequirement2.Requirement.Type != ContextRequirementType.Undefined)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetType(contextRequirement2.Requirement.Type);
					}
					if (contextRequirement2.Requirement.IgnoringSelf)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetIgnoringSelf(contextRequirement2.Requirement.IgnoringSelf);
					}
					if (contextRequirement2.Requirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetOneSideOfPairMustBeInHousehold(contextRequirement2.Requirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement2.Requirement.RecentAction != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetRecentAction(contextRequirement2.Requirement.RecentAction);
					}
					if (contextRequirement2.Requirement.RelationshipLabel != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetRelationshipLabel(contextRequirement2.Requirement.RelationshipLabel);
					}
					if (contextRequirement2.Requirement.RelationshipLabelUseEquivalences)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetRelationshipLabelUseEquivalences(contextRequirement2.Requirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement2.Requirement.WithRelationshipLabel != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetWithRelationshipLabel(contextRequirement2.Requirement.WithRelationshipLabel);
					}
					if (contextRequirement2.Requirement.OtherCharacterMustBeInHousehold)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetOtherCharacterMustBeInHousehold(contextRequirement2.Requirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement2.Requirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement2.Requirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement2.Requirement.Skill != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetSkill(contextRequirement2.Requirement.Skill);
					}
					if (contextRequirement2.Requirement.ItemSkinType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetItemSkinType(contextRequirement2.Requirement.ItemSkinType);
					}
					if (contextRequirement2.Requirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetSkinSkillRequirementProperty(contextRequirement2.Requirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement2.Requirement.InteractionSkin != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetInteractionSkin(contextRequirement2.Requirement.InteractionSkin);
					}
					if (contextRequirement2.Requirement.IgnoreKnowledgeSkills)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetIgnoreKnowledgeSkills(contextRequirement2.Requirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement2.Requirement.WithLevelRequirement)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetWithLevelRequirement(contextRequirement2.Requirement.WithLevelRequirement);
					}
					if (contextRequirement2.Requirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetSkillLevelingRequirementRule(contextRequirement2.Requirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement2.Requirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetSkillLevelingRequirementValue(contextRequirement2.Requirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement2.Requirement.Want != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetWant(contextRequirement2.Requirement.Want);
					}
					if (contextRequirement2.Requirement.Aura != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetAura(contextRequirement2.Requirement.Aura);
					}
					if (contextRequirement2.Requirement.Occupation != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetOccupation(contextRequirement2.Requirement.Occupation);
					}
					if (contextRequirement2.Requirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetOccupationType(contextRequirement2.Requirement.OccupationType);
					}
					if (contextRequirement2.Requirement.OccupationUnlockable != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetOccupationUnlockable(contextRequirement2.Requirement.OccupationUnlockable);
					}
					if (contextRequirement2.Requirement.IsUnlockableFromPresentOccupation)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetIsUnlockableFromPresentOccupation(contextRequirement2.Requirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement2.Requirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetOccupationFrom(contextRequirement2.Requirement.OccupationFrom);
					}
					if (contextRequirement2.Requirement.MinLevel != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetMinLevel(contextRequirement2.Requirement.MinLevel);
					}
					if (contextRequirement2.Requirement.CompanyTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetCompanyTag(contextRequirement2.Requirement.CompanyTag);
					}
					if (contextRequirement2.Requirement.Company != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetCompany(contextRequirement2.Requirement.Company);
					}
					if (contextRequirement2.Requirement.Domain != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetDomain(contextRequirement2.Requirement.Domain);
					}
					if (contextRequirement2.Requirement.Interaction != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetInteraction(contextRequirement2.Requirement.Interaction);
					}
					if (contextRequirement2.Requirement.InteractionGroup != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetInteractionGroup(contextRequirement2.Requirement.InteractionGroup);
					}
					if (contextRequirement2.Requirement.InteractionGroupToIgnore != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetInteractionGroupToIgnore(contextRequirement2.Requirement.InteractionGroupToIgnore);
					}
					if (contextRequirement2.Requirement.ItemState != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetItemState(contextRequirement2.Requirement.ItemState);
					}
					if (contextRequirement2.Requirement.PersonalityTrait != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetPersonalityTrait(contextRequirement2.Requirement.PersonalityTrait);
					}
					if (contextRequirement2.Requirement.OtherPersonalityTrait != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetOtherPersonalityTrait(contextRequirement2.Requirement.OtherPersonalityTrait);
					}
					if (contextRequirement2.Requirement.PersonalityTraitCategory != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetPersonalityTraitCategory(contextRequirement2.Requirement.PersonalityTraitCategory);
					}
					if (contextRequirement2.Requirement.LotType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetLotType(contextRequirement2.Requirement.LotType);
					}
					if (contextRequirement2.Requirement.IsLotTypeForbidden)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetIsLotTypeForbidden(contextRequirement2.Requirement.IsLotTypeForbidden);
					}
					if (contextRequirement2.Requirement.Need != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetNeed(contextRequirement2.Requirement.Need);
					}
					if (contextRequirement2.Requirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetRandomSeedType(contextRequirement2.Requirement.RandomSeedType);
					}
					if (contextRequirement2.Requirement.ValueFrom != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetValueFrom(contextRequirement2.Requirement.ValueFrom);
					}
					if (contextRequirement2.Requirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetNumberOfSkillsToHaveLeveled(contextRequirement2.Requirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement2.Requirement.Emotion != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetEmotion(contextRequirement2.Requirement.Emotion);
					}
					if (contextRequirement2.Requirement.PositiveEmotion)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetPositiveEmotion(contextRequirement2.Requirement.PositiveEmotion);
					}
					if (contextRequirement2.Requirement.BrainLogicGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetBrainLogicGUID(contextRequirement2.Requirement.BrainLogicGUID);
					}
					if (contextRequirement2.Requirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetEmotionsInControl(contextRequirement2.Requirement.EmotionsInControl);
					}
					if (contextRequirement2.Requirement.BodySlider != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetBodySlider(contextRequirement2.Requirement.BodySlider);
					}
					if (contextRequirement2.Requirement.TogetherCard != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetTogetherCard(contextRequirement2.Requirement.TogetherCard);
					}
					if (contextRequirement2.Requirement.TogetherCardCategory != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetTogetherCardCategory(contextRequirement2.Requirement.TogetherCardCategory);
					}
					if (contextRequirement2.Requirement.CheckLevelValue)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetCheckLevelValue(contextRequirement2.Requirement.CheckLevelValue);
					}
					if (contextRequirement2.Requirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetRule(contextRequirement2.Requirement.Rule);
					}
					if (contextRequirement2.Requirement.Value != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetValue(contextRequirement2.Requirement.Value);
					}
					if (contextRequirement2.Requirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetNumberOfItemsRule(contextRequirement2.Requirement.NumberOfItemsRule);
					}
					if (contextRequirement2.Requirement.NumberOfItemsValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetNumberOfItemsValue(contextRequirement2.Requirement.NumberOfItemsValue);
					}
					if (contextRequirement2.Requirement.MinutesValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetMinutesValue(contextRequirement2.Requirement.MinutesValue);
					}
					if (contextRequirement2.Requirement.TimeOfDayMinimum != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetTimeOfDayMinimum(contextRequirement2.Requirement.TimeOfDayMinimum);
					}
					if (contextRequirement2.Requirement.TimeOfDayMaximum != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetTimeOfDayMaximum(contextRequirement2.Requirement.TimeOfDayMaximum);
					}
					if (contextRequirement2.Requirement.MemoryType != MemoryLogType.Action)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetMemoryType(contextRequirement2.Requirement.MemoryType);
					}
					if (contextRequirement2.Requirement.Interval != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetInterval(contextRequirement2.Requirement.Interval);
					}
					if (contextRequirement2.Requirement.CheckInside)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetCheckInside(contextRequirement2.Requirement.CheckInside);
					}
					if (contextRequirement2.Requirement.TargettingSpecificItemTag)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetTargettingSpecificItemTag(contextRequirement2.Requirement.TargettingSpecificItemTag);
					}
					if (contextRequirement2.Requirement.CatalogueItem != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetCatalogueItem(contextRequirement2.Requirement.CatalogueItem);
					}
					if (contextRequirement2.Requirement.CatalogueItemTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetCatalogueItemTag(contextRequirement2.Requirement.CatalogueItemTag);
					}
					if (contextRequirement2.Requirement.TargettingSpecificItemSkin)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetTargettingSpecificItemSkin(contextRequirement2.Requirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement2.Requirement.ItemSkin != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetItemSkin(contextRequirement2.Requirement.ItemSkin);
					}
					if (contextRequirement2.Requirement.TargettingSpecificItemSkinProperty)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetTargettingSpecificItemSkinProperty(contextRequirement2.Requirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement2.Requirement.SkinPropertyTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetSkinPropertyTag(contextRequirement2.Requirement.SkinPropertyTag);
					}
					if (contextRequirement2.Requirement.Price != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetPrice(contextRequirement2.Requirement.Price);
					}
					if (contextRequirement2.Requirement.Equipment != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetEquipment(contextRequirement2.Requirement.Equipment);
					}
					if (contextRequirement2.Requirement.EquipmentTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetEquipmentTag(contextRequirement2.Requirement.EquipmentTag);
					}
					if (contextRequirement2.Requirement.NewspaperArticle != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetNewspaperArticle(contextRequirement2.Requirement.NewspaperArticle);
					}
					if (contextRequirement2.Requirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetNumberOfIssuesSinceLastPublished(contextRequirement2.Requirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement2.Requirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetTimePeriodSinceInMinutes(contextRequirement2.Requirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement2.Requirement.OnlyCheckActiveOccupations)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetOnlyCheckActiveOccupations(contextRequirement2.Requirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement2.Requirement.KnownInformation != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetKnownInformation(contextRequirement2.Requirement.KnownInformation);
					}
					if (contextRequirement2.Requirement.Letter != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetLetter(contextRequirement2.Requirement.Letter);
					}
					if (contextRequirement2.Requirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetSocialActivityCharacterState(contextRequirement2.Requirement.SocialActivityCharacterState);
					}
					if (contextRequirement2.Requirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetSocialClusterCharacterStatus(contextRequirement2.Requirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement2.Requirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetSocialClusterStatus(contextRequirement2.Requirement.SocialClusterStatus);
					}
					if (contextRequirement2.Requirement.Secret != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetSecret(contextRequirement2.Requirement.Secret);
					}
					if (contextRequirement2.Requirement.StatusEffect != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetStatusEffect(contextRequirement2.Requirement.StatusEffect);
					}
					if (contextRequirement2.Requirement.OutcomeType != OutcomeType.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetOutcomeType(contextRequirement2.Requirement.OutcomeType);
					}
					if (contextRequirement2.Requirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetItemTarget(contextRequirement2.Requirement.ItemTarget);
					}
					if (contextRequirement2.Requirement.Goal != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetGoal(contextRequirement2.Requirement.Goal);
					}
					if (contextRequirement2.Requirement.CheckForAnyCharacterInHousehold)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetCheckForAnyCharacterInHousehold(contextRequirement2.Requirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement2.Requirement.Score != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetScore(contextRequirement2.Requirement.Score);
					}
					if (contextRequirement2.Requirement.MaximumScoreValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetMaximumScoreValue(contextRequirement2.Requirement.MaximumScoreValue);
					}
					if (contextRequirement2.Requirement.CharacterRequirement != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetCharacterRequirement(contextRequirement2.Requirement.CharacterRequirement);
					}
					if (contextRequirement2.Requirement.ModelType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetModelType(contextRequirement2.Requirement.ModelType);
					}
					if (contextRequirement2.Requirement.LocatorTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetLocatorTag(contextRequirement2.Requirement.LocatorTag);
					}
					if (contextRequirement2.Requirement.LifeStage != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetLifeStage(contextRequirement2.Requirement.LifeStage);
					}
					if (contextRequirement2.Requirement.EmotionToIgnore != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetEmotionToIgnore(contextRequirement2.Requirement.EmotionToIgnore);
					}
					if (contextRequirement2.Requirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetDays(contextRequirement2.Requirement.Days);
					}
					if (contextRequirement2.Requirement.SuccessRateBaseLevel != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetSuccessRateBaseLevel(contextRequirement2.Requirement.SuccessRateBaseLevel);
					}
					if (contextRequirement2.Requirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetCharacterConversationRole(contextRequirement2.Requirement.CharacterConversationRole);
					}
					if (contextRequirement2.Requirement.ConversationTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetConversationTag(contextRequirement2.Requirement.ConversationTag);
					}
					if (contextRequirement2.Requirement.CheckOnlyIdleCharacters)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetCheckOnlyIdleCharacters(contextRequirement2.Requirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement2.Requirement.MustBeDifferentActions)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetMustBeDifferentActions(contextRequirement2.Requirement.MustBeDifferentActions);
					}
					if (contextRequirement2.Requirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetMultipleRequirementConditionType(contextRequirement2.Requirement.MultipleRequirementConditionType);
					}
					if (contextRequirement2.Requirement.RandomValueMinIsDynamic)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetRandomValueMinIsDynamic(contextRequirement2.Requirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement2.Requirement.RandomValueMaxIsDynamic)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetRandomValueMaxIsDynamic(contextRequirement2.Requirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement2.Requirement.RandomValueMin != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetRandomValueMin(contextRequirement2.Requirement.RandomValueMin);
					}
					if (contextRequirement2.Requirement.RandomValueMax != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetRandomValueMax(contextRequirement2.Requirement.RandomValueMax);
					}
					if (contextRequirement2.Requirement.RandomValueWeighted)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetRandomValueWeighted(contextRequirement2.Requirement.RandomValueWeighted);
					}
					if (contextRequirement2.Requirement.RoundToInt)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetRoundToInt(contextRequirement2.Requirement.RoundToInt);
					}
					if (contextRequirement2.Requirement.TogetherCardMustSucceed)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetTogetherCardMustSucceed(contextRequirement2.Requirement.TogetherCardMustSucceed);
					}
					if (contextRequirement2.Requirement.SpecialLot != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetSpecialLot(contextRequirement2.Requirement.SpecialLot);
					}
					if (contextRequirement2.Requirement.Gender != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetGender(contextRequirement2.Requirement.Gender);
					}
					if (contextRequirement2.Requirement.CommunityBundle != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetCommunityBundle(contextRequirement2.Requirement.CommunityBundle);
					}
					if (contextRequirement2.Requirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetStorytellerBool(contextRequirement2.Requirement.StorytellerBool);
					}
					if (contextRequirement2.Requirement.Level != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetLevel(contextRequirement2.Requirement.Level);
					}
					if (contextRequirement2.Requirement.DoNotUseForTargetting)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetDoNotUseForTargetting(contextRequirement2.Requirement.DoNotUseForTargetting);
					}
					if (contextRequirement2.Requirement.TownAutonomyRule != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetTownAutonomyRule(contextRequirement2.Requirement.TownAutonomyRule);
					}
					if (contextRequirement2.Requirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetTownAutonomyDestinationState(contextRequirement2.Requirement.TownAutonomyDestinationState);
					}
					if (contextRequirement2.Requirement.LotItemLayer != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetLotItemLayer(contextRequirement2.Requirement.LotItemLayer);
					}
					if (contextRequirement2.Requirement.FastTravelMethod != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetFastTravelMethod(contextRequirement2.Requirement.FastTravelMethod);
					}
					if (contextRequirement2.Requirement.ItemFinderRule != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetItemFinderRule(contextRequirement2.Requirement.ItemFinderRule);
					}
					if (contextRequirement2.Requirement.ItemSlotType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetItemSlotType(contextRequirement2.Requirement.ItemSlotType);
					}
					if (contextRequirement2.Requirement.AllSlotMustBeAvailable)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetAllSlotMustBeAvailable(contextRequirement2.Requirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement2.Requirement.CharacterGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetCharacterGUID(contextRequirement2.Requirement.CharacterGUID);
					}
					if (contextRequirement2.Requirement.MustBeTrue)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetMustBeTrue(contextRequirement2.Requirement.MustBeTrue);
					}
					if (contextRequirement2.Requirement.ItemSpawnerGroup != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetItemSpawnerGroup(contextRequirement2.Requirement.ItemSpawnerGroup);
					}
					if (contextRequirement2.Requirement.FromCollection != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetFromCollection(contextRequirement2.Requirement.FromCollection);
					}
					if (contextRequirement2.Requirement.DistanceFromLot != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetDistanceFromLot(contextRequirement2.Requirement.DistanceFromLot);
					}
					if (contextRequirement2.Requirement.WithCurrentGroup)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetWithCurrentGroup(contextRequirement2.Requirement.WithCurrentGroup);
					}
					if (contextRequirement2.Requirement.WithAnyCharacter)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).Requirement.SetWithAnyCharacter(contextRequirement2.Requirement.WithAnyCharacter);
					}
				}
				if (contextRequirement2.IgnoringSelf)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetIgnoringSelf(contextRequirement2.IgnoringSelf);
				}
				if (contextRequirement2.OneSideOfPairMustBeInHousehold)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetOneSideOfPairMustBeInHousehold(contextRequirement2.OneSideOfPairMustBeInHousehold);
				}
				if (contextRequirement2.RecentAction != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetRecentAction(contextRequirement2.RecentAction);
				}
				if (contextRequirement2.RecentActions != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RecentActions_SetArraySize(contextRequirement2.RecentActions.Length);
					for (int num10 = 0; num10 < contextRequirement2.RecentActions.Length; num10++)
					{
						UlongAndGuid ulongAndGuid4 = contextRequirement2.RecentActions[num10];
						ulong gUID15 = ulongAndGuid4.GUID;
						if (ulongAndGuid4.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RecentActions_GetArrayElement(num10, gUID15)
								.SetGUID(ulongAndGuid4.GUID);
						}
						if (ulongAndGuid4.Value != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RecentActions_GetArrayElement(num10, gUID15)
								.SetValue(ulongAndGuid4.Value);
						}
					}
				}
				if (contextRequirement2.RelationshipLabel != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetRelationshipLabel(contextRequirement2.RelationshipLabel);
				}
				if (contextRequirement2.RelationshipLabelUseEquivalences)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetRelationshipLabelUseEquivalences(contextRequirement2.RelationshipLabelUseEquivalences);
				}
				if (contextRequirement2.WithRelationshipLabel != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetWithRelationshipLabel(contextRequirement2.WithRelationshipLabel);
				}
				if (contextRequirement2.OtherCharacterMustBeInHousehold)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetOtherCharacterMustBeInHousehold(contextRequirement2.OtherCharacterMustBeInHousehold);
				}
				if (contextRequirement2.OtherCharacterMustNotBeInHousehold)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetOtherCharacterMustNotBeInHousehold(contextRequirement2.OtherCharacterMustNotBeInHousehold);
				}
				if (contextRequirement2.MustHaveAtLeastOneOfTheseLabels != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MustHaveAtLeastOneOfTheseLabels_SetArraySize(contextRequirement2.MustHaveAtLeastOneOfTheseLabels.Length);
					for (int num11 = 0; num11 < contextRequirement2.MustHaveAtLeastOneOfTheseLabels.Length; num11++)
					{
						UlongAndGuid ulongAndGuid5 = contextRequirement2.MustHaveAtLeastOneOfTheseLabels[num11];
						ulong gUID16 = ulongAndGuid5.GUID;
						if (ulongAndGuid5.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MustHaveAtLeastOneOfTheseLabels_GetArrayElement(num11, gUID16)
								.SetGUID(ulongAndGuid5.GUID);
						}
						if (ulongAndGuid5.Value != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MustHaveAtLeastOneOfTheseLabels_GetArrayElement(num11, gUID16)
								.SetValue(ulongAndGuid5.Value);
						}
					}
				}
				if (contextRequirement2.Skill != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetSkill(contextRequirement2.Skill);
				}
				if (contextRequirement2.ItemSkinType != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetItemSkinType(contextRequirement2.ItemSkinType);
				}
				if (contextRequirement2.SkinSkillRequirementProperty != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetSkinSkillRequirementProperty(contextRequirement2.SkinSkillRequirementProperty);
				}
				if (contextRequirement2.InteractionSkin != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetInteractionSkin(contextRequirement2.InteractionSkin);
				}
				if (contextRequirement2.IgnoreKnowledgeSkills)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetIgnoreKnowledgeSkills(contextRequirement2.IgnoreKnowledgeSkills);
				}
				if (contextRequirement2.WithLevelRequirement)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetWithLevelRequirement(contextRequirement2.WithLevelRequirement);
				}
				if (contextRequirement2.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetSkillLevelingRequirementRule(contextRequirement2.SkillLevelingRequirementRule);
				}
				if (contextRequirement2.SkillLevelingRequirementValue != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetSkillLevelingRequirementValue(contextRequirement2.SkillLevelingRequirementValue);
				}
				if (contextRequirement2.Want != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetWant(contextRequirement2.Want);
				}
				if (contextRequirement2.Aura != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetAura(contextRequirement2.Aura);
				}
				if (contextRequirement2.Occupation != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetOccupation(contextRequirement2.Occupation);
				}
				if (contextRequirement2.OccupationType != SchoolJobTypes.Job)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetOccupationType(contextRequirement2.OccupationType);
				}
				if (contextRequirement2.OccupationUnlockable != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetOccupationUnlockable(contextRequirement2.OccupationUnlockable);
				}
				if (contextRequirement2.IsUnlockableFromPresentOccupation)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetIsUnlockableFromPresentOccupation(contextRequirement2.IsUnlockableFromPresentOccupation);
				}
				if (contextRequirement2.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetOccupationFrom(contextRequirement2.OccupationFrom);
				}
				if (contextRequirement2.MinLevel != 0)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetMinLevel(contextRequirement2.MinLevel);
				}
				if (contextRequirement2.CompanyTag != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetCompanyTag(contextRequirement2.CompanyTag);
				}
				if (contextRequirement2.Company != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetCompany(contextRequirement2.Company);
				}
				if (contextRequirement2.Domain != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetDomain(contextRequirement2.Domain);
				}
				if (contextRequirement2.Interaction != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetInteraction(contextRequirement2.Interaction);
				}
				if (contextRequirement2.MultipleInteractions != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleInteractions_SetArraySize(contextRequirement2.MultipleInteractions.Length);
					for (int num12 = 0; num12 < contextRequirement2.MultipleInteractions.Length; num12++)
					{
						UlongAndGuid ulongAndGuid6 = contextRequirement2.MultipleInteractions[num12];
						ulong gUID17 = ulongAndGuid6.GUID;
						if (ulongAndGuid6.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleInteractions_GetArrayElement(num12, gUID17)
								.SetGUID(ulongAndGuid6.GUID);
						}
						if (ulongAndGuid6.Value != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).MultipleInteractions_GetArrayElement(num12, gUID17)
								.SetValue(ulongAndGuid6.Value);
						}
					}
				}
				if (contextRequirement2.InteractionGroup != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetInteractionGroup(contextRequirement2.InteractionGroup);
				}
				if (contextRequirement2.InteractionGroupToIgnore != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetInteractionGroupToIgnore(contextRequirement2.InteractionGroupToIgnore);
				}
				if (contextRequirement2.ItemState != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetItemState(contextRequirement2.ItemState);
				}
				if (contextRequirement2.PersonalityTrait != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetPersonalityTrait(contextRequirement2.PersonalityTrait);
				}
				if (contextRequirement2.OtherPersonalityTrait != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetOtherPersonalityTrait(contextRequirement2.OtherPersonalityTrait);
				}
				if (contextRequirement2.PersonalityTraitCategory != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetPersonalityTraitCategory(contextRequirement2.PersonalityTraitCategory);
				}
				if (contextRequirement2.LotType != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetLotType(contextRequirement2.LotType);
				}
				if (contextRequirement2.IsLotTypeForbidden)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetIsLotTypeForbidden(contextRequirement2.IsLotTypeForbidden);
				}
				if (contextRequirement2.Need != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetNeed(contextRequirement2.Need);
				}
				if (contextRequirement2.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetRandomSeedType(contextRequirement2.RandomSeedType);
				}
				if (contextRequirement2.ValueFrom != 0)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetValueFrom(contextRequirement2.ValueFrom);
				}
				if (contextRequirement2.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetNumberOfSkillsToHaveLeveled(contextRequirement2.NumberOfSkillsToHaveLeveled);
				}
				if (contextRequirement2.Emotion != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetEmotion(contextRequirement2.Emotion);
				}
				if (contextRequirement2.PositiveEmotion)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetPositiveEmotion(contextRequirement2.PositiveEmotion);
				}
				if (contextRequirement2.BrainLogicGUID != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetBrainLogicGUID(contextRequirement2.BrainLogicGUID);
				}
				if (contextRequirement2.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetEmotionsInControl(contextRequirement2.EmotionsInControl);
				}
				if (contextRequirement2.StatusEffectsToIgnore != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).StatusEffectsToIgnore_SetArraySize(contextRequirement2.StatusEffectsToIgnore.Length);
					for (int num13 = 0; num13 < contextRequirement2.StatusEffectsToIgnore.Length; num13++)
					{
						UlongAndGuid ulongAndGuid7 = contextRequirement2.StatusEffectsToIgnore[num13];
						ulong gUID18 = ulongAndGuid7.GUID;
						if (ulongAndGuid7.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).StatusEffectsToIgnore_GetArrayElement(num13, gUID18)
								.SetGUID(ulongAndGuid7.GUID);
						}
						if (ulongAndGuid7.Value != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).StatusEffectsToIgnore_GetArrayElement(num13, gUID18)
								.SetValue(ulongAndGuid7.Value);
						}
					}
				}
				if (contextRequirement2.BodySlider != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetBodySlider(contextRequirement2.BodySlider);
				}
				if (contextRequirement2.TogetherCard != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetTogetherCard(contextRequirement2.TogetherCard);
				}
				if (contextRequirement2.TogetherCardCategory != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetTogetherCardCategory(contextRequirement2.TogetherCardCategory);
				}
				if (contextRequirement2.CheckLevelValue)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetCheckLevelValue(contextRequirement2.CheckLevelValue);
				}
				if (contextRequirement2.Rule != ComparaisonOperator.LessThan)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetRule(contextRequirement2.Rule);
				}
				if (contextRequirement2.Value != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetValue(contextRequirement2.Value);
				}
				if (contextRequirement2.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetNumberOfItemsRule(contextRequirement2.NumberOfItemsRule);
				}
				if (contextRequirement2.NumberOfItemsValue != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetNumberOfItemsValue(contextRequirement2.NumberOfItemsValue);
				}
				if (contextRequirement2.MinutesValue != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetMinutesValue(contextRequirement2.MinutesValue);
				}
				if (contextRequirement2.TimeOfDayMinimum != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetTimeOfDayMinimum(contextRequirement2.TimeOfDayMinimum);
				}
				if (contextRequirement2.TimeOfDayMaximum != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetTimeOfDayMaximum(contextRequirement2.TimeOfDayMaximum);
				}
				if (contextRequirement2.MemoryType != MemoryLogType.Action)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetMemoryType(contextRequirement2.MemoryType);
				}
				if (contextRequirement2.Interval != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetInterval(contextRequirement2.Interval);
				}
				if (contextRequirement2.CheckInside)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetCheckInside(contextRequirement2.CheckInside);
				}
				if (contextRequirement2.TargettingSpecificItemTag)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetTargettingSpecificItemTag(contextRequirement2.TargettingSpecificItemTag);
				}
				if (contextRequirement2.CatalogueItem != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetCatalogueItem(contextRequirement2.CatalogueItem);
				}
				if (contextRequirement2.CatalogueItemTag != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetCatalogueItemTag(contextRequirement2.CatalogueItemTag);
				}
				if (contextRequirement2.TargettingSpecificItemSkin)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetTargettingSpecificItemSkin(contextRequirement2.TargettingSpecificItemSkin);
				}
				if (contextRequirement2.ItemSkin != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetItemSkin(contextRequirement2.ItemSkin);
				}
				if (contextRequirement2.ItemSkins != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).ItemSkins_SetArraySize(contextRequirement2.ItemSkins.Length);
					for (int num14 = 0; num14 < contextRequirement2.ItemSkins.Length; num14++)
					{
						UlongAndGuid ulongAndGuid8 = contextRequirement2.ItemSkins[num14];
						ulong gUID19 = ulongAndGuid8.GUID;
						if (ulongAndGuid8.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).ItemSkins_GetArrayElement(num14, gUID19)
								.SetGUID(ulongAndGuid8.GUID);
						}
						if (ulongAndGuid8.Value != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).ItemSkins_GetArrayElement(num14, gUID19)
								.SetValue(ulongAndGuid8.Value);
						}
					}
				}
				if (contextRequirement2.TargettingSpecificItemSkinProperty)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetTargettingSpecificItemSkinProperty(contextRequirement2.TargettingSpecificItemSkinProperty);
				}
				if (contextRequirement2.SkinPropertyTag != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetSkinPropertyTag(contextRequirement2.SkinPropertyTag);
				}
				if (contextRequirement2.Price != 0)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetPrice(contextRequirement2.Price);
				}
				if (contextRequirement2.Equipment != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetEquipment(contextRequirement2.Equipment);
				}
				if (contextRequirement2.EquipmentTag != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetEquipmentTag(contextRequirement2.EquipmentTag);
				}
				if (contextRequirement2.NewspaperArticle != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetNewspaperArticle(contextRequirement2.NewspaperArticle);
				}
				if (contextRequirement2.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetNumberOfIssuesSinceLastPublished(contextRequirement2.NumberOfIssuesSinceLastPublished);
				}
				if (contextRequirement2.TimePeriodSinceInMinutes != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetTimePeriodSinceInMinutes(contextRequirement2.TimePeriodSinceInMinutes);
				}
				if (contextRequirement2.OnlyCheckActiveOccupations)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetOnlyCheckActiveOccupations(contextRequirement2.OnlyCheckActiveOccupations);
				}
				if (contextRequirement2.WithOccupationRequirements != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_SetArraySize(contextRequirement2.WithOccupationRequirements.Length);
					for (int num15 = 0; num15 < contextRequirement2.WithOccupationRequirements.Length; num15++)
					{
						ContextRequirement contextRequirement4 = contextRequirement2.WithOccupationRequirements[num15];
						ulong gUID20 = contextRequirement4.GUID;
						if (contextRequirement4.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetGUID(contextRequirement4.GUID);
						}
						if (contextRequirement4.Type != ContextRequirementType.Undefined)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetType(contextRequirement4.Type);
						}
						if (contextRequirement4.IgnoringSelf)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetIgnoringSelf(contextRequirement4.IgnoringSelf);
						}
						if (contextRequirement4.OneSideOfPairMustBeInHousehold)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement4.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement4.RecentAction != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetRecentAction(contextRequirement4.RecentAction);
						}
						if (contextRequirement4.RelationshipLabel != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetRelationshipLabel(contextRequirement4.RelationshipLabel);
						}
						if (contextRequirement4.RelationshipLabelUseEquivalences)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetRelationshipLabelUseEquivalences(contextRequirement4.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement4.WithRelationshipLabel != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetWithRelationshipLabel(contextRequirement4.WithRelationshipLabel);
						}
						if (contextRequirement4.OtherCharacterMustBeInHousehold)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetOtherCharacterMustBeInHousehold(contextRequirement4.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement4.OtherCharacterMustNotBeInHousehold)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement4.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement4.Skill != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetSkill(contextRequirement4.Skill);
						}
						if (contextRequirement4.ItemSkinType != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetItemSkinType(contextRequirement4.ItemSkinType);
						}
						if (contextRequirement4.SkinSkillRequirementProperty != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetSkinSkillRequirementProperty(contextRequirement4.SkinSkillRequirementProperty);
						}
						if (contextRequirement4.InteractionSkin != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetInteractionSkin(contextRequirement4.InteractionSkin);
						}
						if (contextRequirement4.IgnoreKnowledgeSkills)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetIgnoreKnowledgeSkills(contextRequirement4.IgnoreKnowledgeSkills);
						}
						if (contextRequirement4.WithLevelRequirement)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetWithLevelRequirement(contextRequirement4.WithLevelRequirement);
						}
						if (contextRequirement4.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetSkillLevelingRequirementRule(contextRequirement4.SkillLevelingRequirementRule);
						}
						if (contextRequirement4.SkillLevelingRequirementValue != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetSkillLevelingRequirementValue(contextRequirement4.SkillLevelingRequirementValue);
						}
						if (contextRequirement4.Want != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetWant(contextRequirement4.Want);
						}
						if (contextRequirement4.Aura != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetAura(contextRequirement4.Aura);
						}
						if (contextRequirement4.Occupation != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetOccupation(contextRequirement4.Occupation);
						}
						if (contextRequirement4.OccupationType != SchoolJobTypes.Job)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetOccupationType(contextRequirement4.OccupationType);
						}
						if (contextRequirement4.OccupationUnlockable != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetOccupationUnlockable(contextRequirement4.OccupationUnlockable);
						}
						if (contextRequirement4.IsUnlockableFromPresentOccupation)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetIsUnlockableFromPresentOccupation(contextRequirement4.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement4.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetOccupationFrom(contextRequirement4.OccupationFrom);
						}
						if (contextRequirement4.MinLevel != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetMinLevel(contextRequirement4.MinLevel);
						}
						if (contextRequirement4.CompanyTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetCompanyTag(contextRequirement4.CompanyTag);
						}
						if (contextRequirement4.Company != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetCompany(contextRequirement4.Company);
						}
						if (contextRequirement4.Domain != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetDomain(contextRequirement4.Domain);
						}
						if (contextRequirement4.Interaction != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetInteraction(contextRequirement4.Interaction);
						}
						if (contextRequirement4.InteractionGroup != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetInteractionGroup(contextRequirement4.InteractionGroup);
						}
						if (contextRequirement4.InteractionGroupToIgnore != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetInteractionGroupToIgnore(contextRequirement4.InteractionGroupToIgnore);
						}
						if (contextRequirement4.ItemState != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetItemState(contextRequirement4.ItemState);
						}
						if (contextRequirement4.PersonalityTrait != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetPersonalityTrait(contextRequirement4.PersonalityTrait);
						}
						if (contextRequirement4.OtherPersonalityTrait != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetOtherPersonalityTrait(contextRequirement4.OtherPersonalityTrait);
						}
						if (contextRequirement4.PersonalityTraitCategory != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetPersonalityTraitCategory(contextRequirement4.PersonalityTraitCategory);
						}
						if (contextRequirement4.LotType != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetLotType(contextRequirement4.LotType);
						}
						if (contextRequirement4.IsLotTypeForbidden)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetIsLotTypeForbidden(contextRequirement4.IsLotTypeForbidden);
						}
						if (contextRequirement4.Need != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetNeed(contextRequirement4.Need);
						}
						if (contextRequirement4.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetRandomSeedType(contextRequirement4.RandomSeedType);
						}
						if (contextRequirement4.ValueFrom != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetValueFrom(contextRequirement4.ValueFrom);
						}
						if (contextRequirement4.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement4.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement4.Emotion != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetEmotion(contextRequirement4.Emotion);
						}
						if (contextRequirement4.PositiveEmotion)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetPositiveEmotion(contextRequirement4.PositiveEmotion);
						}
						if (contextRequirement4.BrainLogicGUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetBrainLogicGUID(contextRequirement4.BrainLogicGUID);
						}
						if (contextRequirement4.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetEmotionsInControl(contextRequirement4.EmotionsInControl);
						}
						if (contextRequirement4.BodySlider != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetBodySlider(contextRequirement4.BodySlider);
						}
						if (contextRequirement4.TogetherCard != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetTogetherCard(contextRequirement4.TogetherCard);
						}
						if (contextRequirement4.TogetherCardCategory != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetTogetherCardCategory(contextRequirement4.TogetherCardCategory);
						}
						if (contextRequirement4.CheckLevelValue)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetCheckLevelValue(contextRequirement4.CheckLevelValue);
						}
						if (contextRequirement4.Rule != ComparaisonOperator.LessThan)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetRule(contextRequirement4.Rule);
						}
						if (contextRequirement4.Value != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetValue(contextRequirement4.Value);
						}
						if (contextRequirement4.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetNumberOfItemsRule(contextRequirement4.NumberOfItemsRule);
						}
						if (contextRequirement4.NumberOfItemsValue != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetNumberOfItemsValue(contextRequirement4.NumberOfItemsValue);
						}
						if (contextRequirement4.MinutesValue != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetMinutesValue(contextRequirement4.MinutesValue);
						}
						if (contextRequirement4.TimeOfDayMinimum != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetTimeOfDayMinimum(contextRequirement4.TimeOfDayMinimum);
						}
						if (contextRequirement4.TimeOfDayMaximum != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetTimeOfDayMaximum(contextRequirement4.TimeOfDayMaximum);
						}
						if (contextRequirement4.MemoryType != MemoryLogType.Action)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetMemoryType(contextRequirement4.MemoryType);
						}
						if (contextRequirement4.Interval != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetInterval(contextRequirement4.Interval);
						}
						if (contextRequirement4.CheckInside)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetCheckInside(contextRequirement4.CheckInside);
						}
						if (contextRequirement4.TargettingSpecificItemTag)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetTargettingSpecificItemTag(contextRequirement4.TargettingSpecificItemTag);
						}
						if (contextRequirement4.CatalogueItem != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetCatalogueItem(contextRequirement4.CatalogueItem);
						}
						if (contextRequirement4.CatalogueItemTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetCatalogueItemTag(contextRequirement4.CatalogueItemTag);
						}
						if (contextRequirement4.TargettingSpecificItemSkin)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetTargettingSpecificItemSkin(contextRequirement4.TargettingSpecificItemSkin);
						}
						if (contextRequirement4.ItemSkin != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetItemSkin(contextRequirement4.ItemSkin);
						}
						if (contextRequirement4.TargettingSpecificItemSkinProperty)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetTargettingSpecificItemSkinProperty(contextRequirement4.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement4.SkinPropertyTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetSkinPropertyTag(contextRequirement4.SkinPropertyTag);
						}
						if (contextRequirement4.Price != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetPrice(contextRequirement4.Price);
						}
						if (contextRequirement4.Equipment != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetEquipment(contextRequirement4.Equipment);
						}
						if (contextRequirement4.EquipmentTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetEquipmentTag(contextRequirement4.EquipmentTag);
						}
						if (contextRequirement4.NewspaperArticle != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetNewspaperArticle(contextRequirement4.NewspaperArticle);
						}
						if (contextRequirement4.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement4.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement4.TimePeriodSinceInMinutes != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetTimePeriodSinceInMinutes(contextRequirement4.TimePeriodSinceInMinutes);
						}
						if (contextRequirement4.OnlyCheckActiveOccupations)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetOnlyCheckActiveOccupations(contextRequirement4.OnlyCheckActiveOccupations);
						}
						if (contextRequirement4.KnownInformation != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetKnownInformation(contextRequirement4.KnownInformation);
						}
						if (contextRequirement4.Letter != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetLetter(contextRequirement4.Letter);
						}
						if (contextRequirement4.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetSocialActivityCharacterState(contextRequirement4.SocialActivityCharacterState);
						}
						if (contextRequirement4.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetSocialClusterCharacterStatus(contextRequirement4.SocialClusterCharacterStatus);
						}
						if (contextRequirement4.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetSocialClusterStatus(contextRequirement4.SocialClusterStatus);
						}
						if (contextRequirement4.Secret != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetSecret(contextRequirement4.Secret);
						}
						if (contextRequirement4.StatusEffect != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetStatusEffect(contextRequirement4.StatusEffect);
						}
						if (contextRequirement4.OutcomeType != OutcomeType.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetOutcomeType(contextRequirement4.OutcomeType);
						}
						if (contextRequirement4.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetItemTarget(contextRequirement4.ItemTarget);
						}
						if (contextRequirement4.Goal != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetGoal(contextRequirement4.Goal);
						}
						if (contextRequirement4.CheckForAnyCharacterInHousehold)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetCheckForAnyCharacterInHousehold(contextRequirement4.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement4.Score != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetScore(contextRequirement4.Score);
						}
						if (contextRequirement4.MaximumScoreValue != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetMaximumScoreValue(contextRequirement4.MaximumScoreValue);
						}
						if (contextRequirement4.CharacterRequirement != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetCharacterRequirement(contextRequirement4.CharacterRequirement);
						}
						if (contextRequirement4.ModelType != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetModelType(contextRequirement4.ModelType);
						}
						if (contextRequirement4.LocatorTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetLocatorTag(contextRequirement4.LocatorTag);
						}
						if (contextRequirement4.LifeStage != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetLifeStage(contextRequirement4.LifeStage);
						}
						if (contextRequirement4.EmotionToIgnore != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetEmotionToIgnore(contextRequirement4.EmotionToIgnore);
						}
						if (contextRequirement4.Days != ScheduleDaysOfWeek.None)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetDays(contextRequirement4.Days);
						}
						if (contextRequirement4.SuccessRateBaseLevel != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetSuccessRateBaseLevel(contextRequirement4.SuccessRateBaseLevel);
						}
						if (contextRequirement4.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetCharacterConversationRole(contextRequirement4.CharacterConversationRole);
						}
						if (contextRequirement4.ConversationTag != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetConversationTag(contextRequirement4.ConversationTag);
						}
						if (contextRequirement4.CheckOnlyIdleCharacters)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetCheckOnlyIdleCharacters(contextRequirement4.CheckOnlyIdleCharacters);
						}
						if (contextRequirement4.MustBeDifferentActions)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetMustBeDifferentActions(contextRequirement4.MustBeDifferentActions);
						}
						if (contextRequirement4.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetMultipleRequirementConditionType(contextRequirement4.MultipleRequirementConditionType);
						}
						if (contextRequirement4.RandomValueMinIsDynamic)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetRandomValueMinIsDynamic(contextRequirement4.RandomValueMinIsDynamic);
						}
						if (contextRequirement4.RandomValueMaxIsDynamic)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetRandomValueMaxIsDynamic(contextRequirement4.RandomValueMaxIsDynamic);
						}
						if (contextRequirement4.RandomValueMin != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetRandomValueMin(contextRequirement4.RandomValueMin);
						}
						if (contextRequirement4.RandomValueMax != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetRandomValueMax(contextRequirement4.RandomValueMax);
						}
						if (contextRequirement4.RandomValueWeighted)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetRandomValueWeighted(contextRequirement4.RandomValueWeighted);
						}
						if (contextRequirement4.RoundToInt)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetRoundToInt(contextRequirement4.RoundToInt);
						}
						if (contextRequirement4.TogetherCardMustSucceed)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetTogetherCardMustSucceed(contextRequirement4.TogetherCardMustSucceed);
						}
						if (contextRequirement4.SpecialLot != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetSpecialLot(contextRequirement4.SpecialLot);
						}
						if (contextRequirement4.Gender != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetGender(contextRequirement4.Gender);
						}
						if (contextRequirement4.CommunityBundle != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetCommunityBundle(contextRequirement4.CommunityBundle);
						}
						if (contextRequirement4.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetStorytellerBool(contextRequirement4.StorytellerBool);
						}
						if (contextRequirement4.Level != 0)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetLevel(contextRequirement4.Level);
						}
						if (contextRequirement4.DoNotUseForTargetting)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetDoNotUseForTargetting(contextRequirement4.DoNotUseForTargetting);
						}
						if (contextRequirement4.TownAutonomyRule != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetTownAutonomyRule(contextRequirement4.TownAutonomyRule);
						}
						if (contextRequirement4.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetTownAutonomyDestinationState(contextRequirement4.TownAutonomyDestinationState);
						}
						if (contextRequirement4.LotItemLayer != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetLotItemLayer(contextRequirement4.LotItemLayer);
						}
						if (contextRequirement4.FastTravelMethod != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetFastTravelMethod(contextRequirement4.FastTravelMethod);
						}
						if (contextRequirement4.ItemFinderRule != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetItemFinderRule(contextRequirement4.ItemFinderRule);
						}
						if (contextRequirement4.ItemSlotType != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetItemSlotType(contextRequirement4.ItemSlotType);
						}
						if (contextRequirement4.AllSlotMustBeAvailable)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetAllSlotMustBeAvailable(contextRequirement4.AllSlotMustBeAvailable);
						}
						if (contextRequirement4.CharacterGUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetCharacterGUID(contextRequirement4.CharacterGUID);
						}
						if (contextRequirement4.MustBeTrue)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetMustBeTrue(contextRequirement4.MustBeTrue);
						}
						if (contextRequirement4.ItemSpawnerGroup != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetItemSpawnerGroup(contextRequirement4.ItemSpawnerGroup);
						}
						if (contextRequirement4.FromCollection != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetFromCollection(contextRequirement4.FromCollection);
						}
						if (contextRequirement4.DistanceFromLot != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetDistanceFromLot(contextRequirement4.DistanceFromLot);
						}
						if (contextRequirement4.WithCurrentGroup)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetWithCurrentGroup(contextRequirement4.WithCurrentGroup);
						}
						if (contextRequirement4.WithAnyCharacter)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).WithOccupationRequirements_GetArrayElement(num15, gUID20)
								.SetWithAnyCharacter(contextRequirement4.WithAnyCharacter);
						}
					}
				}
				if (contextRequirement2.KnownInformation != 0)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetKnownInformation(contextRequirement2.KnownInformation);
				}
				if (contextRequirement2.Letter != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetLetter(contextRequirement2.Letter);
				}
				if (contextRequirement2.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetSocialActivityCharacterState(contextRequirement2.SocialActivityCharacterState);
				}
				if (contextRequirement2.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetSocialClusterCharacterStatus(contextRequirement2.SocialClusterCharacterStatus);
				}
				if (contextRequirement2.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetSocialClusterStatus(contextRequirement2.SocialClusterStatus);
				}
				if (contextRequirement2.Secret != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetSecret(contextRequirement2.Secret);
				}
				if (contextRequirement2.StatusEffect != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetStatusEffect(contextRequirement2.StatusEffect);
				}
				if (contextRequirement2.OutcomeType != OutcomeType.None)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetOutcomeType(contextRequirement2.OutcomeType);
				}
				if (contextRequirement2.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetItemTarget(contextRequirement2.ItemTarget);
				}
				if (contextRequirement2.Goal != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetGoal(contextRequirement2.Goal);
				}
				if (contextRequirement2.CheckForAnyCharacterInHousehold)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetCheckForAnyCharacterInHousehold(contextRequirement2.CheckForAnyCharacterInHousehold);
				}
				if (contextRequirement2.Score != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetScore(contextRequirement2.Score);
				}
				if (contextRequirement2.MaximumScoreValue != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetMaximumScoreValue(contextRequirement2.MaximumScoreValue);
				}
				if (contextRequirement2.CharacterRequirement != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetCharacterRequirement(contextRequirement2.CharacterRequirement);
				}
				if (contextRequirement2.ModelType != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetModelType(contextRequirement2.ModelType);
				}
				if (contextRequirement2.LocatorTag != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetLocatorTag(contextRequirement2.LocatorTag);
				}
				if (contextRequirement2.LifeStage != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetLifeStage(contextRequirement2.LifeStage);
				}
				if (contextRequirement2.EmotionToIgnore != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetEmotionToIgnore(contextRequirement2.EmotionToIgnore);
				}
				if (contextRequirement2.Days != ScheduleDaysOfWeek.None)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetDays(contextRequirement2.Days);
				}
				if (contextRequirement2.SuccessRateBaseLevel != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetSuccessRateBaseLevel(contextRequirement2.SuccessRateBaseLevel);
				}
				if (contextRequirement2.SuccessRateModifiers != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SuccessRateModifiers_SetArraySize(contextRequirement2.SuccessRateModifiers.Length);
					for (int num16 = 0; num16 < contextRequirement2.SuccessRateModifiers.Length; num16++)
					{
						UlongAndGuid ulongAndGuid9 = contextRequirement2.SuccessRateModifiers[num16];
						ulong gUID21 = ulongAndGuid9.GUID;
						if (ulongAndGuid9.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SuccessRateModifiers_GetArrayElement(num16, gUID21)
								.SetGUID(ulongAndGuid9.GUID);
						}
						if (ulongAndGuid9.Value != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SuccessRateModifiers_GetArrayElement(num16, gUID21)
								.SetValue(ulongAndGuid9.Value);
						}
					}
				}
				if (contextRequirement2.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetCharacterConversationRole(contextRequirement2.CharacterConversationRole);
				}
				if (contextRequirement2.ConversationTag != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetConversationTag(contextRequirement2.ConversationTag);
				}
				if (contextRequirement2.CheckOnlyIdleCharacters)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetCheckOnlyIdleCharacters(contextRequirement2.CheckOnlyIdleCharacters);
				}
				if (contextRequirement2.MustBeDifferentActions)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetMustBeDifferentActions(contextRequirement2.MustBeDifferentActions);
				}
				if (contextRequirement2.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetMultipleRequirementConditionType(contextRequirement2.MultipleRequirementConditionType);
				}
				if (contextRequirement2.RandomValueMinIsDynamic)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetRandomValueMinIsDynamic(contextRequirement2.RandomValueMinIsDynamic);
				}
				if (contextRequirement2.RandomValueMaxIsDynamic)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetRandomValueMaxIsDynamic(contextRequirement2.RandomValueMaxIsDynamic);
				}
				if (contextRequirement2.RandomValueMin != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetRandomValueMin(contextRequirement2.RandomValueMin);
				}
				if (contextRequirement2.RandomValueMax != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetRandomValueMax(contextRequirement2.RandomValueMax);
				}
				if (contextRequirement2.RandomValueMinDynamicRequirement != null)
				{
					if (contextRequirement2.RandomValueMinDynamicRequirement.GUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetGUID(contextRequirement2.RandomValueMinDynamicRequirement.GUID);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetType(contextRequirement2.RandomValueMinDynamicRequirement.Type);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.IgnoringSelf)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetIgnoringSelf(contextRequirement2.RandomValueMinDynamicRequirement.IgnoringSelf);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetOneSideOfPairMustBeInHousehold(contextRequirement2.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.RecentAction != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetRecentAction(contextRequirement2.RandomValueMinDynamicRequirement.RecentAction);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.RelationshipLabel != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetRelationshipLabel(contextRequirement2.RandomValueMinDynamicRequirement.RelationshipLabel);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetRelationshipLabelUseEquivalences(contextRequirement2.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.WithRelationshipLabel != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetWithRelationshipLabel(contextRequirement2.RandomValueMinDynamicRequirement.WithRelationshipLabel);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetOtherCharacterMustBeInHousehold(contextRequirement2.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement2.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Skill != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetSkill(contextRequirement2.RandomValueMinDynamicRequirement.Skill);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.ItemSkinType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetItemSkinType(contextRequirement2.RandomValueMinDynamicRequirement.ItemSkinType);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetSkinSkillRequirementProperty(contextRequirement2.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.InteractionSkin != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetInteractionSkin(contextRequirement2.RandomValueMinDynamicRequirement.InteractionSkin);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetIgnoreKnowledgeSkills(contextRequirement2.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.WithLevelRequirement)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetWithLevelRequirement(contextRequirement2.RandomValueMinDynamicRequirement.WithLevelRequirement);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetSkillLevelingRequirementRule(contextRequirement2.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetSkillLevelingRequirementValue(contextRequirement2.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Want != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetWant(contextRequirement2.RandomValueMinDynamicRequirement.Want);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Aura != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetAura(contextRequirement2.RandomValueMinDynamicRequirement.Aura);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Occupation != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetOccupation(contextRequirement2.RandomValueMinDynamicRequirement.Occupation);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetOccupationType(contextRequirement2.RandomValueMinDynamicRequirement.OccupationType);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.OccupationUnlockable != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetOccupationUnlockable(contextRequirement2.RandomValueMinDynamicRequirement.OccupationUnlockable);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetIsUnlockableFromPresentOccupation(contextRequirement2.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetOccupationFrom(contextRequirement2.RandomValueMinDynamicRequirement.OccupationFrom);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.MinLevel != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetMinLevel(contextRequirement2.RandomValueMinDynamicRequirement.MinLevel);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.CompanyTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetCompanyTag(contextRequirement2.RandomValueMinDynamicRequirement.CompanyTag);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Company != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetCompany(contextRequirement2.RandomValueMinDynamicRequirement.Company);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Domain != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetDomain(contextRequirement2.RandomValueMinDynamicRequirement.Domain);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Interaction != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetInteraction(contextRequirement2.RandomValueMinDynamicRequirement.Interaction);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.InteractionGroup != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetInteractionGroup(contextRequirement2.RandomValueMinDynamicRequirement.InteractionGroup);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetInteractionGroupToIgnore(contextRequirement2.RandomValueMinDynamicRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.ItemState != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetItemState(contextRequirement2.RandomValueMinDynamicRequirement.ItemState);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.PersonalityTrait != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetPersonalityTrait(contextRequirement2.RandomValueMinDynamicRequirement.PersonalityTrait);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetOtherPersonalityTrait(contextRequirement2.RandomValueMinDynamicRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetPersonalityTraitCategory(contextRequirement2.RandomValueMinDynamicRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.LotType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetLotType(contextRequirement2.RandomValueMinDynamicRequirement.LotType);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.IsLotTypeForbidden)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetIsLotTypeForbidden(contextRequirement2.RandomValueMinDynamicRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Need != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetNeed(contextRequirement2.RandomValueMinDynamicRequirement.Need);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetRandomSeedType(contextRequirement2.RandomValueMinDynamicRequirement.RandomSeedType);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.ValueFrom != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetValueFrom(contextRequirement2.RandomValueMinDynamicRequirement.ValueFrom);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetNumberOfSkillsToHaveLeveled(contextRequirement2.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Emotion != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetEmotion(contextRequirement2.RandomValueMinDynamicRequirement.Emotion);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.PositiveEmotion)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetPositiveEmotion(contextRequirement2.RandomValueMinDynamicRequirement.PositiveEmotion);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.BrainLogicGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetBrainLogicGUID(contextRequirement2.RandomValueMinDynamicRequirement.BrainLogicGUID);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetEmotionsInControl(contextRequirement2.RandomValueMinDynamicRequirement.EmotionsInControl);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.BodySlider != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetBodySlider(contextRequirement2.RandomValueMinDynamicRequirement.BodySlider);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.TogetherCard != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetTogetherCard(contextRequirement2.RandomValueMinDynamicRequirement.TogetherCard);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.TogetherCardCategory != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetTogetherCardCategory(contextRequirement2.RandomValueMinDynamicRequirement.TogetherCardCategory);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.CheckLevelValue)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetCheckLevelValue(contextRequirement2.RandomValueMinDynamicRequirement.CheckLevelValue);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetRule(contextRequirement2.RandomValueMinDynamicRequirement.Rule);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Value != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetValue(contextRequirement2.RandomValueMinDynamicRequirement.Value);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetNumberOfItemsRule(contextRequirement2.RandomValueMinDynamicRequirement.NumberOfItemsRule);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.NumberOfItemsValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetNumberOfItemsValue(contextRequirement2.RandomValueMinDynamicRequirement.NumberOfItemsValue);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.MinutesValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetMinutesValue(contextRequirement2.RandomValueMinDynamicRequirement.MinutesValue);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetTimeOfDayMinimum(contextRequirement2.RandomValueMinDynamicRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetTimeOfDayMaximum(contextRequirement2.RandomValueMinDynamicRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetMemoryType(contextRequirement2.RandomValueMinDynamicRequirement.MemoryType);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Interval != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetInterval(contextRequirement2.RandomValueMinDynamicRequirement.Interval);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.CheckInside)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetCheckInside(contextRequirement2.RandomValueMinDynamicRequirement.CheckInside);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.TargettingSpecificItemTag)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetTargettingSpecificItemTag(contextRequirement2.RandomValueMinDynamicRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.CatalogueItem != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetCatalogueItem(contextRequirement2.RandomValueMinDynamicRequirement.CatalogueItem);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.CatalogueItemTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetCatalogueItemTag(contextRequirement2.RandomValueMinDynamicRequirement.CatalogueItemTag);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkin(contextRequirement2.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.ItemSkin != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetItemSkin(contextRequirement2.RandomValueMinDynamicRequirement.ItemSkin);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkinProperty(contextRequirement2.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.SkinPropertyTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetSkinPropertyTag(contextRequirement2.RandomValueMinDynamicRequirement.SkinPropertyTag);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Price != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetPrice(contextRequirement2.RandomValueMinDynamicRequirement.Price);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Equipment != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetEquipment(contextRequirement2.RandomValueMinDynamicRequirement.Equipment);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.EquipmentTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetEquipmentTag(contextRequirement2.RandomValueMinDynamicRequirement.EquipmentTag);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.NewspaperArticle != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetNewspaperArticle(contextRequirement2.RandomValueMinDynamicRequirement.NewspaperArticle);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetNumberOfIssuesSinceLastPublished(contextRequirement2.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetTimePeriodSinceInMinutes(contextRequirement2.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetOnlyCheckActiveOccupations(contextRequirement2.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.KnownInformation != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetKnownInformation(contextRequirement2.RandomValueMinDynamicRequirement.KnownInformation);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Letter != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetLetter(contextRequirement2.RandomValueMinDynamicRequirement.Letter);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetSocialActivityCharacterState(contextRequirement2.RandomValueMinDynamicRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetSocialClusterCharacterStatus(contextRequirement2.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetSocialClusterStatus(contextRequirement2.RandomValueMinDynamicRequirement.SocialClusterStatus);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Secret != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetSecret(contextRequirement2.RandomValueMinDynamicRequirement.Secret);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.StatusEffect != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetStatusEffect(contextRequirement2.RandomValueMinDynamicRequirement.StatusEffect);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetOutcomeType(contextRequirement2.RandomValueMinDynamicRequirement.OutcomeType);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetItemTarget(contextRequirement2.RandomValueMinDynamicRequirement.ItemTarget);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Goal != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetGoal(contextRequirement2.RandomValueMinDynamicRequirement.Goal);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetCheckForAnyCharacterInHousehold(contextRequirement2.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Score != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetScore(contextRequirement2.RandomValueMinDynamicRequirement.Score);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.MaximumScoreValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetMaximumScoreValue(contextRequirement2.RandomValueMinDynamicRequirement.MaximumScoreValue);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.CharacterRequirement != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetCharacterRequirement(contextRequirement2.RandomValueMinDynamicRequirement.CharacterRequirement);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.ModelType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetModelType(contextRequirement2.RandomValueMinDynamicRequirement.ModelType);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.LocatorTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetLocatorTag(contextRequirement2.RandomValueMinDynamicRequirement.LocatorTag);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.LifeStage != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetLifeStage(contextRequirement2.RandomValueMinDynamicRequirement.LifeStage);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.EmotionToIgnore != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetEmotionToIgnore(contextRequirement2.RandomValueMinDynamicRequirement.EmotionToIgnore);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetDays(contextRequirement2.RandomValueMinDynamicRequirement.Days);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetSuccessRateBaseLevel(contextRequirement2.RandomValueMinDynamicRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetCharacterConversationRole(contextRequirement2.RandomValueMinDynamicRequirement.CharacterConversationRole);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.ConversationTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetConversationTag(contextRequirement2.RandomValueMinDynamicRequirement.ConversationTag);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetCheckOnlyIdleCharacters(contextRequirement2.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.MustBeDifferentActions)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetMustBeDifferentActions(contextRequirement2.RandomValueMinDynamicRequirement.MustBeDifferentActions);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetMultipleRequirementConditionType(contextRequirement2.RandomValueMinDynamicRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetRandomValueMinIsDynamic(contextRequirement2.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetRandomValueMaxIsDynamic(contextRequirement2.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.RandomValueMin != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetRandomValueMin(contextRequirement2.RandomValueMinDynamicRequirement.RandomValueMin);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.RandomValueMax != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetRandomValueMax(contextRequirement2.RandomValueMinDynamicRequirement.RandomValueMax);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.RandomValueWeighted)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetRandomValueWeighted(contextRequirement2.RandomValueMinDynamicRequirement.RandomValueWeighted);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.RoundToInt)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetRoundToInt(contextRequirement2.RandomValueMinDynamicRequirement.RoundToInt);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.TogetherCardMustSucceed)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetTogetherCardMustSucceed(contextRequirement2.RandomValueMinDynamicRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.SpecialLot != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetSpecialLot(contextRequirement2.RandomValueMinDynamicRequirement.SpecialLot);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Gender != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetGender(contextRequirement2.RandomValueMinDynamicRequirement.Gender);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.CommunityBundle != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetCommunityBundle(contextRequirement2.RandomValueMinDynamicRequirement.CommunityBundle);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetStorytellerBool(contextRequirement2.RandomValueMinDynamicRequirement.StorytellerBool);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.Level != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetLevel(contextRequirement2.RandomValueMinDynamicRequirement.Level);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.DoNotUseForTargetting)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetDoNotUseForTargetting(contextRequirement2.RandomValueMinDynamicRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.TownAutonomyRule != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetTownAutonomyRule(contextRequirement2.RandomValueMinDynamicRequirement.TownAutonomyRule);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetTownAutonomyDestinationState(contextRequirement2.RandomValueMinDynamicRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.LotItemLayer != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetLotItemLayer(contextRequirement2.RandomValueMinDynamicRequirement.LotItemLayer);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.FastTravelMethod != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetFastTravelMethod(contextRequirement2.RandomValueMinDynamicRequirement.FastTravelMethod);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.ItemFinderRule != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetItemFinderRule(contextRequirement2.RandomValueMinDynamicRequirement.ItemFinderRule);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.ItemSlotType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetItemSlotType(contextRequirement2.RandomValueMinDynamicRequirement.ItemSlotType);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetAllSlotMustBeAvailable(contextRequirement2.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.CharacterGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetCharacterGUID(contextRequirement2.RandomValueMinDynamicRequirement.CharacterGUID);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.MustBeTrue)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetMustBeTrue(contextRequirement2.RandomValueMinDynamicRequirement.MustBeTrue);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetItemSpawnerGroup(contextRequirement2.RandomValueMinDynamicRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.FromCollection != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetFromCollection(contextRequirement2.RandomValueMinDynamicRequirement.FromCollection);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.DistanceFromLot != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetDistanceFromLot(contextRequirement2.RandomValueMinDynamicRequirement.DistanceFromLot);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.WithCurrentGroup)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetWithCurrentGroup(contextRequirement2.RandomValueMinDynamicRequirement.WithCurrentGroup);
					}
					if (contextRequirement2.RandomValueMinDynamicRequirement.WithAnyCharacter)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMinDynamicRequirement.SetWithAnyCharacter(contextRequirement2.RandomValueMinDynamicRequirement.WithAnyCharacter);
					}
				}
				if (contextRequirement2.RandomValueMaxDynamicRequirement != null)
				{
					if (contextRequirement2.RandomValueMaxDynamicRequirement.GUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetGUID(contextRequirement2.RandomValueMaxDynamicRequirement.GUID);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetType(contextRequirement2.RandomValueMaxDynamicRequirement.Type);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.IgnoringSelf)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetIgnoringSelf(contextRequirement2.RandomValueMaxDynamicRequirement.IgnoringSelf);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetOneSideOfPairMustBeInHousehold(contextRequirement2.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.RecentAction != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetRecentAction(contextRequirement2.RandomValueMaxDynamicRequirement.RecentAction);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.RelationshipLabel != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetRelationshipLabel(contextRequirement2.RandomValueMaxDynamicRequirement.RelationshipLabel);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetRelationshipLabelUseEquivalences(contextRequirement2.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.WithRelationshipLabel != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetWithRelationshipLabel(contextRequirement2.RandomValueMaxDynamicRequirement.WithRelationshipLabel);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetOtherCharacterMustBeInHousehold(contextRequirement2.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement2.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Skill != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetSkill(contextRequirement2.RandomValueMaxDynamicRequirement.Skill);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.ItemSkinType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetItemSkinType(contextRequirement2.RandomValueMaxDynamicRequirement.ItemSkinType);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetSkinSkillRequirementProperty(contextRequirement2.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.InteractionSkin != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetInteractionSkin(contextRequirement2.RandomValueMaxDynamicRequirement.InteractionSkin);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetIgnoreKnowledgeSkills(contextRequirement2.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.WithLevelRequirement)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetWithLevelRequirement(contextRequirement2.RandomValueMaxDynamicRequirement.WithLevelRequirement);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementRule(contextRequirement2.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementValue(contextRequirement2.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Want != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetWant(contextRequirement2.RandomValueMaxDynamicRequirement.Want);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Aura != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetAura(contextRequirement2.RandomValueMaxDynamicRequirement.Aura);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Occupation != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetOccupation(contextRequirement2.RandomValueMaxDynamicRequirement.Occupation);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetOccupationType(contextRequirement2.RandomValueMaxDynamicRequirement.OccupationType);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.OccupationUnlockable != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetOccupationUnlockable(contextRequirement2.RandomValueMaxDynamicRequirement.OccupationUnlockable);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetIsUnlockableFromPresentOccupation(contextRequirement2.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetOccupationFrom(contextRequirement2.RandomValueMaxDynamicRequirement.OccupationFrom);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.MinLevel != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetMinLevel(contextRequirement2.RandomValueMaxDynamicRequirement.MinLevel);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.CompanyTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetCompanyTag(contextRequirement2.RandomValueMaxDynamicRequirement.CompanyTag);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Company != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetCompany(contextRequirement2.RandomValueMaxDynamicRequirement.Company);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Domain != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetDomain(contextRequirement2.RandomValueMaxDynamicRequirement.Domain);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Interaction != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetInteraction(contextRequirement2.RandomValueMaxDynamicRequirement.Interaction);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.InteractionGroup != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetInteractionGroup(contextRequirement2.RandomValueMaxDynamicRequirement.InteractionGroup);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetInteractionGroupToIgnore(contextRequirement2.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.ItemState != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetItemState(contextRequirement2.RandomValueMaxDynamicRequirement.ItemState);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.PersonalityTrait != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetPersonalityTrait(contextRequirement2.RandomValueMaxDynamicRequirement.PersonalityTrait);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetOtherPersonalityTrait(contextRequirement2.RandomValueMaxDynamicRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetPersonalityTraitCategory(contextRequirement2.RandomValueMaxDynamicRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.LotType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetLotType(contextRequirement2.RandomValueMaxDynamicRequirement.LotType);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.IsLotTypeForbidden)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetIsLotTypeForbidden(contextRequirement2.RandomValueMaxDynamicRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Need != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetNeed(contextRequirement2.RandomValueMaxDynamicRequirement.Need);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetRandomSeedType(contextRequirement2.RandomValueMaxDynamicRequirement.RandomSeedType);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.ValueFrom != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetValueFrom(contextRequirement2.RandomValueMaxDynamicRequirement.ValueFrom);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetNumberOfSkillsToHaveLeveled(contextRequirement2.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Emotion != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetEmotion(contextRequirement2.RandomValueMaxDynamicRequirement.Emotion);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.PositiveEmotion)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetPositiveEmotion(contextRequirement2.RandomValueMaxDynamicRequirement.PositiveEmotion);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.BrainLogicGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetBrainLogicGUID(contextRequirement2.RandomValueMaxDynamicRequirement.BrainLogicGUID);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetEmotionsInControl(contextRequirement2.RandomValueMaxDynamicRequirement.EmotionsInControl);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.BodySlider != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetBodySlider(contextRequirement2.RandomValueMaxDynamicRequirement.BodySlider);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.TogetherCard != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetTogetherCard(contextRequirement2.RandomValueMaxDynamicRequirement.TogetherCard);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.TogetherCardCategory != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetTogetherCardCategory(contextRequirement2.RandomValueMaxDynamicRequirement.TogetherCardCategory);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.CheckLevelValue)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetCheckLevelValue(contextRequirement2.RandomValueMaxDynamicRequirement.CheckLevelValue);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetRule(contextRequirement2.RandomValueMaxDynamicRequirement.Rule);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Value != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetValue(contextRequirement2.RandomValueMaxDynamicRequirement.Value);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetNumberOfItemsRule(contextRequirement2.RandomValueMaxDynamicRequirement.NumberOfItemsRule);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.NumberOfItemsValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetNumberOfItemsValue(contextRequirement2.RandomValueMaxDynamicRequirement.NumberOfItemsValue);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.MinutesValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetMinutesValue(contextRequirement2.RandomValueMaxDynamicRequirement.MinutesValue);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetTimeOfDayMinimum(contextRequirement2.RandomValueMaxDynamicRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetTimeOfDayMaximum(contextRequirement2.RandomValueMaxDynamicRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetMemoryType(contextRequirement2.RandomValueMaxDynamicRequirement.MemoryType);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Interval != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetInterval(contextRequirement2.RandomValueMaxDynamicRequirement.Interval);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.CheckInside)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetCheckInside(contextRequirement2.RandomValueMaxDynamicRequirement.CheckInside);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemTag(contextRequirement2.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.CatalogueItem != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetCatalogueItem(contextRequirement2.RandomValueMaxDynamicRequirement.CatalogueItem);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.CatalogueItemTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetCatalogueItemTag(contextRequirement2.RandomValueMaxDynamicRequirement.CatalogueItemTag);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkin(contextRequirement2.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.ItemSkin != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetItemSkin(contextRequirement2.RandomValueMaxDynamicRequirement.ItemSkin);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkinProperty(contextRequirement2.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.SkinPropertyTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetSkinPropertyTag(contextRequirement2.RandomValueMaxDynamicRequirement.SkinPropertyTag);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Price != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetPrice(contextRequirement2.RandomValueMaxDynamicRequirement.Price);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Equipment != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetEquipment(contextRequirement2.RandomValueMaxDynamicRequirement.Equipment);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.EquipmentTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetEquipmentTag(contextRequirement2.RandomValueMaxDynamicRequirement.EquipmentTag);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.NewspaperArticle != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetNewspaperArticle(contextRequirement2.RandomValueMaxDynamicRequirement.NewspaperArticle);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetNumberOfIssuesSinceLastPublished(contextRequirement2.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetTimePeriodSinceInMinutes(contextRequirement2.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetOnlyCheckActiveOccupations(contextRequirement2.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.KnownInformation != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetKnownInformation(contextRequirement2.RandomValueMaxDynamicRequirement.KnownInformation);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Letter != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetLetter(contextRequirement2.RandomValueMaxDynamicRequirement.Letter);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetSocialActivityCharacterState(contextRequirement2.RandomValueMaxDynamicRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetSocialClusterCharacterStatus(contextRequirement2.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetSocialClusterStatus(contextRequirement2.RandomValueMaxDynamicRequirement.SocialClusterStatus);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Secret != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetSecret(contextRequirement2.RandomValueMaxDynamicRequirement.Secret);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.StatusEffect != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetStatusEffect(contextRequirement2.RandomValueMaxDynamicRequirement.StatusEffect);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetOutcomeType(contextRequirement2.RandomValueMaxDynamicRequirement.OutcomeType);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetItemTarget(contextRequirement2.RandomValueMaxDynamicRequirement.ItemTarget);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Goal != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetGoal(contextRequirement2.RandomValueMaxDynamicRequirement.Goal);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetCheckForAnyCharacterInHousehold(contextRequirement2.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Score != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetScore(contextRequirement2.RandomValueMaxDynamicRequirement.Score);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.MaximumScoreValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetMaximumScoreValue(contextRequirement2.RandomValueMaxDynamicRequirement.MaximumScoreValue);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.CharacterRequirement != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetCharacterRequirement(contextRequirement2.RandomValueMaxDynamicRequirement.CharacterRequirement);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.ModelType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetModelType(contextRequirement2.RandomValueMaxDynamicRequirement.ModelType);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.LocatorTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetLocatorTag(contextRequirement2.RandomValueMaxDynamicRequirement.LocatorTag);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.LifeStage != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetLifeStage(contextRequirement2.RandomValueMaxDynamicRequirement.LifeStage);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.EmotionToIgnore != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetEmotionToIgnore(contextRequirement2.RandomValueMaxDynamicRequirement.EmotionToIgnore);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetDays(contextRequirement2.RandomValueMaxDynamicRequirement.Days);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetSuccessRateBaseLevel(contextRequirement2.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetCharacterConversationRole(contextRequirement2.RandomValueMaxDynamicRequirement.CharacterConversationRole);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.ConversationTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetConversationTag(contextRequirement2.RandomValueMaxDynamicRequirement.ConversationTag);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetCheckOnlyIdleCharacters(contextRequirement2.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.MustBeDifferentActions)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetMustBeDifferentActions(contextRequirement2.RandomValueMaxDynamicRequirement.MustBeDifferentActions);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetMultipleRequirementConditionType(contextRequirement2.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetRandomValueMinIsDynamic(contextRequirement2.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetRandomValueMaxIsDynamic(contextRequirement2.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.RandomValueMin != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetRandomValueMin(contextRequirement2.RandomValueMaxDynamicRequirement.RandomValueMin);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.RandomValueMax != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetRandomValueMax(contextRequirement2.RandomValueMaxDynamicRequirement.RandomValueMax);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.RandomValueWeighted)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetRandomValueWeighted(contextRequirement2.RandomValueMaxDynamicRequirement.RandomValueWeighted);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.RoundToInt)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetRoundToInt(contextRequirement2.RandomValueMaxDynamicRequirement.RoundToInt);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetTogetherCardMustSucceed(contextRequirement2.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.SpecialLot != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetSpecialLot(contextRequirement2.RandomValueMaxDynamicRequirement.SpecialLot);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Gender != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetGender(contextRequirement2.RandomValueMaxDynamicRequirement.Gender);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.CommunityBundle != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetCommunityBundle(contextRequirement2.RandomValueMaxDynamicRequirement.CommunityBundle);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetStorytellerBool(contextRequirement2.RandomValueMaxDynamicRequirement.StorytellerBool);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.Level != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetLevel(contextRequirement2.RandomValueMaxDynamicRequirement.Level);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.DoNotUseForTargetting)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetDoNotUseForTargetting(contextRequirement2.RandomValueMaxDynamicRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.TownAutonomyRule != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetTownAutonomyRule(contextRequirement2.RandomValueMaxDynamicRequirement.TownAutonomyRule);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetTownAutonomyDestinationState(contextRequirement2.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.LotItemLayer != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetLotItemLayer(contextRequirement2.RandomValueMaxDynamicRequirement.LotItemLayer);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.FastTravelMethod != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetFastTravelMethod(contextRequirement2.RandomValueMaxDynamicRequirement.FastTravelMethod);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.ItemFinderRule != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetItemFinderRule(contextRequirement2.RandomValueMaxDynamicRequirement.ItemFinderRule);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.ItemSlotType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetItemSlotType(contextRequirement2.RandomValueMaxDynamicRequirement.ItemSlotType);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetAllSlotMustBeAvailable(contextRequirement2.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.CharacterGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetCharacterGUID(contextRequirement2.RandomValueMaxDynamicRequirement.CharacterGUID);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.MustBeTrue)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetMustBeTrue(contextRequirement2.RandomValueMaxDynamicRequirement.MustBeTrue);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetItemSpawnerGroup(contextRequirement2.RandomValueMaxDynamicRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.FromCollection != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetFromCollection(contextRequirement2.RandomValueMaxDynamicRequirement.FromCollection);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.DistanceFromLot != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetDistanceFromLot(contextRequirement2.RandomValueMaxDynamicRequirement.DistanceFromLot);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.WithCurrentGroup)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetWithCurrentGroup(contextRequirement2.RandomValueMaxDynamicRequirement.WithCurrentGroup);
					}
					if (contextRequirement2.RandomValueMaxDynamicRequirement.WithAnyCharacter)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).RandomValueMaxDynamicRequirement.SetWithAnyCharacter(contextRequirement2.RandomValueMaxDynamicRequirement.WithAnyCharacter);
					}
				}
				if (contextRequirement2.RandomValueWeighted)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetRandomValueWeighted(contextRequirement2.RandomValueWeighted);
				}
				if (contextRequirement2.RoundToInt)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetRoundToInt(contextRequirement2.RoundToInt);
				}
				if (contextRequirement2.TogetherCardMustSucceed)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetTogetherCardMustSucceed(contextRequirement2.TogetherCardMustSucceed);
				}
				if (contextRequirement2.SpecialLot != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetSpecialLot(contextRequirement2.SpecialLot);
				}
				if (contextRequirement2.Gender != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetGender(contextRequirement2.Gender);
				}
				if (contextRequirement2.AutonomyTags != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).AutonomyTags_SetArraySize(contextRequirement2.AutonomyTags.Length);
					for (int num17 = 0; num17 < contextRequirement2.AutonomyTags.Length; num17++)
					{
						UlongAndGuid ulongAndGuid10 = contextRequirement2.AutonomyTags[num17];
						ulong gUID22 = ulongAndGuid10.GUID;
						if (ulongAndGuid10.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).AutonomyTags_GetArrayElement(num17, gUID22)
								.SetGUID(ulongAndGuid10.GUID);
						}
						if (ulongAndGuid10.Value != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).AutonomyTags_GetArrayElement(num17, gUID22)
								.SetValue(ulongAndGuid10.Value);
						}
					}
				}
				if (contextRequirement2.CommunityBundle != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetCommunityBundle(contextRequirement2.CommunityBundle);
				}
				if (contextRequirement2.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetStorytellerBool(contextRequirement2.StorytellerBool);
				}
				if (contextRequirement2.Level != 0)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetLevel(contextRequirement2.Level);
				}
				if (contextRequirement2.DoNotUseForTargetting)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetDoNotUseForTargetting(contextRequirement2.DoNotUseForTargetting);
				}
				if (contextRequirement2.TownAutonomyRule != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetTownAutonomyRule(contextRequirement2.TownAutonomyRule);
				}
				if (contextRequirement2.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetTownAutonomyDestinationState(contextRequirement2.TownAutonomyDestinationState);
				}
				if (contextRequirement2.LotItemLayer != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetLotItemLayer(contextRequirement2.LotItemLayer);
				}
				if (contextRequirement2.FastTravelMethod != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetFastTravelMethod(contextRequirement2.FastTravelMethod);
				}
				if (contextRequirement2.ItemFinderRule != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetItemFinderRule(contextRequirement2.ItemFinderRule);
				}
				if (contextRequirement2.ItemSlotType != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetItemSlotType(contextRequirement2.ItemSlotType);
				}
				if (contextRequirement2.AllSlotMustBeAvailable)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetAllSlotMustBeAvailable(contextRequirement2.AllSlotMustBeAvailable);
				}
				if (contextRequirement2.CharacterGUID != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetCharacterGUID(contextRequirement2.CharacterGUID);
				}
				if (contextRequirement2.MustBeTrue)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetMustBeTrue(contextRequirement2.MustBeTrue);
				}
				if (contextRequirement2.ItemSpawnerGroup != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetItemSpawnerGroup(contextRequirement2.ItemSpawnerGroup);
				}
				if (contextRequirement2.FromCollection != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetFromCollection(contextRequirement2.FromCollection);
				}
				if (contextRequirement2.DistanceFromLot != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetDistanceFromLot(contextRequirement2.DistanceFromLot);
				}
				if (contextRequirement2.WithCurrentGroup)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetWithCurrentGroup(contextRequirement2.WithCurrentGroup);
				}
				if (contextRequirement2.WithAnyCharacter)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ContextRequirements_GetArrayElement(num8, gUID13).SetWithAnyCharacter(contextRequirement2.WithAnyCharacter);
				}
			}
		}
		if (item.SkinTag != 0L)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetSkinTag(item.SkinTag);
		}
		if (item.AnimationSkinTags != null)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).AnimationSkinTags_SetArraySize(item.AnimationSkinTags.Length);
			for (int num18 = 0; num18 < item.AnimationSkinTags.Length; num18++)
			{
				UlongAndGuid ulongAndGuid11 = item.AnimationSkinTags[num18];
				ulong gUID23 = ulongAndGuid11.GUID;
				if (ulongAndGuid11.GUID != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).AnimationSkinTags_GetArrayElement(num18, gUID23).SetGUID(ulongAndGuid11.GUID);
				}
				if (ulongAndGuid11.Value != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).AnimationSkinTags_GetArrayElement(num18, gUID23).SetValue(ulongAndGuid11.Value);
				}
			}
		}
		if (item.Tags != null)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Tags_SetArraySize(item.Tags.Length);
			for (int num19 = 0; num19 < item.Tags.Length; num19++)
			{
				UlongAndGuid ulongAndGuid12 = item.Tags[num19];
				ulong gUID24 = ulongAndGuid12.GUID;
				if (ulongAndGuid12.GUID != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Tags_GetArrayElement(num19, gUID24).SetGUID(ulongAndGuid12.GUID);
				}
				if (ulongAndGuid12.Value != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Tags_GetArrayElement(num19, gUID24).SetValue(ulongAndGuid12.Value);
				}
			}
		}
		if (item.LoopType != AnimationLoopType.PlayOnce)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetLoopType(item.LoopType);
		}
		if (item.LoopCount != 0)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetLoopCount(item.LoopCount);
		}
		if (item.MinLoopCount != 0)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetMinLoopCount(item.MinLoopCount);
		}
		if (item.MaxLoopCount != 0)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetMaxLoopCount(item.MaxLoopCount);
		}
		if (item.Layer != AnimancerLayer.Base)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetLayer(item.Layer);
		}
		if (item.AnimationMaskingGroup != 0L)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetAnimationMaskingGroup(item.AnimationMaskingGroup);
		}
		if (item.LookAtTarget != LookAtTarget.None)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetLookAtTarget(item.LookAtTarget);
		}
		if (item.UseDefaultItemLocatorForLookAt)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetUseDefaultItemLocatorForLookAt(item.UseDefaultItemLocatorForLookAt);
		}
		if (item.ItemLocator != 0L)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetItemLocator(item.ItemLocator);
		}
		if (item.UseDefaultBodyLocatorForLookAt)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetUseDefaultBodyLocatorForLookAt(item.UseDefaultBodyLocatorForLookAt);
		}
		if (item.BodyLocator != 0L)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetBodyLocator(item.BodyLocator);
		}
		if (item.CanLookAtPasserBy)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetCanLookAtPasserBy(item.CanLookAtPasserBy);
		}
		if (item.Effects != AnimationEffects.None)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetEffects(item.Effects);
		}
		if (item.RiggingConstraints != null)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).RiggingConstraints_SetArraySize(item.RiggingConstraints.Length);
			for (int num20 = 0; num20 < item.RiggingConstraints.Length; num20++)
			{
				AnimationRiggingConstraints animationRiggingConstraints2 = item.RiggingConstraints[num20];
				ulong gUID25 = animationRiggingConstraints2.GUID;
				if (animationRiggingConstraints2.GUID != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).RiggingConstraints_GetArrayElement(num20, gUID25).SetGUID(animationRiggingConstraints2.GUID);
				}
				if (animationRiggingConstraints2.ConstraintGroupGUID != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).RiggingConstraints_GetArrayElement(num20, gUID25).SetConstraintGroupGUID(animationRiggingConstraints2.ConstraintGroupGUID);
				}
				if (animationRiggingConstraints2.WeightsToApply != null)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).RiggingConstraints_GetArrayElement(num20, gUID25).WeightsToApply_SetArraySize(animationRiggingConstraints2.WeightsToApply.Length);
					for (int num21 = 0; num21 < animationRiggingConstraints2.WeightsToApply.Length; num21++)
					{
						AnimationRiggingConstraintWeight animationRiggingConstraintWeight = animationRiggingConstraints2.WeightsToApply[num21];
						ulong gUID26 = animationRiggingConstraintWeight.GUID;
						if (animationRiggingConstraintWeight.GUID != 0L)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).RiggingConstraints_GetArrayElement(num20, gUID25).WeightsToApply_GetArrayElement(num21, gUID26)
								.SetGUID(animationRiggingConstraintWeight.GUID);
						}
						if (animationRiggingConstraintWeight.WeightFunction != AnimationRiggingConstraintsWeightValueType.Constant)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).RiggingConstraints_GetArrayElement(num20, gUID25).WeightsToApply_GetArrayElement(num21, gUID26)
								.SetWeightFunction(animationRiggingConstraintWeight.WeightFunction);
						}
						if (animationRiggingConstraintWeight.ConstantWeight != 0f)
						{
							Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).RiggingConstraints_GetArrayElement(num20, gUID25).WeightsToApply_GetArrayElement(num21, gUID26)
								.SetConstantWeight(animationRiggingConstraintWeight.ConstantWeight);
						}
					}
				}
				if (animationRiggingConstraints2.OverrideLocators == null)
				{
					continue;
				}
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).RiggingConstraints_GetArrayElement(num20, gUID25).OverrideLocators_SetArraySize(animationRiggingConstraints2.OverrideLocators.Length);
				for (int num22 = 0; num22 < animationRiggingConstraints2.OverrideLocators.Length; num22++)
				{
					LocatorTagOverride locatorTagOverride = animationRiggingConstraints2.OverrideLocators[num22];
					ulong gUID27 = locatorTagOverride.GUID;
					if (locatorTagOverride.GUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).RiggingConstraints_GetArrayElement(num20, gUID25).OverrideLocators_GetArrayElement(num22, gUID27)
							.SetGUID(locatorTagOverride.GUID);
					}
				}
			}
		}
		if (item.RiggingConstraintsWithWeights != null)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).RiggingConstraintsWithWeights_SetArraySize(item.RiggingConstraintsWithWeights.Length);
			for (int num23 = 0; num23 < item.RiggingConstraintsWithWeights.Length; num23++)
			{
				UlongAndGuid ulongAndGuid13 = item.RiggingConstraintsWithWeights[num23];
				ulong gUID28 = ulongAndGuid13.GUID;
				if (ulongAndGuid13.GUID != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).RiggingConstraintsWithWeights_GetArrayElement(num23, gUID28).SetGUID(ulongAndGuid13.GUID);
				}
				if (ulongAndGuid13.Value != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).RiggingConstraintsWithWeights_GetArrayElement(num23, gUID28).SetValue(ulongAndGuid13.Value);
				}
			}
		}
		if (item.UseLocatorOfPreviousInteraction)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetUseLocatorOfPreviousInteraction(item.UseLocatorOfPreviousInteraction);
		}
		if (item.PlaySpeed != null)
		{
			if (item.PlaySpeed.RandomizePlaySpeed)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).PlaySpeed.SetRandomizePlaySpeed(item.PlaySpeed.RandomizePlaySpeed);
			}
			if (item.PlaySpeed.PlaySpeed != 0f)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).PlaySpeed.SetPlaySpeed(item.PlaySpeed.PlaySpeed);
			}
			if (item.PlaySpeed.MinPlaySpeed != 0f)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).PlaySpeed.SetMinPlaySpeed(item.PlaySpeed.MinPlaySpeed);
			}
			if (item.PlaySpeed.MaxPlaySpeed != 0f)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).PlaySpeed.SetMaxPlaySpeed(item.PlaySpeed.MaxPlaySpeed);
			}
		}
		if (item.AudioTriggers != null)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).AudioTriggers_SetArraySize(item.AudioTriggers.Length);
			for (int num24 = 0; num24 < item.AudioTriggers.Length; num24++)
			{
				AnimationEffectAudioTrigger animationEffectAudioTrigger2 = item.AudioTriggers[num24];
				ulong gUID29 = animationEffectAudioTrigger2.GUID;
				if (animationEffectAudioTrigger2.GUID != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).AudioTriggers_GetArrayElement(num24, gUID29).SetGUID(animationEffectAudioTrigger2.GUID);
				}
				if (animationEffectAudioTrigger2.StartTimePercentage != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).AudioTriggers_GetArrayElement(num24, gUID29).SetStartTimePercentage(animationEffectAudioTrigger2.StartTimePercentage);
				}
				if (animationEffectAudioTrigger2.Skinnable)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).AudioTriggers_GetArrayElement(num24, gUID29).SetSkinnable(animationEffectAudioTrigger2.Skinnable);
				}
				if (animationEffectAudioTrigger2.AudioContainer != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).AudioTriggers_GetArrayElement(num24, gUID29).SetAudioContainer(animationEffectAudioTrigger2.AudioContainer);
				}
				if (animationEffectAudioTrigger2.SkinTag != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).AudioTriggers_GetArrayElement(num24, gUID29).SetSkinTag(animationEffectAudioTrigger2.SkinTag);
				}
				if (animationEffectAudioTrigger2.StopAudioWhenActionStops)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).AudioTriggers_GetArrayElement(num24, gUID29).SetStopAudioWhenActionStops(animationEffectAudioTrigger2.StopAudioWhenActionStops);
				}
				if (animationEffectAudioTrigger2.StopAudioWhenInteractionStops)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).AudioTriggers_GetArrayElement(num24, gUID29).SetStopAudioWhenInteractionStops(animationEffectAudioTrigger2.StopAudioWhenInteractionStops);
				}
			}
		}
		if (item.FadeInDuration != 0f)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetFadeInDuration(item.FadeInDuration);
		}
		if (item.ReferenceHeight != 0f)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetReferenceHeight(item.ReferenceHeight);
		}
		if (item.ReferenceTranslationSpeed != 0f)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetReferenceTranslationSpeed(item.ReferenceTranslationSpeed);
		}
		if (item.TranslationSpeed != 0f)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetTranslationSpeed(item.TranslationSpeed);
		}
		if (item.AnimationLocomotion != 0L)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetAnimationLocomotion(item.AnimationLocomotion);
		}
		if (item.ConsiderEquipmentHeight)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).SetConsiderEquipmentHeight(item.ConsiderEquipmentHeight);
		}
		if (item.CensoredRectangleOverlay != null)
		{
			if (item.CensoredRectangleOverlay.BoneGroups != null)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).CensoredRectangleOverlay.BoneGroups_SetArraySize(item.CensoredRectangleOverlay.BoneGroups.Length);
				for (int num25 = 0; num25 < item.CensoredRectangleOverlay.BoneGroups.Length; num25++)
				{
					UlongAndGuid ulongAndGuid14 = item.CensoredRectangleOverlay.BoneGroups[num25];
					ulong gUID30 = ulongAndGuid14.GUID;
					if (ulongAndGuid14.GUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).CensoredRectangleOverlay.BoneGroups_GetArrayElement(num25, gUID30).SetGUID(ulongAndGuid14.GUID);
					}
					if (ulongAndGuid14.Value != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).CensoredRectangleOverlay.BoneGroups_GetArrayElement(num25, gUID30).SetValue(ulongAndGuid14.Value);
					}
				}
			}
			if (item.CensoredRectangleOverlay.UseDefaultCensoredRendering)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).CensoredRectangleOverlay.SetUseDefaultCensoredRendering(item.CensoredRectangleOverlay.UseDefaultCensoredRendering);
			}
			if (item.CensoredRectangleOverlay.RenderingEffect != 0L)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).CensoredRectangleOverlay.SetRenderingEffect(item.CensoredRectangleOverlay.RenderingEffect);
			}
		}
		if (item.Outcomes != null)
		{
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_SetArraySize(item.Outcomes.Length);
			for (int num26 = 0; num26 < item.Outcomes.Length; num26++)
			{
				AnimationOutcome animationOutcome2 = item.Outcomes[num26];
				ulong gUID31 = animationOutcome2.GUID;
				if (animationOutcome2.GUID != 0L)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).SetGUID(animationOutcome2.GUID);
				}
				if (animationOutcome2.StartTimePercentage != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).SetStartTimePercentage(animationOutcome2.StartTimePercentage);
				}
				if (animationOutcome2.EndTimePercentage != 0f)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).SetEndTimePercentage(animationOutcome2.EndTimePercentage);
				}
				if (animationOutcome2.Timing != ActionTiming.Start)
				{
					Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).SetTiming(animationOutcome2.Timing);
				}
				if (animationOutcome2.Outcome != null)
				{
					if (animationOutcome2.Outcome.GUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetGUID(animationOutcome2.Outcome.GUID);
					}
					if (animationOutcome2.Outcome.Type != OutcomeType.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetType(animationOutcome2.Outcome.Type);
					}
					if (animationOutcome2.Outcome.Timing != ActionTiming.Start)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetTiming(animationOutcome2.Outcome.Timing);
					}
					if (animationOutcome2.Outcome.Skill != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSkill(animationOutcome2.Outcome.Skill);
					}
					if (animationOutcome2.Outcome.SkillLevelToSet != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSkillLevelToSet(animationOutcome2.Outcome.SkillLevelToSet);
					}
					if (animationOutcome2.Outcome.SkillExperienceGained != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSkillExperienceGained(animationOutcome2.Outcome.SkillExperienceGained);
					}
					if (animationOutcome2.Outcome.AmongSkillsAlreadyPractised)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetAmongSkillsAlreadyPractised(animationOutcome2.Outcome.AmongSkillsAlreadyPractised);
					}
					if (animationOutcome2.Outcome.AmongSkillsUsefulForOccupation)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetAmongSkillsUsefulForOccupation(animationOutcome2.Outcome.AmongSkillsUsefulForOccupation);
					}
					if (animationOutcome2.Outcome.AmongSkillsWorkedOnToday)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetAmongSkillsWorkedOnToday(animationOutcome2.Outcome.AmongSkillsWorkedOnToday);
					}
					if (animationOutcome2.Outcome.PreventSkillLevelUp)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetPreventSkillLevelUp(animationOutcome2.Outcome.PreventSkillLevelUp);
					}
					if (animationOutcome2.Outcome.MessageToCall != null)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetMessageToCall(animationOutcome2.Outcome.MessageToCall);
					}
					if (animationOutcome2.Outcome.CheatToCall != null)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCheatToCall(animationOutcome2.Outcome.CheatToCall);
					}
					if (animationOutcome2.Outcome.LabelToAffect != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetLabelToAffect(animationOutcome2.Outcome.LabelToAffect);
					}
					if (animationOutcome2.Outcome.LabelToImprove != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetLabelToImprove(animationOutcome2.Outcome.LabelToImprove);
					}
					if (animationOutcome2.Outcome.InformationToGet != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetInformationToGet(animationOutcome2.Outcome.InformationToGet);
					}
					if (animationOutcome2.Outcome.Occupation != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetOccupation(animationOutcome2.Outcome.Occupation);
					}
					if (animationOutcome2.Outcome.TargetsSpecificCharacter)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetTargetsSpecificCharacter(animationOutcome2.Outcome.TargetsSpecificCharacter);
					}
					if (animationOutcome2.Outcome.CharacterIndex != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCharacterIndex(animationOutcome2.Outcome.CharacterIndex);
					}
					if (animationOutcome2.Outcome.BillableElement != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetBillableElement(animationOutcome2.Outcome.BillableElement);
					}
					if (animationOutcome2.Outcome.UsageAmount != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetUsageAmount(animationOutcome2.Outcome.UsageAmount);
					}
					if (animationOutcome2.Outcome.MoneyAmount != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetMoneyAmount(animationOutcome2.Outcome.MoneyAmount);
					}
					if (animationOutcome2.Outcome.SkinMoneyProperty != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSkinMoneyProperty(animationOutcome2.Outcome.SkinMoneyProperty);
					}
					if (animationOutcome2.Outcome.StanceChangeValue != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetStanceChangeValue(animationOutcome2.Outcome.StanceChangeValue);
					}
					if (animationOutcome2.Outcome.UsesStaticSuccessRate)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetUsesStaticSuccessRate(animationOutcome2.Outcome.UsesStaticSuccessRate);
					}
					if (animationOutcome2.Outcome.IgnoreGlobalModifiers)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetIgnoreGlobalModifiers(animationOutcome2.Outcome.IgnoreGlobalModifiers);
					}
					if (animationOutcome2.Outcome.SuccessRateBaseLevel != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSuccessRateBaseLevel(animationOutcome2.Outcome.SuccessRateBaseLevel);
					}
					if (animationOutcome2.Outcome.SuccessRate != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSuccessRate(animationOutcome2.Outcome.SuccessRate);
					}
					if (animationOutcome2.Outcome.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetRandomSeedType(animationOutcome2.Outcome.RandomSeedType);
					}
					if (animationOutcome2.Outcome.InteractionSkinGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetInteractionSkinGUID(animationOutcome2.Outcome.InteractionSkinGUID);
					}
					if (animationOutcome2.Outcome.Notification != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetNotification(animationOutcome2.Outcome.Notification);
					}
					if (animationOutcome2.Outcome.IgnoreNonHouseholdCharacters)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetIgnoreNonHouseholdCharacters(animationOutcome2.Outcome.IgnoreNonHouseholdCharacters);
					}
					if (animationOutcome2.Outcome.NotificationNoMoreSkins != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetNotificationNoMoreSkins(animationOutcome2.Outcome.NotificationNoMoreSkins);
					}
					if (animationOutcome2.Outcome.NotificationAlreadyKnown != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetNotificationAlreadyKnown(animationOutcome2.Outcome.NotificationAlreadyKnown);
					}
					if (animationOutcome2.Outcome.PrefabGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetPrefabGUID(animationOutcome2.Outcome.PrefabGUID);
					}
					if (animationOutcome2.Outcome.CatalogueItemGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCatalogueItemGUID(animationOutcome2.Outcome.CatalogueItemGUID);
					}
					if (animationOutcome2.Outcome.DoNotAttemptToAddDataItem)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetDoNotAttemptToAddDataItem(animationOutcome2.Outcome.DoNotAttemptToAddDataItem);
					}
					if (animationOutcome2.Outcome.ShowNotification)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetShowNotification(animationOutcome2.Outcome.ShowNotification);
					}
					if (animationOutcome2.Outcome.CatalogueItemSkinnedByTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCatalogueItemSkinnedByTag(animationOutcome2.Outcome.CatalogueItemSkinnedByTag);
					}
					if (animationOutcome2.Outcome.CatalogueItemSkinnedByTagHasSteps)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCatalogueItemSkinnedByTagHasSteps(animationOutcome2.Outcome.CatalogueItemSkinnedByTagHasSteps);
					}
					if (animationOutcome2.Outcome.CatalogueItemSkinnedByTagStepState != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCatalogueItemSkinnedByTagStepState(animationOutcome2.Outcome.CatalogueItemSkinnedByTagStepState);
					}
					if (animationOutcome2.Outcome.CatalogueItemFurtherSkinned)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCatalogueItemFurtherSkinned(animationOutcome2.Outcome.CatalogueItemFurtherSkinned);
					}
					if (animationOutcome2.Outcome.CatalogueItemFurtherSkinnedByTagStepState != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCatalogueItemFurtherSkinnedByTagStepState(animationOutcome2.Outcome.CatalogueItemFurtherSkinnedByTagStepState);
					}
					if (animationOutcome2.Outcome.CatalogueItemTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCatalogueItemTag(animationOutcome2.Outcome.CatalogueItemTag);
					}
					if (animationOutcome2.Outcome.CopyItemStates)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCopyItemStates(animationOutcome2.Outcome.CopyItemStates);
					}
					if (animationOutcome2.Outcome.WholeNumberOnly)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetWholeNumberOnly(animationOutcome2.Outcome.WholeNumberOnly);
					}
					if (animationOutcome2.Outcome.CollectibleElement != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCollectibleElement(animationOutcome2.Outcome.CollectibleElement);
					}
					if (animationOutcome2.Outcome.ItemLocatorTagGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetItemLocatorTagGUID(animationOutcome2.Outcome.ItemLocatorTagGUID);
					}
					if (animationOutcome2.Outcome.Want != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetWant(animationOutcome2.Outcome.Want);
					}
					if (animationOutcome2.Outcome.WantIgnoresLimit)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetWantIgnoresLimit(animationOutcome2.Outcome.WantIgnoresLimit);
					}
					if (animationOutcome2.Outcome.IsGenericEmotion)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetIsGenericEmotion(animationOutcome2.Outcome.IsGenericEmotion);
					}
					if (animationOutcome2.Outcome.Emotion != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetEmotion(animationOutcome2.Outcome.Emotion);
					}
					if (animationOutcome2.Outcome.ExperienceToLevelUpPercentage != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetExperienceToLevelUpPercentage(animationOutcome2.Outcome.ExperienceToLevelUpPercentage);
					}
					if (animationOutcome2.Outcome.IsSkillRangeValues)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetIsSkillRangeValues(animationOutcome2.Outcome.IsSkillRangeValues);
					}
					if (animationOutcome2.Outcome.SkillLevelRule != ComparaisonOperator.LessThan)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSkillLevelRule(animationOutcome2.Outcome.SkillLevelRule);
					}
					if (animationOutcome2.Outcome.SkillLevelValue != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSkillLevelValue(animationOutcome2.Outcome.SkillLevelValue);
					}
					if (animationOutcome2.Outcome.StartSkillLevelValue != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetStartSkillLevelValue(animationOutcome2.Outcome.StartSkillLevelValue);
					}
					if (animationOutcome2.Outcome.EndSkillLevelValue != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetEndSkillLevelValue(animationOutcome2.Outcome.EndSkillLevelValue);
					}
					if (animationOutcome2.Outcome.EmotionType != EmotionsInControl.None)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetEmotionType(animationOutcome2.Outcome.EmotionType);
					}
					if (animationOutcome2.Outcome.ConsumeEmotionHasRules)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetConsumeEmotionHasRules(animationOutcome2.Outcome.ConsumeEmotionHasRules);
					}
					if (animationOutcome2.Outcome.ConsumeEmotionRule != ComparaisonOperator.LessThan)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetConsumeEmotionRule(animationOutcome2.Outcome.ConsumeEmotionRule);
					}
					if (animationOutcome2.Outcome.ConsumeEmotionRuleValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetConsumeEmotionRuleValue(animationOutcome2.Outcome.ConsumeEmotionRuleValue);
					}
					if (animationOutcome2.Outcome.Secret != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSecret(animationOutcome2.Outcome.Secret);
					}
					if (animationOutcome2.Outcome.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetAffectedOccupation(animationOutcome2.Outcome.AffectedOccupation);
					}
					if (animationOutcome2.Outcome.Company != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCompany(animationOutcome2.Outcome.Company);
					}
					if (animationOutcome2.Outcome.Unlockable != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetUnlockable(animationOutcome2.Outcome.Unlockable);
					}
					if (animationOutcome2.Outcome.NumberOfVacationDays != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetNumberOfVacationDays(animationOutcome2.Outcome.NumberOfVacationDays);
					}
					if (animationOutcome2.Outcome.StayInCurrentInteraction)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetStayInCurrentInteraction(animationOutcome2.Outcome.StayInCurrentInteraction);
					}
					if (animationOutcome2.Outcome.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetItemTarget(animationOutcome2.Outcome.ItemTarget);
					}
					if (animationOutcome2.Outcome.GiveMoney)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetGiveMoney(animationOutcome2.Outcome.GiveMoney);
					}
					if (animationOutcome2.Outcome.BodyLocatorGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetBodyLocatorGUID(animationOutcome2.Outcome.BodyLocatorGUID);
					}
					if (animationOutcome2.Outcome.MakeTakenItemCreatedItem)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetMakeTakenItemCreatedItem(animationOutcome2.Outcome.MakeTakenItemCreatedItem);
					}
					if (animationOutcome2.Outcome.InjectSkinFromItemIntoInteraction)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetInjectSkinFromItemIntoInteraction(animationOutcome2.Outcome.InjectSkinFromItemIntoInteraction);
					}
					if (animationOutcome2.Outcome.MakeItemPlacedOnClickedItem)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetMakeItemPlacedOnClickedItem(animationOutcome2.Outcome.MakeItemPlacedOnClickedItem);
					}
					if (animationOutcome2.Outcome.InjectSkinnedSkin)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetInjectSkinnedSkin(animationOutcome2.Outcome.InjectSkinnedSkin);
					}
					if (animationOutcome2.Outcome.SkinPropertyTagToGrabSkinFrom != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSkinPropertyTagToGrabSkinFrom(animationOutcome2.Outcome.SkinPropertyTagToGrabSkinFrom);
					}
					if (animationOutcome2.Outcome.Duration != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetDuration(animationOutcome2.Outcome.Duration);
					}
					if (animationOutcome2.Outcome.PullCovers)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetPullCovers(animationOutcome2.Outcome.PullCovers);
					}
					if (animationOutcome2.Outcome.RemoveFromDeformation)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetRemoveFromDeformation(animationOutcome2.Outcome.RemoveFromDeformation);
					}
					if (animationOutcome2.Outcome.ItemDirtinessLogic != ActionTiming.Start)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetItemDirtinessLogic(animationOutcome2.Outcome.ItemDirtinessLogic);
					}
					if (animationOutcome2.Outcome.SkinToInject != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSkinToInject(animationOutcome2.Outcome.SkinToInject);
					}
					if (animationOutcome2.Outcome.ItemSkinType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetItemSkinType(animationOutcome2.Outcome.ItemSkinType);
					}
					if (animationOutcome2.Outcome.SkinSkillRequirementProperty != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSkinSkillRequirementProperty(animationOutcome2.Outcome.SkinSkillRequirementProperty);
					}
					if (animationOutcome2.Outcome.AudioContainerSkinTag != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetAudioContainerSkinTag(animationOutcome2.Outcome.AudioContainerSkinTag);
					}
					if (animationOutcome2.Outcome.Equipment != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetEquipment(animationOutcome2.Outcome.Equipment);
					}
					if (animationOutcome2.Outcome.NeedToAffect != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetNeedToAffect(animationOutcome2.Outcome.NeedToAffect);
					}
					if (animationOutcome2.Outcome.StatusEffectGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetStatusEffectGUID(animationOutcome2.Outcome.StatusEffectGUID);
					}
					if (animationOutcome2.Outcome.StatusEffectHasOverrideDuration)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetStatusEffectHasOverrideDuration(animationOutcome2.Outcome.StatusEffectHasOverrideDuration);
					}
					if (animationOutcome2.Outcome.StatusEffectOverrideDuration != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetStatusEffectOverrideDuration(animationOutcome2.Outcome.StatusEffectOverrideDuration);
					}
					if (animationOutcome2.Outcome.ShowStatusEffectAdded)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetShowStatusEffectAdded(animationOutcome2.Outcome.ShowStatusEffectAdded);
					}
					if (animationOutcome2.Outcome.PersonalityExperienceGained != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetPersonalityExperienceGained(animationOutcome2.Outcome.PersonalityExperienceGained);
					}
					if (animationOutcome2.Outcome.BasedOnVariable)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetBasedOnVariable(animationOutcome2.Outcome.BasedOnVariable);
					}
					if (animationOutcome2.Outcome.Multiplier != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetMultiplier(animationOutcome2.Outcome.Multiplier);
					}
					if (animationOutcome2.Outcome.NeedDecayValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetNeedDecayValue(animationOutcome2.Outcome.NeedDecayValue);
					}
					if (animationOutcome2.Outcome.NeedReliefValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetNeedReliefValue(animationOutcome2.Outcome.NeedReliefValue);
					}
					if (animationOutcome2.Outcome.NeedValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetNeedValue(animationOutcome2.Outcome.NeedValue);
					}
					if (animationOutcome2.Outcome.SkillPercentageValueToLevelUp != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSkillPercentageValueToLevelUp(animationOutcome2.Outcome.SkillPercentageValueToLevelUp);
					}
					if (animationOutcome2.Outcome.FloatingTextProfile != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetFloatingTextProfile(animationOutcome2.Outcome.FloatingTextProfile);
					}
					if (animationOutcome2.Outcome.FloatingTextTranslationKey != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetFloatingTextTranslationKey(animationOutcome2.Outcome.FloatingTextTranslationKey);
					}
					if (animationOutcome2.Outcome.NumberOfPoints != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetNumberOfPoints(animationOutcome2.Outcome.NumberOfPoints);
					}
					if (animationOutcome2.Outcome.Domain != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetDomain(animationOutcome2.Outcome.Domain);
					}
					if (animationOutcome2.Outcome.Increment != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetIncrement(animationOutcome2.Outcome.Increment);
					}
					if (animationOutcome2.Outcome.UnlockableValue != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetUnlockableValue(animationOutcome2.Outcome.UnlockableValue);
					}
					if (animationOutcome2.Outcome.MakeTargetMainCharacter)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetMakeTargetMainCharacter(animationOutcome2.Outcome.MakeTargetMainCharacter);
					}
					if (animationOutcome2.Outcome.IgnoringSelf)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetIgnoringSelf(animationOutcome2.Outcome.IgnoringSelf);
					}
					if (animationOutcome2.Outcome.MinutesValue != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetMinutesValue(animationOutcome2.Outcome.MinutesValue);
					}
					if (animationOutcome2.Outcome.AngleOffset != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetAngleOffset(animationOutcome2.Outcome.AngleOffset);
					}
					if (animationOutcome2.Outcome.SpecialLot != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSpecialLot(animationOutcome2.Outcome.SpecialLot);
					}
					if (animationOutcome2.Outcome.ScrollingEnvironmentSquence != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetScrollingEnvironmentSquence(animationOutcome2.Outcome.ScrollingEnvironmentSquence);
					}
					if (animationOutcome2.Outcome.AchievementToTrigger != null)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetAchievementToTrigger(animationOutcome2.Outcome.AchievementToTrigger);
					}
					if (animationOutcome2.Outcome.Name != null)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetName(animationOutcome2.Outcome.Name);
					}
					if (animationOutcome2.Outcome.NormalizedPosition != 0f)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetNormalizedPosition(animationOutcome2.Outcome.NormalizedPosition);
					}
					if (animationOutcome2.Outcome.Storyboard != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetStoryboard(animationOutcome2.Outcome.Storyboard);
					}
					if (animationOutcome2.Outcome.OutfitType != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetOutfitType(animationOutcome2.Outcome.OutfitType);
					}
					if (animationOutcome2.Outcome.SpecificOutfit != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetSpecificOutfit(animationOutcome2.Outcome.SpecificOutfit);
					}
					if (animationOutcome2.Outcome.LimitedCharacterCreatorAccess != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetLimitedCharacterCreatorAccess(animationOutcome2.Outcome.LimitedCharacterCreatorAccess);
					}
					if (animationOutcome2.Outcome.Value != 0)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetValue(animationOutcome2.Outcome.Value);
					}
					if (animationOutcome2.Outcome.CalendarEvent != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCalendarEvent(animationOutcome2.Outcome.CalendarEvent);
					}
					if (animationOutcome2.Outcome.Goal != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetGoal(animationOutcome2.Outcome.Goal);
					}
					if (animationOutcome2.Outcome.Letter != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetLetter(animationOutcome2.Outcome.Letter);
					}
					if (animationOutcome2.Outcome.Aura != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetAura(animationOutcome2.Outcome.Aura);
					}
					if (animationOutcome2.Outcome.AlsoUpdateInteraction)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetAlsoUpdateInteraction(animationOutcome2.Outcome.AlsoUpdateInteraction);
					}
					if (animationOutcome2.Outcome.ItemPlacementSlotsTypeGUID != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetItemPlacementSlotsTypeGUID(animationOutcome2.Outcome.ItemPlacementSlotsTypeGUID);
					}
					if (animationOutcome2.Outcome.PlaceItemOnTargetedItemPlacementSlot)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetPlaceItemOnTargetedItemPlacementSlot(animationOutcome2.Outcome.PlaceItemOnTargetedItemPlacementSlot);
					}
					if (animationOutcome2.Outcome.PageToOpen != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetPageToOpen(animationOutcome2.Outcome.PageToOpen);
					}
					if (animationOutcome2.Outcome.AudioContainer != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetAudioContainer(animationOutcome2.Outcome.AudioContainer);
					}
					if (animationOutcome2.Outcome.TownAutonomyRule != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetTownAutonomyRule(animationOutcome2.Outcome.TownAutonomyRule);
					}
					if (animationOutcome2.Outcome.NotificationOnUserSelectedCharacter != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetNotificationOnUserSelectedCharacter(animationOutcome2.Outcome.NotificationOnUserSelectedCharacter);
					}
					if (animationOutcome2.Outcome.DropOnFloor)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetDropOnFloor(animationOutcome2.Outcome.DropOnFloor);
					}
					if (animationOutcome2.Outcome.FastTravelMethod != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetFastTravelMethod(animationOutcome2.Outcome.FastTravelMethod);
					}
					if (animationOutcome2.Outcome.LotTypeToZoom != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetLotTypeToZoom(animationOutcome2.Outcome.LotTypeToZoom);
					}
					if (animationOutcome2.Outcome.CompanyLotToZoom != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCompanyLotToZoom(animationOutcome2.Outcome.CompanyLotToZoom);
					}
					if (animationOutcome2.Outcome.LotGUIDToZoom != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetLotGUIDToZoom(animationOutcome2.Outcome.LotGUIDToZoom);
					}
					if (animationOutcome2.Outcome.CameraShakeProfile != 0L)
					{
						Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).Outcomes_GetArrayElement(num26, gUID31).Outcome.SetCameraShakeProfile(animationOutcome2.Outcome.CameraShakeProfile);
					}
				}
			}
		}
		if (item.ItemsRequired == null)
		{
			return;
		}
		Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ItemsRequired_SetArraySize(item.ItemsRequired.Length);
		for (int num27 = 0; num27 < item.ItemsRequired.Length; num27++)
		{
			AnimationItemRequired animationItemRequired2 = item.ItemsRequired[num27];
			ulong gUID32 = animationItemRequired2.GUID;
			if (animationItemRequired2.GUID != 0L)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ItemsRequired_GetArrayElement(num27, gUID32).SetGUID(animationItemRequired2.GUID);
			}
			if (animationItemRequired2.TimeRequiredStart != 0f)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ItemsRequired_GetArrayElement(num27, gUID32).SetTimeRequiredStart(animationItemRequired2.TimeRequiredStart);
			}
			if (animationItemRequired2.TimeRequiredEnd != 0f)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ItemsRequired_GetArrayElement(num27, gUID32).SetTimeRequiredEnd(animationItemRequired2.TimeRequiredEnd);
			}
			if (animationItemRequired2.BodyLocatorGUID != 0L)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ItemsRequired_GetArrayElement(num27, gUID32).SetBodyLocatorGUID(animationItemRequired2.BodyLocatorGUID);
			}
			if (animationItemRequired2.ScaleItemToFitCharacterHeight)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ItemsRequired_GetArrayElement(num27, gUID32).SetScaleItemToFitCharacterHeight(animationItemRequired2.ScaleItemToFitCharacterHeight);
			}
			if (animationItemRequired2.CatalogueSource != AnimationItemCatalogueSource.SelectItemCatalogue)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ItemsRequired_GetArrayElement(num27, gUID32).SetCatalogueSource(animationItemRequired2.CatalogueSource);
			}
			if (animationItemRequired2.ItemCatalogueGUID != 0L)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ItemsRequired_GetArrayElement(num27, gUID32).SetItemCatalogueGUID(animationItemRequired2.ItemCatalogueGUID);
			}
			if (animationItemRequired2.TakeSwatchFromUsedItem)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ItemsRequired_GetArrayElement(num27, gUID32).SetTakeSwatchFromUsedItem(animationItemRequired2.TakeSwatchFromUsedItem);
			}
			if (animationItemRequired2.SkinToInjectItem != 0L)
			{
				Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ItemsRequired_GetArrayElement(num27, gUID32).SetSkinToInjectItem(animationItemRequired2.SkinToInjectItem);
			}
			_ = animationItemRequired2.OffsetTowardCharacterRotation;
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ItemsRequired_GetArrayElement(num27, gUID32).SetOffsetTowardCharacterRotation(animationItemRequired2.OffsetTowardCharacterRotation);
			_ = animationItemRequired2.AngleOffset;
			Settings.AnimationsSetterAPI.AllAnimations_GetArrayElement(num, newGUID).ItemsRequired_GetArrayElement(num27, gUID32).SetAngleOffset(animationItemRequired2.AngleOffset);
		}
	}
}
