using UnityEngine;

public class StoryboardCharacterSetter : SetterAdHoc
{
	public StoryboardCharacterSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetCharacter(ulong character)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Character", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(character);
	}

	public void SetCharacterPosition(Vector3 characterPosition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterPosition", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(characterPosition);
	}

	public void SetCharacterRotation(Quaternion characterRotation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterRotation", typeof(Quaternion), -1, 0uL));
		Setter.SetFieldValue(characterRotation);
	}
}
