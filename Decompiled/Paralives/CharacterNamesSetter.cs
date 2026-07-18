using System.Collections.Generic;
using Setting;

public class CharacterNamesSetter : SetterBase
{
	public CharacterNamesSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<CharacterNames>();
		Type = typeof(CharacterNames);
	}

	public CharacterNameSetter AllNames_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNames", typeof(CharacterName[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNames", typeof(CharacterName), index, guid));
		return new CharacterNameSetter
		{
			Setter = this
		};
	}

	public void AllNames_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNames", typeof(CharacterName[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllNames_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNames", typeof(CharacterName[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public CharacterNamesSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
