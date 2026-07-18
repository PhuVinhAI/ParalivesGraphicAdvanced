using System.Collections.Generic;
using Setting;

public class AnimationsSetter : SetterBase
{
	public AnimationsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Animations>();
		Type = typeof(Animations);
	}

	public AnimationUnitSetter AllAnimations_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllAnimations", typeof(AnimationUnit[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllAnimations", typeof(AnimationUnit), index, guid));
		return new AnimationUnitSetter
		{
			Setter = this
		};
	}

	public void AllAnimations_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllAnimations", typeof(AnimationUnit[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllAnimations_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllAnimations", typeof(AnimationUnit[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetDrawLocatorRange(bool drawLocatorRange)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DrawLocatorRange", typeof(bool), -1, 0uL));
		SetFieldValue(drawLocatorRange);
	}

	public AnimationsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
