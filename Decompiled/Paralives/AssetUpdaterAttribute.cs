using System;

[AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
public class AssetUpdaterAttribute : Attribute
{
	public int StartVersion;

	public Type AssetType;

	public bool MustSave;

	public AssetUpdaterAttribute(int startVersion, Type assetType, bool mustSave = false)
	{
		StartVersion = startVersion;
		AssetType = assetType;
		MustSave = mustSave;
	}
}
