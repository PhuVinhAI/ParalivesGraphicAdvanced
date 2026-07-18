using Setting;

public class BrainTriggerAndLogicDuplicator
{
	public static void Duplicate(BrainTriggerAndLogic item)
	{
		int num = Settings.Get<BrainLogic>().BrainTriggersAndLogics.Length;
		Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		if (item.Enabled)
		{
			Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).SetEnabled(item.Enabled);
		}
		if (item.RunOn != BrainLogicRunTypes.Everyone)
		{
			Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).SetRunOn(item.RunOn);
		}
		Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.Triggers != null)
		{
			Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_SetArraySize(item.Triggers.Length);
			for (int i = 0; i < item.Triggers.Length; i++)
			{
				BrainTrigger brainTrigger = item.Triggers[i];
				ulong gUID = brainTrigger.GUID;
				if (brainTrigger.GUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetGUID(brainTrigger.GUID);
				}
				if (brainTrigger.MemoryLogType != MemoryLogType.Action)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetMemoryLogType(brainTrigger.MemoryLogType);
				}
				if (brainTrigger.ActionGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetActionGUID(brainTrigger.ActionGUID);
				}
				if (brainTrigger.ItemStateGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetItemStateGUID(brainTrigger.ItemStateGUID);
				}
				if (brainTrigger.ItemStateComparaisonOperator != ComparaisonOperator.LessThan)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetItemStateComparaisonOperator(brainTrigger.ItemStateComparaisonOperator);
				}
				if (brainTrigger.ItemStateComparaisonValue != 0f)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetItemStateComparaisonValue(brainTrigger.ItemStateComparaisonValue);
				}
				if (brainTrigger.ItemSkinPropertyTag != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetItemSkinPropertyTag(brainTrigger.ItemSkinPropertyTag);
				}
				if (brainTrigger.ItemSkinPropertyTagMustBePresent)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetItemSkinPropertyTagMustBePresent(brainTrigger.ItemSkinPropertyTagMustBePresent);
				}
				if (brainTrigger.ItemSkin != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetItemSkin(brainTrigger.ItemSkin);
				}
				if (brainTrigger.EmotionGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetEmotionGUID(brainTrigger.EmotionGUID);
				}
				if (brainTrigger.NeedGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetNeedGUID(brainTrigger.NeedGUID);
				}
				if (brainTrigger.SkillGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetSkillGUID(brainTrigger.SkillGUID);
				}
				if (brainTrigger.RelationshipLabelGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetRelationshipLabelGUID(brainTrigger.RelationshipLabelGUID);
				}
				if (brainTrigger.StatusEffectGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetStatusEffectGUID(brainTrigger.StatusEffectGUID);
				}
				if (brainTrigger.BrainLogicThatGaveStatusEffectGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetBrainLogicThatGaveStatusEffectGUID(brainTrigger.BrainLogicThatGaveStatusEffectGUID);
				}
				if (brainTrigger.OccupationGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetOccupationGUID(brainTrigger.OccupationGUID);
				}
				if (brainTrigger.OccupationUnlockableGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetOccupationUnlockableGUID(brainTrigger.OccupationUnlockableGUID);
				}
				if (brainTrigger.LotTypeGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetLotTypeGUID(brainTrigger.LotTypeGUID);
				}
				if (brainTrigger.TogetherCardGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetTogetherCardGUID(brainTrigger.TogetherCardGUID);
				}
				if (brainTrigger.PersonalityTraitGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetPersonalityTraitGUID(brainTrigger.PersonalityTraitGUID);
				}
				if (brainTrigger.ItemGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetItemGUID(brainTrigger.ItemGUID);
				}
				if (brainTrigger.EquipmentGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetEquipmentGUID(brainTrigger.EquipmentGUID);
				}
				if (brainTrigger.AuraGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetAuraGUID(brainTrigger.AuraGUID);
				}
				if (brainTrigger.WantGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetWantGUID(brainTrigger.WantGUID);
				}
				if (brainTrigger.LifeStageGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetLifeStageGUID(brainTrigger.LifeStageGUID);
				}
				if (brainTrigger.GoalGUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetGoalGUID(brainTrigger.GoalGUID);
				}
				if (brainTrigger.MemoryLogActionTrigger != MemoryLogTriggerWithCancelAndComplete.OnStart)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetMemoryLogActionTrigger(brainTrigger.MemoryLogActionTrigger);
				}
				if (brainTrigger.MemoryLogTrigger != MemoryLogTrigger.OnStart)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetMemoryLogTrigger(brainTrigger.MemoryLogTrigger);
				}
				if (brainTrigger.MemoryLogValueTrigger != MemoryLogValueTrigger.Is)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetMemoryLogValueTrigger(brainTrigger.MemoryLogValueTrigger);
				}
				if (brainTrigger.Value != 0f)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetValue(brainTrigger.Value);
				}
				if (brainTrigger.ValueRangeStart != 0f)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetValueRangeStart(brainTrigger.ValueRangeStart);
				}
				if (brainTrigger.ValueRangeEnd != 0f)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetValueRangeEnd(brainTrigger.ValueRangeEnd);
				}
				if (brainTrigger.MemoryLogTimeTrigger != MemoryLogValueTrigger.Is)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetMemoryLogTimeTrigger(brainTrigger.MemoryLogTimeTrigger);
				}
				if (brainTrigger.TimeValue != 0f)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetTimeValue(brainTrigger.TimeValue);
				}
				if (brainTrigger.TimeValueRangeStart != 0f)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetTimeValueRangeStart(brainTrigger.TimeValueRangeStart);
				}
				if (brainTrigger.TimeValueRangeEnd != 0f)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetTimeValueRangeEnd(brainTrigger.TimeValueRangeEnd);
				}
				if (brainTrigger.TimeInterval != 0f)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetTimeInterval(brainTrigger.TimeInterval);
				}
				if (brainTrigger.CheckInside)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Triggers_GetArrayElement(i, gUID).SetCheckInside(brainTrigger.CheckInside);
				}
			}
		}
		if (item.ExecuteLogicOn != ExecuteBrainLogicOn.Self)
		{
			Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).SetExecuteLogicOn(item.ExecuteLogicOn);
		}
		if (item.OtherCharactersMustBeInTheSameHousehold)
		{
			Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).SetOtherCharactersMustBeInTheSameHousehold(item.OtherCharactersMustBeInTheSameHousehold);
		}
		if (item.OtherCharacterTargetLocationType != BrainLogicOtherCharacterTargetLocationTypes.Anywhere)
		{
			Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).SetOtherCharacterTargetLocationType(item.OtherCharacterTargetLocationType);
		}
		if (item.Logic != null)
		{
			Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_SetArraySize(item.Logic.Length);
			for (int j = 0; j < item.Logic.Length; j++)
			{
				BrainLogicLine brainLogicLine = item.Logic[j];
				ulong gUID2 = brainLogicLine.GUID;
				if (brainLogicLine.GUID != 0L)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).SetGUID(brainLogicLine.GUID);
				}
				if (brainLogicLine.LogicType != BrainLogicType.DO)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).SetLogicType(brainLogicLine.LogicType);
				}
				if (brainLogicLine.ContextRequirement != null)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_SetArraySize(brainLogicLine.ContextRequirement.Length);
					for (int k = 0; k < brainLogicLine.ContextRequirement.Length; k++)
					{
						ContextRequirement contextRequirement = brainLogicLine.ContextRequirement[k];
						ulong gUID3 = contextRequirement.GUID;
						if (contextRequirement.GUID != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetGUID(contextRequirement.GUID);
						}
						if (contextRequirement.Type != ContextRequirementType.Undefined)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetType(contextRequirement.Type);
						}
						if (contextRequirement.IgnoringSelf)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetIgnoringSelf(contextRequirement.IgnoringSelf);
						}
						if (contextRequirement.OneSideOfPairMustBeInHousehold)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetOneSideOfPairMustBeInHousehold(contextRequirement.OneSideOfPairMustBeInHousehold);
						}
						if (contextRequirement.RecentAction != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetRecentAction(contextRequirement.RecentAction);
						}
						if (contextRequirement.RelationshipLabel != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetRelationshipLabel(contextRequirement.RelationshipLabel);
						}
						if (contextRequirement.RelationshipLabelUseEquivalences)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetRelationshipLabelUseEquivalences(contextRequirement.RelationshipLabelUseEquivalences);
						}
						if (contextRequirement.WithRelationshipLabel != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetWithRelationshipLabel(contextRequirement.WithRelationshipLabel);
						}
						if (contextRequirement.OtherCharacterMustBeInHousehold)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetOtherCharacterMustBeInHousehold(contextRequirement.OtherCharacterMustBeInHousehold);
						}
						if (contextRequirement.OtherCharacterMustNotBeInHousehold)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetOtherCharacterMustNotBeInHousehold(contextRequirement.OtherCharacterMustNotBeInHousehold);
						}
						if (contextRequirement.Skill != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetSkill(contextRequirement.Skill);
						}
						if (contextRequirement.ItemSkinType != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetItemSkinType(contextRequirement.ItemSkinType);
						}
						if (contextRequirement.SkinSkillRequirementProperty != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetSkinSkillRequirementProperty(contextRequirement.SkinSkillRequirementProperty);
						}
						if (contextRequirement.InteractionSkin != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetInteractionSkin(contextRequirement.InteractionSkin);
						}
						if (contextRequirement.IgnoreKnowledgeSkills)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetIgnoreKnowledgeSkills(contextRequirement.IgnoreKnowledgeSkills);
						}
						if (contextRequirement.WithLevelRequirement)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetWithLevelRequirement(contextRequirement.WithLevelRequirement);
						}
						if (contextRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetSkillLevelingRequirementRule(contextRequirement.SkillLevelingRequirementRule);
						}
						if (contextRequirement.SkillLevelingRequirementValue != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetSkillLevelingRequirementValue(contextRequirement.SkillLevelingRequirementValue);
						}
						if (contextRequirement.Want != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetWant(contextRequirement.Want);
						}
						if (contextRequirement.Aura != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetAura(contextRequirement.Aura);
						}
						if (contextRequirement.Occupation != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetOccupation(contextRequirement.Occupation);
						}
						if (contextRequirement.OccupationType != SchoolJobTypes.Job)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetOccupationType(contextRequirement.OccupationType);
						}
						if (contextRequirement.OccupationUnlockable != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetOccupationUnlockable(contextRequirement.OccupationUnlockable);
						}
						if (contextRequirement.IsUnlockableFromPresentOccupation)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetIsUnlockableFromPresentOccupation(contextRequirement.IsUnlockableFromPresentOccupation);
						}
						if (contextRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetOccupationFrom(contextRequirement.OccupationFrom);
						}
						if (contextRequirement.MinLevel != 0)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetMinLevel(contextRequirement.MinLevel);
						}
						if (contextRequirement.CompanyTag != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetCompanyTag(contextRequirement.CompanyTag);
						}
						if (contextRequirement.Company != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetCompany(contextRequirement.Company);
						}
						if (contextRequirement.Domain != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetDomain(contextRequirement.Domain);
						}
						if (contextRequirement.Interaction != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetInteraction(contextRequirement.Interaction);
						}
						if (contextRequirement.InteractionGroup != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetInteractionGroup(contextRequirement.InteractionGroup);
						}
						if (contextRequirement.InteractionGroupToIgnore != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetInteractionGroupToIgnore(contextRequirement.InteractionGroupToIgnore);
						}
						if (contextRequirement.ItemState != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetItemState(contextRequirement.ItemState);
						}
						if (contextRequirement.PersonalityTrait != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetPersonalityTrait(contextRequirement.PersonalityTrait);
						}
						if (contextRequirement.OtherPersonalityTrait != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetOtherPersonalityTrait(contextRequirement.OtherPersonalityTrait);
						}
						if (contextRequirement.PersonalityTraitCategory != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetPersonalityTraitCategory(contextRequirement.PersonalityTraitCategory);
						}
						if (contextRequirement.LotType != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetLotType(contextRequirement.LotType);
						}
						if (contextRequirement.IsLotTypeForbidden)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetIsLotTypeForbidden(contextRequirement.IsLotTypeForbidden);
						}
						if (contextRequirement.Need != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetNeed(contextRequirement.Need);
						}
						if (contextRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetRandomSeedType(contextRequirement.RandomSeedType);
						}
						if (contextRequirement.ValueFrom != 0)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetValueFrom(contextRequirement.ValueFrom);
						}
						if (contextRequirement.NumberOfSkillsToHaveLeveled != 0)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetNumberOfSkillsToHaveLeveled(contextRequirement.NumberOfSkillsToHaveLeveled);
						}
						if (contextRequirement.Emotion != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetEmotion(contextRequirement.Emotion);
						}
						if (contextRequirement.PositiveEmotion)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetPositiveEmotion(contextRequirement.PositiveEmotion);
						}
						if (contextRequirement.BrainLogicGUID != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetBrainLogicGUID(contextRequirement.BrainLogicGUID);
						}
						if (contextRequirement.EmotionsInControl != EmotionsInControl.None)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetEmotionsInControl(contextRequirement.EmotionsInControl);
						}
						if (contextRequirement.BodySlider != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetBodySlider(contextRequirement.BodySlider);
						}
						if (contextRequirement.TogetherCard != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetTogetherCard(contextRequirement.TogetherCard);
						}
						if (contextRequirement.TogetherCardCategory != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetTogetherCardCategory(contextRequirement.TogetherCardCategory);
						}
						if (contextRequirement.CheckLevelValue)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetCheckLevelValue(contextRequirement.CheckLevelValue);
						}
						if (contextRequirement.Rule != ComparaisonOperator.LessThan)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetRule(contextRequirement.Rule);
						}
						if (contextRequirement.Value != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetValue(contextRequirement.Value);
						}
						if (contextRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetNumberOfItemsRule(contextRequirement.NumberOfItemsRule);
						}
						if (contextRequirement.NumberOfItemsValue != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetNumberOfItemsValue(contextRequirement.NumberOfItemsValue);
						}
						if (contextRequirement.MinutesValue != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetMinutesValue(contextRequirement.MinutesValue);
						}
						if (contextRequirement.TimeOfDayMinimum != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetTimeOfDayMinimum(contextRequirement.TimeOfDayMinimum);
						}
						if (contextRequirement.TimeOfDayMaximum != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetTimeOfDayMaximum(contextRequirement.TimeOfDayMaximum);
						}
						if (contextRequirement.MemoryType != MemoryLogType.Action)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetMemoryType(contextRequirement.MemoryType);
						}
						if (contextRequirement.Interval != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetInterval(contextRequirement.Interval);
						}
						if (contextRequirement.CheckInside)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetCheckInside(contextRequirement.CheckInside);
						}
						if (contextRequirement.TargettingSpecificItemTag)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetTargettingSpecificItemTag(contextRequirement.TargettingSpecificItemTag);
						}
						if (contextRequirement.CatalogueItem != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetCatalogueItem(contextRequirement.CatalogueItem);
						}
						if (contextRequirement.CatalogueItemTag != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetCatalogueItemTag(contextRequirement.CatalogueItemTag);
						}
						if (contextRequirement.TargettingSpecificItemSkin)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetTargettingSpecificItemSkin(contextRequirement.TargettingSpecificItemSkin);
						}
						if (contextRequirement.ItemSkin != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetItemSkin(contextRequirement.ItemSkin);
						}
						if (contextRequirement.TargettingSpecificItemSkinProperty)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetTargettingSpecificItemSkinProperty(contextRequirement.TargettingSpecificItemSkinProperty);
						}
						if (contextRequirement.SkinPropertyTag != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetSkinPropertyTag(contextRequirement.SkinPropertyTag);
						}
						if (contextRequirement.Price != 0)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetPrice(contextRequirement.Price);
						}
						if (contextRequirement.Equipment != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetEquipment(contextRequirement.Equipment);
						}
						if (contextRequirement.EquipmentTag != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetEquipmentTag(contextRequirement.EquipmentTag);
						}
						if (contextRequirement.NewspaperArticle != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetNewspaperArticle(contextRequirement.NewspaperArticle);
						}
						if (contextRequirement.NumberOfIssuesSinceLastPublished != 0)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetNumberOfIssuesSinceLastPublished(contextRequirement.NumberOfIssuesSinceLastPublished);
						}
						if (contextRequirement.TimePeriodSinceInMinutes != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetTimePeriodSinceInMinutes(contextRequirement.TimePeriodSinceInMinutes);
						}
						if (contextRequirement.OnlyCheckActiveOccupations)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetOnlyCheckActiveOccupations(contextRequirement.OnlyCheckActiveOccupations);
						}
						if (contextRequirement.KnownInformation != 0)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetKnownInformation(contextRequirement.KnownInformation);
						}
						if (contextRequirement.Letter != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetLetter(contextRequirement.Letter);
						}
						if (contextRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetSocialActivityCharacterState(contextRequirement.SocialActivityCharacterState);
						}
						if (contextRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetSocialClusterCharacterStatus(contextRequirement.SocialClusterCharacterStatus);
						}
						if (contextRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetSocialClusterStatus(contextRequirement.SocialClusterStatus);
						}
						if (contextRequirement.Secret != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetSecret(contextRequirement.Secret);
						}
						if (contextRequirement.StatusEffect != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetStatusEffect(contextRequirement.StatusEffect);
						}
						if (contextRequirement.OutcomeType != OutcomeType.None)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetOutcomeType(contextRequirement.OutcomeType);
						}
						if (contextRequirement.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetItemTarget(contextRequirement.ItemTarget);
						}
						if (contextRequirement.Goal != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetGoal(contextRequirement.Goal);
						}
						if (contextRequirement.CheckForAnyCharacterInHousehold)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetCheckForAnyCharacterInHousehold(contextRequirement.CheckForAnyCharacterInHousehold);
						}
						if (contextRequirement.Score != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetScore(contextRequirement.Score);
						}
						if (contextRequirement.MaximumScoreValue != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetMaximumScoreValue(contextRequirement.MaximumScoreValue);
						}
						if (contextRequirement.CharacterRequirement != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetCharacterRequirement(contextRequirement.CharacterRequirement);
						}
						if (contextRequirement.ModelType != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetModelType(contextRequirement.ModelType);
						}
						if (contextRequirement.LocatorTag != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetLocatorTag(contextRequirement.LocatorTag);
						}
						if (contextRequirement.LifeStage != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetLifeStage(contextRequirement.LifeStage);
						}
						if (contextRequirement.EmotionToIgnore != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetEmotionToIgnore(contextRequirement.EmotionToIgnore);
						}
						if (contextRequirement.Days != ScheduleDaysOfWeek.None)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetDays(contextRequirement.Days);
						}
						if (contextRequirement.SuccessRateBaseLevel != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetSuccessRateBaseLevel(contextRequirement.SuccessRateBaseLevel);
						}
						if (contextRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetCharacterConversationRole(contextRequirement.CharacterConversationRole);
						}
						if (contextRequirement.ConversationTag != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetConversationTag(contextRequirement.ConversationTag);
						}
						if (contextRequirement.CheckOnlyIdleCharacters)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetCheckOnlyIdleCharacters(contextRequirement.CheckOnlyIdleCharacters);
						}
						if (contextRequirement.MustBeDifferentActions)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetMustBeDifferentActions(contextRequirement.MustBeDifferentActions);
						}
						if (contextRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetMultipleRequirementConditionType(contextRequirement.MultipleRequirementConditionType);
						}
						if (contextRequirement.RandomValueMinIsDynamic)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetRandomValueMinIsDynamic(contextRequirement.RandomValueMinIsDynamic);
						}
						if (contextRequirement.RandomValueMaxIsDynamic)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMaxIsDynamic);
						}
						if (contextRequirement.RandomValueMin != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetRandomValueMin(contextRequirement.RandomValueMin);
						}
						if (contextRequirement.RandomValueMax != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetRandomValueMax(contextRequirement.RandomValueMax);
						}
						if (contextRequirement.RandomValueWeighted)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetRandomValueWeighted(contextRequirement.RandomValueWeighted);
						}
						if (contextRequirement.RoundToInt)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetRoundToInt(contextRequirement.RoundToInt);
						}
						if (contextRequirement.TogetherCardMustSucceed)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetTogetherCardMustSucceed(contextRequirement.TogetherCardMustSucceed);
						}
						if (contextRequirement.SpecialLot != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetSpecialLot(contextRequirement.SpecialLot);
						}
						if (contextRequirement.Gender != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetGender(contextRequirement.Gender);
						}
						if (contextRequirement.CommunityBundle != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetCommunityBundle(contextRequirement.CommunityBundle);
						}
						if (contextRequirement.StorytellerBool != StorytellerBools.EatAtWork)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetStorytellerBool(contextRequirement.StorytellerBool);
						}
						if (contextRequirement.Level != 0)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetLevel(contextRequirement.Level);
						}
						if (contextRequirement.DoNotUseForTargetting)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetDoNotUseForTargetting(contextRequirement.DoNotUseForTargetting);
						}
						if (contextRequirement.TownAutonomyRule != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetTownAutonomyRule(contextRequirement.TownAutonomyRule);
						}
						if (contextRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetTownAutonomyDestinationState(contextRequirement.TownAutonomyDestinationState);
						}
						if (contextRequirement.LotItemLayer != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetLotItemLayer(contextRequirement.LotItemLayer);
						}
						if (contextRequirement.FastTravelMethod != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetFastTravelMethod(contextRequirement.FastTravelMethod);
						}
						if (contextRequirement.ItemFinderRule != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetItemFinderRule(contextRequirement.ItemFinderRule);
						}
						if (contextRequirement.ItemSlotType != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetItemSlotType(contextRequirement.ItemSlotType);
						}
						if (contextRequirement.AllSlotMustBeAvailable)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetAllSlotMustBeAvailable(contextRequirement.AllSlotMustBeAvailable);
						}
						if (contextRequirement.CharacterGUID != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetCharacterGUID(contextRequirement.CharacterGUID);
						}
						if (contextRequirement.MustBeTrue)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetMustBeTrue(contextRequirement.MustBeTrue);
						}
						if (contextRequirement.ItemSpawnerGroup != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetItemSpawnerGroup(contextRequirement.ItemSpawnerGroup);
						}
						if (contextRequirement.FromCollection != 0L)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetFromCollection(contextRequirement.FromCollection);
						}
						if (contextRequirement.DistanceFromLot != 0f)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetDistanceFromLot(contextRequirement.DistanceFromLot);
						}
						if (contextRequirement.WithCurrentGroup)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetWithCurrentGroup(contextRequirement.WithCurrentGroup);
						}
						if (contextRequirement.WithAnyCharacter)
						{
							Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).ContextRequirement_GetArrayElement(k, gUID3)
								.SetWithAnyCharacter(contextRequirement.WithAnyCharacter);
						}
					}
				}
				if (brainLogicLine.ContextRequirementEvaluation != ConditionEvaluation.All)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).SetContextRequirementEvaluation(brainLogicLine.ContextRequirementEvaluation);
				}
				if (brainLogicLine.Outcome != null)
				{
					if (brainLogicLine.Outcome.GUID != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetGUID(brainLogicLine.Outcome.GUID);
					}
					if (brainLogicLine.Outcome.Type != OutcomeType.None)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetType(brainLogicLine.Outcome.Type);
					}
					if (brainLogicLine.Outcome.Timing != ActionTiming.Start)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetTiming(brainLogicLine.Outcome.Timing);
					}
					if (brainLogicLine.Outcome.Skill != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSkill(brainLogicLine.Outcome.Skill);
					}
					if (brainLogicLine.Outcome.SkillLevelToSet != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSkillLevelToSet(brainLogicLine.Outcome.SkillLevelToSet);
					}
					if (brainLogicLine.Outcome.SkillExperienceGained != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSkillExperienceGained(brainLogicLine.Outcome.SkillExperienceGained);
					}
					if (brainLogicLine.Outcome.AmongSkillsAlreadyPractised)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetAmongSkillsAlreadyPractised(brainLogicLine.Outcome.AmongSkillsAlreadyPractised);
					}
					if (brainLogicLine.Outcome.AmongSkillsUsefulForOccupation)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetAmongSkillsUsefulForOccupation(brainLogicLine.Outcome.AmongSkillsUsefulForOccupation);
					}
					if (brainLogicLine.Outcome.AmongSkillsWorkedOnToday)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetAmongSkillsWorkedOnToday(brainLogicLine.Outcome.AmongSkillsWorkedOnToday);
					}
					if (brainLogicLine.Outcome.PreventSkillLevelUp)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetPreventSkillLevelUp(brainLogicLine.Outcome.PreventSkillLevelUp);
					}
					if (brainLogicLine.Outcome.MessageToCall != null)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetMessageToCall(brainLogicLine.Outcome.MessageToCall);
					}
					if (brainLogicLine.Outcome.CheatToCall != null)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCheatToCall(brainLogicLine.Outcome.CheatToCall);
					}
					if (brainLogicLine.Outcome.LabelToAffect != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetLabelToAffect(brainLogicLine.Outcome.LabelToAffect);
					}
					if (brainLogicLine.Outcome.LabelToImprove != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetLabelToImprove(brainLogicLine.Outcome.LabelToImprove);
					}
					if (brainLogicLine.Outcome.InformationToGet != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetInformationToGet(brainLogicLine.Outcome.InformationToGet);
					}
					if (brainLogicLine.Outcome.Occupation != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetOccupation(brainLogicLine.Outcome.Occupation);
					}
					if (brainLogicLine.Outcome.TargetsSpecificCharacter)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetTargetsSpecificCharacter(brainLogicLine.Outcome.TargetsSpecificCharacter);
					}
					if (brainLogicLine.Outcome.CharacterIndex != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCharacterIndex(brainLogicLine.Outcome.CharacterIndex);
					}
					if (brainLogicLine.Outcome.BillableElement != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetBillableElement(brainLogicLine.Outcome.BillableElement);
					}
					if (brainLogicLine.Outcome.UsageAmount != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetUsageAmount(brainLogicLine.Outcome.UsageAmount);
					}
					if (brainLogicLine.Outcome.MoneyAmount != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetMoneyAmount(brainLogicLine.Outcome.MoneyAmount);
					}
					if (brainLogicLine.Outcome.SkinMoneyProperty != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSkinMoneyProperty(brainLogicLine.Outcome.SkinMoneyProperty);
					}
					if (brainLogicLine.Outcome.StanceChangeValue != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetStanceChangeValue(brainLogicLine.Outcome.StanceChangeValue);
					}
					if (brainLogicLine.Outcome.UsesStaticSuccessRate)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetUsesStaticSuccessRate(brainLogicLine.Outcome.UsesStaticSuccessRate);
					}
					if (brainLogicLine.Outcome.IgnoreGlobalModifiers)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetIgnoreGlobalModifiers(brainLogicLine.Outcome.IgnoreGlobalModifiers);
					}
					if (brainLogicLine.Outcome.SuccessRateBaseLevel != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSuccessRateBaseLevel(brainLogicLine.Outcome.SuccessRateBaseLevel);
					}
					if (brainLogicLine.Outcome.SuccessRate != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSuccessRate(brainLogicLine.Outcome.SuccessRate);
					}
					if (brainLogicLine.Outcome.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetRandomSeedType(brainLogicLine.Outcome.RandomSeedType);
					}
					if (brainLogicLine.Outcome.InteractionSkinGUID != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetInteractionSkinGUID(brainLogicLine.Outcome.InteractionSkinGUID);
					}
					if (brainLogicLine.Outcome.Notification != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetNotification(brainLogicLine.Outcome.Notification);
					}
					if (brainLogicLine.Outcome.IgnoreNonHouseholdCharacters)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetIgnoreNonHouseholdCharacters(brainLogicLine.Outcome.IgnoreNonHouseholdCharacters);
					}
					if (brainLogicLine.Outcome.NotificationNoMoreSkins != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetNotificationNoMoreSkins(brainLogicLine.Outcome.NotificationNoMoreSkins);
					}
					if (brainLogicLine.Outcome.NotificationAlreadyKnown != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetNotificationAlreadyKnown(brainLogicLine.Outcome.NotificationAlreadyKnown);
					}
					if (brainLogicLine.Outcome.PrefabGUID != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetPrefabGUID(brainLogicLine.Outcome.PrefabGUID);
					}
					if (brainLogicLine.Outcome.CatalogueItemGUID != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCatalogueItemGUID(brainLogicLine.Outcome.CatalogueItemGUID);
					}
					if (brainLogicLine.Outcome.DoNotAttemptToAddDataItem)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetDoNotAttemptToAddDataItem(brainLogicLine.Outcome.DoNotAttemptToAddDataItem);
					}
					if (brainLogicLine.Outcome.ShowNotification)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetShowNotification(brainLogicLine.Outcome.ShowNotification);
					}
					if (brainLogicLine.Outcome.CatalogueItemSkinnedByTag != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCatalogueItemSkinnedByTag(brainLogicLine.Outcome.CatalogueItemSkinnedByTag);
					}
					if (brainLogicLine.Outcome.CatalogueItemSkinnedByTagHasSteps)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCatalogueItemSkinnedByTagHasSteps(brainLogicLine.Outcome.CatalogueItemSkinnedByTagHasSteps);
					}
					if (brainLogicLine.Outcome.CatalogueItemSkinnedByTagStepState != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCatalogueItemSkinnedByTagStepState(brainLogicLine.Outcome.CatalogueItemSkinnedByTagStepState);
					}
					if (brainLogicLine.Outcome.CatalogueItemFurtherSkinned)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCatalogueItemFurtherSkinned(brainLogicLine.Outcome.CatalogueItemFurtherSkinned);
					}
					if (brainLogicLine.Outcome.CatalogueItemFurtherSkinnedByTagStepState != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCatalogueItemFurtherSkinnedByTagStepState(brainLogicLine.Outcome.CatalogueItemFurtherSkinnedByTagStepState);
					}
					if (brainLogicLine.Outcome.CatalogueItemTag != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCatalogueItemTag(brainLogicLine.Outcome.CatalogueItemTag);
					}
					if (brainLogicLine.Outcome.CopyItemStates)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCopyItemStates(brainLogicLine.Outcome.CopyItemStates);
					}
					if (brainLogicLine.Outcome.WholeNumberOnly)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetWholeNumberOnly(brainLogicLine.Outcome.WholeNumberOnly);
					}
					if (brainLogicLine.Outcome.CollectibleElement != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCollectibleElement(brainLogicLine.Outcome.CollectibleElement);
					}
					if (brainLogicLine.Outcome.ItemLocatorTagGUID != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetItemLocatorTagGUID(brainLogicLine.Outcome.ItemLocatorTagGUID);
					}
					if (brainLogicLine.Outcome.Want != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetWant(brainLogicLine.Outcome.Want);
					}
					if (brainLogicLine.Outcome.WantIgnoresLimit)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetWantIgnoresLimit(brainLogicLine.Outcome.WantIgnoresLimit);
					}
					if (brainLogicLine.Outcome.IsGenericEmotion)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetIsGenericEmotion(brainLogicLine.Outcome.IsGenericEmotion);
					}
					if (brainLogicLine.Outcome.Emotion != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetEmotion(brainLogicLine.Outcome.Emotion);
					}
					if (brainLogicLine.Outcome.ExperienceToLevelUpPercentage != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetExperienceToLevelUpPercentage(brainLogicLine.Outcome.ExperienceToLevelUpPercentage);
					}
					if (brainLogicLine.Outcome.IsSkillRangeValues)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetIsSkillRangeValues(brainLogicLine.Outcome.IsSkillRangeValues);
					}
					if (brainLogicLine.Outcome.SkillLevelRule != ComparaisonOperator.LessThan)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSkillLevelRule(brainLogicLine.Outcome.SkillLevelRule);
					}
					if (brainLogicLine.Outcome.SkillLevelValue != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSkillLevelValue(brainLogicLine.Outcome.SkillLevelValue);
					}
					if (brainLogicLine.Outcome.StartSkillLevelValue != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetStartSkillLevelValue(brainLogicLine.Outcome.StartSkillLevelValue);
					}
					if (brainLogicLine.Outcome.EndSkillLevelValue != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetEndSkillLevelValue(brainLogicLine.Outcome.EndSkillLevelValue);
					}
					if (brainLogicLine.Outcome.EmotionType != EmotionsInControl.None)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetEmotionType(brainLogicLine.Outcome.EmotionType);
					}
					if (brainLogicLine.Outcome.ConsumeEmotionHasRules)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetConsumeEmotionHasRules(brainLogicLine.Outcome.ConsumeEmotionHasRules);
					}
					if (brainLogicLine.Outcome.ConsumeEmotionRule != ComparaisonOperator.LessThan)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetConsumeEmotionRule(brainLogicLine.Outcome.ConsumeEmotionRule);
					}
					if (brainLogicLine.Outcome.ConsumeEmotionRuleValue != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetConsumeEmotionRuleValue(brainLogicLine.Outcome.ConsumeEmotionRuleValue);
					}
					if (brainLogicLine.Outcome.Secret != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSecret(brainLogicLine.Outcome.Secret);
					}
					if (brainLogicLine.Outcome.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetAffectedOccupation(brainLogicLine.Outcome.AffectedOccupation);
					}
					if (brainLogicLine.Outcome.Company != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCompany(brainLogicLine.Outcome.Company);
					}
					if (brainLogicLine.Outcome.Unlockable != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetUnlockable(brainLogicLine.Outcome.Unlockable);
					}
					if (brainLogicLine.Outcome.NumberOfVacationDays != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetNumberOfVacationDays(brainLogicLine.Outcome.NumberOfVacationDays);
					}
					if (brainLogicLine.Outcome.StayInCurrentInteraction)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetStayInCurrentInteraction(brainLogicLine.Outcome.StayInCurrentInteraction);
					}
					if (brainLogicLine.Outcome.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetItemTarget(brainLogicLine.Outcome.ItemTarget);
					}
					if (brainLogicLine.Outcome.GiveMoney)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetGiveMoney(brainLogicLine.Outcome.GiveMoney);
					}
					if (brainLogicLine.Outcome.BodyLocatorGUID != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetBodyLocatorGUID(brainLogicLine.Outcome.BodyLocatorGUID);
					}
					if (brainLogicLine.Outcome.MakeTakenItemCreatedItem)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetMakeTakenItemCreatedItem(brainLogicLine.Outcome.MakeTakenItemCreatedItem);
					}
					if (brainLogicLine.Outcome.InjectSkinFromItemIntoInteraction)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetInjectSkinFromItemIntoInteraction(brainLogicLine.Outcome.InjectSkinFromItemIntoInteraction);
					}
					if (brainLogicLine.Outcome.MakeItemPlacedOnClickedItem)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetMakeItemPlacedOnClickedItem(brainLogicLine.Outcome.MakeItemPlacedOnClickedItem);
					}
					if (brainLogicLine.Outcome.InjectSkinnedSkin)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetInjectSkinnedSkin(brainLogicLine.Outcome.InjectSkinnedSkin);
					}
					if (brainLogicLine.Outcome.SkinPropertyTagToGrabSkinFrom != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSkinPropertyTagToGrabSkinFrom(brainLogicLine.Outcome.SkinPropertyTagToGrabSkinFrom);
					}
					if (brainLogicLine.Outcome.Duration != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetDuration(brainLogicLine.Outcome.Duration);
					}
					if (brainLogicLine.Outcome.PullCovers)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetPullCovers(brainLogicLine.Outcome.PullCovers);
					}
					if (brainLogicLine.Outcome.RemoveFromDeformation)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetRemoveFromDeformation(brainLogicLine.Outcome.RemoveFromDeformation);
					}
					if (brainLogicLine.Outcome.ItemDirtinessLogic != ActionTiming.Start)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetItemDirtinessLogic(brainLogicLine.Outcome.ItemDirtinessLogic);
					}
					if (brainLogicLine.Outcome.SkinToInject != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSkinToInject(brainLogicLine.Outcome.SkinToInject);
					}
					if (brainLogicLine.Outcome.ItemSkinType != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetItemSkinType(brainLogicLine.Outcome.ItemSkinType);
					}
					if (brainLogicLine.Outcome.SkinSkillRequirementProperty != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSkinSkillRequirementProperty(brainLogicLine.Outcome.SkinSkillRequirementProperty);
					}
					if (brainLogicLine.Outcome.AudioContainerSkinTag != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetAudioContainerSkinTag(brainLogicLine.Outcome.AudioContainerSkinTag);
					}
					if (brainLogicLine.Outcome.Equipment != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetEquipment(brainLogicLine.Outcome.Equipment);
					}
					if (brainLogicLine.Outcome.NeedToAffect != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetNeedToAffect(brainLogicLine.Outcome.NeedToAffect);
					}
					if (brainLogicLine.Outcome.StatusEffectGUID != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetStatusEffectGUID(brainLogicLine.Outcome.StatusEffectGUID);
					}
					if (brainLogicLine.Outcome.StatusEffectHasOverrideDuration)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetStatusEffectHasOverrideDuration(brainLogicLine.Outcome.StatusEffectHasOverrideDuration);
					}
					if (brainLogicLine.Outcome.StatusEffectOverrideDuration != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetStatusEffectOverrideDuration(brainLogicLine.Outcome.StatusEffectOverrideDuration);
					}
					if (brainLogicLine.Outcome.ShowStatusEffectAdded)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetShowStatusEffectAdded(brainLogicLine.Outcome.ShowStatusEffectAdded);
					}
					if (brainLogicLine.Outcome.PersonalityExperienceGained != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetPersonalityExperienceGained(brainLogicLine.Outcome.PersonalityExperienceGained);
					}
					if (brainLogicLine.Outcome.BasedOnVariable)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetBasedOnVariable(brainLogicLine.Outcome.BasedOnVariable);
					}
					if (brainLogicLine.Outcome.Multiplier != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetMultiplier(brainLogicLine.Outcome.Multiplier);
					}
					if (brainLogicLine.Outcome.NeedDecayValue != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetNeedDecayValue(brainLogicLine.Outcome.NeedDecayValue);
					}
					if (brainLogicLine.Outcome.NeedReliefValue != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetNeedReliefValue(brainLogicLine.Outcome.NeedReliefValue);
					}
					if (brainLogicLine.Outcome.NeedValue != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetNeedValue(brainLogicLine.Outcome.NeedValue);
					}
					if (brainLogicLine.Outcome.SkillPercentageValueToLevelUp != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSkillPercentageValueToLevelUp(brainLogicLine.Outcome.SkillPercentageValueToLevelUp);
					}
					if (brainLogicLine.Outcome.FloatingTextProfile != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetFloatingTextProfile(brainLogicLine.Outcome.FloatingTextProfile);
					}
					if (brainLogicLine.Outcome.FloatingTextTranslationKey != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetFloatingTextTranslationKey(brainLogicLine.Outcome.FloatingTextTranslationKey);
					}
					if (brainLogicLine.Outcome.NumberOfPoints != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetNumberOfPoints(brainLogicLine.Outcome.NumberOfPoints);
					}
					if (brainLogicLine.Outcome.Domain != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetDomain(brainLogicLine.Outcome.Domain);
					}
					if (brainLogicLine.Outcome.Increment != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetIncrement(brainLogicLine.Outcome.Increment);
					}
					if (brainLogicLine.Outcome.UnlockableValue != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetUnlockableValue(brainLogicLine.Outcome.UnlockableValue);
					}
					if (brainLogicLine.Outcome.MakeTargetMainCharacter)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetMakeTargetMainCharacter(brainLogicLine.Outcome.MakeTargetMainCharacter);
					}
					if (brainLogicLine.Outcome.IgnoringSelf)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetIgnoringSelf(brainLogicLine.Outcome.IgnoringSelf);
					}
					if (brainLogicLine.Outcome.MinutesValue != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetMinutesValue(brainLogicLine.Outcome.MinutesValue);
					}
					if (brainLogicLine.Outcome.AngleOffset != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetAngleOffset(brainLogicLine.Outcome.AngleOffset);
					}
					if (brainLogicLine.Outcome.SpecialLot != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSpecialLot(brainLogicLine.Outcome.SpecialLot);
					}
					if (brainLogicLine.Outcome.ScrollingEnvironmentSquence != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetScrollingEnvironmentSquence(brainLogicLine.Outcome.ScrollingEnvironmentSquence);
					}
					if (brainLogicLine.Outcome.AchievementToTrigger != null)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetAchievementToTrigger(brainLogicLine.Outcome.AchievementToTrigger);
					}
					if (brainLogicLine.Outcome.Name != null)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetName(brainLogicLine.Outcome.Name);
					}
					if (brainLogicLine.Outcome.NormalizedPosition != 0f)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetNormalizedPosition(brainLogicLine.Outcome.NormalizedPosition);
					}
					if (brainLogicLine.Outcome.Storyboard != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetStoryboard(brainLogicLine.Outcome.Storyboard);
					}
					if (brainLogicLine.Outcome.OutfitType != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetOutfitType(brainLogicLine.Outcome.OutfitType);
					}
					if (brainLogicLine.Outcome.SpecificOutfit != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetSpecificOutfit(brainLogicLine.Outcome.SpecificOutfit);
					}
					if (brainLogicLine.Outcome.LimitedCharacterCreatorAccess != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetLimitedCharacterCreatorAccess(brainLogicLine.Outcome.LimitedCharacterCreatorAccess);
					}
					if (brainLogicLine.Outcome.Value != 0)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetValue(brainLogicLine.Outcome.Value);
					}
					if (brainLogicLine.Outcome.CalendarEvent != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCalendarEvent(brainLogicLine.Outcome.CalendarEvent);
					}
					if (brainLogicLine.Outcome.Goal != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetGoal(brainLogicLine.Outcome.Goal);
					}
					if (brainLogicLine.Outcome.Letter != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetLetter(brainLogicLine.Outcome.Letter);
					}
					if (brainLogicLine.Outcome.Aura != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetAura(brainLogicLine.Outcome.Aura);
					}
					if (brainLogicLine.Outcome.AlsoUpdateInteraction)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetAlsoUpdateInteraction(brainLogicLine.Outcome.AlsoUpdateInteraction);
					}
					if (brainLogicLine.Outcome.ItemPlacementSlotsTypeGUID != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetItemPlacementSlotsTypeGUID(brainLogicLine.Outcome.ItemPlacementSlotsTypeGUID);
					}
					if (brainLogicLine.Outcome.PlaceItemOnTargetedItemPlacementSlot)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetPlaceItemOnTargetedItemPlacementSlot(brainLogicLine.Outcome.PlaceItemOnTargetedItemPlacementSlot);
					}
					if (brainLogicLine.Outcome.PageToOpen != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetPageToOpen(brainLogicLine.Outcome.PageToOpen);
					}
					if (brainLogicLine.Outcome.AudioContainer != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetAudioContainer(brainLogicLine.Outcome.AudioContainer);
					}
					if (brainLogicLine.Outcome.TownAutonomyRule != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetTownAutonomyRule(brainLogicLine.Outcome.TownAutonomyRule);
					}
					if (brainLogicLine.Outcome.NotificationOnUserSelectedCharacter != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetNotificationOnUserSelectedCharacter(brainLogicLine.Outcome.NotificationOnUserSelectedCharacter);
					}
					if (brainLogicLine.Outcome.DropOnFloor)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetDropOnFloor(brainLogicLine.Outcome.DropOnFloor);
					}
					if (brainLogicLine.Outcome.FastTravelMethod != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetFastTravelMethod(brainLogicLine.Outcome.FastTravelMethod);
					}
					if (brainLogicLine.Outcome.LotTypeToZoom != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetLotTypeToZoom(brainLogicLine.Outcome.LotTypeToZoom);
					}
					if (brainLogicLine.Outcome.CompanyLotToZoom != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCompanyLotToZoom(brainLogicLine.Outcome.CompanyLotToZoom);
					}
					if (brainLogicLine.Outcome.LotGUIDToZoom != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetLotGUIDToZoom(brainLogicLine.Outcome.LotGUIDToZoom);
					}
					if (brainLogicLine.Outcome.CameraShakeProfile != 0L)
					{
						Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).Outcome.SetCameraShakeProfile(brainLogicLine.Outcome.CameraShakeProfile);
					}
				}
				if (brainLogicLine.SeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).SetSeedType(brainLogicLine.SeedType);
				}
				if (brainLogicLine.PickAmount != 0)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).SetPickAmount(brainLogicLine.PickAmount);
				}
				if (brainLogicLine.Indentation != 0)
				{
					Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).Logic_GetArrayElement(j, gUID2).SetIndentation(brainLogicLine.Indentation);
				}
			}
		}
		if (item.PrintSteps)
		{
			Settings.BrainLogicSetterAPI.BrainTriggersAndLogics_GetArrayElement(num, newGUID).SetPrintSteps(item.PrintSteps);
		}
	}
}
