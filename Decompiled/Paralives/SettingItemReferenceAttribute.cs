using System;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class SettingItemReferenceAttribute : Attribute
{
	public Type SettingType;

	public string SettingArrayFieldName;

	public bool ShowNoneOption;

	public SettingItemReferenceAttribute(Type settingType, string settingArrayFieldName, bool showNoneOption = true)
	{
		SettingType = settingType;
		SettingArrayFieldName = settingArrayFieldName;
		ShowNoneOption = showNoneOption;
	}
}
