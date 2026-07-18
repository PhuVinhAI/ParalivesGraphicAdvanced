using Setting;

public class BodySliderSetter : SetterAdHoc
{
	public BodySliderSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetCharacterModelGUID(ulong characterModelGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterModelGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterModelGUID);
	}

	public void SetCursor(ulong cursor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Cursor", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(cursor);
	}

	public void SetZoomRange(ulong zoomRange)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ZoomRange", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(zoomRange);
	}

	public void SetIsCloseZoom(bool isCloseZoom)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsCloseZoom", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isCloseZoom);
	}

	public UlongAndGuidSetter XAxis_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("XAxis", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("XAxis", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void XAxis_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("XAxis", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void XAxis_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("XAxis", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter YAxis_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("YAxis", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("YAxis", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void YAxis_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("YAxis", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void YAxis_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("YAxis", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetIsXAxisInverted(bool isXAxisInverted)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsXAxisInverted", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isXAxisInverted);
	}

	public void SetIsYAxisInverted(bool isYAxisInverted)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsYAxisInverted", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isYAxisInverted);
	}

	public void SetParentSlider(ulong parentSlider)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ParentSlider", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(parentSlider);
	}

	public BoneAnchorSetter BoneAnchors_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneAnchors", typeof(BoneAnchor[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneAnchors", typeof(BoneAnchor), index, guid));
		return new BoneAnchorSetter
		{
			Setter = Setter
		};
	}

	public void BoneAnchors_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneAnchors", typeof(BoneAnchor[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void BoneAnchors_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneAnchors", typeof(BoneAnchor[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
