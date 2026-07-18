using System;
using Setting;

public class ActionUnitSetter : SetterAdHoc
{
	public ActionSetter ActionDuplicate
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionDuplicate", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter DrawLinesOnNearestFree
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DrawLinesOnNearestFree", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter DrawLinesOnAllItemsMatching
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DrawLinesOnAllItemsMatching", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter DrawLinesOnAllSittingItemsMatching
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DrawLinesOnAllSittingItemsMatching", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionUnitSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetType(ActionUnitType type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(ActionUnitType), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public ActionUnitBackpackSetter Items_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(ActionUnitBackpack[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(ActionUnitBackpack), index, guid));
		return new ActionUnitBackpackSetter
		{
			Setter = Setter
		};
	}

	public void Items_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(ActionUnitBackpack[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Items_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(ActionUnitBackpack[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetSkinTag(ulong skinTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinTag);
	}

	public void SetItemStateSkinStepValue(ulong itemStateSkinStepValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemStateSkinStepValue", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemStateSkinStepValue);
	}

	public ContextRequirementSetter SwitchRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void SwitchRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SwitchRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetLoopType(AnimationLoopType loopType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LoopType", typeof(AnimationLoopType), -1, 0uL));
		Setter.SetFieldValue(loopType);
	}

	public void SetIsCancellable(bool isCancellable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsCancellable", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isCancellable);
	}

	public void SetAnimation(ulong animation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Animation", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(animation);
	}

	public void SetEnforcedPosture(ulong enforcedPosture)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EnforcedPosture", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(enforcedPosture);
	}

	public void SetSupportsMultitasking(bool supportsMultitasking)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SupportsMultitasking", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(supportsMultitasking);
	}

	public void SetAllowedPostureForMultitasking(ulong allowedPostureForMultitasking)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AllowedPostureForMultitasking", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(allowedPostureForMultitasking);
	}

	public void SetMainHandFullyOccupied(bool mainHandFullyOccupied)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MainHandFullyOccupied", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(mainHandFullyOccupied);
	}

	public void SetSecondHandFullyOccupied(bool secondHandFullyOccupied)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SecondHandFullyOccupied", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(secondHandFullyOccupied);
	}

	public void SetEndCondition(ActionEndCondition endCondition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndCondition", typeof(ActionEndCondition), -1, 0uL));
		Setter.SetFieldValue(endCondition);
	}

	public void SetEndConditionFixedDurationInMinutes(float endConditionFixedDurationInMinutes)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndConditionFixedDurationInMinutes", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endConditionFixedDurationInMinutes);
	}

	public void SetEndConditionRealtimeSeconds(float endConditionRealtimeSeconds)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndConditionRealtimeSeconds", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endConditionRealtimeSeconds);
	}

	public ContextRequirementSetter Requirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void Requirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Requirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetMinimumDurationInMinutes(float minimumDurationInMinutes)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinimumDurationInMinutes", typeof(float), -1, 0uL));
		Setter.SetFieldValue(minimumDurationInMinutes);
	}

	public void SetAudioContainerSkinTag(ulong audioContainerSkinTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioContainerSkinTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(audioContainerSkinTag);
	}

	public void SetHasConversation(bool hasConversation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasConversation", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasConversation);
	}

	public void SetCarryingCharacterItemType(CarryingCharacterItemType carryingCharacterItemType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CarryingCharacterItemType", typeof(CarryingCharacterItemType), -1, 0uL));
		Setter.SetFieldValue(carryingCharacterItemType);
	}

	public void SetOnCharacterBeingRestrictedToItem(bool onCharacterBeingRestrictedToItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnCharacterBeingRestrictedToItem", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(onCharacterBeingRestrictedToItem);
	}

	public void SetItemFinderRule(ulong itemFinderRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemFinderRule", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemFinderRule);
	}

	public void SetSittingItemFinderRule(ulong sittingItemFinderRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SittingItemFinderRule", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(sittingItemFinderRule);
	}

	public void SetSitOnConnectedSitting(bool sitOnConnectedSitting)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SitOnConnectedSitting", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(sitOnConnectedSitting);
	}

	public void SetRequiredSlotType(ulong requiredSlotType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequiredSlotType", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(requiredSlotType);
	}

	public void SetMinimumAvailableSlotsRequired(int minimumAvailableSlotsRequired)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinimumAvailableSlotsRequired", typeof(int), -1, 0uL));
		Setter.SetFieldValue(minimumAvailableSlotsRequired);
	}

	public void SetAllSlotsMustBeAvailable(bool allSlotsMustBeAvailable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AllSlotsMustBeAvailable", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(allSlotsMustBeAvailable);
	}

	public void SetOnItemFinderNotFound(OnItemFinderNotFound onItemFinderNotFound)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnItemFinderNotFound", typeof(OnItemFinderNotFound), -1, 0uL));
		Setter.SetFieldValue(onItemFinderNotFound);
	}

	public void SetOverrideActionWhenItemNotFound(ulong overrideActionWhenItemNotFound)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideActionWhenItemNotFound", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(overrideActionWhenItemNotFound);
	}

	public void SetIgnoreLocatorAndSlotRules(bool ignoreLocatorAndSlotRules)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoreLocatorAndSlotRules", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoreLocatorAndSlotRules);
	}

	public void SetItemLocatorToLocomotionTo(ulong itemLocatorToLocomotionTo)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemLocatorToLocomotionTo", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemLocatorToLocomotionTo);
	}

	public UlongAndGuidSetter ExtraItemLocatorToLocomotionTo_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraItemLocatorToLocomotionTo", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraItemLocatorToLocomotionTo", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ExtraItemLocatorToLocomotionTo_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraItemLocatorToLocomotionTo", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ExtraItemLocatorToLocomotionTo_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraItemLocatorToLocomotionTo", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetOverrideDistanceForPathFindingToItem(bool overrideDistanceForPathFindingToItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideDistanceForPathFindingToItem", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideDistanceForPathFindingToItem);
	}

	public void SetDistanceForPathfindingToItem(float distanceForPathfindingToItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DistanceForPathfindingToItem", typeof(float), -1, 0uL));
		Setter.SetFieldValue(distanceForPathfindingToItem);
	}

	public void SetCircleAngle(float circleAngle)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CircleAngle", typeof(float), -1, 0uL));
		Setter.SetFieldValue(circleAngle);
	}

	public void SetHasLocomotion(bool hasLocomotion)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasLocomotion", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasLocomotion);
	}

	public void SetOnLocomotionPathFailure(OnLocomotionPathFailure onLocomotionPathFailure)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnLocomotionPathFailure", typeof(OnLocomotionPathFailure), -1, 0uL));
		Setter.SetFieldValue(onLocomotionPathFailure);
	}

	public void SetCanUseOtherItemThenTheOneTargetted(bool canUseOtherItemThenTheOneTargetted)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanUseOtherItemThenTheOneTargetted", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canUseOtherItemThenTheOneTargetted);
	}

	public UlongAndGuidSetter TagsToIgnoreLocatorRaycast_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TagsToIgnoreLocatorRaycast", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TagsToIgnoreLocatorRaycast", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void TagsToIgnoreLocatorRaycast_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TagsToIgnoreLocatorRaycast", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void TagsToIgnoreLocatorRaycast_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TagsToIgnoreLocatorRaycast", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetItemLocatorToMoveTo(ulong itemLocatorToMoveTo)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemLocatorToMoveTo", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemLocatorToMoveTo);
	}

	public void SetItemLocatorToMoveToMoveSpeed(float itemLocatorToMoveToMoveSpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemLocatorToMoveToMoveSpeed", typeof(float), -1, 0uL));
		Setter.SetFieldValue(itemLocatorToMoveToMoveSpeed);
	}

	public void SetItemLocatorToMoveToUseUsedItem(bool itemLocatorToMoveToUseUsedItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemLocatorToMoveToUseUsedItem", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(itemLocatorToMoveToUseUsedItem);
	}

	public void SetItemLocatorToMoveToOffset(float itemLocatorToMoveToOffset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemLocatorToMoveToOffset", typeof(float), -1, 0uL));
		Setter.SetFieldValue(itemLocatorToMoveToOffset);
	}

	public OutcomeSetter Outcomes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void Outcomes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Outcomes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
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

	public void SetActionSuccess(ulong actionSuccess)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionSuccess", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(actionSuccess);
	}

	public void SetActionFailure(ulong actionFailure)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionFailure", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(actionFailure);
	}

	public void SetSocialActivityType(SocialActivityType socialActivityType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialActivityType", typeof(SocialActivityType), -1, 0uL));
		Setter.SetFieldValue(socialActivityType);
	}

	public void SetLeaveGroupIfCantFindTarget(bool leaveGroupIfCantFindTarget)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LeaveGroupIfCantFindTarget", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(leaveGroupIfCantFindTarget);
	}

	public void SetHasToUseTheSameItem(bool hasToUseTheSameItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasToUseTheSameItem", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasToUseTheSameItem);
	}

	public UlongAndGuidSetter SocialActivityItemFinderRule_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialActivityItemFinderRule", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialActivityItemFinderRule", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void SocialActivityItemFinderRule_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialActivityItemFinderRule", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SocialActivityItemFinderRule_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialActivityItemFinderRule", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetKeepSocialActivityWhenAlone(bool keepSocialActivityWhenAlone)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("KeepSocialActivityWhenAlone", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(keepSocialActivityWhenAlone);
	}

	public void SetSocialClusterType(SocialClusterType socialClusterType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialClusterType", typeof(SocialClusterType), -1, 0uL));
		Setter.SetFieldValue(socialClusterType);
	}

	public void SetSocialClusterRules(ulong socialClusterRules)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialClusterRules", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(socialClusterRules);
	}

	public void SetSocialClusterInPositionCondition(SocialClusterInPositionCondition socialClusterInPositionCondition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialClusterInPositionCondition", typeof(SocialClusterInPositionCondition), -1, 0uL));
		Setter.SetFieldValue(socialClusterInPositionCondition);
	}

	public void SetMinimumDistanceBetweenCharacters(float minimumDistanceBetweenCharacters)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinimumDistanceBetweenCharacters", typeof(float), -1, 0uL));
		Setter.SetFieldValue(minimumDistanceBetweenCharacters);
	}

	public void SetIgnoreSocialClusterRuleForGroupOf1(bool ignoreSocialClusterRuleForGroupOf1)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoreSocialClusterRuleForGroupOf1", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoreSocialClusterRuleForGroupOf1);
	}

	public void SetCancelSocialClusterIfAnyoneLeave(bool cancelSocialClusterIfAnyoneLeave)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CancelSocialClusterIfAnyoneLeave", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(cancelSocialClusterIfAnyoneLeave);
	}

	public void SetWaitForEveryoneToBeDone(bool waitForEveryoneToBeDone)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WaitForEveryoneToBeDone", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(waitForEveryoneToBeDone);
	}

	public void SetSocialTargetCharacterMovesAndTurn(bool socialTargetCharacterMovesAndTurn)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialTargetCharacterMovesAndTurn", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(socialTargetCharacterMovesAndTurn);
	}

	public void SetIgnoreTargetCharacterAsSocialTarget(bool ignoreTargetCharacterAsSocialTarget)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoreTargetCharacterAsSocialTarget", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoreTargetCharacterAsSocialTarget);
	}

	public void SetSocialGroupRuleUnit(ulong socialGroupRuleUnit)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialGroupRuleUnit", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(socialGroupRuleUnit);
	}

	public void SetLeaveGroupOnStart(bool leaveGroupOnStart)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LeaveGroupOnStart", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(leaveGroupOnStart);
	}
}
