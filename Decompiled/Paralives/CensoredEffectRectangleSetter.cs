public class CensoredEffectRectangleSetter : SetterAdHoc
{
	public CensoredEffectRectangleSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public UlongAndGuidSetter BoneGroups_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneGroups", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneGroups", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void BoneGroups_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneGroups", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void BoneGroups_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneGroups", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetUseDefaultCensoredRendering(bool useDefaultCensoredRendering)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UseDefaultCensoredRendering", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(useDefaultCensoredRendering);
	}

	public void SetRenderingEffect(ulong renderingEffect)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RenderingEffect", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(renderingEffect);
	}
}
