using System.Collections.Generic;
using Setting;

public class CharacterOutfitsSetter : SetterBase
{
	public CharacterOutfitsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<CharacterOutfits>();
		Type = typeof(CharacterOutfits);
	}

	public OutfitTypeSetter OutfitTypes_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitTypes", typeof(OutfitType[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitTypes", typeof(OutfitType), index, guid));
		return new OutfitTypeSetter
		{
			Setter = this
		};
	}

	public void OutfitTypes_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitTypes", typeof(OutfitType[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void OutfitTypes_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitTypes", typeof(OutfitType[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public OutfitLifeStageSetter OutfitLifeStages_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitLifeStages", typeof(OutfitLifeStage[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitLifeStages", typeof(OutfitLifeStage), index, guid));
		return new OutfitLifeStageSetter
		{
			Setter = this
		};
	}

	public void OutfitLifeStages_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitLifeStages", typeof(OutfitLifeStage[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void OutfitLifeStages_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitLifeStages", typeof(OutfitLifeStage[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetDefaultOutfitType(ulong defaultOutfitType)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultOutfitType", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultOutfitType);
	}

	public void SetAllOutfitsIcon(ulong allOutfitsIcon)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllOutfitsIcon", typeof(ulong), -1, 0uL));
		SetFieldValue(allOutfitsIcon);
	}

	public PremadeOutfitReferenceSetter PoolOfRandomOutfits_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("PoolOfRandomOutfits", typeof(PremadeOutfitReference[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("PoolOfRandomOutfits", typeof(PremadeOutfitReference), index, guid));
		return new PremadeOutfitReferenceSetter
		{
			Setter = this
		};
	}

	public void PoolOfRandomOutfits_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("PoolOfRandomOutfits", typeof(PremadeOutfitReference[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void PoolOfRandomOutfits_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("PoolOfRandomOutfits", typeof(PremadeOutfitReference[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetThumbnailPositionForAdultModelOutfit(ulong thumbnailPositionForAdultModelOutfit)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ThumbnailPositionForAdultModelOutfit", typeof(ulong), -1, 0uL));
		SetFieldValue(thumbnailPositionForAdultModelOutfit);
	}

	public void SetThumbnailPositionForToddlerModelOutfit(ulong thumbnailPositionForToddlerModelOutfit)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ThumbnailPositionForToddlerModelOutfit", typeof(ulong), -1, 0uL));
		SetFieldValue(thumbnailPositionForToddlerModelOutfit);
	}

	public CharacterOutfitsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
