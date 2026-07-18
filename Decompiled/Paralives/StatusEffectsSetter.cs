using System.Collections.Generic;
using Setting;

public class StatusEffectsSetter : SetterBase
{
	public StatusEffectsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<StatusEffects>();
		Type = typeof(StatusEffects);
	}

	public StatusEffectSetter AllStatusEffects_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStatusEffects", typeof(StatusEffect[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStatusEffects", typeof(StatusEffect), index, guid));
		return new StatusEffectSetter
		{
			Setter = this
		};
	}

	public void AllStatusEffects_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStatusEffects", typeof(StatusEffect[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllStatusEffects_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStatusEffects", typeof(StatusEffect[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetStatusEffectNeededForEmotionBar(StatusEffectEffectTypes statusEffectNeededForEmotionBar)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("StatusEffectNeededForEmotionBar", typeof(StatusEffectEffectTypes), -1, 0uL));
		SetFieldValue(statusEffectNeededForEmotionBar);
	}

	public void SetTogetherCardIntervalMultiplier(float togetherCardIntervalMultiplier)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TogetherCardIntervalMultiplier", typeof(float), -1, 0uL));
		SetFieldValue(togetherCardIntervalMultiplier);
	}

	public StatusEffectsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
