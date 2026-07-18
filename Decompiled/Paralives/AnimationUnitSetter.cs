using System;
using Setting;

public class AnimationUnitSetter : SetterAdHoc
{
	public AnimationEffectPlaySpeedSetter PlaySpeed
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PlaySpeed", typeof(AnimationEffectPlaySpeed), -1, 0uL));
			return new AnimationEffectPlaySpeedSetter
			{
				Setter = Setter
			};
		}
	}

	public CensoredEffectRectangleSetter CensoredRectangleOverlay
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CensoredRectangleOverlay", typeof(CensoredEffectRectangle), -1, 0uL));
			return new CensoredEffectRectangleSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter ActionPlayOnSelectedCharacter
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionPlayOnSelectedCharacter", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter ActionPlayOnHouseholdCharacters
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionPlayOnHouseholdCharacters", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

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

	public AnimationUnitSetter Reset()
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

	public void SetCharacterModel(ulong characterModel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterModel", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterModel);
	}

	public void SetType(AnimationUnitType type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(AnimationUnitType), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public void SetDistanceFromTarget(float distanceFromTarget)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DistanceFromTarget", typeof(float), -1, 0uL));
		Setter.SetFieldValue(distanceFromTarget);
	}

	public void SetAnimationAsset(ulong animationAsset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationAsset", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(animationAsset);
	}

	public AnimationUnitSetter Container_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Container", typeof(AnimationUnit[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Container", typeof(AnimationUnit), index, guid));
		return new AnimationUnitSetter
		{
			Setter = Setter
		};
	}

	public void Container_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Container", typeof(AnimationUnit[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Container_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Container", typeof(AnimationUnit[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCondition(AnimationConditionTypes condition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Condition", typeof(AnimationConditionTypes), -1, 0uL));
		Setter.SetFieldValue(condition);
	}

	public FloatAndGuidSetter ConditionValues_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConditionValues", typeof(FloatAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConditionValues", typeof(FloatAndGuid), index, guid));
		return new FloatAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ConditionValues_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConditionValues", typeof(FloatAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ConditionValues_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConditionValues", typeof(FloatAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetConsiderEquipmentHeightOffset(bool considerEquipmentHeightOffset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConsiderEquipmentHeightOffset", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(considerEquipmentHeightOffset);
	}

	public ContextRequirementSetter ContextRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void ContextRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ContextRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetSkinTag(ulong skinTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinTag);
	}

	public UlongAndGuidSetter AnimationSkinTags_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationSkinTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationSkinTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void AnimationSkinTags_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationSkinTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void AnimationSkinTags_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationSkinTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter Tags_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void Tags_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Tags_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetLoopType(AnimationLoopType loopType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LoopType", typeof(AnimationLoopType), -1, 0uL));
		Setter.SetFieldValue(loopType);
	}

	public void SetLoopCount(int loopCount)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LoopCount", typeof(int), -1, 0uL));
		Setter.SetFieldValue(loopCount);
	}

	public void SetMinLoopCount(int minLoopCount)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinLoopCount", typeof(int), -1, 0uL));
		Setter.SetFieldValue(minLoopCount);
	}

	public void SetMaxLoopCount(int maxLoopCount)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxLoopCount", typeof(int), -1, 0uL));
		Setter.SetFieldValue(maxLoopCount);
	}

	public void SetLayer(AnimancerLayer layer)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Layer", typeof(AnimancerLayer), -1, 0uL));
		Setter.SetFieldValue(layer);
	}

	public void SetAnimationMaskingGroup(ulong animationMaskingGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationMaskingGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(animationMaskingGroup);
	}

	public void SetLookAtTarget(LookAtTarget lookAtTarget)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LookAtTarget", typeof(LookAtTarget), -1, 0uL));
		Setter.SetFieldValue(lookAtTarget);
	}

	public void SetUseDefaultItemLocatorForLookAt(bool useDefaultItemLocatorForLookAt)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UseDefaultItemLocatorForLookAt", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(useDefaultItemLocatorForLookAt);
	}

	public void SetItemLocator(ulong itemLocator)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemLocator", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemLocator);
	}

	public void SetUseDefaultBodyLocatorForLookAt(bool useDefaultBodyLocatorForLookAt)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UseDefaultBodyLocatorForLookAt", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(useDefaultBodyLocatorForLookAt);
	}

	public void SetBodyLocator(ulong bodyLocator)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BodyLocator", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(bodyLocator);
	}

	public void SetCanLookAtPasserBy(bool canLookAtPasserBy)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanLookAtPasserBy", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canLookAtPasserBy);
	}

	public void SetEffects(AnimationEffects effects)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Effects", typeof(AnimationEffects), -1, 0uL));
		Setter.SetFieldValue(effects);
	}

	public AnimationRiggingConstraintsSetter RiggingConstraints_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RiggingConstraints", typeof(AnimationRiggingConstraints[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RiggingConstraints", typeof(AnimationRiggingConstraints), index, guid));
		return new AnimationRiggingConstraintsSetter
		{
			Setter = Setter
		};
	}

	public void RiggingConstraints_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RiggingConstraints", typeof(AnimationRiggingConstraints[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RiggingConstraints_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RiggingConstraints", typeof(AnimationRiggingConstraints[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter RiggingConstraintsWithWeights_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RiggingConstraintsWithWeights", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RiggingConstraintsWithWeights", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void RiggingConstraintsWithWeights_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RiggingConstraintsWithWeights", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RiggingConstraintsWithWeights_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RiggingConstraintsWithWeights", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetUseLocatorOfPreviousInteraction(bool useLocatorOfPreviousInteraction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UseLocatorOfPreviousInteraction", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(useLocatorOfPreviousInteraction);
	}

	public AnimationEffectAudioTriggerSetter AudioTriggers_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioTriggers", typeof(AnimationEffectAudioTrigger[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioTriggers", typeof(AnimationEffectAudioTrigger), index, guid));
		return new AnimationEffectAudioTriggerSetter
		{
			Setter = Setter
		};
	}

	public void AudioTriggers_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioTriggers", typeof(AnimationEffectAudioTrigger[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void AudioTriggers_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioTriggers", typeof(AnimationEffectAudioTrigger[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetFadeInDuration(float fadeInDuration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FadeInDuration", typeof(float), -1, 0uL));
		Setter.SetFieldValue(fadeInDuration);
	}

	public void SetReferenceHeight(float referenceHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ReferenceHeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(referenceHeight);
	}

	public void SetReferenceTranslationSpeed(float referenceTranslationSpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ReferenceTranslationSpeed", typeof(float), -1, 0uL));
		Setter.SetFieldValue(referenceTranslationSpeed);
	}

	public void SetTranslationSpeed(float translationSpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TranslationSpeed", typeof(float), -1, 0uL));
		Setter.SetFieldValue(translationSpeed);
	}

	public void SetAnimationLocomotion(ulong animationLocomotion)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationLocomotion", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(animationLocomotion);
	}

	public void SetConsiderEquipmentHeight(bool considerEquipmentHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConsiderEquipmentHeight", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(considerEquipmentHeight);
	}

	public AnimationOutcomeSetter Outcomes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(AnimationOutcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(AnimationOutcome), index, guid));
		return new AnimationOutcomeSetter
		{
			Setter = Setter
		};
	}

	public void Outcomes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(AnimationOutcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Outcomes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(AnimationOutcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public AnimationItemRequiredSetter ItemsRequired_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemsRequired", typeof(AnimationItemRequired[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemsRequired", typeof(AnimationItemRequired), index, guid));
		return new AnimationItemRequiredSetter
		{
			Setter = Setter
		};
	}

	public void ItemsRequired_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemsRequired", typeof(AnimationItemRequired[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ItemsRequired_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemsRequired", typeof(AnimationItemRequired[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
