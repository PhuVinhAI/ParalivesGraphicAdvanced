using Setting;

public class StatusEffectEffectSetter : SetterAdHoc
{
	public ContextRequirementSetter ContextVariable
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextVariable", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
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

	public StatusEffectEffectSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetEffectType(StatusEffectEffectTypes effectType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EffectType", typeof(StatusEffectEffectTypes), -1, 0uL));
		Setter.SetFieldValue(effectType);
	}

	public void SetSkillGUID(ulong skillGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkillGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skillGUID);
	}

	public void SetNeedGUID(ulong needGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NeedGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(needGUID);
	}

	public void SetEmotionGUID(ulong emotionGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EmotionGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(emotionGUID);
	}

	public void SetPersonalityTraitGUID(ulong personalityTraitGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PersonalityTraitGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(personalityTraitGUID);
	}

	public void SetStatusEffectGUID(ulong statusEffectGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StatusEffectGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(statusEffectGUID);
	}

	public void SetAura(ulong aura)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Aura", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(aura);
	}

	public void SetMaskingType(StatusEffectMaskingTypes maskingType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaskingType", typeof(StatusEffectMaskingTypes), -1, 0uL));
		Setter.SetFieldValue(maskingType);
	}

	public void SetBasedOnVariable(bool basedOnVariable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BasedOnVariable", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(basedOnVariable);
	}

	public void SetMultiplier(float multiplier)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Multiplier", typeof(float), -1, 0uL));
		Setter.SetFieldValue(multiplier);
	}

	public void SetValue(float value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(float), -1, 0uL));
		Setter.SetFieldValue(value);
	}

	public void SetBodySliderToChange(ulong bodySliderToChange)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BodySliderToChange", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(bodySliderToChange);
	}

	public void SetSliderRatioIncrementPerHour(float sliderRatioIncrementPerHour)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SliderRatioIncrementPerHour", typeof(float), -1, 0uL));
		Setter.SetFieldValue(sliderRatioIncrementPerHour);
	}

	public void SetStateToAdd(ulong stateToAdd)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StateToAdd", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(stateToAdd);
	}

	public UlongAndGuidSetter AffectedItems_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AffectedItems", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AffectedItems", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void AffectedItems_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AffectedItems", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void AffectedItems_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AffectedItems", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter TagsToHide_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TagsToHide", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TagsToHide", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void TagsToHide_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TagsToHide", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void TagsToHide_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TagsToHide", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
