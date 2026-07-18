using System.Collections.Generic;
using Setting;

public class SkinsSetter : SetterBase
{
	public SkinsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Skins>();
		Type = typeof(Skins);
	}

	public SkinSetter AllSkins_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSkins", typeof(Skin[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSkins", typeof(Skin), index, guid));
		return new SkinSetter
		{
			Setter = this
		};
	}

	public void AllSkins_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSkins", typeof(Skin[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllSkins_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSkins", typeof(Skin[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public IntAndGuidSetter LevelDifferences_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LevelDifferences", typeof(IntAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("LevelDifferences", typeof(IntAndGuid), index, guid));
		return new IntAndGuidSetter
		{
			Setter = this
		};
	}

	public void LevelDifferences_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LevelDifferences", typeof(IntAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void LevelDifferences_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LevelDifferences", typeof(IntAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ColorAndGuidSetter LevelColors_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LevelColors", typeof(ColorAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("LevelColors", typeof(ColorAndGuid), index, guid));
		return new ColorAndGuidSetter
		{
			Setter = this
		};
	}

	public void LevelColors_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LevelColors", typeof(ColorAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void LevelColors_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LevelColors", typeof(ColorAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public SkinsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
