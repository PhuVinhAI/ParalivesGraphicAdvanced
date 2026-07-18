using Setting;

public class TranslationItemSetter : SetterAdHoc
{
	public TranslationItemSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetKey(string key)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Key", typeof(string), -1, 0uL));
		Setter.SetFieldValue(key);
	}

	public void SetValue(string value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(string), -1, 0uL));
		Setter.SetFieldValue(value);
	}

	public void SetInfoForTranslators(string infoForTranslators)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InfoForTranslators", typeof(string), -1, 0uL));
		Setter.SetFieldValue(infoForTranslators);
	}

	public void SetOriginalValue(string originalValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OriginalValue", typeof(string), -1, 0uL));
		Setter.SetFieldValue(originalValue);
	}

	public void SetDoNotTranslate(bool doNotTranslate)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DoNotTranslate", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(doNotTranslate);
	}

	public void SetLocalizationState(LocalizationState localizationState)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LocalizationState", typeof(LocalizationState), -1, 0uL));
		Setter.SetFieldValue(localizationState);
	}
}
