using System.Collections.Generic;
using Setting;

public class CharacterCreatorTagsSetter : SetterBase
{
	public CharacterCreatorTagsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<CharacterCreatorTags>();
		Type = typeof(CharacterCreatorTags);
	}

	public CharacterCreatorTagSetter Tags_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(CharacterCreatorTag[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(CharacterCreatorTag), index, guid));
		return new CharacterCreatorTagSetter
		{
			Setter = this
		};
	}

	public void Tags_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(CharacterCreatorTag[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void Tags_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(CharacterCreatorTag[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ZoomRangeSetter AllZoomRanges_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllZoomRanges", typeof(ZoomRange[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllZoomRanges", typeof(ZoomRange), index, guid));
		return new ZoomRangeSetter
		{
			Setter = this
		};
	}

	public void AllZoomRanges_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllZoomRanges", typeof(ZoomRange[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllZoomRanges_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllZoomRanges", typeof(ZoomRange[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter CharacterCreatorMainTags_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterCreatorMainTags", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterCreatorMainTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void CharacterCreatorMainTags_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterCreatorMainTags", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void CharacterCreatorMainTags_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterCreatorMainTags", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetCharacterCreatorClothingTag(ulong characterCreatorClothingTag)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterCreatorClothingTag", typeof(ulong), -1, 0uL));
		SetFieldValue(characterCreatorClothingTag);
	}

	public void SetCharacterCreatorIdentityTag(ulong characterCreatorIdentityTag)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterCreatorIdentityTag", typeof(ulong), -1, 0uL));
		SetFieldValue(characterCreatorIdentityTag);
	}

	public void SetMaxRecursiveLevelForUnequipAll(int maxRecursiveLevelForUnequipAll)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MaxRecursiveLevelForUnequipAll", typeof(int), -1, 0uL));
		SetFieldValue(maxRecursiveLevelForUnequipAll);
	}

	public void SetMaxRecursiveLevelForTemporaryHide(int maxRecursiveLevelForTemporaryHide)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MaxRecursiveLevelForTemporaryHide", typeof(int), -1, 0uL));
		SetFieldValue(maxRecursiveLevelForTemporaryHide);
	}

	public void SetDefaultAudioEquipmentCategory(AudioEquipmentCategory defaultAudioEquipmentCategory)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultAudioEquipmentCategory", typeof(AudioEquipmentCategory), -1, 0uL));
		SetFieldValue(defaultAudioEquipmentCategory);
	}

	public CharacterCreatorTagsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
