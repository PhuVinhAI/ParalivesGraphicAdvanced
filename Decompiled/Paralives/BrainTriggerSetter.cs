using Setting;

public class BrainTriggerSetter : SetterAdHoc
{
	public BrainTriggerSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetMemoryLogType(MemoryLogType memoryLogType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MemoryLogType", typeof(MemoryLogType), -1, 0uL));
		Setter.SetFieldValue(memoryLogType);
	}

	public void SetActionGUID(ulong actionGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(actionGUID);
	}

	public void SetItemStateGUID(ulong itemStateGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemStateGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemStateGUID);
	}

	public void SetItemStateComparaisonOperator(ComparaisonOperator itemStateComparaisonOperator)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemStateComparaisonOperator", typeof(ComparaisonOperator), -1, 0uL));
		Setter.SetFieldValue(itemStateComparaisonOperator);
	}

	public void SetItemStateComparaisonValue(float itemStateComparaisonValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemStateComparaisonValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(itemStateComparaisonValue);
	}

	public void SetItemSkinPropertyTag(ulong itemSkinPropertyTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSkinPropertyTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemSkinPropertyTag);
	}

	public void SetItemSkinPropertyTagMustBePresent(bool itemSkinPropertyTagMustBePresent)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSkinPropertyTagMustBePresent", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(itemSkinPropertyTagMustBePresent);
	}

	public void SetItemSkin(ulong itemSkin)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSkin", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemSkin);
	}

	public void SetEmotionGUID(ulong emotionGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EmotionGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(emotionGUID);
	}

	public void SetNeedGUID(ulong needGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NeedGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(needGUID);
	}

	public void SetSkillGUID(ulong skillGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkillGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skillGUID);
	}

	public void SetRelationshipLabelGUID(ulong relationshipLabelGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RelationshipLabelGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(relationshipLabelGUID);
	}

	public void SetStatusEffectGUID(ulong statusEffectGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StatusEffectGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(statusEffectGUID);
	}

	public void SetBrainLogicThatGaveStatusEffectGUID(ulong brainLogicThatGaveStatusEffectGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BrainLogicThatGaveStatusEffectGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(brainLogicThatGaveStatusEffectGUID);
	}

	public void SetOccupationGUID(ulong occupationGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OccupationGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(occupationGUID);
	}

	public void SetOccupationUnlockableGUID(ulong occupationUnlockableGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OccupationUnlockableGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(occupationUnlockableGUID);
	}

	public void SetLotTypeGUID(ulong lotTypeGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LotTypeGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(lotTypeGUID);
	}

	public void SetTogetherCardGUID(ulong togetherCardGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TogetherCardGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(togetherCardGUID);
	}

	public void SetPersonalityTraitGUID(ulong personalityTraitGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PersonalityTraitGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(personalityTraitGUID);
	}

	public void SetItemGUID(ulong itemGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemGUID);
	}

	public void SetEquipmentGUID(ulong equipmentGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(equipmentGUID);
	}

	public void SetAuraGUID(ulong auraGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AuraGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(auraGUID);
	}

	public void SetWantGUID(ulong wantGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WantGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(wantGUID);
	}

	public void SetLifeStageGUID(ulong lifeStageGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LifeStageGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(lifeStageGUID);
	}

	public void SetGoalGUID(ulong goalGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GoalGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(goalGUID);
	}

	public void SetMemoryLogActionTrigger(MemoryLogTriggerWithCancelAndComplete memoryLogActionTrigger)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MemoryLogActionTrigger", typeof(MemoryLogTriggerWithCancelAndComplete), -1, 0uL));
		Setter.SetFieldValue(memoryLogActionTrigger);
	}

	public void SetMemoryLogTrigger(MemoryLogTrigger memoryLogTrigger)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MemoryLogTrigger", typeof(MemoryLogTrigger), -1, 0uL));
		Setter.SetFieldValue(memoryLogTrigger);
	}

	public void SetMemoryLogValueTrigger(MemoryLogValueTrigger memoryLogValueTrigger)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MemoryLogValueTrigger", typeof(MemoryLogValueTrigger), -1, 0uL));
		Setter.SetFieldValue(memoryLogValueTrigger);
	}

	public void SetValue(float value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(float), -1, 0uL));
		Setter.SetFieldValue(value);
	}

	public void SetValueRangeStart(float valueRangeStart)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ValueRangeStart", typeof(float), -1, 0uL));
		Setter.SetFieldValue(valueRangeStart);
	}

	public void SetValueRangeEnd(float valueRangeEnd)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ValueRangeEnd", typeof(float), -1, 0uL));
		Setter.SetFieldValue(valueRangeEnd);
	}

	public void SetMemoryLogTimeTrigger(MemoryLogValueTrigger memoryLogTimeTrigger)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MemoryLogTimeTrigger", typeof(MemoryLogValueTrigger), -1, 0uL));
		Setter.SetFieldValue(memoryLogTimeTrigger);
	}

	public void SetTimeValue(float timeValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timeValue);
	}

	public void SetTimeValueRangeStart(float timeValueRangeStart)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeValueRangeStart", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timeValueRangeStart);
	}

	public void SetTimeValueRangeEnd(float timeValueRangeEnd)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeValueRangeEnd", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timeValueRangeEnd);
	}

	public void SetTimeInterval(float timeInterval)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeInterval", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timeInterval);
	}

	public void SetCheckInside(bool checkInside)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CheckInside", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(checkInside);
	}
}
