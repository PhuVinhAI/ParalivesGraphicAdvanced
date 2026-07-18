public class NewspaperArticleRaritySetter : SetterAdHoc
{
	public NewspaperArticleRaritySetter Reset()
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

	public void SetIsFallbackIfNoOtherArticles(bool isFallbackIfNoOtherArticles)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsFallbackIfNoOtherArticles", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isFallbackIfNoOtherArticles);
	}

	public void SetIsForced(bool isForced)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsForced", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isForced);
	}

	public void SetWeight(int weight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Weight", typeof(int), -1, 0uL));
		Setter.SetFieldValue(weight);
	}
}
