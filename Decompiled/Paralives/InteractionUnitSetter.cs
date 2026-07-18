using System;
using Setting;

public class InteractionUnitSetter : SetterAdHoc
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

	public InteractionUnitSetter Reset()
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

	public void SetDisplayNameIsSkinnable(bool displayNameIsSkinnable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayNameIsSkinnable", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(displayNameIsSkinnable);
	}

	public void SetCharacterRequirement(ulong characterRequirement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterRequirement", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterRequirement);
	}

	public void SetSkinTagGUID(ulong skinTagGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinTagGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinTagGUID);
	}

	public void SetInteractionMenuIcon(ulong interactionMenuIcon)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionMenuIcon", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(interactionMenuIcon);
	}

	public void SetInteractionQueueIcon(ulong interactionQueueIcon)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionQueueIcon", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(interactionQueueIcon);
	}

	public void SetActionGUID(ulong actionGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(actionGUID);
	}

	public void SetInteractionIsSkinned(bool interactionIsSkinned)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionIsSkinned", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(interactionIsSkinned);
	}

	public void SetSkinnedInteractionType(SkinnedInteractionTypes skinnedInteractionType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinnedInteractionType", typeof(SkinnedInteractionTypes), -1, 0uL));
		Setter.SetFieldValue(skinnedInteractionType);
	}

	public void SetItemSkinGUID(ulong itemSkinGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSkinGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemSkinGUID);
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

	public void SetInteractionUsesItemFromInventory(bool interactionUsesItemFromInventory)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionUsesItemFromInventory", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(interactionUsesItemFromInventory);
	}

	public void SetForceInteractionDoneSolo(bool forceInteractionDoneSolo)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ForceInteractionDoneSolo", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(forceInteractionDoneSolo);
	}

	public void SetInjectToAllEvenIfTargetted(bool injectToAllEvenIfTargetted)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InjectToAllEvenIfTargetted", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(injectToAllEvenIfTargetted);
	}

	public void SetIsInstant(bool isInstant)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsInstant", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isInstant);
	}

	public void SetInstantIsDoneByOnlyOneCharacter(bool instantIsDoneByOnlyOneCharacter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InstantIsDoneByOnlyOneCharacter", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(instantIsDoneByOnlyOneCharacter);
	}

	public void SetOutfitType(ulong outfitType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitType", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(outfitType);
	}

	public UlongAndGuidSetter GlobalUsabilityRulesToIgnore_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalUsabilityRulesToIgnore", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalUsabilityRulesToIgnore", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void GlobalUsabilityRulesToIgnore_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalUsabilityRulesToIgnore", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void GlobalUsabilityRulesToIgnore_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalUsabilityRulesToIgnore", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public InteractionUsabilityRuleSetter InteractionUsabilityRules_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionUsabilityRules", typeof(InteractionUsabilityRule[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionUsabilityRules", typeof(InteractionUsabilityRule), index, guid));
		return new InteractionUsabilityRuleSetter
		{
			Setter = Setter
		};
	}

	public void InteractionUsabilityRules_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionUsabilityRules", typeof(InteractionUsabilityRule[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void InteractionUsabilityRules_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionUsabilityRules", typeof(InteractionUsabilityRule[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCanPerformIfNeedsAreCritical(bool canPerformIfNeedsAreCritical)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanPerformIfNeedsAreCritical", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canPerformIfNeedsAreCritical);
	}

	public void SetSocialGroupRule(ulong socialGroupRule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SocialGroupRule", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(socialGroupRule);
	}

	public void SetStartingRequirementChecks(RequirementChecks startingRequirementChecks)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartingRequirementChecks", typeof(RequirementChecks), -1, 0uL));
		Setter.SetFieldValue(startingRequirementChecks);
	}

	public void SetRunningRequirementChecks(RequirementChecks runningRequirementChecks)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RunningRequirementChecks", typeof(RequirementChecks), -1, 0uL));
		Setter.SetFieldValue(runningRequirementChecks);
	}

	public void SetOverrideHangoutInteraction(bool overrideHangoutInteraction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideHangoutInteraction", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideHangoutInteraction);
	}

	public void SetHangoutInteraction(ulong hangoutInteraction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HangoutInteraction", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(hangoutInteraction);
	}

	public void SetOnlyOverrideWithTwoCharactersInGroup(bool onlyOverrideWithTwoCharactersInGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnlyOverrideWithTwoCharactersInGroup", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(onlyOverrideWithTwoCharactersInGroup);
	}

	public void SetIsPlayerCancellable(bool isPlayerCancellable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsPlayerCancellable", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isPlayerCancellable);
	}

	public void SetIsCancellableByForcedAutonomy(bool isCancellableByForcedAutonomy)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsCancellableByForcedAutonomy", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isCancellableByForcedAutonomy);
	}

	public void SetErrorNotCancellable(ulong errorNotCancellable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ErrorNotCancellable", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(errorNotCancellable);
	}

	public void SetCancelledByPendingInteractions(bool cancelledByPendingInteractions)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CancelledByPendingInteractions", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(cancelledByPendingInteractions);
	}

	public UlongAndGuidSetter PendingInteractionsThatCanCancel_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PendingInteractionsThatCanCancel", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PendingInteractionsThatCanCancel", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void PendingInteractionsThatCanCancel_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PendingInteractionsThatCanCancel", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void PendingInteractionsThatCanCancel_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PendingInteractionsThatCanCancel", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetOtherCharacterRequirement(ulong otherCharacterRequirement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherCharacterRequirement", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(otherCharacterRequirement);
	}
}
