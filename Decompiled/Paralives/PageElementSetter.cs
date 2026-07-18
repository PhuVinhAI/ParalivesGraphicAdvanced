using Setting;

public class PageElementSetter : SetterAdHoc
{
	public OutcomeSetter ButtonOutcome
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ButtonOutcome", typeof(Outcome), -1, 0uL));
			return new OutcomeSetter
			{
				Setter = Setter
			};
		}
	}

	public PageElementSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetType(PageElementType type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(PageElementType), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public void SetFontStyle(ulong fontStyle)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FontStyle", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(fontStyle);
	}

	public void SetImage(ulong image)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Image", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(image);
	}

	public void SetVideoReference(VideosRef videoReference)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VideoReference", typeof(VideosRef), -1, 0uL));
		Setter.SetFieldValue(videoReference);
	}

	public void SetHasTextLegend(bool hasTextLegend)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasTextLegend", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasTextLegend);
	}

	public OutcomeSetter LinkOutcomes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LinkOutcomes", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LinkOutcomes", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void LinkOutcomes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LinkOutcomes", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void LinkOutcomes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LinkOutcomes", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetButtonOpensURL(string buttonOpensURL)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ButtonOpensURL", typeof(string), -1, 0uL));
		Setter.SetFieldValue(buttonOpensURL);
	}
}
