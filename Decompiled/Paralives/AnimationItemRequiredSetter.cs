using Setting;
using UnityEngine;

public class AnimationItemRequiredSetter : SetterAdHoc
{
	public AnimationItemRequiredSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetTimeRequiredStart(float timeRequiredStart)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeRequiredStart", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timeRequiredStart);
	}

	public void SetTimeRequiredEnd(float timeRequiredEnd)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeRequiredEnd", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timeRequiredEnd);
	}

	public void SetBodyLocatorGUID(ulong bodyLocatorGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BodyLocatorGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(bodyLocatorGUID);
	}

	public void SetScaleItemToFitCharacterHeight(bool scaleItemToFitCharacterHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScaleItemToFitCharacterHeight", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(scaleItemToFitCharacterHeight);
	}

	public void SetCatalogueSource(AnimationItemCatalogueSource catalogueSource)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueSource", typeof(AnimationItemCatalogueSource), -1, 0uL));
		Setter.SetFieldValue(catalogueSource);
	}

	public void SetItemCatalogueGUID(ulong itemCatalogueGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemCatalogueGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemCatalogueGUID);
	}

	public void SetTakeSwatchFromUsedItem(bool takeSwatchFromUsedItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TakeSwatchFromUsedItem", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(takeSwatchFromUsedItem);
	}

	public void SetSkinToInjectItem(ulong skinToInjectItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinToInjectItem", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinToInjectItem);
	}

	public void SetOffsetTowardCharacterRotation(Vector3 offsetTowardCharacterRotation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OffsetTowardCharacterRotation", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(offsetTowardCharacterRotation);
	}

	public void SetAngleOffset(Vector3 angleOffset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AngleOffset", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(angleOffset);
	}
}
