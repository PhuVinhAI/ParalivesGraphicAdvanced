using Setting;

public class NotificationLocalizationParameterSetter : SetterAdHoc
{
	public NotificationLocalizationParameterSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetProperty(NotificationLocalizationProperty property)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Property", typeof(NotificationLocalizationProperty), -1, 0uL));
		Setter.SetFieldValue(property);
	}

	public void SetCharacterIndex(int characterIndex)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterIndex", typeof(int), -1, 0uL));
		Setter.SetFieldValue(characterIndex);
	}
}
