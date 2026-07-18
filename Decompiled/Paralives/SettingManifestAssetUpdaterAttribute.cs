using System;

[AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
public class SettingManifestAssetUpdaterAttribute : Attribute
{
	public int StartVersion;

	public Type SettingType;

	public SettingManifestAssetUpdaterAttribute(int startVersion, Type settingType)
	{
		StartVersion = startVersion;
		SettingType = settingType;
	}
}
