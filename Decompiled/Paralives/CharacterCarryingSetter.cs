using System.Collections.Generic;
using Setting;

public class CharacterCarryingSetter : SetterBase
{
	public CharacterCarryingSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<CharacterCarrying>();
		Type = typeof(CharacterCarrying);
	}

	public CharacterCarryingAnimationSetter CharacterCarryingAnimations_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterCarryingAnimations", typeof(CharacterCarrying.CharacterCarryingAnimation[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterCarryingAnimations", typeof(CharacterCarrying.CharacterCarryingAnimation), index, guid));
		return new CharacterCarryingAnimationSetter
		{
			Setter = this
		};
	}

	public void CharacterCarryingAnimations_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterCarryingAnimations", typeof(CharacterCarrying.CharacterCarryingAnimation[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void CharacterCarryingAnimations_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterCarryingAnimations", typeof(CharacterCarrying.CharacterCarryingAnimation[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetCarriedLocatorEasingDuration(float carriedLocatorEasingDuration)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CarriedLocatorEasingDuration", typeof(float), -1, 0uL));
		SetFieldValue(carriedLocatorEasingDuration);
	}

	public void SetCarriedLocatorDelayBeforeEasingDuration(float carriedLocatorDelayBeforeEasingDuration)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CarriedLocatorDelayBeforeEasingDuration", typeof(float), -1, 0uL));
		SetFieldValue(carriedLocatorDelayBeforeEasingDuration);
	}

	public CharacterCarryingSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
