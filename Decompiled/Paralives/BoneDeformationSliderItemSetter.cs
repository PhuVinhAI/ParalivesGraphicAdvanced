using Setting;
using Unity.Mathematics;

public class BoneDeformationSliderItemSetter : SetterAdHoc
{
	public BoneDeformationSliderItemSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetBoneName(string boneName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(boneName);
	}

	public void SetTransformType(BoneSliderItemType transformType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TransformType", typeof(BoneSliderItemType), -1, 0uL));
		Setter.SetFieldValue(transformType);
	}

	public void SetOffset(float3 offset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Offset", typeof(float3), -1, 0uL));
		Setter.SetFieldValue(offset);
	}

	public void SetDeformationMultiplier(float deformationMultiplier)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DeformationMultiplier", typeof(float), -1, 0uL));
		Setter.SetFieldValue(deformationMultiplier);
	}

	public void SetInvert(bool invert)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Invert", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(invert);
	}

	public void SetStartRatio(float startRatio)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartRatio", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startRatio);
	}

	public void SetEndRatio(float endRatio)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndRatio", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endRatio);
	}

	public void SetAdditiveToAnimation(bool additiveToAnimation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AdditiveToAnimation", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(additiveToAnimation);
	}
}
