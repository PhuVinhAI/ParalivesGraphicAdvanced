using System.Collections.Generic;
using Setting;

public class DeformationSlidersSetter : SetterBase
{
	public DeformationSlidersSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<DeformationSliders>();
		Type = typeof(DeformationSliders);
	}

	public DeformationSliderSetter Sliders_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Sliders", typeof(DeformationSlider[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("Sliders", typeof(DeformationSlider), index, guid));
		return new DeformationSliderSetter
		{
			Setter = this
		};
	}

	public void Sliders_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Sliders", typeof(DeformationSlider[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void Sliders_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Sliders", typeof(DeformationSlider[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetMinConsideredDeformationMagnitude(float minConsideredDeformationMagnitude)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MinConsideredDeformationMagnitude", typeof(float), -1, 0uL));
		SetFieldValue(minConsideredDeformationMagnitude);
	}

	public void SetMaxImportUVDifferenceMagnitude(float maxImportUVDifferenceMagnitude)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MaxImportUVDifferenceMagnitude", typeof(float), -1, 0uL));
		SetFieldValue(maxImportUVDifferenceMagnitude);
	}

	public void SetDeformationTexturePadding(int deformationTexturePadding)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DeformationTexturePadding", typeof(int), -1, 0uL));
		SetFieldValue(deformationTexturePadding);
	}

	public void SetCacheBoneDeformationTransformationsForEachCharacter(bool cacheBoneDeformationTransformationsForEachCharacter)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CacheBoneDeformationTransformationsForEachCharacter", typeof(bool), -1, 0uL));
		SetFieldValue(cacheBoneDeformationTransformationsForEachCharacter);
	}

	public DeformationRangeLimiterSetter DeformationRangeLimiters_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DeformationRangeLimiters", typeof(DeformationRangeLimiter[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("DeformationRangeLimiters", typeof(DeformationRangeLimiter), index, guid));
		return new DeformationRangeLimiterSetter
		{
			Setter = this
		};
	}

	public void DeformationRangeLimiters_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DeformationRangeLimiters", typeof(DeformationRangeLimiter[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void DeformationRangeLimiters_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DeformationRangeLimiters", typeof(DeformationRangeLimiter[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public DeformationSlidersSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
