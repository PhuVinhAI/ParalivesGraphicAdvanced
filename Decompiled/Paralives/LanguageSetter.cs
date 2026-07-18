public class LanguageSetter : SetterAdHoc
{
	public LanguageSetter Reset()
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

	public void SetLocale(string locale)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Locale", typeof(string), -1, 0uL));
		Setter.SetFieldValue(locale);
	}

	public void SetLanguageModPackage(ulong languageModPackage)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LanguageModPackage", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(languageModPackage);
	}

	public void SetNeedsToFormatArtworkNames(bool needsToFormatArtworkNames)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NeedsToFormatArtworkNames", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(needsToFormatArtworkNames);
	}
}
