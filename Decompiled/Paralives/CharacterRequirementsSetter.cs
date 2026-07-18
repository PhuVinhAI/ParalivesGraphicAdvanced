using System.Collections.Generic;
using Setting;

public class CharacterRequirementsSetter : SetterBase
{
	public CharacterRequirementsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<CharacterRequirements>();
		Type = typeof(CharacterRequirements);
	}

	public CharacterRequirementSetter AllCharacterRequirements_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCharacterRequirements", typeof(CharacterRequirement[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCharacterRequirements", typeof(CharacterRequirement), index, guid));
		return new CharacterRequirementSetter
		{
			Setter = this
		};
	}

	public void AllCharacterRequirements_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCharacterRequirements", typeof(CharacterRequirement[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllCharacterRequirements_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCharacterRequirements", typeof(CharacterRequirement[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public CharacterRequirementsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
