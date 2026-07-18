public class StoryCardPackSetter : SetterAdHoc
{
	public StoryCardPackSetter Reset()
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

	public void SetPackDescription(ulong packDescription)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PackDescription", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(packDescription);
	}

	public void SetPackImage(ulong packImage)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PackImage", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(packImage);
	}

	public void SetNumberOfCardsInPack(int numberOfCardsInPack)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfCardsInPack", typeof(int), -1, 0uL));
		Setter.SetFieldValue(numberOfCardsInPack);
	}
}
