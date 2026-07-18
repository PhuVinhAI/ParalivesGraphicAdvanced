public class ItemTagFadingSettingsSetter : SetterAdHoc
{
	public ItemTagFadingSettingsSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetTagGUID(ulong tagGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TagGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(tagGUID);
	}

	public void SetCanOnlyFadeIfFacingItem(bool canOnlyFadeIfFacingItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanOnlyFadeIfFacingItem", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canOnlyFadeIfFacingItem);
	}

	public void SetOverrideFadeDistance(bool overrideFadeDistance)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideFadeDistance", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideFadeDistance);
	}

	public void SetFadeDistance(float fadeDistance)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FadeDistance", typeof(float), -1, 0uL));
		Setter.SetFieldValue(fadeDistance);
	}
}
