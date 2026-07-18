using System;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class AssetInspectorAttribute : Attribute
{
	public AssetType AssetType;

	public bool ShowEditButton = true;

	public AssetInspectorAttribute(AssetType assetType)
	{
		AssetType = assetType;
	}
}
